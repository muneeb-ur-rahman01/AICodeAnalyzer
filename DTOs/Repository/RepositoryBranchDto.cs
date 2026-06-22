namespace AICodeAnalyzer.DTOs.Repository
{
    public class RepositoryBranchDto
    {
        public int Id { get; set; }

        public int RepositoryId { get; set; }

        public string BranchName { get; set; } = "main";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
