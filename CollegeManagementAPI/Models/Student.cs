namespace CollegeManagementAPI.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public string Email { get; set; } = "";
        public ICollection<Result> Results { get; set; } // one-to-many
    }
}
