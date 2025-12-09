using System.ComponentModel.DataAnnotations;

namespace CRM_Travel_Agent.Models
{
    public enum NotificationType
    {
        NewTicket,
        TicketAssigned,
        TicketStatusChanged,
        TicketClosed,
        NewNote,
        SlaWarning
    }

    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }

        [Required]
        public NotificationType Type { get; set; }

        [Required]
        [StringLength(500)]
        public string Message { get; set; }

        public int? TicketId { get; set; }
        public Ticket? Ticket { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReadAt { get; set; }
    }
}
