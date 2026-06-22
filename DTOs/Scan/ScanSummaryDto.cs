namespace AICodeAnalyzer.DTOs.Scan
{
    public class ScanSummaryDto
    {
        public int ScanId { get; set; }

        public string RepositoryName { get; set; } = string.Empty;

        public DateTime ScanDate { get; set; }

        public int TotalIssues { get; set; }

        public int CriticalIssues { get; set; }

        public int HighIssues { get; set; }
    }
}
