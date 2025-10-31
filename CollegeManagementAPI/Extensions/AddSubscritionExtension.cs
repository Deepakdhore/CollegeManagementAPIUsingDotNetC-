using CollegeManagementAPI.Services;
using CollegeManagementAPI.Services.mailService;
using CollegeManagementAPI.Services.notificationService;
using System.Runtime.CompilerServices;

namespace CollegeManagementAPI.Extensions
{
    public static class AddSubscritionExtension
    {
        public static void AddEventSubscriptions(this IApplicationBuilder app)
        {
            var studentEvent = app.ApplicationServices.GetRequiredService<StudentEvent>();
            var email = app.ApplicationServices.GetRequiredService<EmailService>();
            var notifier = app.ApplicationServices.GetRequiredService<NotificationService>();

            studentEvent.StudentCreated += email.OnStudnetedCreated;
            studentEvent.StudentCreated += notifier.OnStudentCreated;
        }
    }
}
