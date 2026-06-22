using AICodeAnalyzer.Interfaces;

namespace AICodeAnalyzer.BackgroundJobs
{
    public class TechnicalDebtJob
    {
        private readonly ITechnicalDebtService _debtService;

        public TechnicalDebtJob(ITechnicalDebtService debtService)
        {
            _debtService = debtService;
        }

        // Scheduled job (weekly / daily)
        public async Task ExecuteAsync(int repositoryId)
        {
            Console.WriteLine($"[DEBT JOB] Calculating technical debt for Repo: {repositoryId}");

            var debtScore = await _debtService.CalculateDebtScoreAsync(repositoryId);

            Console.WriteLine($"[DEBT JOB] Debt Score: {debtScore}");
        }
    }
}