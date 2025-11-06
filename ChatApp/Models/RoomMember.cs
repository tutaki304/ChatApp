using System;
using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models
{
    // Model cho RoomMember (Thành viên phòng)
    public class RoomMember
    {
        [Key]
        public int RoomMemberId { get; set; }

        [Required]
        public int ChatRoomId { get; set; } // Phòng chat

        [Required]
        public int UserId { get; set; } // User tham gia

        public DateTime JoinedAt { get; set; } = DateTime.Now;
    }
}
