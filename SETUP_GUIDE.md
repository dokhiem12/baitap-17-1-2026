# 🚀 Hướng dẫn chi tiết cách chạy Project

## Yêu cầu hệ thống

| Yêu cầu | Phiên bản | Link tải |
|--------|---------|---------|
| .NET SDK | 8.0 trở lên | https://dotnet.microsoft.com/download |
| SQL Server LocalDB | 2022+ | Tích hợp trong Visual Studio |
| Visual Studio | 2022 | https://visualstudio.microsoft.com/downloads |
| Postman | Mới nhất | https://www.postman.com/downloads |

## Bước 1: Kiểm tra .NET SDK đã cài đặt

Mở **Command Prompt** hoặc **PowerShell** và gõ:

```bash
dotnet --version
```

**Kết quả mong đợi:**
```
8.0.0 (hoặc cao hơn)
```

Nếu không cài đặt, tải tại: https://dotnet.microsoft.com/download

## Bước 2: Kiểm tra SQL Server LocalDB

```bash
sqllocaldb info
```

**Kết quả mong đợi:**
```
MSSQLLocalDB
```

Nếu không có, cài đặt Visual Studio 2022 Community với "ASP.NET and web development" workload.

## Bước 3: Mở Project

### Cách 1: Dùng Visual Studio 2022

1. Mở Visual Studio 2022
2. Chọn **File** → **Open** → **Folder**
3. Chọn thư mục `StudentManagement`
4. Chờ Visual Studio load xong

### Cách 2: Dùng VS Code

