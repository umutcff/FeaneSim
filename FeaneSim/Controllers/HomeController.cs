using System.Diagnostics;
using FeaneSim.Contexts;
using FeaneSim.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FeaneSim.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var food = await _context.Foods.Include(x => x.Category).Select(x => new FoodGetVM
            {
                CategoryName = x.Category.Name,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Id = x.Id,
                ImagePath = x.ImagePath,

            }).ToListAsync();
            return View(food);
        }

    }
}
