namespace AICodeAnalyzer.Common.Constants
{
    public class Roles
    {
        public const string Admin = "Admin";
        public const string Developer = "Developer";
        public const string Manager = "Manager";
        public const string Reviewer = "Reviewer";


        private static readonly string[] AllRoles =
        {
            Admin,
            Developer,
            Manager,
            Reviewer
        };
    }
}
