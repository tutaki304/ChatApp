using System;
using System.ComponentModel.DataAnnotations;

namespace ChatApp.Models
{
    // Model cho RecentChat (Cu?c trò chuy?n g?n ?ây)
    public class RecentChat
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; } // User nào

        [Required]
        public int ChatRoomId { get; set; } // Phòng chat nào

        public int? LastMessageId { get; set; } // Tin nh?n cu?i cùng

        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
}
