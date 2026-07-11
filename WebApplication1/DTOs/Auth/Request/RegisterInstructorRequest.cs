namespace WebApplication1.DTOs.Auth.Request
{
    public class RegisterInstructorRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Degree { get; set; }
        public decimal Salary { get; set; }
        public int? DeptId { get; set; }
    }
}
