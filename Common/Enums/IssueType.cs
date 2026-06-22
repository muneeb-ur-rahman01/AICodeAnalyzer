namespace AICodeAnalyzer.Common.Enums
{
    public enum IssueType
    {
        // Code Quality
        CodeSmell = 0,
        Bug = 1,
        Performance = 2,

        // Security
        SecurityVulnerability = 3,
        OWASPIssue = 4,

        // Maintainability
        TechnicalDebt = 5,
        RefactoringNeeded = 6,

        // Architecture
        DesignIssue = 7,
        DependencyIssue = 8,

        // AI generated insights
        AIRecommendation = 9
    }
}
