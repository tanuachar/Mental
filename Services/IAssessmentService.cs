using MentalHealthSupportSystem.Models.Entities;
using MentalHealthSupportSystem.Models.ViewModels;

namespace MentalHealthSupportSystem.Services
{
    public interface IAssessmentService
    {
        Task<bool> CreateAssessmentAsync(AssessmentViewModel model, int userId);
        Task<List<CopingStrategy>> GetRecommendedStrategiesAsync(string severityLevel);
        Task<MentalHealthAssessment?> GetLatestAssessmentAsync(int userId);
        Task<List<MentalHealthAssessment>> GetUserAssessmentsAsync(int userId);
    }
}
