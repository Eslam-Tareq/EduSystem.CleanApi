using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.DTOs.Student.Request;
using WebApplication1.DTOs.Student.Response;

namespace WebApplication1.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentResponse>> GetAllStudentsAsync();
        Task<StudentResponse?> GetStudentByIdAsync(int id);
        Task<StudentResponse> CreateStudentAsync(CreateStudentRequest request);
        Task UpdateStudentAsync(int id, UpdateStudentRequest request);
        Task DeleteStudentAsync(int id);
        Task EnrollInCourseAsync(int studentId, int courseId);
    }
}
