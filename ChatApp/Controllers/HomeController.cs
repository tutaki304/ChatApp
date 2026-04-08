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
            bool isCurrentUserAdmin = false;  // ? Ki?m tra admin
            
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
                                       IsOnline = false,
                                       IsGroup = cr.IsGroup
                                   })
                                   .FirstOrDefault();

                    selectedChat = roomInfo;
                }

                // kiểm tra admin
                if (selectedChat != null && selectedChat.IsGroup)
                {
                    var memberInfo = _context.RoomMembers
                        .FirstOrDefault(rm => rm.ChatRoomId == selectedRoomId.Value && rm.UserId == currentUserId);
                    
                    isCurrentUserAdmin = memberInfo?.IsAdmin ?? false;
                }
            }

            ViewBag.SearchQuery = searchQuery;
            ViewBag.SearchResults = searchResults;
            ViewBag.RecentChats = recentChats;
            ViewBag.CurrentUserId = currentUserId;
            ViewBag.SelectedRoomId = selectedRoomId;
            ViewBag.SelectedChat = selectedChat;
            ViewBag.DisplayName = HttpContext.Session.GetString("DisplayName");
            ViewBag.IsCurrentUserAdmin = isCurrentUserAdmin;  // ? Thêm vào ViewBag

            return View();
        }

        // Helper method to get recent chats
        private List<RecentChatViewModel> GetRecentChats(int userId)
        {
            var recentChats = (from rc in _context.RecentChats
                              join cr in _context.ChatRooms on rc.ChatRoomId equals cr.ChatRoomId
                              where rc.UserId == userId
                              orderby rc.LastUpdated descending
                              select new
                              {
                                  ChatRoom = cr,
                                  RecentChat = rc
                              })
                              .Take(20)
                              .ToList();

            var result = new List<RecentChatViewModel>();

            foreach (var item in recentChats)
            {
                var chatRoom = item.ChatRoom;
                var recentChat = item.RecentChat;

                if (chatRoom.IsGroup)
                {
                    // Chat nhóm
                    var memberCount = _context.RoomMembers
                        .Count(rm => rm.ChatRoomId == chatRoom.ChatRoomId);

                    result.Add(new RecentChatViewModel
                    {
                        ChatRoomId = chatRoom.ChatRoomId,
                        OtherUserId = 0, // Không áp dụng cho nhóm
                        OtherUserName = chatRoom.RoomName,
                        OtherUserDisplayName = $"{chatRoom.RoomName} ({memberCount} thành viên)",
                        LastMessage = _context.Messages
                            .Where(m => m.ChatRoomId == chatRoom.ChatRoomId && m.MessageId == recentChat.LastMessageId)
                            .Select(m => m.Content)
                            .FirstOrDefault() ?? "Bắt đầu trò chuyện",
                        LastUpdated = recentChat.LastUpdated,
                        IsOnline = false,
                        IsGroup = true
                    });
                }
                else
                {
                    // Chat 1-1 (gi? nguyên code c?)
                    var otherMember = (from rm in _context.RoomMembers
                                      join u in _context.Users on rm.UserId equals u.UserId
                                      where rm.ChatRoomId == chatRoom.ChatRoomId && rm.UserId != userId
                                      select u)
                                      .FirstOrDefault();

                    if (otherMember != null)
                    {
                        result.Add(new RecentChatViewModel
                        {
                            ChatRoomId = chatRoom.ChatRoomId,
                            OtherUserId = otherMember.UserId,
                            OtherUserName = otherMember.Username,
                            OtherUserDisplayName = otherMember.DisplayName,
                            LastMessage = _context.Messages
                                .Where(m => m.ChatRoomId == chatRoom.ChatRoomId && m.MessageId == recentChat.LastMessageId)
                                .Select(m => m.Content)
                                .FirstOrDefault() ?? "B?t ??u trò chuy?n",
                            LastUpdated = recentChat.LastUpdated,
                            IsOnline = false,
                            IsGroup = false
                        });
                    }
                }
            }

            return result;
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

        // GET: /Home/GetAllUsers - L?y danh sách t?t c? users (tr? mình)
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var currentUserId = HttpContext.Session.GetInt32("UserId");
            if (!currentUserId.HasValue)
                return Json(new List<object>());

            var users = await _context.Users
                .Where(u => u.UserId != currentUserId.Value)
                .Select(u => new
                {
                    userId = u.UserId,
                    displayName = u.DisplayName,
                    username = u.Username
                })
                .ToListAsync();

            return Json(users);
        }

        // POST: /Home/CreateGroup - Tạo nhóm chat mới
        [HttpPost]
        public IActionResult CreateGroup([FromBody] CreateGroupRequest request)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Json(new { success = false, message = "Chưa đăng nhập" });
            }

            var currentUserId = userId.Value;

            if (string.IsNullOrWhiteSpace(request.GroupName))
            {
                return Json(new { success = false, message = "Tên nhóm không được để trống" });
            }

            if (request.MemberIds == null || request.MemberIds.Count == 0)
            {
                return Json(new { success = false, message = "Phải chọn ít nhất 1 thành viên" });
            }

            try
            {
                // ✅ VALIDATE: Kiểm tra tất cả memberIds có tồn tại không
                var validUserIds = _context.Users
                    .Where(u => request.MemberIds.Contains(u.UserId))
                    .Select(u => u.UserId)
                    .ToList();

                if (validUserIds.Count != request.MemberIds.Count)
                {
                    var invalidIds = request.MemberIds.Except(validUserIds);
                    return Json(new { 
                        success = false, 
                        message = $"Một số UserId không hợp lệ: {string.Join(", ", invalidIds)}" 
                    });
                }

                // ✅ LOG: In ra thông tin trước khi tạo
                Console.WriteLine($"Creating group: {request.GroupName}");
                Console.WriteLine($"Creator: {currentUserId}");
                Console.WriteLine($"Members: {string.Join(", ", request.MemberIds)}");

                // Tạo ChatRoom mới với IsGroup = true
                var chatRoom = new ChatRoom
                {
                    RoomName = request.GroupName,
                    IsGroup = true,
                    CreatedByUserId = currentUserId,
                    CreatedAt = DateTime.Now
                };

                _context.ChatRooms.Add(chatRoom);
                _context.SaveChanges(); // ✅ Save để nhận ChatRoomId

                Console.WriteLine($"ChatRoom created with ID: {chatRoom.ChatRoomId}");

                // Thêm người tạo nhóm vào RoomMembers (với quyền Admin)
                var adminMember = new RoomMember
                {
                    ChatRoomId = chatRoom.ChatRoomId,
                    UserId = currentUserId,
                    JoinedAt = DateTime.Now,
                    IsAdmin = true
                };
                _context.RoomMembers.Add(adminMember);
                _context.SaveChanges(); // ✅ Save từng bước để dễ debug

                Console.WriteLine($"Admin member added: UserId={currentUserId}");

                // Thêm các thành viên khác vào nhóm
                foreach (var memberId in request.MemberIds)
                {
                    if (memberId != currentUserId) // Tránh thêm trùng
                    {
                        var member = new RoomMember
                        {
                            ChatRoomId = chatRoom.ChatRoomId,
                            UserId = memberId,
                            JoinedAt = DateTime.Now,
                            IsAdmin = false
                        };
                        _context.RoomMembers.Add(member);
                        Console.WriteLine($"Member added: UserId={memberId}");
                    }
                }
                _context.SaveChanges(); // ✅ Save members

                // Tạo RecentChat cho người tạo nhóm
                var adminRecentChat = new RecentChat
                {
                    UserId = currentUserId,
                    ChatRoomId = chatRoom.ChatRoomId,
                    LastUpdated = DateTime.Now
                };
                _context.RecentChats.Add(adminRecentChat);

                // Tạo RecentChat cho các thành viên khác
                foreach (var memberId in request.MemberIds)
                {
                    if (memberId != currentUserId)
                    {
                        var memberRecentChat = new RecentChat
                        {
                            UserId = memberId,
                            ChatRoomId = chatRoom.ChatRoomId,
                            LastUpdated = DateTime.Now
                        };
                        _context.RecentChats.Add(memberRecentChat);
                    }
                }

                _context.SaveChanges(); // ✅ Save RecentChats

                Console.WriteLine("✅ Group created successfully!");

                return Json(new { success = true, chatRoomId = chatRoom.ChatRoomId });
            }
            catch (Exception ex)
            {
                // ✅ LOG CHI TIẾT LỖI
                Console.WriteLine("❌ ERROR CREATING GROUP:");
                Console.WriteLine($"Message: {ex.Message}");
                
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                    
                    if (ex.InnerException.InnerException != null)
                    {
                        Console.WriteLine($"Inner Inner Exception: {ex.InnerException.InnerException.Message}");
                    }
                }
                
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                // Trả về message chi tiết
                var errorMessage = ex.InnerException?.Message ?? ex.Message;
                return Json(new { 
                    success = false, 
                    message = $"Lỗi: {errorMessage}",
                    details = ex.ToString() // ⚠️ CHỈ DÙNG KHI DEBUG
                });
            }
        }

        // POST: /Home/DeleteGroup - Xóa nhóm chat (ch? admin)
        [HttpPost]
        public IActionResult DeleteGroup([FromBody] DeleteGroupRequest request)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Json(new { success = false, message = "Ch?a ??ng nh?p" });
            }

            var currentUserId = userId.Value;

            try
            {
                // Ki?m tra nhóm có t?n t?i không
                var chatRoom = _context.ChatRooms
                    .FirstOrDefault(cr => cr.ChatRoomId == request.ChatRoomId && cr.IsGroup);

                if (chatRoom == null)
                {
                    return Json(new { success = false, message = "Nhóm không t?n t?i" });
                }

                // Ki?m tra quy?n admin
                var member = _context.RoomMembers
                    .FirstOrDefault(rm => rm.ChatRoomId == request.ChatRoomId && rm.UserId == currentUserId);

                if (member == null || !member.IsAdmin)
                {
                    return Json(new { success = false, message = "B?n không có quy?n xóa nhóm này" });
                }

                // ? FIX: Xóa theo ?úng th? t? ?? tránh foreign key conflict
                
                // B??c 1: Xóa t?t c? RecentChats liên quan tr??c (vì ph? thu?c vào ChatRoomId)
                var recentChats = _context.RecentChats
                    .Where(rc => rc.ChatRoomId == request.ChatRoomId)
                    .ToList(); // Load vào memory tr??c
                
                if (recentChats.Any())
                {
                    _context.RecentChats.RemoveRange(recentChats);
                    _context.SaveChanges(); // Commit sau m?i b??c ?? tránh deadlock
                }

                // B??c 2: Xóa t?t c? Messages trong nhóm
                var messages = _context.Messages
                    .Where(m => m.ChatRoomId == request.ChatRoomId)
                    .ToList();
                
                if (messages.Any())
                {
                    _context.Messages.RemoveRange(messages);
                    _context.SaveChanges();
                }

                // B??c 3: Xóa t?t c? RoomMembers
                var roomMembers = _context.RoomMembers
                    .Where(rm => rm.ChatRoomId == request.ChatRoomId)
                    .ToList();
                
                if (roomMembers.Any())
                {
                    _context.RoomMembers.RemoveRange(roomMembers);
                    _context.SaveChanges();
                }

                // B??c 4: Cu?i cùng m?i xóa ChatRoom
                _context.ChatRooms.Remove(chatRoom);
                _context.SaveChanges();

                return Json(new { success = true, message = "?ã xóa nhóm thành công" });
            }
            catch (Exception ex)
            {
                // Log chi ti?t l?i ?? debug
                var innerException = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return Json(new { success = false, message = "L?i: " + innerException });
            }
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
