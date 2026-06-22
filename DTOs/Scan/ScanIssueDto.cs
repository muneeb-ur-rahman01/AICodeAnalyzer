namespace AICodeAnalyzer.DTOs.Scan
{
    public class ScanIssueDto
    {
        public int Id { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public int LineNumber { get; set; }

        public string Message { get; set; } = string.Empty;

        public string Severity { get; set; } = string.Empty;

        public string IssueType { get; set; } = string.Empty;
    }
}
