using Microsoft.AspNetCore.Mvc;

namespace AICodeAnalyzer.Controllers
{
    public class SettingsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult save()
        {
            TempData["Success"] = " Setiing Saved Successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
