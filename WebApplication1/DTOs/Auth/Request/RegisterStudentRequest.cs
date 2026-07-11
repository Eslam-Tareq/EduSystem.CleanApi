using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs.Auth.Request
{
    public class RegisterStudentRequest
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
    }
}
