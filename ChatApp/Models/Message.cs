using System;
using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models
{
    // Model cho Message (Tin nhắn)
    public class Message
    {
        [Key]
        public int MessageId { get; set; }

        [Required]
        public int ChatRoomId { get; set; } // Phòng chat

        [Required]
        public int SenderId { get; set; } // Người gửi

        [Required]
        public string Content { get; set; } = string.Empty; // Nội dung tin nhắn

        public DateTime SentAt { get; set; } = DateTime.Now;

        // ✅ Navigation properties
        public ChatRoom? ChatRoom { get; set; }
        public User? Sender { get; set; }
    }
}
