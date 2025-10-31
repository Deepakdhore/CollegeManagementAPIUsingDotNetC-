using CollegeManagementAPI.Data;
using CollegeManagementAPI.Dto;
using CollegeManagementAPI.Interfaces;
using CollegeManagementAPI.Models;

namespace CollegeManagementAPI.Services.studentServices
{
    public class StudentServices : IStudentService
    {
        private readonly AppDbContext _context;
        public StudentServices(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        public Student addStudent(StudentDto dto)
        {
            Student student1 = new Student();
            student1.Name = dto.Name;
            _context.Students.Add(student1);
            _context.SaveChanges();
            return student1;

        }

        public List<Student> getAllStudent()
        {
            return _context.Students.ToList();
        }
    }

}
