using AICodeAnalyzer.Interfaces;

namespace AICodeAnalyzer.Services
{
    public class TechnicalDebtService : ITechnicalDebtService
    {
        public async Task<int> CalculateDebtScoreAsync(int repositoryId)
        {
            await Task.CompletedTask;
            return 42;
        }

        public async Task<string?> GetByRepositoryAsync(int repositoryId)
        {
            await Task.CompletedTask;
            return "Sample debt report";
        }
    }
}