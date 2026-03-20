using Microsoft.EntityFrameworkCore;
using MentalHealthSupportSystem.Data;
using MentalHealthSupportSystem.Models.Entities;
using MentalHealthSupportSystem.Models.ViewModels;

namespace MentalHealthSupportSystem.Services
{
    public class AssessmentService : IAssessmentService
    {
        private readonly MentalHealthDbContext _context;

        public AssessmentService(MentalHealthDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CreateAssessmentAsync(AssessmentViewModel model, int userId)
        {
            try
            {
                int severityScore = CalculateSeverityScore(model);
                string severityLevel = DetermineSeverityLevel(severityScore);

                var assessment = new MentalHealthAssessment
                {
                    UserId = userId,
                    MoodLevel = model.MoodLevel,
                    StressLevel = model.StressLevel,
                    SleepQuality = model.SleepQuality,
                    AnxietyLevel = model.AnxietyLevel,
                    SuicidalThoughts = model.SuicidalThoughts,
                    SeverityScore = severityScore,
                    AssessmentDate = DateTime.Now
                };

                _context.MentalHealthAssessments.Add(assessment);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<CopingStrategy>> GetRecommendedStrategiesAsync(string severityLevel)
        {
            return await _context.CopingStrategies
                .Where(s => s.SeverityLevel == severityLevel && s.IsActive)
                .ToListAsync();
        }

        public async Task<MentalHealthAssessment?> GetLatestAssessmentAsync(int userId)
        {
            return await _context.MentalHealthAssessments
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AssessmentDate)
                .FirstOrDefaultAsync();
        }

        public async Task<List<MentalHealthAssessment>> GetUserAssessmentsAsync(int userId)
        {
            return await _context.MentalHealthAssessments
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AssessmentDate)
                .ToListAsync();
        }

        private int CalculateSeverityScore(AssessmentViewModel model)
        {
            int score = 0;
            score += (6 - model.MoodLevel);
            score += model.StressLevel;
            score += (6 - model.SleepQuality);
            score += model.AnxietyLevel;
            return score;
        }

        private string DetermineSeverityLevel(int score)
        {
            if (score >= 20)
                return "High";
            else if (score >= 12)
                return "Medium";
            else
                return "Low";
        }
    }
}
