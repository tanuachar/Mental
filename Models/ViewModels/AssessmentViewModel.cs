using System.ComponentModel.DataAnnotations;

namespace MentalHealthSupportSystem.Models.ViewModels
{
    public class AssessmentViewModel
    {
        [Required(ErrorMessage = "Please rate your mood")]
        [Range(1, 5, ErrorMessage = "Please rate your mood from 1 to 5")]
        [Display(Name = "How would you rate your overall mood today? (1=Very Poor, 5=Excellent)")]
        public int MoodLevel { get; set; }
        
        [Required(ErrorMessage = "Please rate your stress level")]
        [Range(1, 5, ErrorMessage = "Please rate your stress from 1 to 5")]
        [Display(Name = "How stressed do you feel? (1=Not Stressed, 5=Extremely Stressed)")]
        public int StressLevel { get; set; }
        
        [Required(ErrorMessage = "Please rate your sleep quality")]
        [Range(1, 5, ErrorMessage = "Please rate your sleep from 1 to 5")]
        [Display(Name = "How would you rate your sleep quality? (1=Very Poor, 5=Excellent)")]
        public int SleepQuality { get; set; }
        
        [Required(ErrorMessage = "Please rate your anxiety level")]
        [Range(1, 5, ErrorMessage = "Please rate your anxiety from 1 to 5")]
        [Display(Name = "How anxious do you feel? (1=Not Anxious, 5=Extremely Anxious)")]
        public int AnxietyLevel { get; set; }
        
        [Display(Name = "Are you having thoughts of self-harm or suicide?")]
        public bool SuicidalThoughts { get; set; }
    }
}
