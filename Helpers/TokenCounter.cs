namespace AICodeAnalyzer.Helpers
{
    public static class TokenCounter
    {
        public static int EstimateTokens(string text)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            // rough estimate: 1 token ≈ 4 characters
            return text.Length / 4;
        }

        public static bool IsWithinLimit(string text, int maxTokens)
        {
            return EstimateTokens(text) <= maxTokens;
        }
    }
}