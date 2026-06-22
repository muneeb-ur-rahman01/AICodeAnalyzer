using AICodeAnalyzer.DTOs.Security;

namespace AICodeAnalyzer.Interfaces
{
    public interface ISecurityService
    {
        Task<List<SecurityIssueDto>> GetSecurityIssuesAsync(int scanId);

        Task ScanForVulnerabilitiesAsync(string code);
    }
}