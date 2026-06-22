namespace AIReviewSystem.Services.Scan
{
    public class GitCloneService
    {
        public async Task<string> CloneRepositoryAsync(string gitUrl)
        {
            await Task.CompletedTask;

            if (string.IsNullOrEmpty(gitUrl))
                throw new Exception("Git URL is required");

            // TODO: real git clone (LibGit2Sharp or CLI)
            return $"cloned/repos/{Guid.NewGuid()}";
        }
    }
}