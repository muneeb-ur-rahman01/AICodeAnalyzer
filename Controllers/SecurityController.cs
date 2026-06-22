using Microsoft.AspNetCore.Mvc;
using AICodeAnalyzer.Interfaces;
using AICodeAnalyzer.DTOs.Security;

namespace AICodeAnalyzer.Controllers
{
    public class SecurityController : Controller
    {
        private readonly ISecurityService _securityService;

        public SecurityController(ISecurityService securityService)
        {
            _securityService = securityService;
        }

        // GET: /Security
        public async Task<IActionResult> Index()
        {
            try
            {
                var issues = await _securityService.GetSecurityIssuesAsync(0);

                return View(issues ?? new List<SecurityIssueDto>());
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return View(new List<SecurityIssueDto>());
            }
        }

        // GET: /Security/Details/5
        public async Task<IActionResult> Details(int scanId)
        {
            try
            {
                var issues = await _securityService.GetSecurityIssuesAsync(scanId);

                return View(issues);
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }
    }
}