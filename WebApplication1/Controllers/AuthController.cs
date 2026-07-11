using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication1.DTOs.Auth.Request;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Authentication Controller managing user registration and login.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Registers a new Student in the system.
        /// </summary>
        /// <param name="request">The student registration details.</param>
        /// <returns>A status message indicating success.</returns>
        /// <response code="201">Student registered successfully.</response>
        /// <response code="400">Invalid registration request data.</response>
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterStudent(RegisterStudentRequest request)
        {
            await _authService.RegisterStudentAsync(request);
            return Created("", new { message = "Student registered successfully" });
        }

        /// <summary>
        /// Registers a new Instructor in the system. (Admin Only)
        /// </summary>
        /// <param name="request">The instructor registration details.</param>
        /// <returns>A status message indicating success.</returns>
        /// <response code="201">Instructor registered successfully.</response>
        /// <response code="400">Invalid registration request data.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not an Admin.</response>
        [HttpPost("register-instructor")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> RegisterInstructor(RegisterInstructorRequest request)
        {
            await _authService.RegisterInstructorAsync(request);
            return Created("", new { message = "Instructor registered successfully" });
        }

        /// <summary>
        /// Authenticates a user and generates a JWT Token.
        /// </summary>
        /// <param name="request">The login credentials.</param>
        /// <returns>A JWT Token alongside user information.</returns>
        /// <response code="200">Login successful, returns token.</response>
        /// <response code="401">Invalid credentials provided.</response>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var response = await _authService.LoginAsync(request);
            if (response == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }
            return Ok(response);
        }
    }
}
