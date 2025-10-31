using CollegeManagementAPI.Data;
using CollegeManagementAPI.Dto;
using CollegeManagementAPI.Extensions;
using CollegeManagementAPI.Filters;
using CollegeManagementAPI.Interfaces;
using CollegeManagementAPI.Models;
using CollegeManagementAPI.Services;
using CollegeManagementAPI.Services.studentServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CollegeManagementAPI.Controllers
{
    //[ServiceFilter(typeof(LogActionFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IStudentService _studentService;
        private readonly IStudentService _schoolService;

        public StudentsController(
            AppDbContext context,
            [FromKeyedServices("student")] IStudentService studentEventService,
            [FromKeyedServices("school")] IStudentService schoolEventService
            )
        {
            _studentService = studentEventService;
            _schoolService = schoolEventService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] StudentDto dto)
        {
             if(dto.Name=="")
            {
                return BadRequest("empty Name recieved");

            }

            var student=_studentService.addStudent(dto);
            return Ok(student);
            
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _studentService.getAllStudent();
            students.ForEach(s => Console.WriteLine($"this is length of {s.Name} = {s.Name.lengthInInt()}"));
            students.ForEach(s=> Console.WriteLine($"this is Upper and lenght{s.Name.upperandint()}"));
            return Ok(students);

        }




    }
}
