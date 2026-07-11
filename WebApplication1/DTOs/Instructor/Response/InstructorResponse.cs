namespace WebApplication1.DTOs.Instructor.Response
{
    public class InstructorResponse
    {
        public int InsId { get; set; }
        public string InsName { get; set; }
        public string InsDegree { get; set; }
        public decimal? Salary { get; set; }
        public int? DeptId { get; set; }
        public string? DeptName { get; set; }
        public string? AppUserId { get; set; }
    }
}
