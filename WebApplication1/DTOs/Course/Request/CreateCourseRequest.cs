namespace WebApplication1.DTOs.Course.Request
{
    public class CreateCourseRequest
    {
        public int CrsId { get; set; }
        public string CrsName { get; set; }
        public int? CrsDuration { get; set; }
        public int? TopId { get; set; }
    }
}
