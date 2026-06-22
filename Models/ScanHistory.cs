using AICodeAnalyzer.Common.Enums;
using AICodeAnalyzer.Models;

public class ScanHistory
{
    public int Id { get; set; }

    public int RepositoryId { get; set; }

    public Repository Repository { get; set; } = null!;

    public string Branch { get; set; } = "main";

    public ScanStatus Status { get; set; }

    public DateTime ScanDate { get; set; }

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }

    public ICollection<ScanResult> ScanResults { get; set; } = new List<ScanResult>();
}