using AICodeAnalyzer.Models;

namespace AIReviewSystem.Middleware
{
    public class AuditMiddleware
    {
        private readonly RequestDelegate _next;

        public AuditMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var request = context.Request;

            // Example: simple audit log (can extend with DB logging)
            var log = new AuditLog
            {
                Action = $"{request.Method} {request.Path}",
                Details = $"IP: {context.Connection.RemoteIpAddress}",
                CreatedAt = DateTime.UtcNow
            };

            // store log in context for later use (or DB via service)
            context.Items["AuditLog"] = log;

            await _next(context);
        }
    }
}