using CollegeManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace CollegeManagementAPI.Filters
{
    public class HomeCacheFilter : IResourceFilter
    {
        private readonly IMemoryCache _cache;
        private readonly string _cacheKey = "HomePageData";
        static  double tsec = 10;
        private readonly TimeSpan _cacheDuration = TimeSpan.FromSeconds(tsec);
        public HomeCacheFilter(IMemoryCache cache)
        {
            _cache = cache;
        }

        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            if (_cache.TryGetValue(_cacheKey, out string cachedJson))
            {
                Console.WriteLine("Serving Home data from cache");

                context.Result = new ContentResult
                {
                    Content = cachedJson,
                    ContentType = "application/json",
                    StatusCode = 200
                };
            }
            else
            {
                Console.WriteLine("Cache empty, fetching fresh data...");
            }
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
            if (context.Result is ObjectResult objectResult && objectResult.StatusCode == 200)
            {
                string jsonData = JsonSerializer.Serialize(objectResult.Value);
                _cache.Set(_cacheKey, jsonData, _cacheDuration);
                Console.WriteLine($"Cached Home data for : {tsec}'s");
            }
        }
    }
}
