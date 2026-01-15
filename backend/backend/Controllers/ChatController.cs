using backend.Models;
using backend.Service;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : ControllerBase
    {
        private readonly ChatService _chatService;
        public ChatController(ChatService chatService)
        {
            _chatService = chatService;
        }
        [HttpGet("sessions")]
        public async Task<ActionResult<List<ChatSessions>>> GetSessions()
        {
            var sessions = await _chatService.GetAllSessionsAsync();
            Response.Headers["Cache-Control"] = "no-store";
            return Ok(sessions);
        }

        [HttpPost("sessions")]
        public async Task<ActionResult<ChatSessions>> CreateSession([FromBody] ChatSessions sessions)
        {
            var session = await _chatService.CreateSessionAsync(sessions.Title);
            return Ok(session);
        }
       
        [HttpGet("sessions/{sessionId}/messages")]
        public async Task<ActionResult<List<Message>>> GetMessages(int sessionId)
        {
            var messages = await _chatService.GetMessageAsync(sessionId);
            return Ok(messages);
        }

        [HttpPost("sessions/{sessionId}/messages")]
        public async Task<IActionResult> SendMessage(int sessionId, [FromBody] Message message)
        {
            if (string.IsNullOrWhiteSpace(message.Text)) // Add this check
            {
                return BadRequest("Message text cannot be empty.");
            }
            string text = message.Text;
            await _chatService.AddMessageAsync(sessionId, text);
            return Ok();
        }

        [HttpPut("sessions/{id}")]
        public async Task<IActionResult> RenameSession(int id , [FromBody] ChatSessions session)
        {
            if (string.IsNullOrWhiteSpace(session.Title))
            {
                return BadRequest("Title cannot be empty");
            }
            try
            {
                await _chatService.RenameSessionAsync(id, session.Title);
                return Ok(new { message = "Session renamed successfully" });
            }catch(Exception ex)
            {
                Console.WriteLine($"Rename Error:{ex.Message}");
                return StatusCode(500, "Error renaming session");
            }
        }

        [HttpDelete("sessions/{id}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            try
            {
                await _chatService.DeleteSessionAsync(id);
                return Ok(new { message = "Session deleted successfully" });
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Delete Error:{ex.Message}");
                return StatusCode(500, "Error Deleting Session");
            }
        }
    }
}
