namespace ExamEvaluationService.Models
{
    public class ExamSubmission
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public string Answers { get; set; } = "";
    }

}
