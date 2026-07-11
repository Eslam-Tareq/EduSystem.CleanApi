using System.Threading.Tasks;
using WebApplication1.DTOs.Auth.Request;
using WebApplication1.DTOs.Auth.Response;

namespace WebApplication1.Services
{
    public interface IAuthService
    {
        Task<bool> RegisterStudentAsync(RegisterStudentRequest request);
        Task<bool> RegisterInstructorAsync(RegisterInstructorRequest request);
        Task<AuthResponse?> LoginAsync(LoginRequest request);
    }
}
