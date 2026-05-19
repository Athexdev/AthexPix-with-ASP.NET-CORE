using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AthexPix.Data;
using AthexPix.Models;

namespace AthexPix.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // Dashboard Home: Lists all wallpapers
        public async Task<IActionResult> Index()
        {
            var wallpapers = await _context.Wallpapers
                .Include(w => w.Category)
                .OrderByDescending(w => w.Id)
                .ToListAsync();

            return View(wallpapers);
        }

        // Upload Wallpaper GET
        [HttpGet]
        public async Task<IActionResult> Upload()
        {
            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            return View();
        }

        // Upload Wallpaper POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(string title, string resolution, int categoryId, IFormFile wallpaperFile)
        {
            if (string.IsNullOrEmpty(title))
            {
                ModelState.AddModelError("title", "Title is required");
            }
            if (categoryId <= 0)
            {
                ModelState.AddModelError("categoryId", "Please select a valid category");
            }
            if (wallpaperFile == null || wallpaperFile.Length == 0)
            {
                ModelState.AddModelError("wallpaperFile", "Please upload a wallpaper image file");
            }

            if (ModelState.IsValid && wallpaperFile != null)
            {
                // Ensure uploads directory exists
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Generate unique file name
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(wallpaperFile.FileName);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Save file to disk
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await wallpaperFile.CopyToAsync(fileStream);
                }

                // Save to database
                var wallpaper = new Wallpaper
                {
                    Title = title,
                    Resolution = resolution,
                    CategoryId = categoryId,
                    Src = "/uploads/" + uniqueFileName
                };

                _context.Wallpapers.Add(wallpaper);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Wallpaper uploaded successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", categoryId);
            return View();
        }

        // Edit Wallpaper GET
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var wallpaper = await _context.Wallpapers.FindAsync(id);
            if (wallpaper == null)
            {
                return NotFound();
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", wallpaper.CategoryId);
            return View(wallpaper);
        }

        // Edit Wallpaper POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string title, string resolution, int categoryId, IFormFile? wallpaperFile)
        {
            var wallpaper = await _context.Wallpapers.FindAsync(id);
            if (wallpaper == null)
            {
                return NotFound();
            }

            if (string.IsNullOrEmpty(title))
            {
                ModelState.AddModelError("title", "Title is required");
            }

            if (ModelState.IsValid)
            {
                wallpaper.Title = title;
                wallpaper.Resolution = resolution;
                wallpaper.CategoryId = categoryId;

                // Handle optional replacement file upload
                if (wallpaperFile != null && wallpaperFile.Length > 0)
                {
                    // Delete old local file if it exists and is in /uploads
                    if (wallpaper.Src.StartsWith("/uploads/"))
                    {
                        string oldFilePath = Path.Combine(_webHostEnvironment.WebRootPath, wallpaper.Src.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    // Save new file
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(wallpaperFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await wallpaperFile.CopyToAsync(fileStream);
                    }

                    wallpaper.Src = "/uploads/" + uniqueFileName;
                }

                _context.Update(wallpaper);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Wallpaper updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", wallpaper.CategoryId);
            return View(wallpaper);
        }

        // Delete Wallpaper POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var wallpaper = await _context.Wallpapers.FindAsync(id);
            if (wallpaper != null)
            {
                // Delete physical file if it exists
                if (wallpaper.Src.StartsWith("/uploads/"))
                {
                    string filePath = Path.Combine(_webHostEnvironment.WebRootPath, wallpaper.Src.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.Wallpapers.Remove(wallpaper);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Wallpaper deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        // Manage Categories
        [HttpGet]
        public async Task<IActionResult> Categories()
        {
            var categories = await _context.Categories
                .Include(c => c.Wallpapers)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(categories);
        }

        // Add Category POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCategory(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                TempData["ErrorMessage"] = "Category name cannot be empty.";
                return RedirectToAction(nameof(Categories));
            }

            var categoryExists = await _context.Categories.AnyAsync(c => c.Name.ToLower() == name.ToLower());
            if (categoryExists)
            {
                TempData["ErrorMessage"] = "Category already exists.";
                return RedirectToAction(nameof(Categories));
            }

            var category = new Category { Name = name };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Category '{name}' added successfully!";
            return RedirectToAction(nameof(Categories));
        }

        // Delete Category POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.Include(c => c.Wallpapers).FirstOrDefaultAsync(c => c.Id == id);
            if (category != null)
            {
                // Delete physical image files of wallpapers in this category
                foreach (var wallpaper in category.Wallpapers)
                {
                    if (wallpaper.Src.StartsWith("/uploads/"))
                    {
                        string filePath = Path.Combine(_webHostEnvironment.WebRootPath, wallpaper.Src.TrimStart('/'));
                        if (System.IO.File.Exists(filePath))
                        {
                            System.IO.File.Delete(filePath);
                        }
                    }
                }

                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Category '{category.Name}' and its associated wallpapers deleted successfully!";
            }

            return RedirectToAction(nameof(Categories));
        }
    }
}
