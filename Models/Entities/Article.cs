using System.ComponentModel.DataAnnotations;

namespace MentalHealthSupportSystem.Models.Entities
{
    public class Article
    {
        [Key]
        public int ArticleId { get; set; }
        
        [Required]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        public string Content { get; set; } = string.Empty;
        
        public string Summary { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        
        public DateTime PublishedDate { get; set; } = DateTime.Now;
        public bool IsPublished { get; set; } = true;
        public int ReadTime { get; set; } = 5; // minutes
    }
}
