using ChatApp.Data;
using ChatApp.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace ChatApp.Hubs
{
    // Hub xử lý chat real-time qua SignalR
    public class ChatHub : Hub
    {
        private readonly ChatAppContext _context;
        private readonly ILogger<ChatHub> _logger;

        public ChatHub(ChatAppContext context, ILogger<ChatHub> logger)
        {
            _context = context;
            _logger = logger;
        }

        // Gửi tin nhắn cho tất cả người trong phòng
        public async Task SendMessage(string roomId, string user, string message)
        {
            try
            {
                _logger.LogInformation($"SendMessage called: roomId={roomId}, user={user}, message={message}");

                // Parse roomId
                if (!int.TryParse(roomId, out int chatRoomId))
                {
                    _logger.LogError($"Invalid roomId: {roomId}");
                    return;
                }

                // Get sender user ID from displayname
                var sender = await _context.Users
                    .FirstOrDefaultAsync(u => u.DisplayName == user || u.Username == user);
                
                if (sender == null)
                {
                    _logger.LogError($"User not found: {user}");
                    return;
                }

                _logger.LogInformation($"Found sender: UserId={sender.UserId}, DisplayName={sender.DisplayName}");

                // Save message to database
                var newMessage = new Message
                {
                    ChatRoomId = chatRoomId,
                    SenderId = sender.UserId,
                    Content = message,
                    SentAt = DateTime.Now
                };

                _context.Messages.Add(newMessage);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Message saved: MessageId={newMessage.MessageId}");

                // Update RecentChats for all room members
                var roomMembers = await _context.RoomMembers
                    .Where(rm => rm.ChatRoomId == chatRoomId)
                    .ToListAsync();

                _logger.LogInformation($"Found {roomMembers.Count} room members");

                foreach (var member in roomMembers)
                {
                    var recentChat = await _context.RecentChats
                        .FirstOrDefaultAsync(rc => rc.UserId == member.UserId && rc.ChatRoomId == chatRoomId);

                    if (recentChat != null)
                    {
                        recentChat.LastMessageId = newMessage.MessageId;
                        recentChat.LastUpdated = DateTime.Now;
                    }
                    else
                    {
                        _context.RecentChats.Add(new RecentChat
                        {
                            UserId = member.UserId,
                            ChatRoomId = chatRoomId,
                            LastMessageId = newMessage.MessageId,
                            LastUpdated = DateTime.Now
                        });
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("RecentChats updated");

                // Gửi message đến tất cả client trong group này với messageId
                await Clients.Group(roomId).SendAsync("ReceiveMessage", user, message, newMessage.MessageId);
                _logger.LogInformation($"Message sent to group {roomId} with MessageId={newMessage.MessageId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in SendMessage: {ex.Message}");
                throw;
            }
        }

        // Tham gia phòng chat
        public async Task JoinRoom(string roomId)
        {
            try
            {
                _logger.LogInformation($"JoinRoom called: roomId={roomId}, ConnectionId={Context.ConnectionId}");
                await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
                _logger.LogInformation($"Successfully joined room {roomId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in JoinRoom: {ex.Message}");
                throw;
            }
        }

        // Rời khỏi phòng chat
        public async Task LeaveRoom(string roomId)
        {
            try
            {
                _logger.LogInformation($"LeaveRoom called: roomId={roomId}, ConnectionId={Context.ConnectionId}");
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
                _logger.LogInformation($"Successfully left room {roomId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error in LeaveRoom: {ex.Message}");
                throw;
            }
        }

        public override async Task OnConnectedAsync()
        {
            _logger.LogInformation($"Client connected: {Context.ConnectionId}");
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            _logger.LogInformation($"Client disconnected: {Context.ConnectionId}");
            if (exception != null)
            {
                _logger.LogError(exception, "Disconnection error");
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}
