using MentalHealthSupportSystem.Models.Entities;

namespace MentalHealthSupportSystem.Models.ViewModels
{
    public class DashboardViewModel
    {
        public string UserName { get; set; } = string.Empty;
        public bool HasTakenAssessment { get; set; }
        public DateTime LastAssessmentDate { get; set; }
        public string SeverityLevel { get; set; } = string.Empty;
        public int LastSeverityScore { get; set; }  // int, not int?
        public List<MentalHealthAssessment> RecentAssessments { get; set; } = new List<MentalHealthAssessment>();
        public List<CopingStrategy> RecommendedStrategies { get; set; } = new List<CopingStrategy>();
    }
}