1. Mở folder `StudentManagement` trong VS Code
2. Mở integrated terminal (Ctrl + `)

### Cách 3: Dùng Command Line

```bash
cd "c:\Users\hoang\Downloads\fontend&backend\buoi 3 17-1-2026\StudentManagement"
```

## Bước 4: Cài đặt Dependencies

Mở **Package Manager Console** hoặc **Terminal**:

```bash
dotnet restore
```

**Giải thích:**
- `dotnet restore` sẽ tải tất cả các NuGet packages được định nghĩa trong `.csproj`
- Các packages cần tải:
  - Microsoft.EntityFrameworkCore
  - Microsoft.EntityFrameworkCore.SqlServer
  - Microsoft.EntityFrameworkCore.Tools
  - Swashbuckle.AspNetCore

**Thời gian:** 1-2 phút (tùy tốc độ internet)

## Bước 5: Tạo Database và Seed Data

Cài đặt **Entity Framework CLI** (chạy một lần):

```bash
dotnet tool install --global dotnet-ef
```

Hoặc update nếu đã cài:

```bash
dotnet tool update --global dotnet-ef
```

Tạo database migration (nếu thay đổi model):

```bash
dotnet ef migrations add InitialCreate
```

**Áp dụng migration vào database:**

```bash
dotnet ef database update
```

**Hoặc dùng Package Manager Console:**

```powershell
Update-Database
```

**Kết quả mong đợi:**
```
Build started...
Build succeeded.
Applying migration '20240117000000_InitialCreate'.
Done.
```

**Database sẽ được tạo tại:**
```
(localdb)\mssqllocaldb
StudentManagementDb
```

## Bước 6: Chạy Project

### Cách 1: Visual Studio

1. Nhấn **F5** hoặc chọn **Debug** → **Start Debugging**
2. Visual Studio sẽ compile và chạy project
3. Trình duyệt sẽ tự động mở Swagger UI

### Cách 2: Command Line

```bash
dotnet run
```

**Output mong đợi:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7001
      Now listening on: http://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to exit.
```

## Bước 7: Kiểm tra API

### Option 1: Swagger UI (Tự động)

Trình duyệt sẽ mở tự động, hoặc truy cập:

```
https://localhost:7001/swagger
```

Bạn sẽ thấy tất cả endpoints được list và có thể test trực tiếp.

### Option 2: Postman (Recommended)

1. Mở Postman
2. Chọn **File** → **Import**
3. Chọn file: `StudentManagement.postman_collection.json`
4. Postman sẽ import tất cả API requests
5. Chọn request và nhấn **Send**

### Option 3: cURL (Command Line)

```bash
# Get all classes
curl -X GET "https://localhost:7001/api/classes" --insecure

# Create a class
curl -X POST "https://localhost:7001/api/classes" ^
  -H "Content-Type: application/json" ^
  -d "{\"name\": \"Class 10D\", \"description\": \"Test Class\"}" ^
  --insecure
```

## Kiểm tra các Endpoints

### Classes API

```bash
# 1. Get all classes
GET https://localhost:7001/api/classes

# 2. Get class by ID
GET https://localhost:7001/api/classes/1

# 3. Create class
POST https://localhost:7001/api/classes
Content-Type: application/json

{
  "name": "Class 10C",
  "description": "English Class"
}
```

### Students API

```bash
# 1. Get all students
GET https://localhost:7001/api/students

# 2. Get student by ID
GET https://localhost:7001/api/students/1

# 3. Create student
POST https://localhost:7001/api/students
Content-Type: application/json

{
  "fullName": "Phạm Văn E",
  "email": "phame@example.com",
  "dateOfBirth": "2005-07-20",
  "classId": 1
}

# 4. Update student
PUT https://localhost:7001/api/students/1
Content-Type: application/json

{
  "fullName": "Phạm Văn E Updated",
  "email": "phame.updated@example.com",
  "dateOfBirth": "2005-07-20",
  "classId": 2
}

# 5. Delete student
DELETE https://localhost:7001/api/students/1
```

## Dừng Project

Nhấn **Ctrl + C** trong terminal hoặc đóng Visual Studio.

## 🔧 Troubleshooting

### Lỗi 1: "Unable to connect to the remote server"

**Nguyên nhân:** SSL certificate issue

**Giải pháp:**
```bash
# Tạo certificate cho development
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

### Lỗi 2: "Cannot open database"

**Nguyên nhân:** LocalDB không chạy hoặc connection string sai

**Giải pháp:**
```bash
# Kiểm tra LocalDB instance
sqllocaldb info

# Chạy LocalDB instance
sqllocaldb start mssqllocaldb

# Cập nhật appsettings.json nếu cần:
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=StudentManagementDb;Trusted_Connection=true;"
}
```

### Lỗi 3: "Port 7001 is already in use"

**Giải pháp:**
```bash
# Windows - tìm process dùng port 7001
netstat -ano | findstr :7001

# Kill process (VD: PID=1234)
taskkill /PID 1234 /F

# Hoặc thay port trong launchSettings.json
"applicationUrl": "https://localhost:7002;http://localhost:5002"
```

### Lỗi 4: "EntityFramework Core not found"

**Giải pháp:**
```bash
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update
```

## ✅ Verification Checklist

Để kiểm tra project chạy đúng:

- [ ] `dotnet --version` → Hiển thị version 8.0+
- [ ] `sqllocaldb info` → Hiển thị MSSQLLocalDB
- [ ] `dotnet restore` → Thành công không lỗi
- [ ] `dotnet ef database update` → Tạo database thành công
- [ ] `dotnet run` → Server chạy trên port 7001
- [ ] `https://localhost:7001/swagger` → Mở được Swagger UI
- [ ] GET `/api/classes` → Trả về 2 class mẫu
- [ ] GET `/api/students` → Trả về 3 student mẫu
- [ ] POST `/api/classes` → Tạo class mới thành công
- [ ] POST `/api/students` → Tạo student mới thành công

## 📞 Cần Giúp?

1. Kiểm tra lại tất cả bước trên
2. Xóa folder `bin/` và `obj/`, chạy lại `dotnet restore`
3. Xóa database, chạy lại `dotnet ef database update`
4. Kiểm tra console output có error gì không

---

**Good luck! 🎉**
