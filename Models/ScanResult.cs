using AICodeAnalyzer.Common.Enums;

namespace AICodeAnalyzer.Models
{
    public class ScanResult
    {
        public int Id { get; set; }

        public int ScanHistoryId { get; set; }

        public int TotalIssues { get; set; }

        public int CriticalIssues { get; set; }

        public int SecurityIssues { get; set; }

        public int CodeSmells { get; set; }
        public SeverityLevel Severity { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public ScanHistory ScanHistory { get; set; } = null!;
    }
}
