using AICodeAnalyzer.Common.Enums;

namespace AICodeAnalyzer.Models
{
    public class SecurityIssue
    {
        public int Id { get; set; }

        public int ScanHistoryId { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public string Vulnerability { get; set; } = string.Empty;

        public string Recommendation { get; set; } = string.Empty;

        public SeverityLevel Severity { get; set; }
    }
}
