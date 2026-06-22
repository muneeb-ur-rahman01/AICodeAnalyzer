using System.Diagnostics;

namespace AICodeAnalyzer.Helpers
{
    public static class GitHelper
    {
        public static async Task<string> CloneRepositoryAsync(string gitUrl, string basePath)
        {
            var folderName = Guid.NewGuid().ToString();
            var fullPath = Path.Combine(basePath, folderName);

            Directory.CreateDirectory(fullPath);

            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "git",
                    Arguments = $"clone {gitUrl} \"{fullPath}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            await process.WaitForExitAsync();

            return fullPath;
        }
    }
}