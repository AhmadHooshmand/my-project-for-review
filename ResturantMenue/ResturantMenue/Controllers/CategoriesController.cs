using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResturantMenue.Models;
using ResturantMenue.Data;

namespace ResturantMenue.Controllers
{
    public class CategoriesController : Controller
    {

        private readonly ResturantDbContext _context;

        public CategoriesController(ResturantDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> MainPage()
        {
            var categories = await _context.Categories.ToListAsync();
            return View(categories);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }
                _context.Add(category);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(MainPage));
            
            
        }

        public IActionResult Edit(int Id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == Id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                return View(category);
            }

            _context.Categories.Update(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(MainPage));
        }

        public async Task<IActionResult> Details (int? Id)
        {
            if (Id == null)
                return NotFound();

            var category = await _context.Categories.Include(c=> c.Foods).FirstOrDefaultAsync(c => c.Id == Id);
            
            if (category == null)
                return NotFound();
            return View(category);
        }





        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var category = await _context.Categories
                .Include(c => c.Foods)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound();

            return View(category);
        }



        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Foods)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound();

            // اگر غذا داشته باشد نمی‌گذاریم حذف شود
            if (category.Foods.Any())
            {
                ModelState.AddModelError("", "این دسته‌بند دارد و قابل حذف نیست.");
                return View(category);
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MainPage));
        }


    }
}
