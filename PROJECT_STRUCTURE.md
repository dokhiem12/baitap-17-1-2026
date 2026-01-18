# 📊 Project Structure Overview

## Directory Tree

```
StudentManagement/
│
├── 📂 Controllers/                 # Presentation Layer
│   ├── ClassesController.cs        # Class endpoints
│   └── StudentsController.cs       # Student endpoints
│
├── 📂 Services/                    # Application/Business Layer
│   ├── ClassService.cs             # Class business logic
│   └── StudentService.cs           # Student business logic
│
├── 📂 Repositories/                # Infrastructure/Data Access Layer
│   ├── Repository.cs               # Generic repository base class
│   ├── ClassRepository.cs          # Class data access
│   └── StudentRepository.cs        # Student data access
│
├── 📂 Data/                        # Database Layer (EF Core)
│   └── ApplicationDbContext.cs     # DbContext with relationships
│
├── 📂 Models/                      # Entity Models
│   ├── Class.cs                    # Class entity
│   └── Student.cs                  # Student entity
│
├── 📂 DTOs/                        # Data Transfer Objects
│   ├── ClassDto.cs                 # Class DTOs
│   └── StudentDto.cs               # Student DTOs
│
├── 📂 Properties/
│   └── launchSettings.json         # Launch configuration
│
├── 📄 Program.cs                   # Startup & DI configuration
├── 📄 appsettings.json            # App configuration
├── 📄 appsettings.Development.json # Dev configuration
├── 📄 StudentManagement.csproj    # Project file
├── 📄 .gitignore                  # Git ignore rules
├── 📄 README.md                   # Project documentation
├── 📄 SETUP_GUIDE.md              # Detailed setup guide
└── 📄 StudentManagement.postman_collection.json # Postman tests

```

## Class Dependencies

```
Presentation Layer (Controllers)
    ↓ injects
Application Layer (Services)
    ↓ injects
Infrastructure Layer (Repositories)
    ↓ uses
Data Access Layer (DbContext)
    ↓ connects to
SQL Server Database
```

## Data Flow

### GET /api/students Request Flow:
```
HTTP GET Request (Postman)
    ↓
StudentsController.GetAllStudents()
    ↓
StudentsController injects IStudentService
    ↓
StudentService.GetAllStudentsAsync()
    ↓
StudentService injects IStudentRepository
    ↓
StudentRepository.GetAllAsync()
    ↓
Repository<T> uses _context.Set<Student>
    ↓
DbContext executes database query
    ↓
SQL Server returns Student records
    ↓
Repository returns List<Student>
    ↓
StudentService maps to List<StudentDto>
    ↓
Controller returns HTTP 200 OK with JSON
    ↓
Postman displays response
```

### POST /api/students Request Flow:
```
HTTP POST Request with JSON body
    ↓
StudentsController.CreateStudent(CreateStudentDto)
    ↓
StudentService.CreateStudentAsync(CreateStudentDto)
    ↓
StudentService validates ClassId exists
    ↓
StudentService creates new Student entity
    ↓
StudentRepository.AddAsync(student)
    ↓
DbContext.Students.AddAsync()
    ↓
StudentRepository.SaveAsync()
    ↓
DbContext.SaveChangesAsync()
    ↓
SQL Server inserts record
    ↓
StudentService maps to StudentDto
    ↓
Controller returns HTTP 201 Created with location header
    ↓
Postman displays response with new student data
```

## Responsibility of Each Layer

### Controllers (Presentation)
```csharp
- Receive HTTP requests
- Validate ModelState
- Call appropriate Service methods
- Return HTTP responses (200, 201, 400, 404, etc.)
- Handle routing
✗ NEVER directly access DbContext
✗ NEVER query database directly
```

### Services (Business Logic)
```csharp
- Implement business rules
- Validate input data
- Check foreign key constraints
- Transform data between DTOs and Entities
- Coordinate between Controller and Repository
- Handle application-level exceptions
✗ NOT for HTTP handling
✗ NOT for database queries (use Repository)
```

### Repositories (Data Access)
```csharp
- CRUD operations (Create, Read, Update, Delete)
- Database queries using DbContext
- Save changes to database
- Query optimization
✗ NOT for business logic
✗ NOT for HTTP handling
✗ NOT for data validation (Service responsibility)
```

### DbContext (Data Layer)
```csharp
- Define database tables (DbSets)
- Configure relationships
- Configure constraints
- Manage database migrations
✗ NEVER accessed directly from Controllers
✗ Used ONLY through Repositories
```

## Key Design Patterns

### 1. Repository Pattern
```csharp
// Separates data access logic from business logic
// Allows easy testing with mock repositories
public interface IStudentRepository : IRepository<Student>
{
    Task<Student> GetStudentWithClassAsync(int id);
}

public class StudentRepository : Repository<Student>, IStudentRepository
{
    // Implementation
}
```

### 2. Dependency Injection
```csharp
// Program.cs
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

// StudentsController.cs
public StudentsController(IStudentService studentService)
{
    _studentService = studentService; // Injected by DI Container
}
```

### 3. DTO Pattern
```csharp
// Separate DTOs for different operations
public class CreateStudentDto { } // For POST requests
public class UpdateStudentDto { } // For PUT requests
public class StudentDto { }        // For responses
```

### 4. Generic Repository
```csharp
// Base class with common CRUD operations
public class Repository<T> : IRepository<T> where T : class
{
    public async Task<IEnumerable<T>> GetAllAsync() { }
    public async Task<T> GetByIdAsync(int id) { }
    public async Task AddAsync(T entity) { }
    // etc...
}

// Inheritance
public class StudentRepository : Repository<Student> { }
```

## Integration Points

### Database Connection String
**Location:** `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=StudentManagementDb;Trusted_Connection=true;"
  }
}
```

### Dependency Injection Configuration
**Location:** `Program.cs`
```csharp
// Register DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Repositories
builder.Services.AddScoped<IClassRepository, ClassRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

// Register Services
builder.Services.AddScoped<IClassService, ClassService>();
builder.Services.AddScoped<IStudentService, StudentService>();
```

## API Route Mapping

```
Base URL: https://localhost:7001

/api/classes
    ├── GET    /api/classes              → GetAllClasses()
    ├── GET    /api/classes/{id}         → GetClassById(id)
    └── POST   /api/classes              → CreateClass(dto)

/api/students
    ├── GET    /api/students             → GetAllStudents()
    ├── GET    /api/students/{id}        → GetStudentById(id)
    ├── POST   /api/students             → CreateStudent(dto)
    ├── PUT    /api/students/{id}        → UpdateStudent(id, dto)
    └── DELETE /api/students/{id}        → DeleteStudent(id)
```

## Database Relationships

```
Classes (1) ─────────────── (Many) Students
   │                             │
   ├─ Id (PK)                    ├─ Id (PK)
   ├─ Name                       ├─ FullName
   └─ Description                ├─ Email
                                 ├─ DateOfBirth
                                 └─ ClassId (FK → Classes.Id)
                                    ON DELETE CASCADE

Navigation Properties:
  Class.Students (Collection)
  Student.Class (Single Reference)
```

---

**This structure ensures clean separation of concerns and maintainability!**
