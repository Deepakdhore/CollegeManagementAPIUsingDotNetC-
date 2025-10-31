namespace CollegeManagementAPI.Extensions
{
    public record StringInt(string Message, int Count);

    public static class StringExtension
    {
        public static int lengthInInt(this string s)
        {
            return s.Length;
        }

        public static char[] charecters(this string s)
        {
            return s.ToCharArray();
        }

        public static StringInt upperandint(this string s)
        {
            return new StringInt(s.ToUpper(),s.Length);
        }
    }
}
