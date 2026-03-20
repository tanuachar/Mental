using System.ComponentModel.DataAnnotations;

namespace MentalHealthSupportSystem.Models.Entities
{
    public class MentalHealthProfessional
    {
        [Key]
        public int ProfessionalId { get; set; }
        
        [Required]
        public string Name { get; set; } = string.Empty;
        
        public string Specialization { get; set; } = string.Empty;
        
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
        
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
    }
}
