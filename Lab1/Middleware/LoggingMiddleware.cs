using System.Diagnostics;

namespace Lab1.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();

            _logger.LogInformation($"Request started: {context.Request.Method} {context.Request.Path}");

            await _next(context);

            sw.Stop();

            _logger.LogInformation($"Response: {context.Response.StatusCode}, Duration: {sw.ElapsedMilliseconds} ms");
        }
    }
}