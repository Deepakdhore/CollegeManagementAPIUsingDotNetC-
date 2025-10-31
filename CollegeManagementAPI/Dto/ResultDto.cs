namespace CollegeManagementAPI.Dto
{
    public class ResultDto
    {
        public int StudentId { get; set; }  // Must match existing student
        public int CourseId { get; set; }   // Must match existing course
        public int Marks { get; set; }
    }
}
