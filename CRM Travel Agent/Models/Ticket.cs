using System.ComponentModel.DataAnnotations;

namespace CRM_Travel_Agent.Models
{
    public enum TicketStatus
    {
        Active,
        Pending,
        Closed
    }

    public enum MessageSource
    {
        WhatsApp,
        Email,
        Manual
    }

    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string TicketNumber { get; set; }

        [Required]
        [StringLength(200)]
        public string Subject { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        public TicketStatus Status { get; set; } = TicketStatus.Active;

        [Required]
        public MessageSource Source { get; set; }

        [StringLength(255)]
        public string SenderEmail { get; set; }

        [StringLength(50)]
        public string? SenderPhone { get; set; }

        [StringLength(100)]
        public string? SenderName { get; set; }

        // Email tracking to prevent duplicates
        [StringLength(500)]
        public string? EmailMessageId { get; set; }

        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        public int? AssignedToId { get; set; }
        public User? AssignedTo { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? AssignedAt { get; set; }
        public DateTime? ClosedAt { get; set; }

        public int? ClosedById { get; set; }
        public User? ClosedBy { get; set; }

        // SLA Tracking
        public DateTime? FirstResponseAt { get; set; }
        public DateTime? SlaDeadline { get; set; }

        public int Priority { get; set; } = 1; // 1-Low, 2-Medium, 3-High, 4-Urgent

        // Navigation properties
        public ICollection<TicketNote> Notes { get; set; } = new List<TicketNote>();
        public ICollection<TicketHistory> History { get; set; } = new List<TicketHistory>();
    }
}
