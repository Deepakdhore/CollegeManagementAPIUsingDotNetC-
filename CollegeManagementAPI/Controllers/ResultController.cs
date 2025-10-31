using CollegeManagementAPI.Data;
using CollegeManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using CollegeManagementAPI.Dto;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
[ApiController]
[Route("api/[controller]")]
public class ResultsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public ResultsController(AppDbContext context,IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpPost("create_result")]
    public async Task<IActionResult> CreateResult([FromBody] ResultDto dto)
    {
        // Optional: Check if student and course exist
        var studentExists = await _context.Students.AnyAsync(s => s.Id == dto.StudentId);
        var courseExists = await _context.Courses.AnyAsync(c => c.Id == dto.CourseId);

        if (!studentExists || !courseExists)
            return BadRequest("Invalid StudentId or CourseId.");

        //var result = new Result
        //{
        //    StudentId = dto.StudentId,
        //    CourseId = dto.CourseId,
        //    Marks = dto.Marks
        //};

        var result = _mapper.Map<Result>(dto);
        

        _context.Results.Add(result);
        await _context.SaveChangesAsync();

        return Ok(result);
    }

    [HttpGet("getallresult")]
    public async Task<IActionResult> GetAll()
    {
        var results = await _context.Results
            .Include(r => r.Student)
            .Include(r => r.Course)
            .Select(r => new
            {
                r.Id,
                StudentName = r.Student.Name,
                CourseTitle = r.Course.Title,
                r.Marks
            })
            .ToListAsync();

        return Ok(results);
    }
}
