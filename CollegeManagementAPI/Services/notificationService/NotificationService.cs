using CollegeManagementAPI.Models;

namespace CollegeManagementAPI.Services.notificationService
{
    public class NotificationService
    {

        
        public void OnStudentCreated(Student student)
        {
            Console.WriteLine(
                $"------------------------[NotificationService]----------------------------\n " +
                $"New student registered: {student.Name}\n" +
                $"------------------------[NotificationService]----------------------------\n");
        }
    }

}
