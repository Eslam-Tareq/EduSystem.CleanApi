namespace WebApplication1.DTOs.Instructor.Request
{
    public class AssignGradeRequest
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public int Grade { get; set; }
    }
}
