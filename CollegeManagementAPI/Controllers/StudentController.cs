using CollegeManagementAPI.Data;
using CollegeManagementAPI.Dto;
using CollegeManagementAPI.Filters;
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
        private readonly StudentServices _studentEventService;

        public StudentsController(AppDbContext context,StudentServices studentEventService)
        {
            _context = context;
            _studentEventService = studentEventService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] StudentDto dto)
        {
            var student = new Student { Name = dto.Name };
            if(dto.Name=="")
            {
                return BadRequest("empty Name recieved");

            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            _studentEventService.OnStudentCreatedService(student);

            return Ok(student);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }
    }
}
