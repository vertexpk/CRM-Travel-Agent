using Microsoft.AspNetCore.Mvc;
using CRM_Travel_Agent.Services;
using CRM_Travel_Agent.Models;
using CRM_Travel_Agent.Models.ViewModels;
using CRM_Travel_Agent.Filters;

namespace CRM_Travel_Agent.Controllers
{
    [SessionAuth]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;
        private readonly IDepartmentService _departmentService;
        private readonly IDashboardService _dashboardService;

        public UsersController(
            IUserService userService,
            IDepartmentService departmentService,
            IDashboardService dashboardService)
        {
            _userService = userService;
            _departmentService = departmentService;
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(UserRole? role = null, int? departmentId = null)
        {
            var users = await _userService.GetAllUsersAsync();
            var departments = await _departmentService.GetAllDepartmentsAsync();
            
            // Apply filters
            if (role.HasValue)
            {
                users = users.Where(u => u.Role == role.Value).ToList();
            }
            
            if (departmentId.HasValue)
            {
                users = users.Where(u => u.DepartmentId == departmentId.Value).ToList();
            }
            
            var viewModel = new UserListViewModel
            {
                Users = users,
                FilterRole = role,
                FilterDepartment = departmentId,
                Departments = departments
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            
            var viewModel = new CreateUserViewModel
            {
                Departments = departments
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Departments = await _departmentService.GetAllDepartmentsAsync();
                return View(model);
            }

            // TODO: Get current user from session
            var currentUserId = 1;

            // TODO: Hash password properly
            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                PasswordHash = model.Password, // Should use proper password hashing
                Role = model.Role,
                DepartmentId = model.DepartmentId
            };

            var result = await _userService.CreateUserAsync(user, currentUserId);

            if (result != null)
            {
                TempData["Success"] = "User created successfully";
                return RedirectToAction(nameof(Details), new { id = result.Id });
            }

            TempData["Error"] = "Failed to create user. Check permissions.";
            model.Departments = await _departmentService.GetAllDepartmentsAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var viewModel = new UserDetailViewModel
            {
                User = user
            };

            if (user.Role == UserRole.Assignee)
            {
                var performers = await _dashboardService.GetTopPerformersAsync(user.DepartmentId);
                viewModel.Performance = performers.FirstOrDefault(p => p.UserId == id);
            }

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Deactivate(int id)
        {
            var result = await _userService.DeactivateUserAsync(id);

            if (result)
            {
                TempData["Success"] = "User deactivated successfully";
            }
            else
            {
                TempData["Error"] = "Failed to deactivate user";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
