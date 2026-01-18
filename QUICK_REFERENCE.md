# ⚡ Quick Reference Guide

## 🚀 Start Project in 5 Minutes

```bash
# 1. Navigate to project folder
cd "c:\Users\hoang\Downloads\fontend&backend\buoi 3 17-1-2026\StudentManagement"

# 2. Restore dependencies
dotnet restore

# 3. Create database
dotnet ef database update

# 4. Run project
dotnet run

# 5. Open in browser
# https://localhost:7001/swagger
```

---

## 📌 Key Files at a Glance

| File | Purpose | Key Info |
|------|---------|----------|
| **Program.cs** | Application startup | DI configuration |
| **ApplicationDbContext.cs** | Database config | DbSets, relationships |
| **ClassService.cs** | Class business logic | CRUD operations |
| **StudentService.cs** | Student business logic | CRUD + validation |
| **ClassesController.cs** | Class API endpoints | GET, POST routes |
| **StudentsController.cs** | Student API endpoints | GET, POST, PUT, DELETE |
| **ClassRepository.cs** | Class data access | Query logic |
| **StudentRepository.cs** | Student data access | Query logic |

---

## 🔌 API Endpoints Quick Reference

### Classes
```
GET    /api/classes           → Get all classes
GET    /api/classes/{id}      → Get class by ID
POST   /api/classes           → Create class
```

### Students
```
GET    /api/students          → Get all students
GET    /api/students/{id}     → Get student by ID
POST   /api/students          → Create student
PUT    /api/students/{id}     → Update student
DELETE /api/students/{id}     → Delete student
```

---

## 📊 Database Schema Quick View

### Classes Table
```
Id (int, PK)
Name (varchar)
Description (varchar)
↓
Students (Navigation)
```

### Students Table
```
Id (int, PK)
FullName (varchar)
Email (varchar)
DateOfBirth (date)
ClassId (int, FK)
↓
Class (Navigation)
```

---

## 🏗️ Architecture in One Diagram

```
HTTP Request
    ↓
  Controller (REST endpoints)
    ↓ injects
  Service (Business logic)
    ↓ injects
  Repository (Data access)
    ↓ uses
  DbContext (EF Core)
    ↓ connects to
  SQL Server Database
```

**Key Rule:** Controller → Service → Repository → DbContext

---

## 💾 Seed Data Included

**Classes:**
- Class 10A (Advanced Mathematics)
- Class 10B (Science)

**Students:**
- Nguyễn Văn A → Class 10A
- Trần Thị B → Class 10A
- Lê Văn C → Class 10B

---

## 🧪 Test Single Endpoint with Curl

```bash
# Get all classes
curl -X GET "https://localhost:7001/api/classes" --insecure

# Create class
curl -X POST "https://localhost:7001/api/classes" ^
  -H "Content-Type: application/json" ^
  -d "{\"name\": \"Test Class\", \"description\": \"Test\"}" ^
  --insecure

# Get student by ID
curl -X GET "https://localhost:7001/api/students/1" --insecure
```

---

## 📁 Project Folder Location

```
c:\Users\hoang\Downloads\fontend&backend\buoi 3 17-1-2026\StudentManagement
```

---

## 📚 Documentation Files

| File | Content |
|------|---------|
| **README.md** | Complete project documentation |
| **SETUP_GUIDE.md** | Step-by-step setup instructions |
| **PROJECT_STRUCTURE.md** | Architecture overview |
| **API_TESTING.md** | Testing examples |
| **SUBMISSION_SUMMARY.md** | Project summary |
| **FILE_LISTING.md** | Detailed file descriptions |
| **QUICK_REFERENCE.md** | This file |

---

## 🔧 Common Commands

```bash
# Restore packages
dotnet restore

# Clean build
dotnet clean

# Build project
dotnet build

# Create database
dotnet ef database update

# Create migration
dotnet ef migrations add <MigrationName>

# View database
# Use SQL Server Management Studio or
# View in: (localdb)\mssqllocaldb → StudentManagementDb

# Stop project
Ctrl + C
```

---

## 🐛 Quick Troubleshooting

| Problem | Solution |
|---------|----------|
| Port 7001 in use | `taskkill /PID <pid> /F` or change port in launchSettings.json |
| Database not found | Run `dotnet ef database update` |
| Packages not installed | Run `dotnet restore` |
| EF CLI not found | Run `dotnet tool install --global dotnet-ef` |
| SSL certificate error | Run `dotnet dev-certs https --trust` |

---

## ✅ Verification Steps

1. **Project runs:**
   ```bash
   dotnet run
   ```
   Expected: "Now listening on: https://localhost:7001"

2. **Swagger UI loads:**
   ```
   https://localhost:7001/swagger
   ```
   Expected: Shows all API endpoints

3. **Database has seed data:**
   ```bash
   curl https://localhost:7001/api/classes --insecure
   ```
   Expected: Returns 2 classes

4. **Can create student:**
   ```bash
   # Use Postman or curl to POST to /api/students
   ```
   Expected: Returns 201 Created

---

## 🎯 What's Implemented

✅ **Architecture:** Layered (Controller → Service → Repository → DbContext)
✅ **Models:** Class and Student entities
✅ **Database:** Two related tables with seed data
✅ **APIs:** 8 RESTful endpoints (GET, POST, PUT, DELETE)
✅ **Services:** Business logic layer
✅ **Repositories:** Data access layer
✅ **Documentation:** 6 comprehensive guides
✅ **Testing:** Postman collection with 8 requests
✅ **Configuration:** appsettings and Program.cs
✅ **Error Handling:** Try-catch in all layers

---

## 📞 Getting Help

1. **Setup issues?** → See SETUP_GUIDE.md
2. **Architecture questions?** → See PROJECT_STRUCTURE.md
3. **API testing?** → See API_TESTING.md
4. **General info?** → See README.md
5. **File details?** → See FILE_LISTING.md

---

## 🎓 Next Steps After Setup

1. ✅ Run `dotnet run`
2. ✅ Open Swagger UI at `https://localhost:7001/swagger`
3. ✅ Test a GET request for classes
4. ✅ Test a POST request to create a student
5. ✅ Import Postman collection for more tests
6. ✅ Explore the code structure
7. ✅ Modify and extend as needed

---

## 💡 Pro Tips

- Use Swagger UI for quick API testing without Postman
- Check database directly using SQL Server Management Studio
- Read comments in code for detailed explanations
- All async methods use `async/await`
- All layers properly separated
- No DbContext access from Controllers

---

## 🎉 Ready to Go!

Everything is set up and ready to run. Just follow the **5-minute quickstart** above!

---

*Last Updated: January 17, 2026*
*Status: ✅ Complete and Ready*
