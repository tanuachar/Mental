using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MentalHealthSupportSystem.Data;
using MentalHealthSupportSystem.Models.ViewModels;
using MentalHealthSupportSystem.Services;

namespace MentalHealthSupportSystem.Controllers
{
    public class ProfileController : Controller
    {
        private readonly MentalHealthDbContext _context;
        private readonly IAuthService _authService;
        
        public ProfileController(MentalHealthDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }
        
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");
                
            var user = await _authService.GetUserByIdAsync(userId.Value);
            if (user == null)
                return RedirectToAction("Login", "Account");
                
            var assessmentCount = await _context.MentalHealthAssessments
                .CountAsync(a => a.UserId == userId.Value);
                
            var lastAssessment = await _context.MentalHealthAssessments
                .Where(a => a.UserId == userId.Value)
                .OrderByDescending(a => a.AssessmentDate)
                .FirstOrDefaultAsync();
                
            var profileModel = new UserProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber ?? string.Empty,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender ?? string.Empty,
                MemberSince = user.CreatedDate,
                TotalAssessments = assessmentCount,
                LastAssessment = lastAssessment?.AssessmentDate
            };
            
            return View(profileModel);
        }
        
        [HttpPost]
        public async Task<IActionResult> UpdateProfile(UserProfileViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");
                
            if (!ModelState.IsValid)
                return View("Index", model);
                
            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null)
                return RedirectToAction("Login", "Account");
                
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.DateOfBirth = model.DateOfBirth;
            user.Gender = model.Gender;
            
            await _context.SaveChangesAsync();
            
            // Update session
            HttpContext.Session.SetString("UserName", $"{user.FirstName} {user.LastName}");
            
            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction("Index");
        }
        
        public IActionResult ChangePassword()
        {
            return View();
        }
        
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");
                
            if (!ModelState.IsValid)
                return View(model);
                
            var user = await _context.Users.FindAsync(userId.Value);
            if (user == null || !_authService.VerifyPassword(model.CurrentPassword, user.PasswordHash))
            {
                ModelState.AddModelError("CurrentPassword", "Current password is incorrect");
                return View(model);
            }
            
            user.PasswordHash = _authService.HashPassword(model.NewPassword);
            await _context.SaveChangesAsync();
            
            TempData["Success"] = "Password changed successfully!";
            return RedirectToAction("Index");
        }
    }
}
