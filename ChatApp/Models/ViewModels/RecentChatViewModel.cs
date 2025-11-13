using System;

namespace ChatApp.Models.ViewModels
{
    public class RecentChatViewModel
    {
        public int ChatRoomId { get; set; }
        public int OtherUserId { get; set; }
        public string OtherUserName { get; set; } = string.Empty;
        public string OtherUserDisplayName { get; set; } = string.Empty;
        public string LastMessage { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; }
        public bool IsOnline { get; set; }
        public bool IsGroup { get; set; }  // Thêm ?? phân bi?t chat nhóm và chat 1-1
    }
}
