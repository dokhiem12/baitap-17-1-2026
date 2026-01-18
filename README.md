# Student Management System - Backend API

## 📋 Giới thiệu Dự án

Đây là một hệ thống quản lý sinh viên được xây dựng theo **Layered Architecture** (Kiến trúc phân lớp), gồm các API RESTful để quản lý lớp học và sinh viên.

## 🏗️ Kiến trúc Dự án (Layered Architecture)

```
┌─────────────────────────────────┐
│      Presentation Layer         │  ← Controllers
│   (HTTP Requests/Responses)     │
└────────────────┬────────────────┘
                 │
┌────────────────▼────────────────┐
│    Application Layer (Service)  │  ← Business Logic
│                                 │
└────────────────┬────────────────┘
                 │
┌────────────────▼────────────────┐
│  Infrastructure Layer (Repo)    │  ← Database Access
│                                 │
└────────────────┬────────────────┘
                 │
┌────────────────▼────────────────┐
│      Data Access Layer          │  ← DbContext
│    (Entity Framework Core)      │
└────────────────┬────────────────┘
                 │
┌────────────────▼────────────────┐
│        Database (MSSQL)         │
│                                 │
└─────────────────────────────────┘
```

### Các tầng chính:

1. **Controller (Presentation Layer)**
   - `ClassesController` - Xử lý HTTP requests cho Classes
   - `StudentsController` - Xử lý HTTP requests cho Students
   - Chỉ định tuyến đường và response HTTP
   - **KHÔNG truy cập trực tiếp DbContext**

2. **Service (Application Layer)**
   - `ClassService` - Logic nghiệp vụ cho lớp học
   - `StudentService` - Logic nghiệp vụ cho sinh viên
   - Xử lý validation, business rules
   - Gọi Repository để truy cập dữ liệu

3. **Repository (Infrastructure Layer)**
   - `ClassRepository` - Truy cập dữ liệu Classes
   - `StudentRepository` - Truy cập dữ liệu Students
   - `Repository<T>` - Generic Repository pattern
   - Gọi DbContext để thực hiện CRUD operations

4. **Data Access Layer**
   - `ApplicationDbContext` - Entity Framework Core DbContext
   - Định nghĩa các DbSet, migrations
   - Cấu hình relationships, seed data

5. **Database**
   - SQL Server LocalDB
   - 2 bảng: Classes và Students

## 📁 Cấu trúc thư mục

```
StudentManagement/
│
├── Controllers/              # Presentation Layer
│   ├── ClassesController.cs
│   └── StudentsController.cs
│
├── Services/                 # Application Layer
│   ├── ClassService.cs
│   └── StudentService.cs
│
├── Repositories/             # Infrastructure Layer
│   ├── Repository.cs         # Generic Repository
│   ├── ClassRepository.cs
│   └── StudentRepository.cs
│
├── Data/                     # Data Access Layer
│   └── ApplicationDbContext.cs
│
├── Models/                   # Entity Models
│   ├── Class.cs
│   └── Student.cs
│
├── DTOs/                     # Data Transfer Objects
│   ├── ClassDto.cs
│   └── StudentDto.cs
│
├── Program.cs                # Startup Configuration
├── appsettings.json          # Configuration
├── StudentManagement.csproj   # Project File
├── StudentManagement.postman_collection.json # Postman Collection
└── README.md                 # This file
```

## 🗄️ Database Schema

### Bảng Classes
```sql
CREATE TABLE Classes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500)
);
```

### Bảng Students
```sql
CREATE TABLE Students (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    DateOfBirth DATE NOT NULL,
    ClassId INT NOT NULL,
    FOREIGN KEY (ClassId) REFERENCES Classes(Id) ON DELETE CASCADE
);
```

## 📡 RESTful API Endpoints

### Class APIs

| Method | Endpoint | Mô tả |
|--------|----------|-------|
| GET | `/api/classes` | Lấy danh sách tất cả lớp học |
| GET | `/api/classes/{id}` | Lấy thông tin lớp học theo ID |
| POST | `/api/classes` | Tạo lớp học mới |

**Example - Create Class:**
```json
POST /api/classes
Content-Type: application/json

{
  "name": "Class 10A",
  "description": "Advanced Mathematics Class"
}
```

**Example - Response:**
```json
{
  "id": 1,
  "name": "Class 10A",
  "description": "Advanced Mathematics Class"
}
```

### Student APIs

| Method | Endpoint | Mô tả |
|--------|----------|-------|
| GET | `/api/students` | Lấy danh sách tất cả sinh viên |
| GET | `/api/students/{id}` | Lấy thông tin sinh viên theo ID |
| POST | `/api/students` | Tạo sinh viên mới |
| PUT | `/api/students/{id}` | Cập nhật thông tin sinh viên |
| DELETE | `/api/students/{id}` | Xóa sinh viên |

**Example - Create Student:**
```json
POST /api/students
Content-Type: application/json

{
  "fullName": "Nguyễn Văn A",
  "email": "nguyena@example.com",
  "dateOfBirth": "2005-03-15",
  "classId": 1
}
```

**Example - Update Student:**
```json
PUT /api/students/1
Content-Type: application/json

{
  "fullName": "Nguyễn Văn A Updated",
  "email": "nguyena.updated@example.com",
  "dateOfBirth": "2005-03-15",
  "classId": 2
}
```

