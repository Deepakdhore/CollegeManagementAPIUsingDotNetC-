using Microsoft.AspNetCore.Builder;

namespace CollegeManagementAPI.Extensions
{
    public static class AppBuilderExtension
    {
        public static IApplicationBuilder UseAppBuilderExtention(this IApplicationBuilder app)
        {

            app.UseHttpsRedirection();

            app.UseAuthorization();


            return app;
        }
    }
}
