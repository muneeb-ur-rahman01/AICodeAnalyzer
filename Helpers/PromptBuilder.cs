namespace AICodeAnalyzer.Helpers
{
    public static class PromptBuilder
    {
        public static string BuildCodeReviewPrompt(string code)
        {
            return $@"
You are an expert software code reviewer.

Analyze the following code for:
- Bugs
- Security issues
- Performance problems
- Code smells
- Refactoring suggestions

Code:
{code}

Return structured JSON response.
";
        }

        public static string BuildSecurityPrompt(string code)
        {
            return $@"
Perform a security analysis based on OWASP guidelines.

Code:
{code}

Return vulnerabilities with severity level.
";
        }

        public static string BuildRefactoringPrompt(string code)
        {
            return $@"
Suggest clean architecture improvements and refactoring steps.

Code:
{code}
";
        }
    }
}