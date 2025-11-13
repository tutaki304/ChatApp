# CHANGELOG - C?P NH?T TÍNH N?NG GROUP CHAT

## ?? Ngày c?p nh?t: 13/11/2024

---

## ?? T?NG QUAN
Thêm tính n?ng t?o và qu?n lý nhóm chat (Group Chat) vào ?ng d?ng ChatApp.

---

## ?? CHI TI?T CÁC THAY ??I

### 1?? **DATABASE UPDATES** (Migration: `AddGroupChatColumns`)

#### **File:** `ChatApp\Migrations\20251113084043_AddGroupChatColumns.cs`
**Mô t?:** Thêm các c?t m?i ?? h? tr? group chat

**Thay ??i trong b?ng `ChatRooms`:**
- ? `CreatedByUserId` (int, nullable) - L?u ID ng??i t?o nhóm
- ? `GroupAvatar` (nvarchar(500), nullable) - ???ng d?n avatar nhóm
- ? `CreatedAt` (datetime2, not null) - Th?i gian t?o nhóm
- ? Foreign Key: `FK_ChatRooms_Users_CreatedByUserId` ? `Users.UserId`
- ? Index: `IX_ChatRooms_CreatedByUserId`

**Thay ??i trong b?ng `RoomMembers`:**
- ? `IsAdmin` (bit, not null, default: false) - Quy?n admin trong nhóm

**L?u ý:** Migration s? d?ng SQL có ?i?u ki?n ?? tránh l?i duplicate column

---

### 2?? **MODELS UPDATE**

#### **File:** `ChatApp\Models\ChatRoom.cs` (?ã có s?n, không c?n s?a)
```csharp
public class ChatRoom
{
    public int ChatRoomId { get; set; }
    public string RoomName { get; set; }
    public bool IsGroup { get; set; }  // true = nhóm, false = chat 1-1
    
    // ? CÁC TR??NG M?I:
    public int? CreatedByUserId { get; set; }
    public string? GroupAvatar { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Navigation properties
    public User? CreatedBy { get; set; }
    public ICollection<RoomMember> RoomMembers { get; set; }
    public ICollection<Message> messages { get; set; }
}
```

#### **File:** `ChatApp\Models\RoomMember.cs` (?ã có s?n, không c?n s?a)
```csharp
public class RoomMember
{
    public int RoomMemberId { get; set; }
    public int ChatRoomId { get; set; }
    public int UserId { get; set; }
    public DateTime JoinedAt { get; set; }
    
    // ? TR??NG M?I:
    public bool IsAdmin { get; set; }  // Quy?n admin
    
    // Navigation properties
    public ChatRoom? ChatRoom { get; set; }
    public User? User { get; set; }
}
```

#### **File:** `ChatApp\Models\ViewModels\RecentChatViewModel.cs`
**Dòng thay ??i:** Thêm dòng 13
```csharp
public class RecentChatViewModel
{
    public int ChatRoomId { get; set; }
    public int OtherUserId { get; set; }
    public string OtherUserName { get; set; }
    public string OtherUserDisplayName { get; set; }
    public string LastMessage { get; set; }
    public DateTime LastUpdated { get; set; }
    public bool IsOnline { get; set; }
    
    // ? THÊM M?I:
    public bool IsGroup { get; set; }  // Phân bi?t chat nhóm và chat 1-1
}
```

#### **File:** `ChatApp\Models\ViewModels\CreateGroupRequest.cs` *(M?I)*
**Mô t?:** Model ?? nh?n request t?o nhóm t? frontend
```csharp
public class CreateGroupRequest
{
    public string GroupName { get; set; }
    public List<int> MemberIds { get; set; }
}
```

---

### 3?? **DATA CONTEXT UPDATE**

#### **File:** `ChatApp\Data\ChatAppContext.cs`
**Dòng thay ??i:** Thêm method `OnModelCreating` (dòng 18-46)

