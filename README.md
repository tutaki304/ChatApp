# ?? Simple Chat Application

![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![SignalR](https://img.shields.io/badge/SignalR-Real--time-green)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-red)

?ng d?ng chat real-time ??n gi?n ???c xây d?ng b?ng ASP.NET Core 8.0, SignalR và Entity Framework Core.

---

## ?? M?c L?c
- [T?ng Quan](#-t?ng-quan)
- [Tính N?ng](#-tính-n?ng)
- [Công Ngh? S? D?ng](#-công-ngh?-s?-d?ng)
- [C?u Trúc D? Án](#-c?u-trúc-d?-án)
- [Database Schema](#-database-schema)
- [Các B??c Th?c Hi?n D? Án](#-các-b??c-th?c-hi?n-d?-án)
- [H??ng D?n Cài ??t](#-h??ng-d?n-cài-??t)
- [Các V?n ?? ?ã Gi?i Quy?t](#-các-v?n-??-?ã-gi?i-quy?t)
- [API Endpoints](#-api-endpoints)
- [Screenshots](#-screenshots)

---

## ?? T?ng Quan

Simple Chat Application là m?t ?ng d?ng nh?n tin real-time cho phép ng??i dùng:
- ??ng ký và ??ng nh?p tài kho?n
- Tìm ki?m và b?t ??u chat v?i ng??i dùng khác
- G?i và nh?n tin nh?n real-time qua SignalR
- Xem l?ch s? tin nh?n t? database
- Qu?n lý danh sách chat g?n ?ây

---

## ? Tính N?ng

### ?? **Authentication & Authorization**
- ? ??ng ký tài kho?n v?i username, password, display name, phone number
- ? ??ng nh?p v?i session-based authentication
- ? Logout và qu?n lý session
- ? Password hashing b?ng SHA-256

### ?? **Chat Features**
- ? Real-time messaging qua SignalR WebSocket
- ? T?o phòng chat 1-1 t? ??ng
- ? Hi?n th? tr?ng thái k?t n?i (Connected/Disconnected)
- ? Load l?ch s? tin nh?n t? database
- ? Duplicate message detection
- ? Auto-scroll khi có tin nh?n m?i
- ? Phân bi?t tin nh?n g?i/nh?n (màu s?c khác nhau)

### ?? **Search & Navigation**
- ? Tìm ki?m user theo display name, username, phone number
- ? Danh sách chat g?n ?ây (Recent Chats)
- ? Highlight chat ?ang ???c ch?n

### ?? **UI/UX**
- ? Giao di?n gi?ng Facebook Messenger
- ? Responsive design
- ? Avatar v?i ch? cái ??u tên
- ? Smooth animations và transitions
- ? Debug mode (Ctrl+Shift+D)

---

## ??? Công Ngh? S? D?ng

### **Backend**
| Công ngh? | Phiên b?n | M?c ?ích |
|-----------|-----------|----------|
| ASP.NET Core | 8.0 | Web Framework |
| Entity Framework Core | 9.0.10 | ORM cho database |
| SignalR | 1.2.0 | Real-time communication |
| SQL Server | Express | Database engine |
| log4net | 3.2.0 | Logging framework |

### **Frontend**
| Công ngh? | Phiên b?n | M?c ?ích |
|-----------|-----------|----------|
| Razor Pages | .NET 8 | Server-side rendering |
| SignalR Client | 7.0.5 | WebSocket client |
| Vanilla JavaScript | ES6+ | Client-side logic |
| CSS3 | - | Styling |

### **Authentication**
- Cookie-based authentication
- Session management
- SHA-256 password hashing

---

## ?? C?u Trúc D? Án

```
ChatApp/
?
??? ?? Controllers/              # MVC Controllers
?   ??? AccountController.cs     # X? lý ??ng ký/??ng nh?p
?   ??? HomeController.cs        # Trang ch? và chat list
?   ??? ChatController.cs        # API l?y tin nh?n
?
??? ?? Models/                   # Data Models
?   ??? User.cs                  # Model ng??i dùng
?   ??? ChatRoom.cs              # Model phòng chat
?   ??? Message.cs               # Model tin nh?n
?   ??? RoomMember.cs            # Model thành viên phòng
?   ??? RecentChat.cs            # Model chat g?n ?ây
?   ??? ViewModels/
?       ??? RecentChatViewModel.cs
?
??? ?? Hubs/                     # SignalR Hubs
?   ??? ChatHub.cs               # Hub x? lý real-time messaging
?
??? ?? Data/                     # Database Context
?   ??? ChatAppContext.cs        # EF Core DbContext
?
??? ?? Views/                    # Razor Views
?   ??? Account/
?   ?   ??? Login.cshtml         # Trang ??ng nh?p
?   ?   ??? Register.cshtml      # Trang ??ng ký
?   ??? Home/
?   ?   ??? Index.cshtml         # Trang chat chính
?   ??? Shared/
?       ??? _Layout.cshtml       # Layout chung
?       ??? Error.cshtml         # Trang l?i
?
??? ?? Migrations/               # EF Core Migrations
?   ??? ...
?
??? ?? Scripts/                  # SQL Scripts
?   ??? CheckDatabase.sql        # Script ki?m tra database
?
??? Program.cs                   # Entry point & DI configuration
??? appsettings.json            # Configuration file
??? log4net.config              # Logging configuration
??? README.md                   # Documentation (file này)
```

---

## ??? Database Schema

### **ERD (Entity Relationship Diagram)**

```
???????????????         ????????????????         ???????????????
?   Users     ?         ?  ChatRooms   ?         ?  Messages   ?
???????????????         ????????????????         ???????????????
? UserId (PK) ??????    ? ChatRoomId PK?    ????? MessageId PK?
? Username    ?    ?    ? RoomName     ?    ?   ? ChatRoomId FK?
? PasswordHash?    ?    ? IsGroup      ?    ?   ? SenderId FK ?
? DisplayName ?    ?    ? CreatedAt    ?    ?   ? Content     ?
? PhoneNumber ?    ?    ????????????????    ?   ? SentAt      ?
? CreatedAt   ?    ?            ?            ?   ???????????????
???????????????    ?            ?            ?
                   ?    ????????????????    ?
                   ????>? RoomMembers  ?<????
                        ????????????????
                        ? RoomMemberId ?
                        ? ChatRoomId FK?
                        ? UserId FK    ?
                        ? JoinedAt     ?
                        ????????????????
                                ?
                        ????????????????
                        ? RecentChats  ?
                        ????????????????
                        ? Id (PK)      ?
                        ? UserId FK    ?
                        ? ChatRoomId FK?
                        ? LastMessageId?
                        ? LastUpdated  ?
                        ????????????????
```

### **B?ng Chi Ti?t**

#### **1. Users** - B?ng ng??i dùng
| Column | Type | Description |
|--------|------|-------------|
| UserId | int (PK) | ID ng??i dùng (auto-increment) |
| Username | nvarchar(100) | Tên ??ng nh?p (unique) |
| PasswordHash | nvarchar(max) | Password ?ã hash (SHA-256) |
| DisplayName | nvarchar(200) | Tên hi?n th? |
| PhoneNumber | nvarchar(20) | S? ?i?n tho?i (unique) |
| CreatedAt | datetime2 | Th?i gian t?o tài kho?n |

#### **2. ChatRooms** - B?ng phòng chat
| Column | Type | Description |
|--------|------|-------------|
| ChatRoomId | int (PK) | ID phòng chat |
| RoomName | nvarchar(200) | Tên phòng |
| IsGroup | bit | Phòng nhóm hay 1-1 |
| CreatedAt | datetime2 | Th?i gian t?o |

#### **3. Messages** - B?ng tin nh?n
| Column | Type | Description |
|--------|------|-------------|
| MessageId | int (PK) | ID tin nh?n |
| ChatRoomId | int (FK) | ID phòng chat |
| SenderId | int (FK) | ID ng??i g?i |
| Content | nvarchar(max) | N?i dung tin nh?n |
| SentAt | datetime2 | Th?i gian g?i |

#### **4. RoomMembers** - B?ng thành viên phòng
| Column | Type | Description |
|--------|------|-------------|
| RoomMemberId | int (PK) | ID thành viên |
| ChatRoomId | int (FK) | ID phòng chat |
| UserId | int (FK) | ID ng??i dùng |
| JoinedAt | datetime2 | Th?i gian tham gia |

#### **5. RecentChats** - B?ng chat g?n ?ây
| Column | Type | Description |
|--------|------|-------------|
| Id | int (PK) | ID record |
| UserId | int (FK) | ID ng??i dùng |
| ChatRoomId | int (FK) | ID phòng chat |
| LastMessageId | int (FK, nullable) | ID tin nh?n cu?i |
| LastUpdated | datetime2 | Th?i gian c?p nh?t |

---

## ?? Các B??c Th?c Hi?n D? Án

### **GIAI ?O?N 1: SETUP PROJECT (Ngày 1)**

#### **B??c 1: T?o Project**
```bash
# T?o project ASP.NET Core MVC
dotnet new mvc -n ChatApp
cd ChatApp
```

#### **B??c 2: Cài ??t NuGet Packages**
```bash
# Entity Framework Core cho SQL Server
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 9.0.10
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 9.0.10

# SignalR cho real-time chat
dotnet add package Microsoft.AspNetCore.SignalR --version 1.2.0

# Authentication
dotnet add package Microsoft.AspNetCore.Authentication.Cookies --version 2.3.0

# Logging
dotnet add package log4net --version 3.2.0
```

#### **B??c 3: T?o Database Models**

**Models/User.cs:**
```csharp
public class User
{
    public int UserId { get; set; }
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public string DisplayName { get; set; }
    public string PhoneNumber { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

**Models/ChatRoom.cs:**
```csharp
public class ChatRoom
{
    public int ChatRoomId { get; set; }
    public string RoomName { get; set; }
    public bool IsGroup { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

**Models/Message.cs:**
```csharp
public class Message
{
    public int MessageId { get; set; }
    public int ChatRoomId { get; set; }
    public int SenderId { get; set; }
    public string Content { get; set; }
    public DateTime SentAt { get; set; }
}
```

**Models/RoomMember.cs:**
```csharp
public class RoomMember
{
    public int RoomMemberId { get; set; }
    public int ChatRoomId { get; set; }
    public int UserId { get; set; }
    public DateTime JoinedAt { get; set; }
}
```

**Models/RecentChat.cs:**
```csharp
public class RecentChat
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ChatRoomId { get; set; }
    public int? LastMessageId { get; set; }
    public DateTime LastUpdated { get; set; }
}
```

---

### **GIAI ?O?N 2: SETUP DATABASE (Ngày 1-2)**

#### **B??c 4: T?o DbContext**

**Data/ChatAppContext.cs:**
```csharp
public class ChatAppContext : DbContext
{
    public ChatAppContext(DbContextOptions<ChatAppContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<ChatRoom> ChatRooms { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<RoomMember> RoomMembers { get; set; }
    public DbSet<RecentChat> RecentChats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure primary keys
        modelBuilder.Entity<User>().HasKey(u => u.UserId);
        modelBuilder.Entity<ChatRoom>().HasKey(c => c.ChatRoomId);
        modelBuilder.Entity<Message>().HasKey(m => m.MessageId);
        modelBuilder.Entity<RoomMember>().HasKey(r => r.RoomMemberId);
        modelBuilder.Entity<RecentChat>().HasKey(r => r.Id);

        // Configure unique constraints
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.PhoneNumber).IsUnique();
    }
}
```

#### **B??c 5: C?u Hình Connection String**

**appsettings.json:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=SimpleChatApp;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

#### **B??c 6: Configure Services trong Program.cs**

**Program.cs:**
```csharp
var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<ChatAppContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Add MVC
builder.Services.AddControllersWithViews();

// Add SignalR
builder.Services.AddSignalR();

// Add Authentication
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Account/Login";
    });

var app = builder.Build();

// Configure middleware
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Map SignalR Hub
app.MapHub<ChatHub>("/chatHub");

// Map default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

#### **B??c 7: T?o Migration và Update Database**
```bash
# T?o migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

---

### **GIAI ?O?N 3: XÂY D?NG AUTHENTICATION (Ngày 2-3)**

#### **B??c 8: T?o AccountController**

**Controllers/AccountController.cs:**
```csharp
public class AccountController : Controller
{
    private readonly ChatAppContext _context;

    public AccountController(ChatAppContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public IActionResult Register(User model)
    {
        // Validate input
        if (string.IsNullOrEmpty(model.Username) || 
            string.IsNullOrEmpty(model.Password))
        {
            ModelState.AddModelError("", "Username and password required");
            return View();
        }

        // Check if username exists
        if (_context.Users.Any(u => u.Username == model.Username))
        {
            ModelState.AddModelError("", "Username already exists");
            return View();
        }

        // Hash password
        var hash = ComputeSha256Hash(model.Password);

        // Create user
        var user = new User
        {
            Username = model.Username,
            PasswordHash = hash,
            DisplayName = model.DisplayName,
            PhoneNumber = model.PhoneNumber,
            CreatedAt = DateTime.Now
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        var hash = ComputeSha256Hash(password);
        var user = _context.Users
            .FirstOrDefault(u => u.Username == username && u.PasswordHash == hash);

        if (user == null)
        {
            ModelState.AddModelError("", "Invalid credentials");
            return View();
        }

        // Set session
        HttpContext.Session.SetInt32("UserId", user.UserId);
        HttpContext.Session.SetString("DisplayName", user.DisplayName);

        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    private string ComputeSha256Hash(string rawData)
    {
        using (SHA256 sha256Hash = SHA256.Create())
        {
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }
    }
}
```

#### **B??c 9: T?o Views cho Register/Login**

**Views/Account/Register.cshtml:**
```html
<form method="post">
    <input type="text" name="Username" placeholder="Username" required />
    <input type="password" name="Password" placeholder="Password" required />
    <input type="text" name="DisplayName" placeholder="Display Name" required />
    <input type="text" name="PhoneNumber" placeholder="Phone" required />
    <button type="submit">Register</button>
</form>
```

**Views/Account/Login.cshtml:**
```html
<form method="post">
    <input type="text" name="username" placeholder="Username" required />
    <input type="password" name="password" placeholder="Password" required />
    <button type="submit">Login</button>
</form>
```

---

### **GIAI ?O?N 4: XÂY D?NG CHAT FEATURES (Ngày 3-5)**

#### **B??c 10: T?o HomeController**

**Controllers/HomeController.cs:**
```csharp
public class HomeController : Controller
{
    private readonly ChatAppContext _context;

    public HomeController(ChatAppContext context)
    {
        _context = context;
    }

    public IActionResult Index(string searchQuery, int? selectedRoomId)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Account");

        // Get recent chats
        var recentChats = GetRecentChats(userId.Value);

        // Search users
        List<User> searchResults = new List<User>();
        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            searchResults = _context.Users
                .Where(u => u.UserId != userId.Value && 
                           (u.DisplayName.Contains(searchQuery) || 
                            u.PhoneNumber.Contains(searchQuery)))
                .Take(10)
                .ToList();
        }

        // Get selected chat
        RecentChatViewModel selectedChat = null;
        if (selectedRoomId.HasValue)
        {
            selectedChat = recentChats.FirstOrDefault(rc => 
                rc.ChatRoomId == selectedRoomId.Value);
        }

        ViewBag.RecentChats = recentChats;
        ViewBag.SearchResults = searchResults;
        ViewBag.SearchQuery = searchQuery;
        ViewBag.CurrentUserId = userId;
        ViewBag.SelectedRoomId = selectedRoomId;
        ViewBag.SelectedChat = selectedChat;
        ViewBag.DisplayName = HttpContext.Session.GetString("DisplayName");

        return View();
    }

    [HttpPost]
    public IActionResult StartChat(int otherUserId)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Account");

        // Check if chat room exists
        var existingRoom = (from cr in _context.ChatRooms
                           join rm1 in _context.RoomMembers on cr.ChatRoomId equals rm1.ChatRoomId
                           join rm2 in _context.RoomMembers on cr.ChatRoomId equals rm2.ChatRoomId
                           where !cr.IsGroup && 
                                 rm1.UserId == userId.Value && 
                                 rm2.UserId == otherUserId
                           select cr.ChatRoomId)
                           .FirstOrDefault();

        if (existingRoom != 0)
            return RedirectToAction("Index", "Home", new { selectedRoomId = existingRoom });

        // Create new chat room
        var otherUser = _context.Users.Find(otherUserId);
        var chatRoom = new ChatRoom
        {
            RoomName = $"{otherUser.DisplayName}",
            IsGroup = false,
            CreatedAt = DateTime.Now
        };

        _context.ChatRooms.Add(chatRoom);
        _context.SaveChanges();

        // Add members
        _context.RoomMembers.Add(new RoomMember
        {
            ChatRoomId = chatRoom.ChatRoomId,
            UserId = userId.Value,
            JoinedAt = DateTime.Now
        });

        _context.RoomMembers.Add(new RoomMember
        {
            ChatRoomId = chatRoom.ChatRoomId,
            UserId = otherUserId,
            JoinedAt = DateTime.Now
        });

        // Create recent chats
        _context.RecentChats.Add(new RecentChat
        {
            UserId = userId.Value,
            ChatRoomId = chatRoom.ChatRoomId,
            LastUpdated = DateTime.Now
        });

        _context.RecentChats.Add(new RecentChat
        {
            UserId = otherUserId,
            ChatRoomId = chatRoom.ChatRoomId,
            LastUpdated = DateTime.Now
        });

        _context.SaveChanges();

        return RedirectToAction("Index", "Home", new { selectedRoomId = chatRoom.ChatRoomId });
    }
}
```

#### **B??c 11: T?o ChatHub (SignalR)**

**Hubs/ChatHub.cs:**
```csharp
public class ChatHub : Hub
{
    private readonly ChatAppContext _context;
    private readonly ILogger<ChatHub> _logger;

    public ChatHub(ChatAppContext context, ILogger<ChatHub> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SendMessage(string roomId, string user, string message)
    {
        try
        {
            if (!int.TryParse(roomId, out int chatRoomId))
                return;

            // Get sender
            var sender = await _context.Users
                .FirstOrDefaultAsync(u => u.DisplayName == user || u.Username == user);
            
            if (sender == null)
                return;

            // Save message
            var newMessage = new Message
            {
                ChatRoomId = chatRoomId,
                SenderId = sender.UserId,
                Content = message,
                SentAt = DateTime.Now
            };

            _context.Messages.Add(newMessage);
            await _context.SaveChangesAsync();

            // Update RecentChats
            var roomMembers = await _context.RoomMembers
                .Where(rm => rm.ChatRoomId == chatRoomId)
                .ToListAsync();

            foreach (var member in roomMembers)
            {
                var recentChat = await _context.RecentChats
                    .FirstOrDefaultAsync(rc => rc.UserId == member.UserId && 
                                              rc.ChatRoomId == chatRoomId);

                if (recentChat != null)
                {
                    recentChat.LastMessageId = newMessage.MessageId;
                    recentChat.LastUpdated = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();

            // Broadcast to group
            await Clients.Group(roomId).SendAsync("ReceiveMessage", user, message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in SendMessage");
        }
    }

    public async Task JoinRoom(string roomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
    }

    public async Task LeaveRoom(string roomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
    }
}
```

#### **B??c 12: T?o ChatController API**

**Controllers/ChatController.cs:**
```csharp
public class ChatController : Controller
{
    private readonly ChatAppContext _context;

    public ChatController(ChatAppContext context)
    {
        _context = context;
    }

    [HttpGet("Chat/GetMessages/{roomId}")]
    public IActionResult GetMessages(int roomId)
    {
        try
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Unauthorized(new { error = "Session expired" });

            var messages = _context.Messages
                .Where(m => m.ChatRoomId == roomId)
                .OrderBy(m => m.SentAt)
                .Select(m => new
                {
                    MessageId = m.MessageId,
                    SenderId = m.SenderId,
                    Content = m.Content,
                    SentAt = m.SentAt,
                    SenderName = _context.Users
                        .Where(u => u.UserId == m.SenderId)
                        .Select(u => u.DisplayName)
                        .FirstOrDefault()
                })
                .ToList();

            return Json(messages);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}
```

---

### **GIAI ?O?N 5: XÂY D?NG UI (Ngày 5-6)**

#### **B??c 13: T?o Chat Interface**

**Views/Home/Index.cshtml** - Xem file hi?n t?i trong project ?? có full code.

**Highlights:**
- 2-column layout: Sidebar (chat list) + Chat area (messages)
- SignalR client integration
- Real-time message display
- Search functionality
- Responsive design

---

### **GIAI ?O?N 6: DEBUGGING & OPTIMIZATION (Ngày 6-7)**

#### **V?n ?? 1: Tin nh?n bi?n m?t ngay sau khi g?i**

**Nguyên nhân:**
- JavaScript kh?i t?o `roomId = ""` thay vì `null`
- Route parameter không bind ?úng (default route `{id?}` không kh?p v?i parameter `roomId`)

**Gi?i pháp:**
```javascript
// FIX 1: JavaScript initialization
const roomId = @(selectedRoomId.HasValue ? selectedRoomId.Value.ToString() : "null");

// FIX 2: Add explicit route attribute
[HttpGet("Chat/GetMessages/{roomId}")]
public IActionResult GetMessages(int roomId) { ... }
```

#### **V?n ?? 2: Tin nh?n hi?n th? 2 l?n**

**Nguyên nhân:**
- Optimistic update (`addMessage()` ngay sau g?i)
- SignalR broadcast c?ng g?i `ReceiveMessage()` ? duplicate

**Gi?i pháp:**
```javascript
// Lo?i b? optimistic update trong sendMessage()
// Ch? d?a vào SignalR ReceiveMessage event

// Thêm duplicate detection
const existingMessages = container.querySelectorAll('.message-bubble');
for (let bubble of existingMessages) {
    if (bubble.textContent === content) {
        return; // Skip duplicate
    }
}
```

#### **V?n ?? 3: L?ch s? tin nh?n không load**

**Nguyên nhân:**
- `roomId = 0` ???c g?i ??n API
- Query `WHERE ChatRoomId = 0` ? 0 k?t qu?

**Gi?i pháp:**
- Fix route binding (nh? v?n ?? 1)
- Thêm validation tr??c khi g?i API
- Improved logging ?? debug

---

## ?? H??ng D?n Cài ??t

### **Yêu C?u H? Th?ng**
- .NET 8.0 SDK
- SQL Server (Express ho?c Developer)
- Visual Studio 2022 ho?c VS Code
- Trình duy?t h? tr? WebSocket (Chrome, Edge, Firefox)

### **Các B??c Cài ??t**

#### **1. Clone ho?c download project**
```bash
cd D:\YourPath\
```

#### **2. C?u hình Database Connection String**

M? `appsettings.json` và s?a connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=SimpleChatApp;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**L?u ý:** Thay `YOUR_SERVER_NAME` b?ng:
- `(localdb)\\mssqllocaldb` - N?u dùng LocalDB
- `localhost\\SQLEXPRESS` - N?u dùng SQL Server Express
- `YOUR_PC_NAME\\SQLEXPRESS` - Ho?c tên máy c?a b?n

#### **3. Restore NuGet Packages**
```bash
cd ChatApp
dotnet restore
```

#### **4. Apply Database Migrations**
```bash
# T?o database và tables
dotnet ef database update
```

Ho?c ch?y trong Package Manager Console (Visual Studio):
```powershell
Update-Database
```

#### **5. Run Application**
```bash
dotnet run
```

Ho?c nh?n **F5** trong Visual Studio.

#### **6. M? trình duy?t**
```
https://localhost:7013
ho?c
http://localhost:5219
```

#### **7. T?o tài kho?n và test**
1. Click **Register** ? T?o 2-3 tài kho?n test
2. Login v?i user 1
3. Search và start chat v?i user 2
4. G?i tin nh?n
5. Login user 2 ? tab khác ? Xem tin nh?n real-time

---

## ?? Các V?n ?? ?ã Gi?i Quy?t

### **1. Route Parameter Binding Issue**

**Mô t?:** 
API endpoint `/Chat/GetMessages/2` nh?n `roomId = 0` thay vì `2`

**Root Cause:**
```csharp
// Default route pattern
pattern: "{controller=Home}/{action=Index}/{id?}"

// Method parameter name không kh?p
public IActionResult GetMessages(int roomId) // ? tên là "roomId" không ph?i "id"
```

**Fix:**
```csharp
[HttpGet("Chat/GetMessages/{roomId}")] // ? Explicit route v?i tên parameter ?úng
public IActionResult GetMessages(int roomId)
```

---

### **2. Message Disappearing After Send**

**Mô t?:** 
Tin nh?n xu?t hi?n r?i bi?n m?t ngay l?p t?c

**Root Cause:**
```javascript
// JavaScript nh?n roomId = "" (empty string)
const roomId = "@(selectedRoomId?.ToString() ?? "")";

// Khi reload: fetch(`/Chat/GetMessages/${roomId}`) 
// ? URL: /Chat/GetMessages/ (không có roomId)
// ? Server nh?n roomId = 0
// ? Query: WHERE ChatRoomId = 0
// ? K?t qu?: 0 messages
// ? UI clear và hi?n th? "No messages"
```

**Fix:**
```javascript
// JavaScript nh?n roomId = null ho?c s? h?p l?
const roomId = @(selectedRoomId.HasValue ? selectedRoomId.Value.ToString() : "null");

// Validation tr??c khi g?i API
if (!roomId || roomId === null || roomId <= 0) {
    return; // Không g?i API v?i roomId invalid
}
```

---

### **3. Duplicate Messages**

**Mô t?:** 
Tin nh?n hi?n th? 2 l?n khi g?i

**Root Cause:**
```javascript
// Optimistic update
addMessage(displayName, message, false); // L?n 1

// SignalR broadcast ??n T?T C? clients (k? c? ng??i g?i)
connection.on("ReceiveMessage", (user, message) => {
    addMessage(user, message, ...); // L?n 2
});
```

**Fix:**
```javascript
// Lo?i b? optimistic update
// Ch? d?a vào SignalR ReceiveMessage

// Thêm duplicate detection trong addMessage()
const existingMessages = container.querySelectorAll('.message-bubble');
for (let bubble of existingMessages) {
    if (bubble.textContent === content) {
        return; // Skip
    }
}
```

---

### **4. SignalR Connection Issues**

**Fix:**
```javascript
// Thêm auto-reconnect
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub")
    .withAutomaticReconnect() // ?
    .build();

// Handle disconnection
connection.onclose(() => {
    setTimeout(startConnection, 5000); // Reconnect sau 5s
});
```

---

## ?? API Endpoints

### **Authentication**
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/Account/Register` | Hi?n th? form ??ng ký |
| POST | `/Account/Register` | X? lý ??ng ký |
| GET | `/Account/Login` | Hi?n th? form ??ng nh?p |
| POST | `/Account/Login` | X? lý ??ng nh?p |
| GET | `/Account/Logout` | ??ng xu?t |

### **Chat**
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/Home/Index?selectedRoomId={id}` | Trang chat chính |
| GET | `/Home/Index?searchQuery={query}` | Tìm ki?m user |
| POST | `/Home/StartChat` | T?o chat m?i |
| GET | `/Chat/GetMessages/{roomId}` | L?y l?ch s? tin nh?n |

### **SignalR Hub**
| Method | Parameters | Description |
|--------|-----------|-------------|
| `SendMessage` | roomId, user, message | G?i tin nh?n |
| `JoinRoom` | roomId | Tham gia phòng chat |
| `LeaveRoom` | roomId | R?i phòng chat |
| `ReceiveMessage` | user, message | Event nh?n tin nh?n (client) |

---

## ?? Screenshots

### **1. Register Page**
```
???????????????????????????????????
?        REGISTER                 ?
???????????????????????????????????
? Username:    [____________]     ?
? Password:    [____________]     ?
? Display Name:[____________]     ?
? Phone:       [____________]     ?
?                                 ?
?        [REGISTER BUTTON]        ?
???????????????????????????????????
```

### **2. Chat Interface**
```
????????????????????????????????????????????????
?  SIDEBAR   ?      CHAT AREA                  ?
????????????????????????????????????????????????
? Chats      ?  ?? Nguy?n V?n A    [Connected] ?
? [?? Search]? ??????????????????????????????????
?            ?                                  ?
? ?? User A  ?  ?? Hello!                      ?
?    Hello   ?  ?  (received)                  ?
?            ?                                  ?
? ?? User B  ?            ?? Hi there! ?????  ?
?    Hi      ?            ? (sent)          ?  ?
?            ?                                  ?
?            ?  ?? How are you?                ?
?            ?                                  ?
?            ? ??????????????????????????????????
?            ?  [Type a message...] [?]        ?
????????????????????????????????????????????????
```

---

## ?? Bài H?c Rút Ra

### **1. Route Binding trong ASP.NET Core**
- Parameter name ph?i kh?p v?i route template
- Ho?c dùng explicit route attribute `[HttpGet("path/{param}")]`
- Default route `{id?}` không t? ??ng bind sang `roomId`

### **2. SignalR Best Practices**
- Broadcast ??n T?T C? clients trong group (k? c? sender)
- Không c?n optimistic update n?u dùng SignalR
- Nên có duplicate detection
- Implement auto-reconnect

### **3. JavaScript Type Coercion**
- `"" == 0` ? true (loose equality)
- `null > 0` ? false
- Luôn validate input tr??c khi x? lý

### **4. Entity Framework Tips**
- Dùng `.AsNoTracking()` khi ch? ??c d? li?u
- Eager loading v?i `.Include()` khi c?n related data
- Projection v?i `.Select()` ?? gi?m data transfer

### **5. Debugging Techniques**
- Console.log ? nhi?u ?i?m trong lu?ng x? lý
- Check network tab ?? xem HTTP requests
- SignalR console logs (LogLevel.Information)
- Database profiling (SQL Server Profiler)

---

## ?? T?i ?u Hóa Ti?p Theo

### **Performance**
- [ ] Implement message pagination (load 50 messages/page)
- [ ] Add Redis cache cho recent chats
- [ ] Optimize database indexes
- [ ] Image compression cho avatars

### **Features**
- [ ] Typing indicator ("User is typing...")
- [ ] Read receipts (seen/delivered status)
- [ ] File/image sharing
- [ ] Group chat support
- [ ] Emoji picker
- [ ] Dark mode

### **Security**
- [ ] Input sanitization (XSS protection)
- [ ] Rate limiting
- [ ] CSRF token validation
- [ ] Password strength requirements
- [ ] Use bcrypt instead of SHA-256

### **UX Improvements**
- [ ] Notification sounds
- [ ] Desktop notifications
- [ ] Unread message count
- [ ] Last seen online status
- [ ] Message search

---

## ?? Tài Li?u Tham Kh?o

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [SignalR Documentation](https://docs.microsoft.com/aspnet/core/signalr)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [SQL Server Documentation](https://docs.microsoft.com/sql)

---

## ????? Tác Gi?

**Project:** Simple Chat Application  
**Created:** November 2024  
**Technologies:** ASP.NET Core 8.0, SignalR, EF Core, SQL Server  
**Purpose:** Learning real-time web application development

---

## ?? License

This project is for educational purposes only.

---

## ?? L?i C?m ?n

C?m ?n GitHub Copilot ?ã h? tr? debug và optimize code! ??

---

**Happy Coding! ????**
