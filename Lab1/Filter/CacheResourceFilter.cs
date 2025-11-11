using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace Lab1.Filters
{
    public class CacheResourceFilter : Attribute, IResourceFilter
    {
        private readonly IMemoryCache _cache;
        private readonly int _durationInSeconds;
        private string _cacheKey;

        public CacheResourceFilter(int durationInSeconds = 60)
        {
            _durationInSeconds = durationInSeconds;
        }

        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            // Generate cache key based on the request
            _cacheKey = $"{context.HttpContext.Request.Path}_{context.HttpContext.Request.QueryString}";

            // Try to get cached response
            var cache = context.HttpContext.RequestServices.GetService<IMemoryCache>();

            if (cache != null && cache.TryGetValue(_cacheKey, out object cachedResult))
            {
                Console.WriteLine($"[Cache Filter] Returning cached result for: {_cacheKey}");
                context.Result = cachedResult as IActionResult;
            }
            else
            {
                Console.WriteLine($"[Cache Filter] Cache miss for: {_cacheKey}");
            }
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
            // Cache the result if not already cached
            if (context.Result != null && string.IsNullOrEmpty(context.HttpContext.Response.Headers["X-Cached"]))
            {
                var cache = context.HttpContext.RequestServices.GetService<IMemoryCache>();

                if (cache != null)
                {
                    var cacheOptions = new MemoryCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(_durationInSeconds)
                    };

                    cache.Set(_cacheKey, context.Result, cacheOptions);
                    Console.WriteLine($"[Cache Filter] Cached result for {_durationInSeconds} seconds");
                }
            }
        }
    }
}