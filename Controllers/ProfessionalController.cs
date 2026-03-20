using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MentalHealthSupportSystem.Data;

namespace MentalHealthSupportSystem.Controllers
{
    public class ProfessionalController : Controller
    {
        private readonly MentalHealthDbContext _context;

        public ProfessionalController(MentalHealthDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> FindProfessional()
        {
            var professionals = await _context.MentalHealthProfessionals
                .Where(p => p.IsAvailable)
                .ToListAsync();
            
            return View(professionals);
        }

        public async Task<IActionResult> EmergencyContact()
        {
            var professionals = await _context.MentalHealthProfessionals
                .Where(p => p.IsAvailable)
                .ToListAsync();
            
            return View(professionals);
        }
    }
}
