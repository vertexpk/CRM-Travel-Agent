using CRM_Travel_Agent.Models;

namespace CRM_Travel_Agent.Models.ViewModels
{
    public class TicketListViewModel
    {
        public List<Ticket> Tickets { get; set; } = new();
        public TicketStatus? FilterStatus { get; set; }
        public int? FilterDepartment { get; set; }
        public int? FilterAssignee { get; set; }
        public DateTime? FilterStartDate { get; set; }
        public DateTime? FilterEndDate { get; set; }
        public int TotalCount { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public List<Department> Departments { get; set; } = new();
        public List<User> Users { get; set; } = new();
    }

    public class TicketDetailViewModel
    {
        public Ticket Ticket { get; set; }
        public List<TicketNote> Notes { get; set; } = new();
        public List<TicketHistory> History { get; set; } = new();
        public List<User> AvailableAssignees { get; set; } = new();
        public List<Department> AvailableDepartments { get; set; } = new();
        public bool CanEdit { get; set; }
        public bool CanAssign { get; set; }
        public bool CanClose { get; set; }
    }

    public class CreateTicketViewModel
    {
        public string Subject { get; set; }
        public string Content { get; set; }
        public string SenderEmail { get; set; }
        public string? SenderPhone { get; set; }
        public string? SenderName { get; set; }
        public int? DepartmentId { get; set; }
        public int Priority { get; set; } = 1;
        public List<Department> Departments { get; set; } = new();
    }
}
