-- Script to check and fix database schema for ChatApp
-- Run this in SQL Server Management Studio

USE SimpleChatApp;
GO

-- 1. Check current Users table structure
SELECT 
    c.name AS ColumnName,
    t.name AS DataType,
    c.max_length AS MaxLength,
    c.is_nullable AS IsNullable
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('Users')
ORDER BY c.column_id;
GO

-- 2. Check ChatRooms table
SELECT 
    c.name AS ColumnName,
    t.name AS DataType
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('ChatRooms')
ORDER BY c.column_id;
GO

-- 3. Check Messages table
SELECT 
    c.name AS ColumnName,
    t.name AS DataType
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('Messages')
ORDER BY c.column_id;
GO

-- 4. Check RoomMembers table
SELECT 
    c.name AS ColumnName,
    t.name AS DataType
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('RoomMembers')
ORDER BY c.column_id;
GO

-- 5. Check RecentChats table
SELECT 
    c.name AS ColumnName,
    t.name AS DataType
FROM sys.columns c
INNER JOIN sys.types t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID('RecentChats')
ORDER BY c.column_id;
GO

-- 6. Check existing data
SELECT COUNT(*) AS TotalUsers FROM Users;
SELECT COUNT(*) AS TotalChatRooms FROM ChatRooms;
SELECT COUNT(*) AS TotalMessages FROM Messages;
SELECT COUNT(*) AS TotalRoomMembers FROM RoomMembers;
SELECT COUNT(*) AS TotalRecentChats FROM RecentChats;
GO

-- 7. Show recent chats with details
SELECT 
    rc.Id,
    rc.UserId,
    u.DisplayName AS UserName,
    rc.ChatRoomId,
    cr.RoomName,
    rc.LastMessageId,
    rc.LastUpdated
FROM RecentChats rc
LEFT JOIN Users u ON rc.UserId = u.UserId
LEFT JOIN ChatRooms cr ON rc.ChatRoomId = cr.ChatRoomId
ORDER BY rc.LastUpdated DESC;
GO

-- 8. Show room members
SELECT 
    rm.RoomMemberId,
    rm.ChatRoomId,
    cr.RoomName,
    rm.UserId,
    u.DisplayName
FROM RoomMembers rm
LEFT JOIN Users u ON rm.UserId = u.UserId
LEFT JOIN ChatRooms cr ON rm.ChatRoomId = cr.ChatRoomId;
GO

-- 9. Show messages
SELECT TOP 20
    m.MessageId,
    m.ChatRoomId,
    cr.RoomName,
    m.SenderId,
    u.DisplayName AS SenderName,
    m.Content,
    m.SentAt
FROM Messages m
LEFT JOIN Users u ON m.SenderId = u.UserId
LEFT JOIN ChatRooms cr ON m.ChatRoomId = cr.ChatRoomId
ORDER BY m.SentAt DESC;
GO
