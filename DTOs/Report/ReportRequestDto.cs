namespace AICodeAnalyzer.DTOs.Report
{
    public class ReportRequestDto
    {
        public int ScanId { get; set; }
        public string Format { get; set; } = "PDF";
    }
}