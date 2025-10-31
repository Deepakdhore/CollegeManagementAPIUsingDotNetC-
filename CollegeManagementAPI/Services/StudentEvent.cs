using CollegeManagementAPI.Models;

namespace CollegeManagementAPI.Services
{
    public delegate void StudentCreatedHandler(Student student);
    public class StudentEvent
    {
        public event StudentCreatedHandler StudentCreated;
        public void StudentEventInvoke(Student student)
        {
            StudentCreated?.Invoke(student);
        }
    }
}

