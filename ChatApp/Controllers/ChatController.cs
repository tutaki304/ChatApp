using ChatApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ChatApp.Controllers
{
    public class ChatController : Controller
    {
        private readonly ChatAppContext _context;

        public ChatController(ChatAppContext context)
        {
            _context = context;
        }

        // GET: /Chat/Index (Old - for backward compatibility)
        public IActionResult Index()
        {
            // Redirect to Home
            return RedirectToAction("Index", "Home");
        }

        // GET: /Chat/GetMessages/{roomId}
        [HttpGet("Chat/GetMessages/{roomId}")]
        public IActionResult GetMessages(int roomId)
        {
            try
            {
                var userId = HttpContext.Session.GetInt32("UserId");
                if (userId == null)
                {
                    return Unauthorized(new { error = "Session expired. Please login again." });
                }

                // ? FIX: Add better logging to see what roomId is received
                Console.WriteLine($"[GetMessages] Called with RoomId={roomId}");

                var messages = _context.Messages
                    .Where(m => m.ChatRoomId == roomId)
                    .OrderBy(m => m.SentAt)
                    .Select(m => new
                    {
                        MessageId = m.MessageId,
                        SenderId = m.SenderId,
                        Content = m.Content,
                        SentAt = m.SentAt,
                        SenderName = _context.Users
                            .Where(u => u.UserId == m.SenderId)
                            .Select(u => u.DisplayName)
                            .FirstOrDefault()
                    })
                    .ToList();

                // Log for debugging
                Console.WriteLine($"[GetMessages] Found {messages.Count} messages for RoomId={roomId}");
                if (messages.Any())
                {
                    Console.WriteLine($"[GetMessages] First message: {messages[0].SenderName}: {messages[0].Content}");
                }

                // Return array directly for backward compatibility
                return Json(messages);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetMessages] ERROR: {ex.Message}");
                Console.WriteLine($"[GetMessages] Stack: {ex.StackTrace}");
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}
