using Microsoft.AspNetCore.Mvc;

namespace FeaneSim.Areas.Admin.Controllers;

    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }

