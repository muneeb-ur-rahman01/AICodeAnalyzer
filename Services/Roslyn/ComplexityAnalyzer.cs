namespace AIReviewSystem.Services.Roslyn
{
    public class ComplexityAnalyzer
    {
        public int Calculate(string code)
        {
            return code.Split(';').Length;
        }
    }
}