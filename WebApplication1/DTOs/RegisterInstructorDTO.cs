using System.ComponentModel.DataAnnotations;

namespace WebApplication1.DTOs
{
    public class RegisterInstructorDTO
    {
        [Required]
        [Length(3, 50)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        [MaxLength(50)]
        public string Degree { get; set; }

        [Required]
        [Range(0, 1000000)]
        public decimal Salary { get; set; }

        public int? DeptId { get; set; }
    }
}
