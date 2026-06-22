using AICodeAnalyzer.Common.Enums;

namespace AICodeAnalyzer.Models
{
    public class TechnicalDebt
    {
        public int Id { get; set; }

        public int ScanHistoryId { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public SeverityLevel Severity { get; set; }

        public int EstimatedFixTimeHours { get; set; }
    }
}
