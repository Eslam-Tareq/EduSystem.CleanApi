using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApplication1.DTOs.Student.Request;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Students Controller managing student profiles and course enrollments.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        /// <summary>
        /// Retrieves all student records. (Admins and Instructors Only)
        /// </summary>
        /// <returns>A list of students.</returns>
        /// <response code="200">List of students successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not Admin/Instructor.</response>
        [HttpGet]
        [Authorize(Roles = "admin,instructor")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _studentService.GetAllStudentsAsync();
            return Ok(students);
        }

        /// <summary>
        /// Retrieves a specific student record by its ID.
        /// </summary>
        /// <param name="id">The student identifier.</param>
        /// <returns>The student record detail.</returns>
        /// <response code="200">Student record successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if a student tries to access another student's record.</response>
        /// <response code="404">Student with the specified ID was not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            // Student role resource protection
            if (User.IsInRole("student"))
            {
                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (student.AppUserId != currentUserId)
                {
                    return Forbid();
                }
            }

            return Ok(student);
        }

        /// <summary>
        /// Updates a student's profile information.
        /// </summary>
        /// <param name="id">The student identifier.</param>
        /// <param name="request">The updated student details.</param>
        /// <returns>No Content on success.</returns>
        /// <response code="244">No Content - successfully updated.</response>
        /// <response code="400">Id mismatch or invalid request payload.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the student tries to update someone else's profile.</response>
        /// <response code="404">Student with the specified ID was not found.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutStudent(int id, UpdateStudentRequest request)
        {
            if (id != request.StId)
            {
                return BadRequest(new { message = "Id mismatch" });
            }

            // Student role resource protection
            if (User.IsInRole("student"))
            {
                var student = await _studentService.GetStudentByIdAsync(id);
                if (student == null) return NotFound();

                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (student.AppUserId != currentUserId)
                {
                    return Forbid();
                }
            }

            await _studentService.UpdateStudentAsync(id, request);
            return NoContent();
        }

        /// <summary>
        /// Creates a new Student record manually. (Admin Only)
        /// </summary>
        /// <param name="request">The student creation details.</param>
        /// <returns>The created student record.</returns>
        /// <response code="201">Student successfully created.</response>
        /// <response code="400">Invalid payload details.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not Admin.</response>
        [HttpPost]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PostStudent(CreateStudentRequest request)
        {
            var student = await _studentService.CreateStudentAsync(request);
            return CreatedAtAction("GetStudent", new { id = student.StId }, student);
        }

        /// <summary>
        /// Deletes a Student record from the system. (Admin Only)
        /// </summary>
        /// <param name="id">The student identifier.</param>
        /// <returns>No Content on success.</returns>
        /// <response code="204">Student successfully deleted.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not Admin.</response>
        /// <response code="404">Student with the specified ID was not found.</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await _studentService.DeleteStudentAsync(id);
            return NoContent();
        }

        /// <summary>
        /// Enrolls a student in a course. (Admins or the Student themselves)
        /// </summary>
        /// <param name="id">The student identifier.</param>
        /// <param name="request">The enrollment details containing the Course ID.</param>
        /// <returns>A status message indicating success.</returns>
        /// <response code="200">Enrollment completed successfully.</response>
        /// <response code="400">Student is already enrolled or parameters are invalid.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the student tries to enroll another student.</response>
        /// <response code="404">Student or Course not found.</response>
        [HttpPost("{id}/enroll")]
        [Authorize(Roles = "admin,student")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> EnrollInCourse(int id, EnrollRequest request)
        {
            // Student role resource protection: student can only enroll themselves
            if (User.IsInRole("student"))
            {
                var student = await _studentService.GetStudentByIdAsync(id);
                if (student == null) return NotFound();

                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (student.AppUserId != currentUserId)
                {
                    return Forbid();
                }
            }

            await _studentService.EnrollInCourseAsync(id, request.CrsId);
            return Ok(new { message = "Successfully enrolled in course" });
        }
    }
}
