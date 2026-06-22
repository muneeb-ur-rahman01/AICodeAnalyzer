namespace AICodeAnalyzer.Models
{
    public class RefactoringSuggestion
    {
        public int Id { get; set; }

        public int ScanHistoryId { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public string SuggestedChange { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public string Priority { get; set; } = "Medium";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}