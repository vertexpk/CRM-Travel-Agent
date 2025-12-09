using CRM_Travel_Agent.Models;
using CRM_Travel_Agent.Data;
using Microsoft.EntityFrameworkCore;

namespace CRM_Travel_Agent.Services
{
    public interface IUserService
    {
        Task<User?> GetUserByIdAsync(int id);
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> CreateUserAsync(User user, int createdById);
        Task<bool> CanCreateUserAsync(int creatorId, UserRole roleToCreate);
        Task<List<User>> GetUsersByDepartmentAsync(int departmentId);
        Task<List<User>> GetAssigneesByDepartmentAsync(int departmentId);
        Task<List<User>> GetAllUsersAsync();
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeactivateUserAsync(int userId);
    }

    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Department)
                .Include(u => u.CreatedBy)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Department)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> CreateUserAsync(User user, int createdById)
        {
            var creator = await GetUserByIdAsync(createdById);
            if (creator == null || !await CanCreateUserAsync(createdById, user.Role))
            {
                return null;
            }

            user.CreatedById = createdById;
            user.CreatedAt = DateTime.UtcNow;

            // If creator is SubAdmin, assign to their department
            if (creator.Role == UserRole.SubAdmin)
            {
                user.DepartmentId = creator.DepartmentId;
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task<bool> CanCreateUserAsync(int creatorId, UserRole roleToCreate)
        {
            var creator = await GetUserByIdAsync(creatorId);
            if (creator == null) return false;

            // Admin can create SubAdmin and Assignee
            if (creator.Role == UserRole.Admin)
            {
                return roleToCreate == UserRole.SubAdmin || roleToCreate == UserRole.Assignee;
            }

            // SubAdmin can only create Assignee
            if (creator.Role == UserRole.SubAdmin)
            {
                return roleToCreate == UserRole.Assignee;
            }

            // Assignee cannot create anyone
            return false;
        }

        public async Task<List<User>> GetUsersByDepartmentAsync(int departmentId)
        {
            return await _context.Users
                .Where(u => u.DepartmentId == departmentId && u.IsActive)
                .Include(u => u.Department)
                .ToListAsync();
        }

        public async Task<List<User>> GetAssigneesByDepartmentAsync(int departmentId)
        {
            return await _context.Users
                .Where(u => u.DepartmentId == departmentId && u.Role == UserRole.Assignee && u.IsActive)
                .ToListAsync();
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(u => u.Department)
                .Where(u => u.IsActive)
                .OrderBy(u => u.Name)
                .ToListAsync();
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            _context.Users.Update(user);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> DeactivateUserAsync(int userId)
        {
            var user = await GetUserByIdAsync(userId);
            if (user == null) return false;

            user.IsActive = false;
            return await UpdateUserAsync(user);
        }
    }
}
