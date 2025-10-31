using CollegeManagementAPI.Dto;
using CollegeManagementAPI.Interfaces;
using CollegeManagementAPI.Models;

namespace CollegeManagementAPI.Services
{
    public class SchoolService : IStudentService
    {
        public Student addStudent(StudentDto dto)
        {
            Console.WriteLine("Implementation from SchoolService : adding student");
            return null;
        }

        public List<Student> getAllStudent()
        {
            Console.WriteLine("Implementaion from SchoolService : getting an students");
            return null;
        }
    }
}
