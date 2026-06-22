namespace AICodeAnalyzer.Common.Responses
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        public T? Data { get; set; }

        public List<String> Errors { get; set; } = new();

        public static ApiResponse<T> SuccessResponse (
            T data,
            string message = "Reques Completed Successfully")
        {
            return new ApiResponse<T>
            {
                Success = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> FailureResponse(
            string message,
            List<String> errors = null          
            )
        {
            return new ApiResponse<T>
            { Success = false,
                Message = message,
                Errors = errors ?? new List<String>()};
        }
    }
}
