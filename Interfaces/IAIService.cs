namespace AICodeAnalyzer.Interfaces
{
    public interface IAIService
    {
        Task<string> AnalyzeCodeAsync(string code);

        Task<string> GenerateRefactoringSuggestionsAsync(string code);

        Task<string> SecurityReviewAsync(string code);
    }
}