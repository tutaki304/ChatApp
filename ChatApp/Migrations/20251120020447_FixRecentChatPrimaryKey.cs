using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatApp.Migrations
{
    /// <inheritdoc />
    public partial class FixRecentChatPrimaryKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoomMembers_Users_UserId",
                table: "RoomMembers");

            migrationBuilder.CreateIndex(
                name: "IX_RecentChats_ChatRoomId",
                table: "RecentChats",
                column: "ChatRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_RecentChats_UserId_ChatRoomId",
                table: "RecentChats",
                columns: new[] { "UserId", "ChatRoomId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_SenderId",
                table: "Messages",
                column: "SenderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_Users_SenderId",
                table: "Messages",
                column: "SenderId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RecentChats_ChatRooms_ChatRoomId",
                table: "RecentChats",
                column: "ChatRoomId",
                principalTable: "ChatRooms",
                principalColumn: "ChatRoomId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecentChats_Users_UserId",
                table: "RecentChats",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RoomMembers_Users_UserId",
                table: "RoomMembers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_Users_SenderId",
                table: "Messages");

            migrationBuilder.DropForeignKey(
                name: "FK_RecentChats_ChatRooms_ChatRoomId",
                table: "RecentChats");

            migrationBuilder.DropForeignKey(
                name: "FK_RecentChats_Users_UserId",
                table: "RecentChats");

            migrationBuilder.DropForeignKey(
                name: "FK_RoomMembers_Users_UserId",
                table: "RoomMembers");

            migrationBuilder.DropIndex(
                name: "IX_RecentChats_ChatRoomId",
                table: "RecentChats");

            migrationBuilder.DropIndex(
                name: "IX_RecentChats_UserId_ChatRoomId",
                table: "RecentChats");

            migrationBuilder.DropIndex(
                name: "IX_Messages_SenderId",
                table: "Messages");

            migrationBuilder.AddForeignKey(
                name: "FK_RoomMembers_Users_UserId",
                table: "RoomMembers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
