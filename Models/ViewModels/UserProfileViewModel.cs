using System.ComponentModel.DataAnnotations;

namespace MentalHealthSupportSystem.Models.ViewModels
{
    public class UserProfileViewModel
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }
        
        public string Gender { get; set; } = string.Empty;
        
        public DateTime MemberSince { get; set; }
        public int TotalAssessments { get; set; }
        public DateTime? LastAssessment { get; set; }
    }
}
