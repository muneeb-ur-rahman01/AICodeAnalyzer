namespace AICodeAnalyzer.Models
{
    public class RepositoryBranch
    {

        public int Id { get; set; }

        public int RepositoryId { get; set; }

        public string BranchName { get; set; } = "main";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
