using CRM_Travel_Agent.Models;
using CRM_Travel_Agent.Services;
using System.ComponentModel.DataAnnotations;

namespace CRM_Travel_Agent.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }

    public class SignupViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Role is required")]
        public UserRole Role { get; set; }

        public int? DepartmentId { get; set; }

        public List<Department> Departments { get; set; } = new();
    }

    public class UserListViewModel
    {
        public List<User> Users { get; set; } = new();
        public UserRole? FilterRole { get; set; }
        public int? FilterDepartment { get; set; }
        public List<Department> Departments { get; set; } = new();
    }

    public class CreateUserViewModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }
        public int? DepartmentId { get; set; }
        public List<Department> Departments { get; set; } = new();
    }

    public class UserDetailViewModel
    {
        public User User { get; set; }
        public List<Ticket> AssignedTickets { get; set; } = new();
        public AssigneePerformance? Performance { get; set; }
    }
}
