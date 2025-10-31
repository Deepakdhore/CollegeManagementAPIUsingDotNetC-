using CollegeManagementAPI.Models;

namespace CollegeManagementAPI.Services.mailService
{
    public class EmailService
    {

        public void OnStudnetedCreated(Student student)
        {
            Console.WriteLine
                (
                $"--------------Mail Service-------------\n" +
                $"*** Congratulations {student.Name} u r Registered !! ***\n" +
                $"--------------Mail Service-------------\n"
                );
        }
    }
}
