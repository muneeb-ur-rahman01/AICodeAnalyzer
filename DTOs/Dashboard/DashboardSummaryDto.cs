namespace AICodeAnalyzer.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalRepositories { get; set; }
        public int TotalScans { get; set; }
        public int TotalIssues { get; set; }
        public int CriticalIssues { get; set; }
        public int SecurityIssues { get; set; }
        public int TechnicalDebtItems { get; set; }
    }
}