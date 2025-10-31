using CollegeManagementAPI.Interfaces;
using CollegeManagementAPI.Services;
using CollegeManagementAPI.Services.courseServices;
using CollegeManagementAPI.Services.mailService;
using CollegeManagementAPI.Services.notificationService;
using CollegeManagementAPI.Services.studentServices;

namespace CollegeManagementAPI.Extensions
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddCollegeServices(this IServiceCollection services)
        {
            services.AddKeyedScoped<IStudentService, StudentServices>("student");
            services.AddKeyedScoped<IStudentService, SchoolService>("school");
            services.AddScoped<ICourseService, CourseService>();
            services.AddSingleton<NotificationService>();
            services.AddSingleton<EmailService>();
            services.AddSingleton<StudentEvent>();
            return services;
        }
    }
}


