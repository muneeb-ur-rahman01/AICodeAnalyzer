using AICodeAnalyzer.Interfaces;

namespace AIReviewSystem.Services.AI
{
    public class OllamaService : IAIService
    {
        public async Task<string> AnalyzeCodeAsync(string code)
        {
            await Task.CompletedTask;
            return "AI analysis result";
        }

        public async Task<string> GenerateRefactoringSuggestionsAsync(string code)
        {
            await Task.CompletedTask;
            return "Refactoring suggestions";
        }

        public async Task<string> SecurityReviewAsync(string code)
        {
            await Task.CompletedTask;
            return "Security review result";
        }
    }
}