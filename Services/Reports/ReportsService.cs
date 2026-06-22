using AICodeAnalyzer.Interfaces;
using AIReviewSystem.Interfaces;

namespace AIReviewSystem.Services.Reports
{
    public class ReportService : IReportService
    {
        public async Task<byte[]> GeneratePdfAsync(int scanId)
        {
            await Task.CompletedTask;
            return new byte[0];
        }

        public async Task<byte[]> GenerateExcelAsync(int scanId)
        {
            await Task.CompletedTask;
            return new byte[0];
        }
    }
}