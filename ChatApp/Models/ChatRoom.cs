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


        //**************** New Update _ 13/11/2025 ********************//
        //Save User create group
        public int? CreatedByUserId { get; set; }
        [MaxLength(500)]
        public string? GroupAvatar { get; set; }  
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //Navigation properties 

        public User? CreatedBy { get;set; }
        public ICollection<RoomMember> RoomMembers { get; set; } = new List<RoomMember>();
        public ICollection<Message> messages { get; set; } = new List<Message>();
       
        //*************************************************************//
    }
}
