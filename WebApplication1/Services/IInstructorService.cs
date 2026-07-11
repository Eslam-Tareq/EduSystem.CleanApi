using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.DTOs.Instructor.Request;
using WebApplication1.DTOs.Instructor.Response;

namespace WebApplication1.Services
{
    public interface IInstructorService
    {
        Task<IEnumerable<InstructorResponse>> GetAllInstructorsAsync();
        Task<InstructorResponse?> GetInstructorByIdAsync(int id);
        Task<InstructorResponse> CreateInstructorAsync(CreateInstructorRequest request);
        Task UpdateInstructorAsync(int id, UpdateInstructorRequest request);
        Task DeleteInstructorAsync(int id);
        Task AssignGradeAsync(int instructorId, AssignGradeRequest request);
    }
}
