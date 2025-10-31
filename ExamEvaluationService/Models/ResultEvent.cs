namespace ExamEvaluationService.Models
{
    public class ResultEvent
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int Marks { get; set; }
        public DateTime DeclaredAt { get; set; } = DateTime.UtcNow;
    }

}
