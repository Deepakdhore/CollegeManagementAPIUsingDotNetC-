using CollegeManagementAPI.Filters;

namespace CollegeManagementAPI.Extensions
{
    public static class CachingExtension
    {
        public static IServiceCollection AddCaching(this IServiceCollection service)
        {
            service.AddMemoryCache();
            service.AddScoped<HomeCacheFilter>();
            return service;
        }
    }
}
