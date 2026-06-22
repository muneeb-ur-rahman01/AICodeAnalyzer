using AICodeAnalyzer.Interfaces;

namespace AICodeAnalyzer.BackgroundJobs
{
    public class RepositoryScanJob
    {
        private readonly IScanService _scanService;

        public RepositoryScanJob(IScanService scanService)
        {
            _scanService = scanService;
        }

        // This will be triggered by Hangfire / Scheduler
        public async Task ExecuteAsync(int repositoryId)
        {
            Console.WriteLine($"[SCAN JOB] Starting scan for Repo: {repositoryId}");

            var scanId = await _scanService.StartScanAsync(repositoryId);

            Console.WriteLine($"[SCAN JOB] Completed Scan ID: {scanId}");
        }
    }
}