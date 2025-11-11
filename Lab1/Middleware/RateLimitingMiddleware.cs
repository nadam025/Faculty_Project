using System.Collections.Concurrent;

namespace Lab1.Middleware
{
    public class RateLimitingMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly ConcurrentDictionary<string, (DateTime resetTime, int requestCount)> _clients
            = new ConcurrentDictionary<string, (DateTime, int)>();

        private readonly int _requestLimit = 100; // Max requests
        private readonly TimeSpan _timeWindow = TimeSpan.FromMinutes(1); // Per minute

        public RateLimitingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var clientId = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

            var now = DateTime.UtcNow;

            if (_clients.TryGetValue(clientId, out var clientInfo))
            {
                if (now < clientInfo.resetTime)
                {
                    if (clientInfo.requestCount >= _requestLimit)
                    {
                        context.Response.StatusCode = 429; // Too Many Requests
                        context.Response.ContentType = "application/json";
                        await context.Response.WriteAsync("{\"error\": \"Rate limit exceeded. Try again later.\"}");
                        return;
                    }

                    _clients[clientId] = (clientInfo.resetTime, clientInfo.requestCount + 1);
                }
                else
                {
                    _clients[clientId] = (now.Add(_timeWindow), 1);
                }
            }
            else
            {
                _clients[clientId] = (now.Add(_timeWindow), 1);
            }

            await _next(context);
        }
    }
}