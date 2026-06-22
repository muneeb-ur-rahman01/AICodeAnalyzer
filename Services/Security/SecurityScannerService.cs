using AICodeAnalyzer.DTOs.Security;
using AICodeAnalyzer.Interfaces;
using AICodeAnalyzer.Common.Enums;

namespace AICodeAnalyzer.Services.Security
{
    public class SecurityScannerService : ISecurityService
    {
        public async Task<List<SecurityIssueDto>> GetSecurityIssuesAsync(int scanId)
        {
            await Task.CompletedTask;

            return new List<SecurityIssueDto>
            {
                new SecurityIssueDto
                {
                    FilePath = "Program.cs",
                    Vulnerability = "SQL Injection",
                    Severity = SeverityLevel.Critical.ToString()
                },

                new SecurityIssueDto
                {
                    FilePath = "AccountController.cs",
                    Vulnerability = "Weak Password Validation",
                    Severity = SeverityLevel.High.ToString()
                }
            }; 
        }

        public async Task ScanForVulnerabilitiesAsync(string code)
        {
            await Task.CompletedTask;
        }
    }
}