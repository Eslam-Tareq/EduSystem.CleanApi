using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication1.DTOs.Topic.Request;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Topics Controller managing course topics.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TopicsController : ControllerBase
    {
        private readonly ITopicService _topicService;

        public TopicsController(ITopicService topicService)
        {
            _topicService = topicService;
        }

        /// <summary>
        /// Retrieves all topics.
        /// </summary>
        /// <returns>A list of topics.</returns>
        /// <response code="200">List of topics successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetTopics()
        {
            var topics = await _topicService.GetAllTopicsAsync();
            return Ok(topics);
        }

        /// <summary>
        /// Retrieves a specific topic by ID.
        /// </summary>
        /// <param name="id">The topic identifier.</param>
        /// <returns>The topic record detail.</returns>
        /// <response code="200">Topic successfully retrieved.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="404">Topic not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTopic(int id)
        {
            var topic = await _topicService.GetTopicByIdAsync(id);
            if (topic == null)
            {
                return NotFound();
            }
            return Ok(topic);
        }

        /// <summary>
        /// Updates a topic's details. (Admins and Instructors Only)
        /// </summary>
        /// <param name="id">The topic identifier.</param>
        /// <param name="request">The updated topic details.</param>
        /// <returns>No Content on success.</returns>
        /// <response code="204">No Content - successfully updated.</response>
        /// <response code="400">Id mismatch or invalid request payload.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the user is a student.</response>
        /// <response code="404">Topic not found.</response>
        [HttpPut("{id}")]
        [Authorize(Roles = "admin,instructor")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PutTopic(int id, UpdateTopicRequest request)
        {
            if (id != request.TopId)
            {
                return BadRequest(new { message = "Id mismatch" });
            }

            await _topicService.UpdateTopicAsync(id, request);
            return NoContent();
        }

        /// <summary>
        /// Creates a new Topic. (Admins and Instructors Only)
        /// </summary>
        /// <param name="request">The new topic details.</param>
        /// <returns>The created topic record.</returns>
        /// <response code="201">Topic successfully created.</response>
        /// <response code="400">Topic already exists or payload is invalid.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the user is a student.</response>
        [HttpPost]
        [Authorize(Roles = "admin,instructor")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PostTopic(CreateTopicRequest request)
        {
            var topic = await _topicService.CreateTopicAsync(request);
            return CreatedAtAction("GetTopic", new { id = topic.TopId }, topic);
        }

        /// <summary>
        /// Deletes a Topic. (Admin Only)
        /// </summary>
        /// <param name="id">The topic identifier.</param>
        /// <returns>No Content on success.</returns>
        /// <response code="204">Topic successfully deleted.</response>
        /// <response code="401">Unauthorized if the caller is not authenticated.</response>
        /// <response code="403">Forbidden if the caller is not Admin.</response>
        /// <response code="404">Topic not found.</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteTopic(int id)
        {
            await _topicService.DeleteTopicAsync(id);
            return NoContent();
        }
    }
}
