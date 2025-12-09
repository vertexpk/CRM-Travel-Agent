using System.ComponentModel.DataAnnotations;

namespace CRM_Travel_Agent.Models
{
    public enum UserRole
    {
        Admin,
        SubAdmin,
        Assignee
    }

    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        public int? CreatedById { get; set; }
        public User? CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
        public ICollection<TicketNote> TicketNotes { get; set; } = new List<TicketNote>();
    }
}
