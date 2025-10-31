using CollegeManagementAPI.Models;

namespace CollegeManagementAPI.Services.studentServices
{
   public class StudentServices
{
        public delegate void StudentCreatedHandler(Student student);

        
        public event StudentCreatedHandler? StudentCreated;

        
        public void OnStudentCreatedService(Student student)
        {
            StudentCreated?.Invoke(student);
        }
    }

}
