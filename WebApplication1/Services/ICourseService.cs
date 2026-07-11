using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.DTOs.Course.Request;
using WebApplication1.DTOs.Course.Response;

namespace WebApplication1.Services
{
    public interface ICourseService
    {
        Task<IEnumerable<CourseResponse>> GetAllCoursesAsync();
        Task<CourseResponse?> GetCourseByIdAsync(int id);
        Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request);
        Task UpdateCourseAsync(int id, UpdateCourseRequest request);
        Task DeleteCourseAsync(int id);
        Task<IEnumerable<CourseResponse>> GetTopCoursesAsync(int count);
    }
}
