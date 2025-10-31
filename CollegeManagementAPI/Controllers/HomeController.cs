using CollegeManagementAPI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace CollegeManagementAPI.Controllers
{
    [ServiceFilter(typeof(HomeCacheFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly Random _rnd = new();

        [HttpGet]
        public IActionResult GetHomeUpdates()
        {
            // simulate fetching data from DB
            var data = new
            {
                Message = "Today's Updates",
                Date = DateTime.Now,
                TrendingTopics = new[]
                {
                "AI in Healthcare",
                "C# 13 Released",
                "ASP.NET 9 Preview Features"
            },
                VisitorCount = _rnd.Next(1000, 5000)
            };

            Console.WriteLine("Controller executed - fetched new data");
            return Ok(data);
        }
    }

}
