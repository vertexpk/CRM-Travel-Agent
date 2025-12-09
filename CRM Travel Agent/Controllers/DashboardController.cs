using Microsoft.AspNetCore.Mvc;
using CRM_Travel_Agent.Services;
using CRM_Travel_Agent.Models.ViewModels;
using CRM_Travel_Agent.Filters;

namespace CRM_Travel_Agent.Controllers
{
    [SessionAuth]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly ITicketService _ticketService;
        private readonly INotificationService _notificationService;

        public DashboardController(
            IDashboardService dashboardService,
            ITicketService ticketService,
            INotificationService notificationService)
        {
            _dashboardService = dashboardService;
            _ticketService = ticketService;
            _notificationService = notificationService;
        }

        public async Task<IActionResult> Index(int? departmentId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            // TODO: Get current user from session/authentication
            var currentUserId = 1; // Placeholder

            var metrics = await _dashboardService.GetDashboardMetricsAsync(departmentId, startDate, endDate);
            
            var recentTickets = await _ticketService.GetTicketsByStatusAsync(Models.TicketStatus.Active);
            var notifications = await _notificationService.GetUserNotificationsAsync(currentUserId, unreadOnly: true);

            var viewModel = new DashboardViewModel
            {
                Metrics = metrics,
                RecentTickets = recentTickets.Take(10).ToList(),
                RecentNotifications = notifications.Take(5).ToList()
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> GetMetrics(int? departmentId = null)
        {
            var metrics = await _dashboardService.GetDashboardMetricsAsync(departmentId);
            return Json(metrics);
        }

        [HttpGet]
        public async Task<IActionResult> TopPerformers(int? departmentId = null)
        {
            var performers = await _dashboardService.GetTopPerformersAsync(departmentId);
            return Json(performers);
        }

        [HttpGet]
        public async Task<IActionResult> DepartmentStats()
        {
            var stats = await _dashboardService.GetDepartmentStatisticsAsync();
            return Json(stats);
        }

        [HttpGet]
        public async Task<IActionResult> OverdueTickets()
        {
            var tickets = await _dashboardService.GetOverdueTicketsAsync();
            return Json(tickets);
        }
    }
}
