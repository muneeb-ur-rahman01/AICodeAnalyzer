namespace AICodeAnalyzer.Models
{
    public class SonarResult
    {
        public int Id { get; set; }

        public int RepositoryId { get; set; }

        public string IssueKey { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string Severity { get; set; } = string.Empty;

        public string Rule { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}