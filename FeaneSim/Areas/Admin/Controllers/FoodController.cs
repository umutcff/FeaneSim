using System.Threading.Tasks;
using FeaneSim.Contexts;
using FeaneSim.Helpers;
using FeaneSim.Models;
using FeaneSim.ViewModels.FoodViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FeaneSim.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FoodController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _envoriment;
        private readonly string _folderPath;

        public FoodController(AppDbContext context, IWebHostEnvironment envoriment)
        {
            _context = context;
            _envoriment = envoriment;
            _folderPath = Path.Combine(_envoriment.WebRootPath, "assets", "images");
        }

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

        public async Task<IActionResult> Create()
        {
            await _SendCategoryViewBag();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(FoodCreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var isExistCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);

            if (!isExistCategory)
            {
                ModelState.AddModelError("", "Category tapilmadi");
                return View(vm);
            }

            if (!vm.Image.CheckType())
            {
                ModelState.AddModelError("Image", "Daxil etdiyiniz fayl image tipinde olmalidir");
                return View(vm);
            }

            if (!vm.Image.CheckSize(3))
            {
                ModelState.AddModelError("Image", "Daxil etdiyiniz olcu 3-mbdan kicik olamlidir");
                return View(vm);
            }

            var uniqueImagePath = await vm.Image.UploadFileAsync(_folderPath);

            Food food = new()
            {
                Name = vm.Name,
                Description = vm.Description,
                Price = vm.Price,
                ImagePath = uniqueImagePath,
                CategoryId = vm.CategoryId,
            };

            await _context.Foods.AddAsync(food);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var deletedFood = await _context.Foods.FindAsync(id);

            if (deletedFood == null)
            {
                return BadRequest();
            }

            _context.Foods.Remove(deletedFood);
            await _context.SaveChangesAsync();

            var deletedPath = Path.Combine(_folderPath, deletedFood.ImagePath);
            ExtensionMethods.DeleteFile(deletedPath);

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Update(int id)
        {
            var updatedFood = await _context.Foods.FindAsync(id);

            if (updatedFood == null)
            {
                return BadRequest();
            }

            FoodUpdateVM vm = new()
            {
                Description = updatedFood.Description,
                Name = updatedFood.Name,
                Price = updatedFood.Price,
                CategoryId = updatedFood.CategoryId

            };

            return View(vm);
        }


        [HttpPost]
        public async Task<IActionResult> Update(FoodUpdateVM vm)
        {
            await _SendCategoryViewBag();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var isUpdatedCategory = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);

            if (!isUpdatedCategory)
            {
                ModelState.AddModelError("", "Bele bir category yoxdu");
                return View(vm);
            }


            if (!vm.Image.CheckType())
            {
                ModelState.AddModelError("Image", "Daxil etdiyiniz fayl image tipinde olmalidir");
                return View(vm);
            }

            if (!vm.Image.CheckSize(3))
            {
                ModelState.AddModelError("Image", "Daxil etdiyiniz olcu 3-mbdan kicik olamlidir");
                return View(vm);
            }


            var updatedFood = await _context.Foods.FindAsync(vm.Id);

            if (updatedFood == null)
            {
                return BadRequest();
            }

            updatedFood.Name = vm.Name;
            updatedFood.Price = vm.Price;
            updatedFood.Description = vm.Description;
            updatedFood.CategoryId = vm.CategoryId;

            if (vm.Image is not null)
            {
                var oldImagePath = Path.Combine(_folderPath, updatedFood.ImagePath);
                var updatedImagePath = await vm.Image.UploadFileAsync(_folderPath);
                ExtensionMethods.DeleteFile(oldImagePath);
                updatedFood.ImagePath = updatedImagePath;
            }

            _context.Foods.Update(updatedFood);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }





        private async Task _SendCategoryViewBag()
        {
            var category = await _context.Categories.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.Name
            }).ToListAsync();

            ViewBag.Category = category;
        }
    }
}