**Mô t?:** C?u hình relationships gi?a các entities

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // ? ChatRoom - User (CreatedBy)
    modelBuilder.Entity<ChatRoom>()
        .HasOne(cr => cr.CreatedBy)
        .WithMany()
        .HasForeignKey(cr => cr.CreatedByUserId)
        .OnDelete(DeleteBehavior.SetNull);

    // ? RoomMember - ChatRoom
    modelBuilder.Entity<RoomMember>()
        .HasOne(rm => rm.ChatRoom)
        .WithMany(cr => cr.RoomMembers)
        .HasForeignKey(rm => rm.ChatRoomId)
        .OnDelete(DeleteBehavior.Cascade);

    // ? RoomMember - User
    modelBuilder.Entity<RoomMember>()
        .HasOne(rm => rm.User)
        .WithMany()
        .HasForeignKey(rm => rm.UserId)
        .OnDelete(DeleteBehavior.Cascade);
}
```

---

### 4?? **CONTROLLER UPDATES**

#### **File:** `ChatApp\Controllers\HomeController.cs`

##### **A. C?p nh?t method `GetRecentChats()`** (Dòng 92-168)
**Mô t?:** Thêm logic phân bi?t chat 1-1 và group chat

**Thay ??i chính:**
```csharp
private List<RecentChatViewModel> GetRecentChats(int userId)
{
    // Query c? b?n không join Users ngay
    var recentChats = (from rc in _context.RecentChats
                      join cr in _context.ChatRooms on rc.ChatRoomId equals cr.ChatRoomId
                      where rc.UserId == userId
                      orderby rc.LastUpdated descending
                      select new { ChatRoom = cr, RecentChat = rc })
                      .Take(20)
                      .ToList();

    var result = new List<RecentChatViewModel>();

    foreach (var item in recentChats)
    {
        if (item.ChatRoom.IsGroup)
        {
            // ? X? LÝ CHAT NHÓM
            var memberCount = _context.RoomMembers
                .Count(rm => rm.ChatRoomId == item.ChatRoom.ChatRoomId);

            result.Add(new RecentChatViewModel
            {
                ChatRoomId = item.ChatRoom.ChatRoomId,
                OtherUserId = 0,
                OtherUserName = item.ChatRoom.RoomName,
                OtherUserDisplayName = $"{item.ChatRoom.RoomName} ({memberCount} thành viên)",
                LastMessage = GetLastMessage(item),
                LastUpdated = item.RecentChat.LastUpdated,
                IsOnline = false,
                IsGroup = true  // ? ?ÁU HI?U NHÓM
            });
        }
        else
        {
            // ? X? LÝ CHAT 1-1 (Gi? nguyên logic c?)
            var otherMember = (from rm in _context.RoomMembers
                              join u in _context.Users on rm.UserId equals u.UserId
                              where rm.ChatRoomId == item.ChatRoom.ChatRoomId 
                                    && rm.UserId != userId
                              select u)
                              .FirstOrDefault();

            if (otherMember != null)
            {
                result.Add(new RecentChatViewModel
                {
                    // ... (logic c?)
                    IsGroup = false  // ? CHAT 1-1
                });
            }
        }
    }

    return result;
}
```

##### **B. Thêm API `GetAllUsers()`** (Dòng 276-293) - ? C?P NH?T ASYNC
**Mô t?:** API l?y danh sách t?t c? users ?? ch?n thành viên nhóm

```csharp
[HttpGet]
public async Task<IActionResult> GetAllUsers()  // ? Async
{
    var currentUserId = HttpContext.Session.GetInt32("UserId");
    if (!currentUserId.HasValue)
        return Json(new List<object>());

    var users = await _context.Users
        .Where(u => u.UserId != currentUserId.Value)
        .Select(u => new
        {
            userId = u.UserId,
            displayName = u.DisplayName,
            username = u.Username
        })
        .ToListAsync();  // ? ToListAsync()

    return Json(users);
}
```

##### **C. Thêm API `CreateGroup()`** (Dòng 295-372)
**Mô t?:** API t?o nhóm chat m?i

**Ch?c n?ng:**
- T?o ChatRoom v?i `IsGroup = true`
- L?u `CreatedByUserId`
- Thêm ng??i t?o v?i `IsAdmin = true`
- Thêm các thành viên khác v?i `IsAdmin = false`
- T?o RecentChat cho t?t c? thành viên

```csharp
[HttpPost]
public IActionResult CreateGroup([FromBody] CreateGroupRequest request)
{
    var userId = HttpContext.Session.GetInt32("UserId");
    if (userId == null)
        return Json(new { success = false, message = "Ch?a ??ng nh?p" });

    var currentUserId = userId.Value;

    // Validate
    if (string.IsNullOrWhiteSpace(request.GroupName))
        return Json(new { success = false, message = "Tên nhóm không ???c ?? tr?ng" });

    if (request.MemberIds == null || request.MemberIds.Count == 0)
        return Json(new { success = false, message = "Ph?i ch?n ít nh?t 1 thành viên" });

    try
    {
        // 1. T?o ChatRoom
        var chatRoom = new ChatRoom
        {
            RoomName = request.GroupName,
            IsGroup = true,  // ? ?ÁNH D?U LÀ NHÓM
            CreatedByUserId = currentUserId,
            CreatedAt = DateTime.Now
        };
        _context.ChatRooms.Add(chatRoom);
        _context.SaveChanges();

        // 2. Thêm ng??i t?o (Admin)
        _context.RoomMembers.Add(new RoomMember
        {
            ChatRoomId = chatRoom.ChatRoomId,
            UserId = currentUserId,
            JoinedAt = DateTime.Now,
            IsAdmin = true  // ? QUY?N ADMIN
        });

        // 3. Thêm các thành viên khác
        foreach (var memberId in request.MemberIds)
        {
            if (memberId != currentUserId)
            {
                _context.RoomMembers.Add(new RoomMember
                {
                    ChatRoomId = chatRoom.ChatRoomId,
                    UserId = memberId,
                    JoinedAt = DateTime.Now,
                    IsAdmin = false
                });
            }
        }

        // 4. T?o RecentChat cho t?t c?
        _context.RecentChats.Add(new RecentChat
        {
            UserId = currentUserId,
            ChatRoomId = chatRoom.ChatRoomId,
            LastUpdated = DateTime.Now
        });

        foreach (var memberId in request.MemberIds)
        {
            if (memberId != currentUserId)
            {
                _context.RecentChats.Add(new RecentChat
                {
                    UserId = memberId,
                    ChatRoomId = chatRoom.ChatRoomId,
                    LastUpdated = DateTime.Now
                });
            }
        }

        _context.SaveChanges();

        return Json(new { success = true, chatRoomId = chatRoom.ChatRoomId });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = ex.Message });
    }
}
```

---

### 5?? **VIEW UPDATES**

#### **File:** `ChatApp\Views\Home\Index.cshtml`

##### **A. Thêm nút "T?o Nhóm" trong sidebar** (Trong th? `<div class="chat-list">`)
```html
<!-- ? THÊM HEADER V?I NÚT T?O NHÓM -->
<div class="chat-list-header" style="display: flex; justify-content: space-between; align-items: center; padding: 15px; border-bottom: 1px solid #e4e6eb;">
    <h3 style="margin: 0; font-size: 16px; font-weight: 600;">Cu?c trò chuy?n</h3>
    <button id="createGroupBtn" class="btn-create-group" title="T?o nhóm m?i">
        <i class="fas fa-users"></i> + Nhóm
    </button>
