using CollegeManagementAPI.Dto;
using CollegeManagementAPI.Models;

namespace CollegeManagementAPI.Interfaces
{
    
   
    public interface IStudentService
    {
      
       
        public Student addStudent(StudentDto dto);
        public List<Student> getAllStudent();
    }
}
