using AICodeAnalyzer.Common.Enums;

namespace AICodeAnalyzer.DTOs.Code
{
    public class CodeIssueDto
    {
        public int Id { get; set; }

        public int ScanHistoryId { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public SeverityLevel Severity { get; set; }

        public IssueType IssueType { get; set; }

        public int LineNumber { get; set; }
    }
}
