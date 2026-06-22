namespace AICodeAnalyzer.DTOs.Report
{
    public class ReportDto
    {
        public string FileName { get; set; } = string.Empty;
        public string DownloadUrl { get; set; } = string.Empty;
        public DateTime GeneratedAt { get; set; }
    }
}