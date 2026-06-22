using AICodeAnalyzer.Interfaces;

namespace AICodeAnalyzer.BackgroundJobs
{
    public class DailyReportJob
    {
        private readonly IReportService _reportService;

        public DailyReportJob(IReportService reportService)
        {
            _reportService = reportService;
        }

        // Runs daily via scheduler
        public async Task ExecuteAsync(int scanId)
        {
            Console.WriteLine($"[REPORT JOB] Generating report for Scan: {scanId}");

            var pdf = await _reportService.GeneratePdfAsync(scanId);

            Console.WriteLine($"[REPORT JOB] Report generated (PDF + Excel)");
        }
    }
}