</div>
```

##### **B. C?p nh?t hi?n th? chat trong sidebar** (Trong foreach loop)
```csharp
@foreach (var chat in recentChats)
{
    // ? PHÂN BI?T CLASS CHO NHÓM
    var cssClass = chat.IsGroup ? "chat-item group-chat" : "chat-item";
    cssClass += (selectedRoomId == chat.ChatRoomId ? " active" : "");
    
    <a href="/Home/Index?selectedRoomId=@chat.ChatRoomId" class="@cssClass">
        <div class="avatar">
            @if (chat.IsGroup)
            {
                // ? ICON NHÓM
                <span>??</span>
            }
            else
            {
                @chat.OtherUserDisplayName.Substring(0, 1).ToUpper()
            }
        </div>
        <div class="chat-info">
            <div class="chat-name">
                @chat.OtherUserDisplayName
                @if (chat.IsGroup)
                {
                    // ? BADGE NHÓM
                    <span class="group-badge">Nhóm</span>
                }
            </div>
            <div class="chat-message">@chat.LastMessage</div>
        </div>
    </a>
}
```

##### **C. Thêm Modal t?o nhóm** (Tr??c th? `</body>`)
```html
<!-- ? MODAL T?O NHÓM -->
<div id="createGroupModal" class="modal" style="display:none;">
    <div class="modal-content">
        <div class="modal-header">
            <h2>T?o Nhóm Chat M?i</h2>
            <span class="close">&times;</span>
        </div>
        
        <div class="modal-body">
            <div class="form-group">
                <label for="groupNameInput">Tên nhóm:</label>
                <input type="text" id="groupNameInput" placeholder="Nh?p tên nhóm..." class="form-control" />
            </div>
            
            <div class="form-group">
                <label>Tìm ki?m thành viên:</label>
                <input type="text" id="memberSearchInput" placeholder="Tìm theo tên..." class="form-control" />
            </div>
            
            <div id="memberSelection" class="member-list">
                <h4>Ch?n thành viên: <span id="selectedCount">(0 ng??i)</span></h4>
                <div id="userCheckboxList"></div>
            </div>
        </div>
        
        <div class="modal-footer">
            <button id="confirmCreateGroup" class="btn-primary">T?o Nhóm</button>
            <button id="cancelCreateGroup" class="btn-secondary">H?y</button>
        </div>
    </div>
