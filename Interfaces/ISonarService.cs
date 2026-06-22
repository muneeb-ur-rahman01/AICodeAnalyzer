namespace AICodeAnalyzer.Interfaces
{
    public interface ISonarService
    {
        Task<object> AnalyzeRepositoryAsync(string repoPath);

        Task<object> GetIssuesAsync(int scanId);
    }
}