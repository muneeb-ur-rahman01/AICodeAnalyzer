namespace AICodeAnalyzer.Interfaces
{
    public interface IReportService
    {
        Task<byte[]> GeneratePdfAsync(int scanId);
    }
}