</div>
```

##### **D. Thêm CSS cho Modal và Group Chat** (Trong th? `<style>`)
```css
/* ? CSS CHO MODAL */
.modal { /* ... */ }
.modal-content { /* ... */ }
.modal-header { /* ... */ }
.modal-body { /* ... */ }
.modal-footer { /* ... */ }

/* ? CSS CHO NÚT T?O NHÓM */
.btn-create-group {
    background: #0084ff;
    color: white;
    border: none;
    padding: 8px 15px;
    border-radius: 20px;
    cursor: pointer;
    font-size: 13px;
    font-weight: 600;
    display: flex;
    align-items: center;
    gap: 5px;
}

/* ? CSS CHO NHÓM TRONG SIDEBAR */
.chat-item.group-chat .avatar {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    font-size: 28px;
}

.group-badge {
    background: #28a745;
    color: white;
    padding: 2px 6px;
    border-radius: 10px;
    font-size: 10px;
    margin-left: 5px;
}
```

##### **E. Thêm JavaScript x? lý Modal** (Tr??c th? `</body>`)
```javascript
<script>
document.addEventListener('DOMContentLoaded', function() {
    const modal = document.getElementById('createGroupModal');
    const createBtn = document.getElementById('createGroupBtn');
    let allUsers = [];
    
    // ? M? MODAL
    createBtn.addEventListener('click', async () => {
        await loadAllUsers();
        modal.style.display = 'block';
    });
    
    // ? LOAD DANH SÁCH USERS
    async function loadAllUsers() {
        const response = await fetch('/Home/GetAllUsers');
        allUsers = await response.json();
        renderUserList(allUsers);
    }
    
    // ? HI?N TH? DANH SÁCH
    function renderUserList(users) {
        const checkboxList = document.getElementById('userCheckboxList');
        checkboxList.innerHTML = users.map(user => `
            <label>
                <input type="checkbox" value="${user.userId}" />
                <div>
                    <div style="font-weight: 600;">${user.displayName}</div>
                    <div style="font-size: 12px; color: #65676b;">@${user.username}</div>
                </div>
            </label>
        `).join('');
    }
    
    // ? TÌM KI?M THÀNH VIÊN
    memberSearchInput.addEventListener('input', (e) => {
        const query = e.target.value.toLowerCase();
        const filtered = allUsers.filter(u => 
            u.displayName.toLowerCase().includes(query) ||
            u.username.toLowerCase().includes(query)
        );
        renderUserList(filtered);
    });
    
    // ? XÁC NH?N T?O NHÓM
    confirmBtn.addEventListener('click', async () => {
        const groupName = document.getElementById('groupNameInput').value.trim();
        const selectedMembers = Array.from(
            document.querySelectorAll('#userCheckboxList input:checked')
        ).map(cb => parseInt(cb.value));
        
        if (!groupName || selectedMembers.length === 0) {
            alert('Vui lòng nh?p tên nhóm và ch?n thành viên!');
            return;
        }
        
        const response = await fetch('/Home/CreateGroup', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ groupName, memberIds: selectedMembers })
        });
        
        const result = await response.json();
        
        if (result.success) {
            alert('T?o nhóm thành công!');
            window.location.href = `/Home/Index?selectedRoomId=${result.chatRoomId}`;
        } else {
            alert('L?i: ' + result.message);
        }
    });
});
</script>
```

---

## ?? T?NG K?T THAY ??I

| Lo?i thay ??i | S? l??ng |
|---------------|----------|
| Database Migrations | 1 |
| Models c?p nh?t | 2 |
| Models m?i | 1 |
| Controllers c?p nh?t | 1 |
| Views c?p nh?t | 1 |
| API endpoints m?i | 2 |

---

## ? TÍNH N?NG ?Ã HOÀN THÀNH

- [x] T?o database schema cho group chat
- [x] Model ChatRoom h? tr? IsGroup
- [x] Model RoomMember h? tr? IsAdmin
- [x] API GetAllUsers (async)
- [x] API CreateGroup
- [x] UI Modal t?o nhóm
- [x] Tìm ki?m và ch?n thành viên
- [x] Hi?n th? group chat trong sidebar
- [x] Badge và icon phân bi?t nhóm
- [x] Phân bi?t chat 1-1 và nhóm trong GetRecentChats

---

## ?? TÍNH N?NG CÒN L?I (FUTURE UPDATES)

- [ ] Upload avatar cho nhóm
- [ ] Thêm/xóa thành viên kh?i nhóm
- [ ] ??i tên nhóm
- [ ] R?i kh?i nhóm
- [ ] Ch? admin m?i ???c s?a/xóa nhóm
- [ ] Hi?n th? tên ng??i g?i trong tin nh?n nhóm
- [ ] Xem danh sách thành viên nhóm
- [ ] Phân quy?n admin cho thành viên khác

---

## ?? L?NH ?Ã CH?Y

```bash
# Xóa migration c?
dotnet ef migrations remove

