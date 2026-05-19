using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AthexPix.Data;
using AthexPix.Models;

namespace AthexPix.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var wallpapers = await _context.Wallpapers
                .Include(w => w.Category)
                .Select(w => new {
                    id = w.Id,
                    title = w.Title,
                    category = w.Category != null ? w.Category.Name : "Uncategorized",
                    resolution = w.Resolution,
                    src = w.Src
                })
                .ToListAsync();

            var categories = await _context.Categories
                .Select(c => c.Name)
                .ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.WallpapersJson = System.Text.Json.JsonSerializer.Serialize(wallpapers);

            return View();
        }
    }
}
