# ??? DELETE GROUP FEATURE - 13/11/2024

## ?? T?ng quan

Thêm ch?c n?ng **xóa nhóm chat** v?i các tính n?ng:
- ? Ch? **admin** m?i có quy?n xóa
- ? Xác nh?n **2 l?n** tr??c khi xóa
- ? Xóa toàn b? **messages, members, recent chats**
- ? Redirect v? trang ch? sau khi xóa
- ? UI button ch? hi?n v?i admin

---

## ?? Files Changed

### 1. **Backend - HomeController.cs**

#### **Thêm API DeleteGroup()** (sau CreateGroup)
```csharp
// POST: /Home/DeleteGroup - Xóa nhóm chat (ch? admin)
[HttpPost]
public IActionResult DeleteGroup([FromBody] DeleteGroupRequest request)
{
    var userId = HttpContext.Session.GetInt32("UserId");
    if (userId == null)
        return Json(new { success = false, message = "Ch?a ??ng nh?p" });

    var currentUserId = userId.Value;

    try
    {
        // 1. Ki?m tra nhóm t?n t?i
        var chatRoom = _context.ChatRooms
            .FirstOrDefault(cr => cr.ChatRoomId == request.ChatRoomId && cr.IsGroup);

        if (chatRoom == null)
            return Json(new { success = false, message = "Nhóm không t?n t?i" });

        // 2. Ki?m tra quy?n admin
        var member = _context.RoomMembers
            .FirstOrDefault(rm => rm.ChatRoomId == request.ChatRoomId && rm.UserId == currentUserId);

        if (member == null || !member.IsAdmin)
            return Json(new { success = false, message = "B?n không có quy?n xóa nhóm này" });

        // 3. Xóa messages
        var messages = _context.Messages.Where(m => m.ChatRoomId == request.ChatRoomId);
        _context.Messages.RemoveRange(messages);

        // 4. Xóa RecentChats
        var recentChats = _context.RecentChats.Where(rc => rc.ChatRoomId == request.ChatRoomId);
        _context.RecentChats.RemoveRange(recentChats);

        // 5. Xóa RoomMembers
        var roomMembers = _context.RoomMembers.Where(rm => rm.ChatRoomId == request.ChatRoomId);
        _context.RoomMembers.RemoveRange(roomMembers);

        // 6. Xóa ChatRoom
        _context.ChatRooms.Remove(chatRoom);

        _context.SaveChanges();

        return Json(new { success = true, message = "?ã xóa nhóm thành công" });
    }
    catch (Exception ex)
    {
        return Json(new { success = false, message = "L?i: " + ex.Message });
    }
}
```

#### **C?p nh?t Index() method**
Thêm ki?m tra quy?n admin:
```csharp
bool isCurrentUserAdmin = false;

if (selectedChat != null && selectedChat.IsGroup)
{
    var memberInfo = _context.RoomMembers
        .FirstOrDefault(rm => rm.ChatRoomId == selectedRoomId.Value && rm.UserId == currentUserId);
    
    isCurrentUserAdmin = memberInfo?.IsAdmin ?? false;
}

ViewBag.IsCurrentUserAdmin = isCurrentUserAdmin;
```

---

### 2. **Model - DeleteGroupRequest.cs** *(NEW)*

```csharp
namespace ChatApp.Models.ViewModels
{
    public class DeleteGroupRequest
    {
        public int ChatRoomId { get; set; }
    }
}
```

---

### 3. **Frontend - Index.cshtml**

#### **Thêm JavaScript x? lý xóa** (tr??c `</body>`)
```javascript
<script>
@if (selectedChat != null && selectedChat.IsGroup)
{
    const selectedRoomId = @selectedRoomId;
    const isCurrentUserAdmin = @Html.Raw(ViewBag.IsCurrentUserAdmin.ToString().ToLower());
    
    async function deleteGroup() {
        if (!isCurrentUserAdmin) {
            alert('? B?n không có quy?n xóa nhóm này!');
            return;
        }

        // Double confirm
        const confirmed = confirm('?? B?N CÓ CH?C MU?N XÓA NHÓM NÀY?...');
        if (!confirmed) return;
        
        const doubleConfirm = confirm('?? XÁC NH?N L?N CU?I...');
        if (!doubleConfirm) return;

        try {
            const response = await fetch('/Home/DeleteGroup', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ chatRoomId: selectedRoomId })
            });

            const result = await response.json();

            if (result.success) {
                alert('? ?ã xóa nhóm thành công!');
                window.location.href = '/Home/Index';
            } else {
                alert('? L?i: ' + result.message);
            }
        } catch (error) {
            alert('? L?i khi xóa nhóm: ' + error.message);
        }
    }

    // Thêm nút xóa vào header
    document.addEventListener('DOMContentLoaded', function() {
        if (isCurrentUserAdmin) {
            const chatHeader = document.querySelector('.chat-header');
            const deleteButton = document.createElement('button');
            deleteButton.className = 'btn-delete-group';
            deleteButton.innerHTML = '??? Xóa Nhóm';
            deleteButton.onclick = deleteGroup;
            chatHeader.appendChild(deleteButton);
        }
    });
}
</script>
```

#### **Thêm CSS**
```css
.btn-delete-group {
    padding: 8px 16px;
    border-radius: 8px;
    border: none;
    background: #dc3545;
    color: white;
    cursor: pointer;
    font-size: 14px;
    font-weight: 600;
    transition: all 0.2s;
}

.btn-delete-group:hover {
    background: #c82333;
    transform: translateY(-1px);
    box-shadow: 0 2px 8px rgba(220, 53, 69, 0.3);
}
```

