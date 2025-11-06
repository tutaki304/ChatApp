using System;
using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models
{
    // Model cho ChatRoom (Phòng chat)
    public class ChatRoom
    {
        [Key]
        public int ChatRoomId { get; set; }

        [Required]
        [MaxLength(200)]
        public string RoomName { get; set; } = string.Empty;

        public bool IsGroup { get; set; } // true = nhóm, false = chat 1-1

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
