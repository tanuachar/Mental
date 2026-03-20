using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MentalHealthSupportSystem.Data;

namespace MentalHealthSupportSystem.Controllers
{
    public class ArticleController : Controller
    {
        private readonly MentalHealthDbContext _context;
        
        public ArticleController(MentalHealthDbContext context)
        {
            _context = context;
        }
        
        public async Task<IActionResult> Index()
        {
            var articles = await _context.Articles
                .Where(a => a.IsPublished)
                .OrderByDescending(a => a.PublishedDate)
                .ToListAsync();
                
            return View(articles);
        }
        
        public async Task<IActionResult> Details(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null || !article.IsPublished)
                return NotFound();
                
            return View(article);
        }
        
        public async Task<IActionResult> ByCategory(string category)
        {
            var articles = await _context.Articles
                .Where(a => a.IsPublished && a.Category == category)
                .OrderByDescending(a => a.PublishedDate)
                .ToListAsync();
                
            ViewBag.Category = category;
            return View("Index", articles);
        }
    }
}
