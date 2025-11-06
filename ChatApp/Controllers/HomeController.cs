using ChatApp.Data;
using ChatApp.Models;
using ChatApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Linq;

namespace ChatApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ChatAppContext _context;

        public HomeController(ChatAppContext context)
        {
            _context = context;
        }

        // GET: /Home/Index
        public IActionResult Index(string searchQuery, int? selectedRoomId)
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var currentUserId = userId.Value;

            // Get recent chats for current user
            var recentChats = GetRecentChats(currentUserId);

            // Search users if search query provided
            List<User> searchResults = new List<User>();
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                searchResults = _context.Users
                    .Where(u => u.UserId != currentUserId && 
                               (u.DisplayName.Contains(searchQuery) || 
                                u.PhoneNumber.Contains(searchQuery) ||
                                u.Username.Contains(searchQuery)))
                    .Take(10)
                    .ToList();
            }

            // Get selected room info if provided
            RecentChatViewModel selectedChat = null;
            if (selectedRoomId.HasValue)
            {
                // Try to find in recent chats first
                selectedChat = recentChats.FirstOrDefault(rc => rc.ChatRoomId == selectedRoomId.Value);
                
                // If not found in recent chats, get directly from database
                if (selectedChat == null)
                {
                    var roomInfo = (from cr in _context.ChatRooms
                                   join rm in _context.RoomMembers on cr.ChatRoomId equals rm.ChatRoomId
                                   join u in _context.Users on rm.UserId equals u.UserId
                                   where cr.ChatRoomId == selectedRoomId.Value && rm.UserId != currentUserId
                                   select new RecentChatViewModel
                                   {
                                       ChatRoomId = cr.ChatRoomId,
                                       OtherUserId = u.UserId,
                                       OtherUserName = u.Username,
                                       OtherUserDisplayName = u.DisplayName,
                                       LastMessage = "Start a conversation",
                                       LastUpdated = DateTime.Now,
                                       IsOnline = false
                                   })
                                   .FirstOrDefault();

                    selectedChat = roomInfo;
                }
            }

            ViewBag.SearchQuery = searchQuery;
            ViewBag.SearchResults = searchResults;
            ViewBag.RecentChats = recentChats;
            ViewBag.CurrentUserId = currentUserId;
            ViewBag.SelectedRoomId = selectedRoomId;
            ViewBag.SelectedChat = selectedChat;
            ViewBag.DisplayName = HttpContext.Session.GetString("DisplayName");

            return View();
        }

        // Helper method to get recent chats
        private List<RecentChatViewModel> GetRecentChats(int userId)
        {
            var recentChats = (from rc in _context.RecentChats
                              join cr in _context.ChatRooms on rc.ChatRoomId equals cr.ChatRoomId
                              join rm in _context.RoomMembers on cr.ChatRoomId equals rm.ChatRoomId
                              join u in _context.Users on rm.UserId equals u.UserId
                              where rc.UserId == userId && rm.UserId != userId
                              orderby rc.LastUpdated descending
                              select new RecentChatViewModel
                              {
                                  ChatRoomId = cr.ChatRoomId,
                                  OtherUserId = u.UserId,
                                  OtherUserName = u.Username,
                                  OtherUserDisplayName = u.DisplayName,
                                  LastMessage = _context.Messages
                                      .Where(m => m.ChatRoomId == cr.ChatRoomId && m.MessageId == rc.LastMessageId)
                                      .Select(m => m.Content)
                                      .FirstOrDefault() ?? "Start a conversation",
                                  LastUpdated = rc.LastUpdated,
                                  IsOnline = false
                              })
                              .Take(20)
                              .ToList();

            return recentChats;
        }

        // POST: /Home/StartChat - Start a new chat with a user
        [HttpPost]
        public IActionResult StartChat(int otherUserId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var currentUserId = userId.Value;

            // Check if chat room already exists between these two users
            var existingRoom = (from cr in _context.ChatRooms
                               join rm1 in _context.RoomMembers on cr.ChatRoomId equals rm1.ChatRoomId
                               join rm2 in _context.RoomMembers on cr.ChatRoomId equals rm2.ChatRoomId
                               where !cr.IsGroup && 
                                     rm1.UserId == currentUserId && 
                                     rm2.UserId == otherUserId
                               select cr.ChatRoomId)
                               .FirstOrDefault();

            if (existingRoom != 0)
            {
                // Redirect to home with selected room
                return RedirectToAction("Index", "Home", new { selectedRoomId = existingRoom });
            }

            // Create new chat room
            var otherUser = _context.Users.Find(otherUserId);
            if (otherUser == null)
            {
                return NotFound();
            }

            var chatRoom = new ChatRoom
            {
                RoomName = $"{otherUser.DisplayName}",
                IsGroup = false,
                CreatedAt = DateTime.Now
            };

            _context.ChatRooms.Add(chatRoom);
            _context.SaveChanges();

            // Add both users to room
            _context.RoomMembers.Add(new RoomMember
            {
                ChatRoomId = chatRoom.ChatRoomId,
                UserId = currentUserId,
                JoinedAt = DateTime.Now
            });

            _context.RoomMembers.Add(new RoomMember
            {
                ChatRoomId = chatRoom.ChatRoomId,
                UserId = otherUserId,
                JoinedAt = DateTime.Now
            });

            // Create recent chat entries for both users
            _context.RecentChats.Add(new RecentChat
            {
                UserId = currentUserId,
                ChatRoomId = chatRoom.ChatRoomId,
                LastUpdated = DateTime.Now
            });

            _context.RecentChats.Add(new RecentChat
            {
                UserId = otherUserId,
                ChatRoomId = chatRoom.ChatRoomId,
                LastUpdated = DateTime.Now
            });

            _context.SaveChanges();

            // Redirect to home with new room selected
            return RedirectToAction("Index", "Home", new { selectedRoomId = chatRoom.ChatRoomId });
        }

        // GET: /Home/Privacy
        public IActionResult Privacy()
        {
            return View();
        }

        // GET: /Home/Error
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
