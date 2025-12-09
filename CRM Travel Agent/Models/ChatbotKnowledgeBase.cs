using System.ComponentModel.DataAnnotations;

namespace CRM_Travel_Agent.Models
{
    public class ChatbotKnowledgeBase
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Question { get; set; }

        [Required]
        public string Answer { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        public int? DepartmentId { get; set; }
        public Department? Department { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
