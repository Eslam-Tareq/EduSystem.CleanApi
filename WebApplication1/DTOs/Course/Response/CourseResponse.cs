namespace WebApplication1.DTOs.Course.Response
{
    public class CourseResponse
    {
        public int CrsId { get; set; }
        public string CrsName { get; set; }
        public int? CrsDuration { get; set; }
        public int? TopId { get; set; }
        public string? TopName { get; set; }
        public int StudentCount { get; set; }
    }
}
