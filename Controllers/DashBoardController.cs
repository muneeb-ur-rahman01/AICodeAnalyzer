using Microsoft.AspNetCore.Mvc;
using AICodeAnalyzer.Interfaces;

namespace AIReviewSystem.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            // ✅ SESSION CHECK
            var userId = HttpContext.Session.GetString("UserId");

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var model = await _dashboardService.GetDashboardSummaryAsync();
            return View(model);
        }
    }
}