using Microsoft.EntityFrameworkCore;
using AICodeAnalyzer.DTOs.Scan;
using AICodeAnalyzer.Models;
using AICodeAnalyzer.Common.Enums;
using AICodeAnalyzer.Data;
using AICodeAnalyzer.Interfaces;

namespace AICodeAnalyzer.Services.Scan
{
    public class ScanService : IScanService
    {
        private readonly ApplicationDbContext _context;
        private readonly ScanOrchestrator _orchestrator;

        public ScanService(ApplicationDbContext context, ScanOrchestrator orchestrator)
        {
            _context = context;
            _orchestrator = orchestrator;
        }

        public async Task<int> StartScanAsync(int repositoryId)
        {
            var repo = await _context.Repositories
                .FirstOrDefaultAsync(x => x.Id == repositoryId);

            if (repo == null)
                throw new Exception("Repository not found");

            return await _orchestrator.ExecuteScanAsync(repo);
        }

        public async Task<ScanResultDto> GetScanResultAsync(int scanId)
        {
            var results = await _context.ScanResults
                .Where(x => x.ScanHistoryId == scanId)
                .ToListAsync();

            return new ScanResultDto
            {
                ScanId = scanId,
                Status = "Completed",
                TotalIssues = results.Count,
                CriticalIssues = results.Count(x => x.Severity == SeverityLevel.Critical),
                SecurityIssues = results.Count(x => x.Severity == SeverityLevel.High),
                CodeSmells = results.Count(x => x.Severity == SeverityLevel.Low)
            };
        }
    }
}