using CollegeManagementAPI.Data;
using CollegeManagementAPI.Models;

namespace CollegeManagementAPI.Services
{
    public class StudentService
    {
        private readonly AppDbContext _context;
        public StudentService(AppDbContext context)
        {
            _context = context;
        }

        //public async Task<List<Student>> GetTopStudnetAsync()
        //{
        //    return await _context.Students
        //        .Where(s=>s.Marks>80)
        //        .OrderByDescending(s=>s.Marks)
        //        .ToListAsync();
        //}
    }
}
