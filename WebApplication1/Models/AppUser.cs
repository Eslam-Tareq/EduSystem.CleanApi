using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Models
{
    public enum UserRole
    {
        Student,
        Instructor,
        Admin
    }

    public class AppUser : IdentityUser
    {
        public UserRole Role { get; set; }
    }
}

