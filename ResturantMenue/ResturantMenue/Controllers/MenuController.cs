using System;
using Microsoft.AspNetCore.Mvc;
using ResturantMenue.Data;
using Microsoft.EntityFrameworkCore;
namespace ResturantMenue.Controllers
{
    public class MenuController : Controller
    {
        private readonly ResturantDbContext _context;

        public MenuController(ResturantDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Include(c => c.Foods)
                .ToListAsync();

            return View(categories);
        }
    }

}