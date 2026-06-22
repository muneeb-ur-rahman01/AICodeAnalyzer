using AICodeAnalyzer.Interfaces;
using AIReviewSystem.Interfaces;

namespace AIReviewSystem.Services.Roslyn
{
    public class RoslynAnalyzerService : IRoslynService
    {
        public async Task<List<object>> AnalyzeCodeAsync(string filePath)
        {
            await Task.CompletedTask;
            return new List<object>();
        }

        public async Task<int> CalculateComplexityAsync(string code)
        {
            await Task.CompletedTask;
            return 5;
        }

        public async Task<List<string>> DetectDeadCodeAsync(string code)
        {
            await Task.CompletedTask;
            return new List<string>();
        }
    }
}