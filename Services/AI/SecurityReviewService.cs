namespace AIReviewSystem.Services.AI
{
    public class SecurityReviewService
    {
        public async Task<string> AnalyzeAsync(string code)
        {
            await Task.CompletedTask;
            return "Security issues detected";
        }
    }
}