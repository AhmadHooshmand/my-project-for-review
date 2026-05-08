using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResturantMenue.Data;
using ResturantMenue.Models;


public class FoodController : Controller
{
    private readonly ResturantDbContext _context;

    public FoodController(ResturantDbContext context)
    {
        _context = context;
    }


    public async Task<IActionResult> Index()
    {
        var food = await _context.Foods.Include(f => f.Category).ToListAsync();
        return View(food);
    }

    public IActionResult Create()
    {
        ViewBag.Categories = _context.Categories.ToList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Food food, IFormFile imageFile)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        if (imageFile != null && imageFile.Length > 0)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            food.ImagePath = "/images/" + fileName;
        }

        _context.Foods.Add(food);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var food = await _context.Foods.FindAsync(id);

        if (food == null)
            return NotFound();

        ViewBag.Categories = _context.Categories.ToList();

        return View(food);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Food food)
    {
        if (id != food.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View(food);
        }

        _context.Update(food);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }





    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)

            return NotFound();

        var food = await _context.Foods.Include(f => f.Category) .FirstOrDefaultAsync(m => m.Id == id);

        if (food == null)

            return NotFound();

        return View(food);
    }


    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) 
            return NotFound();

        var food = await _context.Foods.Include(f => f.Category).FirstOrDefaultAsync(m => m.Id == id);

        if (food == null)
            return NotFound();

        return View(food);
    }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var food = await _context.Foods.FindAsync(id);
        if (food != null)
        {
            _context.Foods.Remove(food);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }




}