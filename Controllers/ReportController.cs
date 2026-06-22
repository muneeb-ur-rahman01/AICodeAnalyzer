using Microsoft.AspNetCore.Mvc;
using AICodeAnalyzer.Interfaces;

namespace AICodeAnalyzer.Controllers
{
    public class ReportController : Controller
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<FileResult> DownloadPdf(int scanId)
        {
            var file = await _reportService.GeneratePdfAsync(scanId);

            return File(
                file,
                "application/pdf",
                $"ScanReport_{scanId}.pdf");

        }
    }
}
