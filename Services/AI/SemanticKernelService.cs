namespace AIReviewSystem.Services.AI
{
    public class SemanticKernelService
    {
        public async Task<string> RunPromptAsync(string prompt)
        {
            await Task.CompletedTask;
            return "Semantic Kernel response";
        }
    }
}