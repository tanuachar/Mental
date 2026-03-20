using Microsoft.AspNetCore.Mvc;
using MentalHealthSupportSystem.Models.ViewModels;
using MentalHealthSupportSystem.Services;

namespace MentalHealthSupportSystem.Controllers
{
    public class AssessmentController : Controller
    {
        private readonly IAssessmentService _assessmentService;

        public AssessmentController(IAssessmentService assessmentService)
        {
            _assessmentService = assessmentService;
        }

        [HttpGet]
        public IActionResult TakeAssessment()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> TakeAssessment(AssessmentViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (!userId.HasValue)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            if (model.SuicidalThoughts)
            {
                TempData["Critical"] = "Please seek immediate help. You are being directed to crisis resources.";
                return RedirectToAction("EmergencyContact", "Professional");
            }

            var result = await _assessmentService.CreateAssessmentAsync(model, userId.Value);

            if (result)
            {
                var latestAssessment = await _assessmentService.GetLatestAssessmentAsync(userId.Value);
                if (latestAssessment != null)
                {
                    string severityLevel = DetermineSeverityLevel(latestAssessment.SeverityScore);
                    var strategies = await _assessmentService.GetRecommendedStrategiesAsync(severityLevel);
                    
                    ViewBag.SeverityLevel = severityLevel;
                    ViewBag.SeverityScore = latestAssessment.SeverityScore;
                    
                    return View("ShowRecommendations", strategies);
                }
            }

            TempData["Error"] = "Failed to save assessment. Please try again.";
            return RedirectToAction("TakeAssessment");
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
