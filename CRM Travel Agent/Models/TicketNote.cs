using System.ComponentModel.DataAnnotations;

namespace CRM_Travel_Agent.Models
{
    public class TicketNote
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TicketId { get; set; }
        public Ticket Ticket { get; set; }

        [Required]
        public int CreatedById { get; set; }
        public User CreatedBy { get; set; }

        [Required]
        public string Content { get; set; }

        public bool IsInternal { get; set; } = false; // Internal notes visible only to admin/sub-admin

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
