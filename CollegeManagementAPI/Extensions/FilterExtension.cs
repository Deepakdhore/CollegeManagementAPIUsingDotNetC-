using CollegeManagementAPI.Filters;

namespace CollegeManagementAPI.Extensions
{
    public static class FilterExtension
    {
        public static IServiceCollection AddFilters(this IServiceCollection services)
        {
            services.AddControllers(options =>
            {
                options.Filters.Add<LogActionFilter>();
            });
            services.AddControllers(options =>
            {
                options.Filters.Add<ResponseLoggingResultFilter>();
            });
            services.AddControllers(options =>
            {
                options.Filters.Add<RequestTimingResourceFilter>();
            });
            //builder.Services.AddScoped<LogActionFilter>();
            //builder.Services.AddScoped<RequestTimingResourceFilter>();
            //builder.Services.AddScoped<ResponseLoggingResultFilter>();


            return services;
        }
    }
}
