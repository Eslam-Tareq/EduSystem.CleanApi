using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication1.DTOs.Course.Request;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Courses Controller managing course catalogs, updates, and popularity rankings.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        /// <summary>
        /// Retrieves all courses.
        /// </summary>
        /// <returns>A list of courses.</returns>
        /// <response code="200">List of courses successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return Ok(courses);
        }

        /// <summary>
        /// Retrieves a specific course detail by ID.
        /// </summary>
        /// <param name="id">The course identifier.</param>
        /// <returns>The course record detail.</returns>
        /// <response code="200">Course successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="404">Course not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCourse(int id)
        {
            var course = await _courseService.GetCourseByIdAsync(id);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }

        /// <summary>
        /// Updates a course's parameters. (Admins and Instructors Only)
        /// </summary>
        /// <param name="id">The course identifier.</param>
        /// <param name="request">The updated course parameters.</param>
        /// <returns>No Content on success.</returns>
        /// <response code="204">No Content - successfully updated.</response>
        /// <response code="400">Id mismatch or invalid request payload.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the user is a student.</response>
        /// <response code="404">Course not found.</response>
        [HttpPut("{id}")]
        [Authorize(Roles = "admin,instructor")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutCourse(int id, UpdateCourseRequest request)
        {
            if (id != request.CrsId)
            {
                return BadRequest(new { message = "Id mismatch" });
            }

            await _courseService.UpdateCourseAsync(id, request);
            return NoContent();
        }

        /// <summary>
        /// Creates a new Course. (Admins and Instructors Only)
        /// </summary>
        /// <param name="request">The new course details.</param>
        /// <returns>The created course record.</returns>
        /// <response code="201">Course successfully created.</response>
        /// <response code="400">Course already exists or payload is invalid.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the user is a student.</response>
        [HttpPost]
        [Authorize(Roles = "admin,instructor")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PostCourse(CreateCourseRequest request)
        {
            var course = await _courseService.CreateCourseAsync(request);
            return CreatedAtAction("GetCourse", new { id = course.CrsId }, course);
        }

        /// <summary>
        /// Deletes a Course record. (Admin Only)
        /// </summary>
        /// <param name="id">The course identifier.</param>
        /// <returns>No Content on success.</returns>
        /// <response code="204">Course successfully deleted.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not Admin.</response>
        /// <response code="404">Course not found.</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            await _courseService.DeleteCourseAsync(id);
            return NoContent();
        }

        /// <summary>
        /// Retrieves the top courses ranked by enrollment counts.
        /// </summary>
        /// <param name="count">The number of courses to retrieve (defaults to 3).</param>
        /// <returns>A list of popular courses.</returns>
        /// <response code="200">Top courses list successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        [HttpGet("top/{count}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetTopCourses(int count = 3)
        {
            var topCourses = await _courseService.GetTopCoursesAsync(count);
            return Ok(topCourses);
        }
    }
}
