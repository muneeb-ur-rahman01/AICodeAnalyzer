namespace AICodeAnalyzer    .DTOs.Security
{
    public class SecurityIssueDto
    {
        public string FilePath { get; set; } = string.Empty;
        public string Issue { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;

        public string Vulnerability { get; set; } = string.Empty;
    }
}