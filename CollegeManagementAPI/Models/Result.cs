namespace CollegeManagementAPI.Models
{
    public class Result
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int Marks { get; set; }

        public Student Student { get; set; }
        public Course Course { get; set; }
    }
}