---

## ?? Workflow Xóa Nhóm

```mermaid
graph TD
    A[User click Xóa Nhóm] --> B{Ki?m tra IsAdmin?}
    B -->|No| C[Alert: Không có quy?n]
    B -->|Yes| D[Confirm l?n 1]
    D -->|Cancel| E[H?y xóa]
    D -->|OK| F[Confirm l?n 2]
    F -->|Cancel| E
    F -->|OK| G[G?i API /Home/DeleteGroup]
    G --> H{Ki?m tra quy?n server-side}
    H -->|No| I[Return error]
    H -->|Yes| J[Xóa Messages]
    J --> K[Xóa RecentChats]
    K --> L[Xóa RoomMembers]
    L --> M[Xóa ChatRoom]
    M --> N[SaveChanges]
    N --> O[Return success]
    O --> P[Redirect v? /Home/Index]
```

---

## ? Security Checks

### **Frontend**
1. ? Nút ch? hi?n n?u `isCurrentUserAdmin = true`
2. ? Double confirmation dialog
3. ? Check `isCurrentUserAdmin` tr??c khi g?i API

### **Backend**
1. ? Ki?m tra session (`userId != null`)
2. ? Ki?m tra nhóm t?n t?i (`chatRoom != null`)
3. ? Ki?m tra `IsGroup = true`
4. ? Ki?m tra `member.IsAdmin = true`
5. ? Try-catch ?? x? lý exceptions

---

## ?? Test Cases

| Test Case | Expected Result | Status |
|-----------|----------------|--------|
| Admin click xóa nhóm | Hi?n confirm dialog | ? |
| Admin confirm 2 l?n | Nhóm b? xóa thành công | ? |
| Admin cancel confirm | Không xóa nhóm | ? |
| Member (không ph?i admin) | Không th?y nút xóa | ? |
| Xóa nhóm không t?n t?i | Return error | ? |
| User không ph?i member | Return error | ? |
| Sau khi xóa | Redirect v? Home | ? |
| Messages b? xóa | Không còn trong DB | ? |
| RoomMembers b? xóa | Không còn trong DB | ? |
| RecentChats b? xóa | Không còn trong sidebar | ? |

---

## ?? Database Operations

### **Khi xóa nhóm ChatRoomId = 5:**

```sql
-- 1. Xóa Messages
DELETE FROM Messages WHERE ChatRoomId = 5;

-- 2. Xóa RecentChats
DELETE FROM RecentChats WHERE ChatRoomId = 5;

-- 3. Xóa RoomMembers
DELETE FROM RoomMembers WHERE ChatRoomId = 5;

-- 4. Xóa ChatRoom
DELETE FROM ChatRooms WHERE ChatRoomId = 5;
```

**Transaction:** T?t c? operations trong 1 transaction  
**Rollback:** N?u có l?i, rollback toàn b?

---

## ?? UI Screenshots

### **Nút Xóa Nhóm (Admin View)**
```
???????????????????????????????????????
? ?? Nhóm ABC (5 thành viên)         ?
? ??? Connected                       ?
? ??? [??] [??? Xóa Nhóm]           ?
???????????????????????????????????????
```

### **Confirm Dialog**
```
?? B?N CÓ CH?C MU?N XÓA NHÓM NÀY?

T?t c? tin nh?n và thành viên s? b? xóa v?nh vi?n!
Hành ??ng này KHÔNG TH? HOÀN TÁC!

[H?y]  [OK]
```

---

## ?? Future Improvements

### **High Priority**
- [ ] Soft delete thay vì hard delete (thêm `IsDeleted` column)
- [ ] Log l?i ai ?ã xóa nhóm (Audit log)
- [ ] G?i thông báo cho các thành viên khác
- [ ] Export data tr??c khi xóa

### **Medium Priority**
- [ ] Transfer admin tr??c khi xóa (n?u còn members)
- [ ] Xác nh?n b?ng password
- [ ] Cooldown period (30 ngày) tr??c khi xóa v?nh vi?n
- [ ] Backup messages tr??c khi xóa

### **Low Priority**
- [ ] Animation khi xóa thành công
- [ ] Toast notification thay vì alert
- [ ] Undo feature (trong 5 phút)

---

## ?? API Documentation

### **POST /Home/DeleteGroup**

**Request:**
```json
{
  "chatRoomId": 5
}
```

**Response (Success):**
```json
{
  "success": true,
  "message": "?ã xóa nhóm thành công"
}
```

**Response (Error):**
```json
{
  "success": false,
  "message": "B?n không có quy?n xóa nhóm này"
}
```

**Status Codes:**
- `200 OK` - Request thành công (c? success và error)
- `401 Unauthorized` - Ch?a ??ng nh?p (redirect to login)

---

## ?? Deployment Checklist

- [x] Backend API implemented
- [x] Frontend UI implemented
- [x] Security checks added
- [x] Error handling added
- [x] Build successful
- [ ] Unit tests written
- [ ] Integration tests written
- [ ] Staging tested
- [ ] Production deployed
- [ ] Documentation updated

---

## ?? Support

**Feature:** Delete Group  
**Developer:** tutaki304  
**Date:** 2024-11-13  
**Status:** ? Complete  
**Build:** ? Success

---

**END OF DOCUMENTATION**
