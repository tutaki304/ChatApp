using System;
using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models
{
    // Model cho RecentChat (Cuộc trò chuyện gần đây)
    public class RecentChat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; } // User nào

        [Required]
        public int ChatRoomId { get; set; } // Phòng chat nào

        public int? LastMessageId { get; set; } 

        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
