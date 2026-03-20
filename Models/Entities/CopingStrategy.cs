using System.ComponentModel.DataAnnotations;

namespace MentalHealthSupportSystem.Models.Entities
{
    public class CopingStrategy
    {
        [Key]
        public int StrategyId { get; set; }
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public string Category { get; set; } = string.Empty;
        
        [Required]
        public string SeverityLevel { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
    }
}
