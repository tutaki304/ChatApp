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

            // C?u hình m?i quan h? ChatRoom - User (CreatedBy)
            modelBuilder.Entity<ChatRoom>()
                .HasOne(cr => cr.CreatedBy)
                .WithMany()
                .HasForeignKey(cr => cr.CreatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // C?u hình m?i quan h? RoomMember - ChatRoom
            modelBuilder.Entity<RoomMember>()
                .HasOne(rm => rm.ChatRoom)
                .WithMany(cr => cr.RoomMembers)
                .HasForeignKey(rm => rm.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            // C?u hình m?i quan h? RoomMember - User
            modelBuilder.Entity<RoomMember>()
                .HasOne(rm => rm.User)
                .WithMany()
                .HasForeignKey(rm => rm.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
