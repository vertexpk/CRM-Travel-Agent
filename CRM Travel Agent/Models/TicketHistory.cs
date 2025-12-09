using System.ComponentModel.DataAnnotations;

namespace CRM_Travel_Agent.Models
{
    public class TicketHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; }

        [Required]
        public int ChangedById { get; set; }
        public User ChangedBy { get; set; }

        [Required]
        [StringLength(100)]
        public string Action { get; set; } // e.g., "Status Changed", "Assigned", "Note Added"

        [StringLength(100)]
        public string? OldValue { get; set; }

        [StringLength(100)]
        public string? NewValue { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
