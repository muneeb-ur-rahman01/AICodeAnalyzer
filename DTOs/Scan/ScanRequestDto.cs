namespace AICodeAnalyzer.DTOs.Scan
{
    public class ScanRequestDto
    {
        public int RepositoryId { get; set; }
        public string? Branch { get; set; }
    }
}