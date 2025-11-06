-- ==========================================
-- DEBUG MESSAGES SCRIPT
-- Ki?m tra t?i sao tin nh?n b? m?t
-- ==========================================

-- 1. Ki?m tra t?t c? messages
SELECT 
    m.MessageId,
    m.ChatRoomId,
    m.SenderId,
    u.DisplayName AS SenderName,
    m.Content,
    m.SentAt
FROM Messages m
LEFT JOIN Users u ON m.SenderId = u.UserId
ORDER BY m.SentAt DESC;

-- 2. Ki?m tra messages theo ChatRoomId
SELECT 
    m.MessageId,
    m.Content,
    u.DisplayName AS Sender,
    m.SentAt
FROM Messages m
JOIN Users u ON m.SenderId = u.UserId
WHERE m.ChatRoomId = 1  -- Thay ??i s? 1 thành ChatRoomId c?a b?n
ORDER BY m.SentAt ASC;

-- 3. ??m s? l??ng messages trong m?i room
SELECT 
    cr.ChatRoomId,
    cr.RoomName,
    COUNT(m.MessageId) AS MessageCount,
    MAX(m.SentAt) AS LastMessageTime
FROM ChatRooms cr
LEFT JOIN Messages m ON cr.ChatRoomId = m.ChatRoomId
GROUP BY cr.ChatRoomId, cr.RoomName;

-- 4. Ki?m tra RecentChats
SELECT 
    rc.RecentChatId,
    rc.UserId,
    u.DisplayName,
    rc.ChatRoomId,
    rc.LastMessageId,
    m.Content AS LastMessage,
    rc.LastUpdated
FROM RecentChats rc
JOIN Users u ON rc.UserId = u.UserId
LEFT JOIN Messages m ON rc.LastMessageId = m.MessageId
ORDER BY rc.LastUpdated DESC;

-- 5. Ki?m tra RoomMembers
SELECT 
    rm.RoomMemberId,
    rm.ChatRoomId,
    cr.RoomName,
    rm.UserId,
    u.DisplayName
FROM RoomMembers rm
JOIN ChatRooms cr ON rm.ChatRoomId = cr.ChatRoomId
JOIN Users u ON rm.UserId = u.UserId;

-- 6. Ki?m tra messages g?n ?ây nh?t (24h)
SELECT 
    m.MessageId,
    cr.RoomName,
    u.DisplayName AS Sender,
    m.Content,
    m.SentAt,
    DATEDIFF(MINUTE, m.SentAt, GETDATE()) AS MinutesAgo
FROM Messages m
JOIN ChatRooms cr ON m.ChatRoomId = cr.ChatRoomId
JOIN Users u ON m.SenderId = u.UserId
WHERE m.SentAt >= DATEADD(DAY, -1, GETDATE())
ORDER BY m.SentAt DESC;

-- 7. Xóa t?t c? messages (CH? DÙNG KHI TEST)
-- C?NH BÁO: Câu l?nh này s? xóa toàn b? tin nh?n!
-- DELETE FROM Messages;

-- 8. Test: Thêm message th? nghi?m
-- INSERT INTO Messages (ChatRoomId, SenderId, Content, SentAt)
-- VALUES (1, 1, 'Test message from SQL', GETDATE());
