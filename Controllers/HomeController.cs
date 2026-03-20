using Microsoft.AspNetCore.Mvc;
using MentalHealthSupportSystem.Models.ViewModels;
using MentalHealthSupportSystem.Services;
using MentalHealthSupportSystem.Models.Entities;

namespace MentalHealthSupportSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAssessmentService _assessmentService;

        public HomeController(IAssessmentService assessmentService)
        {
            _assessmentService = assessmentService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            var userName = HttpContext.Session.GetString("UserName") ?? "User";
            var latestAssessment = await _assessmentService.GetLatestAssessmentAsync(userId.Value);
            var recentAssessments = await _assessmentService.GetUserAssessmentsAsync(userId.Value);

            var dashboardModel = new DashboardViewModel
            {
                UserName = userName,
                HasTakenAssessment = latestAssessment != null,
                LastAssessmentDate = latestAssessment?.AssessmentDate ?? DateTime.Now,
                SeverityLevel = latestAssessment != null ? DetermineSeverityLevel(latestAssessment.SeverityScore) : "None",
                LastSeverityScore = latestAssessment?.SeverityScore ?? 0,
                RecentAssessments = recentAssessments.Take(5).ToList(),
                RecommendedStrategies = new List<CopingStrategy>()
            };

            if (latestAssessment != null)
            {
                string severityLevel = DetermineSeverityLevel(latestAssessment.SeverityScore);
                dashboardModel.RecommendedStrategies = await _assessmentService.GetRecommendedStrategiesAsync(severityLevel);
            }

            return View(dashboardModel);
        }

        public IActionResult Privacy()
        {
            return View();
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
