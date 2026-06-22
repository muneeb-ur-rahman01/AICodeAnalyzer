namespace AICodeAnalyzer.DTOs.Repository
{
    public class RepositoryDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string GitUrl { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public int BranchCount { get; set; }
    }
}