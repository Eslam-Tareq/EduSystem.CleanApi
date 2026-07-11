using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApplication1.DTOs.Instructor.Request;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Instructors Controller managing instructor records and grade assignments.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InstructorsController : ControllerBase
    {
        private readonly IInstructorService _instructorService;

        public InstructorsController(IInstructorService instructorService)
        {
            _instructorService = instructorService;
        }

        /// <summary>
        /// Retrieves all instructor records.
        /// </summary>
        /// <returns>A list of instructors.</returns>
        /// <response code="200">List of instructors successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetInstructors()
        {
            var instructors = await _instructorService.GetAllInstructorsAsync();
            return Ok(instructors);
        }

        /// <summary>
        /// Retrieves a specific instructor record by ID.
        /// </summary>
        /// <param name="id">The instructor identifier.</param>
        /// <returns>The instructor record detail.</returns>
        /// <response code="200">Instructor record successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="404">Instructor not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetInstructor(int id)
        {
            var instructor = await _instructorService.GetInstructorByIdAsync(id);
            if (instructor == null)
            {
                return NotFound();
            }
            return Ok(instructor);
        }

        /// <summary>
        /// Updates an instructor's profile information. (Admins or the Instructor themselves)
        /// </summary>
        /// <param name="id">The instructor identifier.</param>
        /// <param name="request">The updated instructor details.</param>
        /// <returns>No Content on success.</returns>
        /// <response code="204">No Content - successfully updated.</response>
        /// <response code="400">Id mismatch or invalid request payload.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the instructor tries to update someone else's profile.</response>
        /// <response code="404">Instructor not found.</response>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutInstructor(int id, UpdateInstructorRequest request)
        {
            if (id != request.InsId)
            {
                return BadRequest(new { message = "Id mismatch" });
            }

            // Instructor role resource protection
            if (User.IsInRole("instructor"))
            {
                var instructor = await _instructorService.GetInstructorByIdAsync(id);
                if (instructor == null) return NotFound();

                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (instructor.AppUserId != currentUserId)
                {
                    return Forbid();
                }
            }
            else if (!User.IsInRole("admin"))
            {
                return Forbid();
            }

            await _instructorService.UpdateInstructorAsync(id, request);
            return NoContent();
        }

        /// <summary>
        /// Creates a new Instructor record manually. (Admin Only)
        /// </summary>
        /// <param name="request">The instructor creation details.</param>
        /// <returns>The created instructor record.</returns>
        /// <response code="201">Instructor successfully created.</response>
        /// <response code="400">Invalid payload details.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not Admin.</response>
        [HttpPost]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PostInstructor(CreateInstructorRequest request)
        {
            var instructor = await _instructorService.CreateInstructorAsync(request);
            return CreatedAtAction("GetInstructor", new { id = instructor.InsId }, instructor);
        }

        /// <summary>
        /// Deletes an Instructor record. (Admin Only)
        /// </summary>
        /// <param name="id">The instructor identifier.</param>
        /// <returns>No Content on success.</returns>
        /// <response code="204">Instructor successfully deleted.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not Admin.</response>
        /// <response code="404">Instructor not found.</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteInstructor(int id)
        {
            await _instructorService.DeleteInstructorAsync(id);
            return NoContent();
        }

        /// <summary>
        /// Assigns a grade to a student enrolled in a course. (Admins or the Instructor teaching that course)
        /// </summary>
        /// <param name="id">The instructor identifier.</param>
        /// <param name="request">The grade assignment details containing Student ID, Course ID, and Grade.</param>
        /// <returns>A status message indicating success.</returns>
        /// <response code="200">Grade assigned successfully.</response>
        /// <response code="400">Instructor does not teach the course or invalid payload details.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the instructor tries to update grades under another instructor's ID.</response>
        /// <response code="404">Instructor, Student, or Course not found.</response>
        [HttpPost("{id}/grade")]
        [Authorize(Roles = "admin,instructor")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> AssignGrade(int id, AssignGradeRequest request)
        {
            // Instructor role protection: instructors can only assign grades if they are updating their own record/courses
            if (User.IsInRole("instructor"))
            {
                var instructor = await _instructorService.GetInstructorByIdAsync(id);
                if (instructor == null) return NotFound();

                var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (instructor.AppUserId != currentUserId)
                {
                    return Forbid();
                }
            }

            await _instructorService.AssignGradeAsync(id, request);
            return Ok(new { message = "Grade assigned successfully" });
        }
    }
}
