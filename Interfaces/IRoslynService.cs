namespace AICodeAnalyzer.Interfaces
{
    public interface IRoslynService
    {
        Task<List<object>> AnalyzeCodeAsync(string filePath);

        Task<int> CalculateComplexityAsync(string code);

        Task<List<string>> DetectDeadCodeAsync(string code);
    }
}