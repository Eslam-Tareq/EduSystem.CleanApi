using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication1.DTOs.Department.Request;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Departments Controller managing university departments.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        /// <summary>
        /// Retrieves all departments.
        /// </summary>
        /// <returns>A list of departments.</returns>
        /// <response code="200">List of departments successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetDepartments()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            return Ok(departments);
        }

        /// <summary>
        /// Retrieves a specific department by ID.
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <returns>The department record detail.</returns>
        /// <response code="200">Department successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="404">Department not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetDepartment(int id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return NotFound();
            }
            return Ok(department);
        }

        /// <summary>
        /// Updates a department's details. (Admin Only)
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <param name="request">The updated department details.</param>
        /// <returns>No Content on success.</returns>
        /// <response code="204">No Content - successfully updated.</response>
        /// <response code="400">Id mismatch or invalid request payload.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not Admin.</response>
        /// <response code="404">Department not found.</response>
        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutDepartment(int id, UpdateDepartmentRequest request)
        {
            if (id != request.DeptId)
            {
                return BadRequest(new { message = "Id mismatch" });
            }

            await _departmentService.UpdateDepartmentAsync(id, request);
            return NoContent();
        }

        /// <summary>
        /// Creates a new Department. (Admin Only)
        /// </summary>
        /// <param name="request">The new department details.</param>
        /// <returns>The created department record.</returns>
        /// <response code="201">Department successfully created.</response>
        /// <response code="400">Department already exists or payload is invalid.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not Admin.</response>
        [HttpPost]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PostDepartment(CreateDepartmentRequest request)
        {
            var department = await _departmentService.CreateDepartmentAsync(request);
            return CreatedAtAction("GetDepartment", new { id = department.DeptId }, department);
        }

        /// <summary>
        /// Deletes a Department. (Admin Only)
        /// </summary>
        /// <param name="id">The department identifier.</param>
        /// <returns>No Content on success.</returns>
        /// <response code="204">Department successfully deleted.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not Admin.</response>
        /// <response code="404">Department not found.</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            await _departmentService.DeleteDepartmentAsync(id);
            return NoContent();
        }
    }
}
