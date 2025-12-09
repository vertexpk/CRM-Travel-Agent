using Microsoft.AspNetCore.Mvc;
using CRM_Travel_Agent.Services;
using CRM_Travel_Agent.Models;
using CRM_Travel_Agent.Models.ViewModels;

namespace CRM_Travel_Agent.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly IDepartmentService _departmentService;

        public AccountController(IUserService userService, IDepartmentService departmentService)
        {
            _userService = userService;
            _departmentService = departmentService;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            // If already logged in, redirect to dashboard
            if (HttpContext.Session.GetInt32("UserId").HasValue)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var users = await _userService.GetAllUsersAsync();
            var user = users.FirstOrDefault(u => 
                u.Email.ToLower() == model.Email.ToLower() && 
                u.PasswordHash == model.Password && // TODO: Use proper password hashing
                u.IsActive);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            // Set session
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetInt32("UserRole", (int)user.Role);
            if (user.DepartmentId.HasValue)
            {
                HttpContext.Session.SetInt32("UserDepartmentId", user.DepartmentId.Value);
            }

            TempData["Success"] = $"Welcome back, {user.Name}!";

            // Redirect to return URL or dashboard
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public async Task<IActionResult> Signup()
        {
            // If already logged in, redirect to dashboard
            if (HttpContext.Session.GetInt32("UserId").HasValue)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            var departments = await _departmentService.GetAllDepartmentsAsync();
            var model = new SignupViewModel
            {
                Departments = departments
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Signup(SignupViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Departments = await _departmentService.GetAllDepartmentsAsync();
                return View(model);
            }

            // Check if email already exists
            var users = await _userService.GetAllUsersAsync();
            if (users.Any(u => u.Email.ToLower() == model.Email.ToLower()))
            {
                ModelState.AddModelError("Email", "Email already registered.");
                model.Departments = await _departmentService.GetAllDepartmentsAsync();
                return View(model);
            }

            // Create new user
            var user = new User
            {
                Name = model.Name,
                Email = model.Email,
                PasswordHash = model.Password, // TODO: Use proper password hashing
                Role = model.Role,
                DepartmentId = model.DepartmentId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // For signup, we'll use system user (ID 1) as creator
            var createdUser = await _userService.CreateUserAsync(user, 1);

            if (createdUser != null)
            {
                // Auto login after signup
                HttpContext.Session.SetInt32("UserId", createdUser.Id);
                HttpContext.Session.SetString("UserName", createdUser.Name);
                HttpContext.Session.SetString("UserEmail", createdUser.Email);
                HttpContext.Session.SetInt32("UserRole", (int)createdUser.Role);
                if (createdUser.DepartmentId.HasValue)
                {
                    HttpContext.Session.SetInt32("UserDepartmentId", createdUser.DepartmentId.Value);
                }

                TempData["Success"] = "Account created successfully! Welcome to CRM Travel Agent.";
                return RedirectToAction("Index", "Dashboard");
            }

            ModelState.AddModelError("", "Failed to create account. Please try again.");
            model.Departments = await _departmentService.GetAllDepartmentsAsync();
            return View(model);
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "You have been logged out successfully.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
            {
                return RedirectToAction("Login");
            }

            var user = await _userService.GetUserByIdAsync(userId.Value);
            if (user == null)
            {
                return RedirectToAction("Login");
            }

            return View(user);
        }
    }
}
