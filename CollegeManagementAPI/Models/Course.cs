namespace CollegeManagementAPI.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";

        public ICollection<Result> Results { get; set; }
    }
}
