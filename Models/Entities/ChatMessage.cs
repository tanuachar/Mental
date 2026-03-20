using System.ComponentModel.DataAnnotations;

namespace MentalHealthSupportSystem.Models.Entities
{
    public class ChatMessage
    {
        [Key]
        public int MessageId { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public string Message { get; set; } = string.Empty;
        
        public string Response { get; set; } = string.Empty;
        public DateTime MessageTime { get; set; } = DateTime.Now;
        public bool IsUrgent { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
    }
}
