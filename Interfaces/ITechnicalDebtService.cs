namespace AICodeAnalyzer.Interfaces
{
    public interface ITechnicalDebtService
    {
        Task<int> CalculateDebtScoreAsync(int repositoryId);

        Task<string?> GetByRepositoryAsync(int repositoryId);
    }
}