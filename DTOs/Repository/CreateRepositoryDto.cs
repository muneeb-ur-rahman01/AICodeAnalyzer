namespace AICodeAnalyzer.DTOs.Repository
{
    public class CreateRepositoryDto
    {
        public string Name { get; set; } = string.Empty;
        public string GitUrl { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}