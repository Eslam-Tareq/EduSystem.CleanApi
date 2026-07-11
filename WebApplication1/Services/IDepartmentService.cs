using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.DTOs.Department.Request;
using WebApplication1.DTOs.Department.Response;

namespace WebApplication1.Services
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentResponse>> GetAllDepartmentsAsync();
        Task<DepartmentResponse?> GetDepartmentByIdAsync(int id);
        Task<DepartmentResponse> CreateDepartmentAsync(CreateDepartmentRequest request);
        Task UpdateDepartmentAsync(int id, UpdateDepartmentRequest request);
        Task DeleteDepartmentAsync(int id);
    }
}
