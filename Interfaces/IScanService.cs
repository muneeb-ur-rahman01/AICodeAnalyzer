using AICodeAnalyzer.DTOs.Scan;

namespace AICodeAnalyzer.Interfaces
{
    public interface IScanService
    {
        Task<int> StartScanAsync(int repositoryId);

        Task<ScanResultDto> GetScanResultAsync(int scanId);
    }
}