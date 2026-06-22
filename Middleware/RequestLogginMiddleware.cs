using System.Diagnostics;

namespace AICodeAnalyzer.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            var request = context.Request;

            Console.WriteLine($"[REQUEST] {request.Method} {request.Path}");

            await _next(context);

            stopwatch.Stop();

            Console.WriteLine($"[RESPONSE] {request.Method} {request.Path} - {context.Response.StatusCode} - {stopwatch.ElapsedMilliseconds}ms");
        }
    }
}