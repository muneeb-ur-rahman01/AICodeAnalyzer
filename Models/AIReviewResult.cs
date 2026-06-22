namespace AICodeAnalyzer.Models
{
    public class AIReviewResult
    {
        public int Id { get; set; }

        public int ScanHistoryId { get; set; }

        public string Summary { get; set; } = string.Empty;

        public string RawAIResponse { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
