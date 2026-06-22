using Microsoft.AspNetCore.Mvc;
using AICodeAnalyzer.Interfaces;
namespace AICodeAnalyzer.Controllers
{
    public class TechnicalDebtController : Controller
    {
        private readonly ITechnicalDebtService _technicalService;

        public TechnicalDebtController(ITechnicalDebtService technicalService)
        {
            _technicalService = technicalService;
        }
       public async Task<IActionResult> Index (int repositoryId = 1)
        {
            var debtItems = await _technicalService.GetByRepositoryAsync(repositoryId);

            ViewBag.DebtScore = await _technicalService.CalculateDebtScoreAsync(repositoryId);

            return View(debtItems);
        }

    }
}
