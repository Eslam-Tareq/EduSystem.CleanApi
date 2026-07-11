namespace WebApplication1.DTOs.Student.Response
{
    public class StudentResponse
    {
        public int StId { get; set; }
        public string StFname { get; set; }
        public string StLname { get; set; }
        public string StAddress { get; set; }
        public int? StAge { get; set; }
        public int? DeptId { get; set; }
        public string? DeptName { get; set; }
        public int? StSuper { get; set; }
        public string StEmail { get; set; }
        public string? AppUserId { get; set; }
    }
}
