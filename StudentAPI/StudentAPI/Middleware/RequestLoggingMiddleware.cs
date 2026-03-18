using System.Diagnostics;

namespace StudentAPI.Middleware
{
    // -------------------------------------------------------
    // Assignment 3 – Implementing and Managing Middleware
    // This middleware logs every HTTP request with timing info
    // -------------------------------------------------------
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next   = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "[REQUEST]  {Method} {Path} started at {Time}",
                context.Request.Method,
                context.Request.Path,
                DateTime.UtcNow.ToString("HH:mm:ss"));

            await _next(context);   // pass to next middleware / controller

            stopwatch.Stop();

            _logger.LogInformation(
                "[RESPONSE] {Method} {Path} => {StatusCode} | Duration: {Ms}ms",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }

    // Extension method for clean registration in Program.cs
    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder app)
            => app.UseMiddleware<RequestLoggingMiddleware>();
    }
}