**Example - Response:**
```json
{
  "id": 1,
  "fullName": "Nguyễn Văn A",
  "email": "nguyena@example.com",
  "dateOfBirth": "2005-03-15T00:00:00",
  "classId": 1,
  "className": "Class 10A"
}
```

## 🚀 Hướng dẫn cài đặt và chạy

### Yêu cầu
- **.NET 8.0 SDK** hoặc cao hơn
- **SQL Server LocalDB** (hoặc SQL Server khác)
- **Visual Studio 2022** hoặc **VS Code**
- **Postman** (để test API)

### Bước 1: Clone hoặc Download Project
```bash
# Nếu dùng git
git clone <repository-url>

# Hoặc giải nén file ZIP
```

### Bước 2: Mở Project
```bash
# Dùng Visual Studio
- Mở Visual Studio
- Open → Folder → Chọn thư mục StudentManagement

# Hoặc dùng VS Code
code StudentManagement
```

### Bước 3: Restore Dependencies
```bash
dotnet restore
```

### Bước 4: Database Migration
```bash
# Tạo database và seed data
dotnet ef database update
```

Nếu gặp lỗi "dotnet ef not found", cài đặt:
```bash
dotnet tool install --global dotnet-ef
```

### Bước 5: Chạy Project
```bash
# Chạy debug mode
dotnet run

# Hoặc dùng Visual Studio
- Nhấn F5 hoặc Debug → Start Debugging
```

**Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7001
      Now listening on: http://localhost:5001
```

### Bước 6: Kiểm tra API

**Swagger UI** (tự động):
```
https://localhost:7001/swagger
```

Hoặc dùng **Postman**:
1. Import file `StudentManagement.postman_collection.json` vào Postman
2. Chạy các request để test API

## 🔄 Luồng xử lý Request

Ví dụ: `POST /api/students`

```
1. Client gửi HTTP Request (Postman)
   ↓
2. StudentsController.CreateStudent() nhận request
   ↓
3. Controller gọi IStudentService.CreateStudentAsync()
   ↓
4. StudentService xử lý business logic, validation
   ↓
5. StudentService gọi IStudentRepository.AddAsync()
   ↓
6. StudentRepository gọi DbContext.Students.AddAsync()
   ↓
7. StudentRepository gọi DbContext.SaveAsync()
   ↓
8. DbContext thực hiện INSERT vào SQL Server
   ↓
9. Repository trả kết quả về Service
   ↓
10. Service mapping sang DTO trả về Controller
   ↓
11. Controller trả HTTP Response 201 Created
   ↓
12. Client (Postman) nhận response
```

## 🎯 Design Patterns áp dụng

1. **Repository Pattern**
   - Tách logic truy cập dữ liệu
   - Dễ test và mock

2. **Dependency Injection**
   - Sử dụng DI Container của ASP.NET Core
   - Quản lý lifecycle của services

3. **Generic Repository Pattern**
   - Base `Repository<T>` cho CRUD chung
   - Specific repositories cho logic riêng

4. **DTO Pattern**
   - Transfer data giữa layers
   - Che giấu entity structure

5. **Service Layer Pattern**
   - Tập trung business logic
   - Giảm responsibility của controller

## 🔐 Seed Data

Project tự động seed dữ liệu mẫu:

### Classes:
- Class 10A - Advanced Mathematics Class
- Class 10B - Science Class

### Students:
- Nguyễn Văn A (nguyena@example.com) → Class 10A
- Trần Thị B (tranb@example.com) → Class 10A
- Lê Văn C (levc@example.com) → Class 10B

## 📝 Ghi chú quan trọng

1. **Controller không truy cập DbContext**
   - ✅ Controller → Service → Repository → DbContext
   - ❌ Controller không được → DbContext

2. **Business Logic ở Service**
   - Validation, kiểm tra FK, xử lý dữ liệu

3. **Repository chỉ truy cập dữ liệu**
   - CRUD operations
   - Query logic

4. **Tất cả async methods**
   - Sử dụng `async/await`
   - Tăng performance

## 🐛 Troubleshooting

### Lỗi: "Cannot connect to database"
```
Giải pháp:
- Kiểm tra SQL Server LocalDB đang chạy
- Cập nhật connection string trong appsettings.json
- Chạy: dotnet ef database update
```

### Lỗi: "dotnet ef not found"
```
Giải pháp:
dotnet tool install --global dotnet-ef
```

### Lỗi: "Port 7001 đang dùng"
```
Giải pháp:
- Thay port trong launchSettings.json
- Hoặc kill process dùng port: netstat -ano | findstr :7001
```

## 📚 Tài liệu tham khảo

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/ef/core)
- [RESTful API Best Practices](https://restfulapi.net)
- [Repository Pattern](https://martinfowler.com/eaaCatalog/repository.html)

## ✅ Checklist

- [x] Layered Architecture
- [x] Controller → Service → Repository → DbContext
- [x] 2 Entity Models (Class, Student)
- [x] DbContext với relationships
- [x] Repository Pattern (Generic + Specific)
- [x] Service Layer
- [x] Controllers với đầy đủ endpoints
- [x] Seed Data
- [x] Postman Collection
- [x] README Documentation

## 📧 Tác giả

Backend Developer - January 17, 2026

---

**Happy Coding! 🚀**
