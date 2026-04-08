using Microsoft.EntityFrameworkCore;
using ChatApp.Models;

namespace ChatApp.Data
{
    public class ChatAppContext : DbContext
    {
        public ChatAppContext(DbContextOptions<ChatAppContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<RoomMember> RoomMembers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<RecentChat> RecentChats { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ? C?u hình m?i quan h? ChatRoom - User (CreatedBy)
            modelBuilder.Entity<ChatRoom>()
                .HasOne(cr => cr.CreatedBy)
                .WithMany()
                .HasForeignKey(cr => cr.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull); // OK - set null khi user b? xóa

            // ? C?u hình m?i quan h? RoomMember - ChatRoom
            modelBuilder.Entity<RoomMember>()
                .HasOne(rm => rm.ChatRoom)
                .WithMany(cr => cr.RoomMembers)
                .HasForeignKey(rm => rm.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade); // OK - xóa members khi xóa room

            // ?? FIX: RoomMember - User ph?i dùng Restrict ho?c NoAction
            modelBuilder.Entity<RoomMember>()
                .HasOne(rm => rm.User)
                .WithMany()
                .HasForeignKey(rm => rm.UserId)
                .OnDelete(DeleteBehavior.Restrict); // Không cho xóa User n?u còn trong room

            // ? C?u hình m?i quan h? Message - ChatRoom
            modelBuilder.Entity<Message>()
                .HasOne(m => m.ChatRoom)
                .WithMany(cr => cr.messages)
                .HasForeignKey(m => m.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa messages khi xóa room

            // ? C?u hình m?i quan h? Message - User (Sender)
            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict); // Không cho xóa User n?u còn messages

            // ? C?u hình m?i quan h? RecentChat - ChatRoom
            modelBuilder.Entity<RecentChat>()
                .HasIndex(rc => new { rc.UserId, rc.ChatRoomId })
                .IsUnique(); // ? ?????? 1 user ch? c? 1 recent chat cho 1 room

            modelBuilder.Entity<RecentChat>()
                .HasOne<ChatRoom>()
                .WithMany()
                .HasForeignKey(rc => rc.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa recent chat khi xóa room

            modelBuilder.Entity<RecentChat>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(rc => rc.UserId)
                .OnDelete(DeleteBehavior.Cascade); // Xóa recent chat khi xóa user
        }
    }
}
