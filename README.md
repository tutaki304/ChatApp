# 💬 Simple Chat Application

![.NET](https://img.shields.io/badge/.NET-8.0-blue)
![SignalR](https://img.shields.io/badge/SignalR-Real--time-green)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-red)

Ứng dụng chat real-time đơn giản được xây dựng bằng ASP.NET Core 8.0, SignalR và Entity Framework Core.

---

## 📋 Mục Lục
- [Tổng Quan](#-tổng-quan)
- [Tính Năng](#-tính-năng)
- [Công Nghệ Sử Dụng](#-công-nghệ-sử-dụng)
- [Cấu Trúc Dự Án](#-cấu-trúc-dự-án)
- [Database Schema](#-database-schema)
- [Hướng Dẫn Cài Đặt](#-hướng-dẫn-cài-đặt)
- [Các Vấn Đề Đã Giải Quyết](#-các-vấn-đề-đã-giải-quyết)
- [API Endpoints](#-api-endpoints)

---

## 🎯 Tổng Quan

Simple Chat Application là một ứng dụng nhắn tin real-time cho phép người dùng:
- Đăng ký và đăng nhập tài khoản
- Tìm kiếm và bắt đầu chat với người dùng khác
- Gửi và nhận tin nhắn real-time qua SignalR
- Xem lịch sử tin nhắn từ database
- Quản lý danh sách chat gần đây

---

## ✨ Tính Năng

### 🔐 **Authentication & Authorization**
- ✅ Đăng ký tài khoản với username, password, display name, phone number
- ✅ Đăng nhập với session-based authentication
- ✅ Logout và quản lý session
- ✅ Password hashing bằng SHA-256

### 💬 **Chat Features**
- ✅ Real-time messaging qua SignalR WebSocket
- ✅ Tạo phòng chat 1-1 tự động
- ✅ Hiển thị trạng thái kết nối (Connected/Disconnected)
- ✅ Load lịch sử tin nhắn từ database
- ✅ Duplicate message detection
- ✅ Auto-scroll khi có tin nhắn mới
- ✅ Phân biệt tin nhắn gửi/nhận (màu sắc khác nhau)

### 🔍 **Search & Navigation**
- ✅ Tìm kiếm user theo display name, username, phone number
- ✅ Danh sách chat gần đây (Recent Chats)
- ✅ Highlight chat đang được chọn

### 🎨 **UI/UX**
- ✅ Giao diện giống Facebook Messenger
- ✅ Responsive design
- ✅ Avatar với chữ cái đầu tên
- ✅ Smooth animations và transitions
- ✅ Debug mode (Ctrl+Shift+D)

---

## 🛠️ Công Nghệ Sử Dụng

### **Backend**
| Công nghệ | Phiên bản | Mục đích |
|-----------|-----------|----------|
| ASP.NET Core | 8.0 | Web Framework |
| Entity Framework Core | 9.0.10 | ORM cho database |
| SignalR | 1.2.0 | Real-time communication |
| SQL Server | Express | Database engine |
| log4net | 3.2.0 | Logging framework |

### **Frontend**
| Công nghệ | Phiên bản | Mục đích |
|-----------|-----------|----------|
| Razor Pages | .NET 8 | Server-side rendering |
| SignalR Client | 7.0.5 | WebSocket client |
| Vanilla JavaScript | ES6+ | Client-side logic |
| CSS3 | - | Styling |

---

## 📁 Cấu Trúc Dự Án

```
ChatApp/
│
├── 📂 Controllers/              # MVC Controllers
│   ├── AccountController.cs     # Xử lý đăng ký/đăng nhập
│   ├── HomeController.cs        # Trang chủ và chat list
│   └── ChatController.cs        # API lấy tin nhắn
│
├── 📂 Models/                   # Data Models
│   ├── User.cs                  # Model người dùng
│   ├── ChatRoom.cs              # Model phòng chat
│   ├── Message.cs               # Model tin nhắn
│   ├── RoomMember.cs            # Model thành viên phòng
│   ├── RecentChat.cs            # Model chat gần đây
│   └── ViewModels/
│       └── RecentChatViewModel.cs
│
├── 📂 Hubs/                     # SignalR Hubs
│   └── ChatHub.cs               # Hub xử lý real-time messaging
│
├── 📂 Data/                     # Database Context
│   └── ChatAppContext.cs        # EF Core DbContext
│
├── 📂 Views/                    # Razor Views
│   ├── Account/
│   │   ├── Login.cshtml         # Trang đăng nhập
│   │   └── Register.cshtml      # Trang đăng ký
│   ├── Home/
│   │   └── Index.cshtml         # Trang chat chính
│   └── Shared/
│       ├── _Layout.cshtml       # Layout chung
│       └── Error.cshtml         # Trang lỗi
│
├── Program.cs                   # Entry point
├── appsettings.json            # Configuration
└── README.md                   # Documentation
```

---

## 🗄️ Database Schema

### **Tables**

#### **1. Users** - Bảng người dùng
| Column | Type | Description |
|--------|------|-------------|
| UserId | int (PK) | ID người dùng (auto-increment) |
| Username | nvarchar(100) | Tên đăng nhập (unique) |
| PasswordHash | nvarchar(max) | Password đã hash (SHA-256) |
| DisplayName | nvarchar(200) | Tên hiển thị |
| PhoneNumber | nvarchar(20) | Số điện thoại (unique) |
| CreatedAt | datetime2 | Thời gian tạo tài khoản |

#### **2. ChatRooms** - Bảng phòng chat
| Column | Type | Description |
|--------|------|-------------|
| ChatRoomId | int (PK) | ID phòng chat |
| RoomName | nvarchar(200) | Tên phòng |
| IsGroup | bit | Phòng nhóm hay 1-1 |
| CreatedAt | datetime2 | Thời gian tạo |

#### **3. Messages** - Bảng tin nhắn
| Column | Type | Description |
|--------|------|-------------|
| MessageId | int (PK) | ID tin nhắn |
| ChatRoomId | int (FK) | ID phòng chat |
| SenderId | int (FK) | ID người gửi |
| Content | nvarchar(max) | Nội dung tin nhắn |
| SentAt | datetime2 | Thời gian gửi |

---

## 💻 Hướng Dẫn Cài Đặt

### **Yêu Cầu Hệ Thống**
- .NET 8.0 SDK
- SQL Server (Express hoặc Developer)
- Visual Studio 2022 hoặc VS Code
- Trình duyệt hỗ trợ WebSocket (Chrome, Edge, Firefox)

### **Các Bước Cài Đặt**

#### **1. Clone repository**
```bash
git clone https://github.com/tutaki304/ChatApp.git
cd ChatApp
```

#### **2. Cấu hình Database Connection String**

Copy file example và cập nhật connection string:
```bash
cd ChatApp
cp appsettings.Example.json appsettings.json
```

Mở `appsettings.json` và sửa:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=SimpleChatApp;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

**Lưu ý:** Thay `YOUR_SERVER_NAME` bằng:
- `(localdb)\\mssqllocaldb` - LocalDB
- `localhost\\SQLEXPRESS` - SQL Server Express
- `YOUR_PC_NAME\\SQLEXPRESS` - Tên máy của bạn

#### **3. Restore NuGet Packages**
```bash
dotnet restore
```

#### **4. Apply Database Migrations**
```bash
dotnet ef database update
```

#### **5. Run Application**
```bash
dotnet run
```

Hoặc nhấn **F5** trong Visual Studio.

#### **6. Mở trình duyệt**
```
https://localhost:7013
```

#### **7. Tạo tài khoản và test**
1. Click **Register** → Tạo 2-3 tài khoản
2. Login với user 1
3. Search và start chat với user 2
4. Gửi tin nhắn
5. Login user 2 ở tab khác → Xem tin nhắn real-time

---

## 🐛 Các Vấn Đề Đã Giải Quyết

### **1. Route Parameter Binding Issue**

**Mô tả:** API endpoint `/Chat/GetMessages/2` nhận `roomId = 0` thay vì `2`

**Fix:**
```csharp
[HttpGet("Chat/GetMessages/{roomId}")]
public IActionResult GetMessages(int roomId)
```

### **2. Message Disappearing After Send**

**Mô tả:** Tin nhắn xuất hiện rồi biến mất ngay lập tức

**Fix:**
```javascript
const roomId = @(selectedRoomId.HasValue ? selectedRoomId.Value.ToString() : "null");
```

### **3. Duplicate Messages**

**Mô tả:** Tin nhắn hiển thị 2 lần khi gửi

**Fix:** Loại bỏ optimistic update, chỉ dựa vào SignalR ReceiveMessage

---

## 📡 API Endpoints

### **Authentication**
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/Account/Register` | Hiển thị form đăng ký |
| POST | `/Account/Register` | Xử lý đăng ký |
| GET | `/Account/Login` | Hiển thị form đăng nhập |
| POST | `/Account/Login` | Xử lý đăng nhập |
| GET | `/Account/Logout` | Đăng xuất |

### **Chat**
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/Home/Index?selectedRoomId={id}` | Trang chat chính |
| GET | `/Home/Index?searchQuery={query}` | Tìm kiếm user |
| POST | `/Home/StartChat` | Tạo chat mới |
| GET | `/Chat/GetMessages/{roomId}` | Lấy lịch sử tin nhắn |

### **SignalR Hub**
| Method | Parameters | Description |
|--------|-----------|-------------|
| `SendMessage` | roomId, user, message | Gửi tin nhắn |
| `JoinRoom` | roomId | Tham gia phòng chat |
| `LeaveRoom` | roomId | Rời phòng chat |
| `ReceiveMessage` | user, message | Event nhận tin nhắn (client) |

---

## 🔧 Tối Ưu Hóa Tiếp Theo

### **Performance**
- [ ] Message pagination (load 50 messages/page)
- [ ] Redis cache cho recent chats
- [ ] Optimize database indexes

### **Features**
- [ ] Typing indicator
- [ ] Read receipts
- [ ] File/image sharing
- [ ] Group chat support
- [ ] Emoji picker
- [ ] Dark mode

### **Security**
- [ ] Input sanitization (XSS protection)
- [ ] Rate limiting
- [ ] CSRF token validation
- [ ] Use bcrypt instead of SHA-256

---

## 📚 Tài Liệu Tham Khảo

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [SignalR Documentation](https://docs.microsoft.com/aspnet/core/signalr)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)

---

## 👨‍💻 Tác Giả

**Project:** Simple Chat Application  
**Created:** November 2024  
**Technologies:** ASP.NET Core 8.0, SignalR, EF Core, SQL Server  
**Purpose:** Learning real-time web application development

---

## 📝 License

This project is for educational purposes only.

---

**Happy Coding! 💻🎉**
