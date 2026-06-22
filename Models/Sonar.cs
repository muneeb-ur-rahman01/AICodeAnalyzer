namespace AICodeAnalyzer.Models
{
    public class Sonar
    {
        public int Id { get; set; }

        public int ScanHistoryId { get; set; }

        public string IssueKey { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string Severity { get; set; } = string.Empty;
    }
}
