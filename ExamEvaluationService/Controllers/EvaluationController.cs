namespace ExamEvaluationService.Controllers
{
    using ExamEvaluationService.Dto;
    using ExamEvaluationService.Models;
    using ExamEvaluationService.Services;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class EvaluationController : ControllerBase
    {
        private readonly ResultPublisher _publisher = new ResultPublisher();

        [HttpPost("evaluate")]
        public async Task<IActionResult> evaluation([FromBody] ResultDto result)
        {
            ResultEvent res = new ResultEvent();
            res.StudentId = result.student_id;
            res.CourseId = result.course_id;
            res.Marks = result.marks;

            var response = await _publisher.PublishResult(res);

            return Ok(res);
        }
    }

}
