using Microsoft.EntityFrameworkCore.Migrations;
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
        public int ChatRoomId { get; set; } // chat room

        [Required]
        public int UserId { get; set; } // User join

        public DateTime JoinedAt { get; set; } = DateTime.Now;

        //**************** New Update _ 13/11/2025 ********************//

        //   Add New - Admin rights
        public bool IsAdmin { get; set; }
        //   Navigation properties
        public ChatRoom? ChatRoom { get; set; }
        public User? User { get; set; }

        //*************************************************************//
    }
}
