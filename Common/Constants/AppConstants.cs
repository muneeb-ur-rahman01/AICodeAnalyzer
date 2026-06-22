namespace AICodeAnalyzer.Common.Constants
{
    public class AppConstants
    {
        public const string Name = " AI Review System";
        public const string ApiVersion = "v1";

        public const string DefaultAIModel = "llama3";
        public const string OllamaProvider = " Ollama";

        public const string DefaultBranch = "main";
        public const string RepoStoragePath = "wwwroot/Repositories";

        public const string ReportStoragepath = " wwwroot/Reports";
        public const string PdfFormat = "PDF";
        public const string ExcelFormat = "Excel";

        public const int DefaultPageSize = 10;
        public const int MaxpageSize = 200;

        public const int MaxConcurrentScan = 3;

        public const string TraceHeader = "X-Trace-Id";

        public static class Messages
        {
            public const string Unauthorized = "Unauthorized access";
            public const string NotFound = " Not Found ";
            public const string ServerError = "Something went wrong";
            public const string StartScanning = " Scan Started Succesfully";
            public const string ScanCompleted = " Scan Completed Successfully";
            public const string RepoNotFound = " Repository not Found";

        }

    }
}
