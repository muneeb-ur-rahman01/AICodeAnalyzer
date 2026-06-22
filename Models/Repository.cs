namespace AICodeAnalyzer.Models
{
    public class Repository
    {
        public int Id { get; set; }

        // 👇 OWNER (IMPORTANT FIX)
        public int UserId { get; set; }

        public User User { get; set; }

        public ICollection<RepositoryBranch> Branches { get; set; }
            = new List<RepositoryBranch>();

        public string Name { get; set; } = string.Empty;

        public string GitUrl { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? LocalPath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<ScanHistory> ScanHistories { get; set; }
            = new List<ScanHistory>();
    }
}