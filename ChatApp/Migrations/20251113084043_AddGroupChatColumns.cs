using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChatApp.Migrations
{
    /// <inheritdoc />
    public partial class AddGroupChatColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Kiểm tra và thêm cột CreatedByUserId vào ChatRooms nếu chưa có
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'ChatRooms' AND COLUMN_NAME = 'CreatedByUserId')
                BEGIN
                    ALTER TABLE [ChatRooms] ADD [CreatedByUserId] int NULL;
                END
            ");

            // Kiểm tra và thêm cột GroupAvatar vào ChatRooms nếu chưa có
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'ChatRooms' AND COLUMN_NAME = 'GroupAvatar')
                BEGIN
                    ALTER TABLE [ChatRooms] ADD [GroupAvatar] nvarchar(500) NULL;
                END
            ");

            // Kiểm tra và thêm cột CreatedAt vào ChatRooms nếu chưa có
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'ChatRooms' AND COLUMN_NAME = 'CreatedAt')
                BEGIN
                    ALTER TABLE [ChatRooms] ADD [CreatedAt] datetime2 NOT NULL DEFAULT (GETDATE());
                END
            ");

            // Thêm cột IsAdmin vào RoomMembers nếu chưa có
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'RoomMembers' AND COLUMN_NAME = 'IsAdmin')
                BEGIN
                    ALTER TABLE [RoomMembers] ADD [IsAdmin] bit NOT NULL DEFAULT 0;
                END
            ");

            // Tạo index cho CreatedByUserId nếu chưa có
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes 
                    WHERE name='IX_ChatRooms_CreatedByUserId' AND object_id = OBJECT_ID('ChatRooms'))
                BEGIN
                    CREATE INDEX [IX_ChatRooms_CreatedByUserId] ON [ChatRooms] ([CreatedByUserId]);
                END
            ");

            // Thêm foreign key cho CreatedByUserId nếu chưa có
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.foreign_keys 
                    WHERE name='FK_ChatRooms_Users_CreatedByUserId')
                BEGIN
                    ALTER TABLE [ChatRooms]
                    ADD CONSTRAINT [FK_ChatRooms_Users_CreatedByUserId] 
                    FOREIGN KEY ([CreatedByUserId]) 
                    REFERENCES [Users] ([UserId]) 
                    ON DELETE SET NULL;
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Xóa foreign key nếu tồn tại
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.foreign_keys 
                    WHERE name='FK_ChatRooms_Users_CreatedByUserId')
                BEGIN
                    ALTER TABLE [ChatRooms] DROP CONSTRAINT [FK_ChatRooms_Users_CreatedByUserId];
                END
            ");

            // Xóa index nếu tồn tại
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes 
                    WHERE name='IX_ChatRooms_CreatedByUserId' AND object_id = OBJECT_ID('ChatRooms'))
                BEGIN
                    DROP INDEX [IX_ChatRooms_CreatedByUserId] ON [ChatRooms];
                END
            ");

            // Xóa các cột đã thêm
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'ChatRooms' AND COLUMN_NAME = 'CreatedByUserId')
                BEGIN
                    ALTER TABLE [ChatRooms] DROP COLUMN [CreatedByUserId];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'ChatRooms' AND COLUMN_NAME = 'GroupAvatar')
                BEGIN
                    ALTER TABLE [ChatRooms] DROP COLUMN [GroupAvatar];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'ChatRooms' AND COLUMN_NAME = 'CreatedAt')
                BEGIN
                    ALTER TABLE [ChatRooms] DROP COLUMN [CreatedAt];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = 'RoomMembers' AND COLUMN_NAME = 'IsAdmin')
                BEGIN
                    ALTER TABLE [RoomMembers] DROP COLUMN [IsAdmin];
                END
            ");
        }
    }
}
