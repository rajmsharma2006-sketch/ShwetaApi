using StudentAPI.Models;

namespace StudentAPI.Data
{
    public static class StudentStore
    {
        public static List<Student> Students { get; } = new List<Student>
        {
            new Student { Id = 1, Name = "Rahul Sharma", Email = "rahul@example.com", Age = 20, Course = "Computer Science" },
            new Student { Id = 2, Name = "Priya Patel",  Email = "priya@example.com", Age = 22, Course = "Information Technology" },
            new Student { Id = 3, Name = "Amit Verma",   Email = "amit@example.com",  Age = 21, Course = "Electronics" }
        };
    }
}