# T?o migration m?i
dotnet ef migrations add AddGroupChatColumns

# Áp d?ng migration vào database
dotnet ef database update

# Build project
dotnet build
```

---

## ?? GHI CHÚ QUAN TR?NG

1. **Migration s? d?ng SQL có ?i?u ki?n** ?? tránh l?i duplicate column khi ch?y l?i
2. **GetAllUsers() ?ã c?p nh?t thành async** ?? t?i ?u performance
3. **Foreign key** gi?a ChatRoom và User có `OnDelete: SetNull` ?? tránh m?t d? li?u khi xóa user
4. **Modal JavaScript** s? d?ng `fetch API` ?? g?i backend
5. **Group chat avatar** hi?n t?i ch? có c?t trong database, ch?a implement upload

---

## ?? LIÊN H?

**Developer:** [Tên c?a b?n]  
**Date:** 13/11/2024  
**Project:** ChatApp - ASP.NET Core 8  
**Repository:** https://github.com/tutaki304/ChatApp

---

## ?? LIÊN K?T H?U ÍCH

- [Entity Framework Core Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/)
- [ASP.NET Core SignalR](https://learn.microsoft.com/en-us/aspnet/core/signalr/introduction)
- [Bootstrap Modal](https://getbootstrap.com/docs/5.0/components/modal/)

---

**END OF CHANGELOG**
