using AICodeAnalyzer.Models;
using AICodeAnalyzer.Common.Enums;
using AICodeAnalyzer.Data;
using AIReviewSystem.Services.Scan;

namespace AICodeAnalyzer.Services.Scan
{
    public class ScanOrchestrator
    {
        private readonly ApplicationDbContext _context;
        private readonly GitCloneService _git;

        public ScanOrchestrator(ApplicationDbContext context, GitCloneService git)
        {
            _context = context;
            _git = git;
        }

        public async Task<int> ExecuteScanAsync(Repository repo)
        {
            var path = await _git.CloneRepositoryAsync(repo.GitUrl);

            var code = "SELECT * FROM Users; password = '123'; Console.WriteLine('debug');";

            var scan = new ScanHistory
            {
                RepositoryId = repo.Id,
                Status = ScanStatus.Completed,
                ScanDate = DateTime.UtcNow
            };

            _context.ScanHistories.Add(scan);
            await _context.SaveChangesAsync();

            var results = new List<ScanResult>();

            // 🔴 AI RULE ENGINE

            if (code.Contains("SELECT *"))
            {
                results.Add(new ScanResult
                {
                    ScanHistoryId = scan.Id,
                    Message = "SQL Injection Risk",
                    Severity = SeverityLevel.Critical,
                    FilePath = "DataAccess.cs"
                });
            }

            if (code.Contains("password"))
            {
                results.Add(new ScanResult
                {
                    ScanHistoryId = scan.Id,
                    Message = "Hardcoded Password",
                    Severity = SeverityLevel.High,
                    FilePath = "Auth.cs"
                });
            }

            if (code.Contains("Console.WriteLine"))
            {
                results.Add(new ScanResult
                {
                    ScanHistoryId = scan.Id,
                    Message = "Debug Code Found",
                    Severity = SeverityLevel.Low,
                    FilePath = "Program.cs"
                });
            }

            _context.ScanResults.AddRange(results);
            await _context.SaveChangesAsync();

            return scan.Id;
        }
    }
}