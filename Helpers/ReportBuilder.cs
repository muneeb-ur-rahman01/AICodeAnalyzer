namespace AICodeAnalyzer.Helpers
{
    public class ReportBuilder
    {
        public string BuildSummaryReport(int totalIssues, int critical, int security)
        {
            return $@"
SCAN REPORT SUMMARY
---------------------
Total Issues: {totalIssues}
Critical Issues: {critical}
Security Issues: {security}

Overall Status: {(critical > 0 ? "HIGH RISK" : "OK")}
";
        }

        public string BuildTechnicalDebtReport(int debtScore)
        {
            return $@"
TECHNICAL DEBT REPORT
---------------------
Debt Score: {debtScore}

Status: {(debtScore > 70 ? "HIGH DEBT" : "MANAGEABLE")}
";
        }
    }
}