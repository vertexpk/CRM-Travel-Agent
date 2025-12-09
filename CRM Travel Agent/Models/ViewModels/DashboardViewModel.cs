using CRM_Travel_Agent.Services;

namespace CRM_Travel_Agent.Models.ViewModels
{
    public class DashboardViewModel
    {
        public DashboardMetrics Metrics { get; set; }
        public List<Ticket> RecentTickets { get; set; } = new();
        public List<Notification> RecentNotifications { get; set; } = new();
        public User CurrentUser { get; set; }
    }
}
