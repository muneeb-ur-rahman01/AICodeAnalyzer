namespace AICodeAnalyzer.DTOs.Scan
{
    public class ScanResultDto
    {
        public int ScanId { get; set; }
        public string Status { get; set; } = string.Empty;
        public int TotalIssues { get; set; }
        public int CriticalIssues { get; set; }
        public int SecurityIssues { get; set; }
        public int CodeSmells { get; set; }
    }
}