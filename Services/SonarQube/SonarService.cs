using AICodeAnalyzer.Interfaces;
using AIReviewSystem.Interfaces;

namespace AIReviewSystem.Services.SonarQube
{
    public class SonarService : ISonarService
    {
        public async Task<object> AnalyzeRepositoryAsync(string repoPath)
        {
            await Task.CompletedTask;
            return new { Status = "OK" };
        }

        public async Task<object> GetIssuesAsync(int scanId)
        {
            await Task.CompletedTask;
            return new List<object>();
        }
    }
}