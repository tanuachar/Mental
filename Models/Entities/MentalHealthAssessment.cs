using System.ComponentModel.DataAnnotations;

namespace MentalHealthSupportSystem.Models.Entities
{
    public class MentalHealthAssessment
    {
        [Key]
        public int AssessmentId { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Range(1, 5)]
        public int MoodLevel { get; set; }
        
        [Range(1, 5)]
        public int StressLevel { get; set; }
        
        [Range(1, 5)]
        public int SleepQuality { get; set; }
        
        [Range(1, 5)]
        public int AnxietyLevel { get; set; }
        
        public bool SuicidalThoughts { get; set; }
        
        public int SeverityScore { get; set; }  // Changed from int? to int
        
        public DateTime AssessmentDate { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
    }
}
