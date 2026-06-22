namespace AICodeAnalyzer.DTOs.Scan
{
    public class RefactoringSuggestionDto
    {
        public int Id { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public string SuggestedChange { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public string Priority { get; set; } = "Medium";
    }
}