using Microsoft.AspNetCore.Mvc;

namespace AICodeAnalyzer.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
