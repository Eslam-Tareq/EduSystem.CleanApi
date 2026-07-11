namespace WebApplication1.DTOs.Instructor.Request
{
    public class UpdateInstructorRequest
    {
        public int InsId { get; set; }
        public string InsName { get; set; }
        public string InsDegree { get; set; }
        public decimal? Salary { get; set; }
        public int? DeptId { get; set; }
    }
}
