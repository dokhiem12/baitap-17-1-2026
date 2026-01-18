# 🧪 API Testing Examples

## cURL Commands for Testing

### Classes API

#### 1. Get All Classes
```bash
curl -X GET "https://localhost:7001/api/classes" \
  -H "accept: application/json" \
  --insecure
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "name": "Class 10A",
    "description": "Advanced Mathematics Class"
  },
  {
    "id": 2,
    "name": "Class 10B",
    "description": "Science Class"
  }
]
```

---

#### 2. Get Class by ID
```bash
curl -X GET "https://localhost:7001/api/classes/1" \
  -H "accept: application/json" \
  --insecure
```

**Response (200 OK):**
```json
{
  "id": 1,
  "name": "Class 10A",
  "description": "Advanced Mathematics Class"
}
```

**Response (404 Not Found):**
```json
{
  "message": "Class not found"
}
```

---

#### 3. Create Class
```bash
curl -X POST "https://localhost:7001/api/classes" \
  -H "Content-Type: application/json" \
  -d "{\"name\": \"Class 10D\", \"description\": \"Physical Education Class\"}" \
  --insecure
```

**Request Body:**
```json
{
  "name": "Class 10D",
  "description": "Physical Education Class"
}
```

**Response (201 Created):**
```json
{
  "id": 3,
  "name": "Class 10D",
  "description": "Physical Education Class"
}
```

**Response Header:**
```
Location: https://localhost:7001/api/classes/3
```

---

### Students API

#### 1. Get All Students
```bash
curl -X GET "https://localhost:7001/api/students" \
  -H "accept: application/json" \
  --insecure
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "fullName": "Nguyễn Văn A",
    "email": "nguyena@example.com",
    "dateOfBirth": "2005-03-15T00:00:00",
    "classId": 1,
    "className": "Class 10A"
  },
  {
    "id": 2,
    "fullName": "Trần Thị B",
    "email": "tranb@example.com",
    "dateOfBirth": "2005-06-20T00:00:00",
    "classId": 1,
    "className": "Class 10A"
  },
  {
    "id": 3,
    "fullName": "Lê Văn C",
    "email": "levc@example.com",
    "dateOfBirth": "2005-09-10T00:00:00",
    "classId": 2,
    "className": "Class 10B"
  }
]
```

---

#### 2. Get Student by ID
```bash
curl -X GET "https://localhost:7001/api/students/1" \
  -H "accept: application/json" \
  --insecure
```

**Response (200 OK):**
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

**Response (404 Not Found):**
```json
{
  "message": "Student not found"
}
```

---

#### 3. Create Student
```bash
curl -X POST "https://localhost:7001/api/students" \
  -H "Content-Type: application/json" \
  -d "{\"fullName\": \"Phạm Văn E\", \"email\": \"phame@example.com\", \"dateOfBirth\": \"2005-12-05\", \"classId\": 1}" \
  --insecure
```

**Request Body:**
```json
{
  "fullName": "Phạm Văn E",
  "email": "phame@example.com",
  "dateOfBirth": "2005-12-05",
  "classId": 1
}
```

**Response (201 Created):**
```json
{
  "id": 4,
  "fullName": "Phạm Văn E",
  "email": "phame@example.com",
  "dateOfBirth": "2005-12-05T00:00:00",
  "classId": 1,
  "className": "Class 10A"
}
```

**Response (400 Bad Request - Invalid Class):**
```json
{
  "message": "Class not found"
}
```

---

#### 4. Update Student
```bash
curl -X PUT "https://localhost:7001/api/students/1" \
  -H "Content-Type: application/json" \
  -d "{\"fullName\": \"Nguyễn Văn A Updated\", \"email\": \"nguyena.updated@example.com\", \"dateOfBirth\": \"2005-03-15\", \"classId\": 2}" \
  --insecure
```

**Request Body:**
```json
{
  "fullName": "Nguyễn Văn A Updated",
  "email": "nguyena.updated@example.com",
  "dateOfBirth": "2005-03-15",
  "classId": 2
}
```

**Response (200 OK):**
```json
{
  "id": 1,
  "fullName": "Nguyễn Văn A Updated",
  "email": "nguyena.updated@example.com",
  "dateOfBirth": "2005-03-15T00:00:00",
  "classId": 2,
  "className": "Class 10B"
}
```

**Response (404 Not Found):**
```json
{
  "message": "Student not found"
}
```

---

#### 5. Delete Student
```bash
curl -X DELETE "https://localhost:7001/api/students/1" \
  --insecure
```

**Response (200 OK):**
```json
{
  "message": "Student deleted successfully"
}
```

**Response (404 Not Found):**
```json
{
  "message": "Student not found"
}
```

---

## Postman Usage

### How to Import Collection

1. **Download Postman** from https://www.postman.com/downloads
2. **Open Postman** → Click **Import** button (top-left)
3. **Select file:** `StudentManagement.postman_collection.json`
4. **Confirm Import** → Collections now available in left sidebar

### How to Use Collection

1. **Expand Collections** in left sidebar
2. **Select endpoint** (e.g., "Get All Students")
3. **Click Send** button
4. **View response** in bottom panel

### Setting Variables (Optional)

**Postman Environment Variables for Base URL:**

1. Click **Environments** (left sidebar)
2. Click **Create New**
3. Add variable:
   ```
   Name: base_url
   Type: default
   Initial Value: https://localhost:7001
   Current Value: https://localhost:7001
   ```
4. Use in requests: `{{base_url}}/api/students`

---

## PowerShell Testing Commands

### Classes API

```powershell
# 1. Get all classes
$Response = Invoke-RestMethod -Uri "https://localhost:7001/api/classes" `
  -Method GET `
  -SkipCertificateCheck
$Response | ConvertTo-Json | Write-Host

# 2. Create class
$Body = @{
    name = "Class 10E"
    description = "Test Class"
} | ConvertTo-Json

$Response = Invoke-RestMethod -Uri "https://localhost:7001/api/classes" `
  -Method POST `
  -ContentType "application/json" `
  -Body $Body `
  -SkipCertificateCheck
$Response | ConvertTo-Json | Write-Host
```

### Students API

```powershell
# 1. Get all students
$Response = Invoke-RestMethod -Uri "https://localhost:7001/api/students" `
  -Method GET `
  -SkipCertificateCheck
$Response | ConvertTo-Json | Write-Host

# 2. Create student
$Body = @{
    fullName = "Hoàng Văn Test"
    email = "hoang@example.com"
    dateOfBirth = "2005-01-15"
    classId = 1
} | ConvertTo-Json

$Response = Invoke-RestMethod -Uri "https://localhost:7001/api/students" `
  -Method POST `
  -ContentType "application/json" `
  -Body $Body `
  -SkipCertificateCheck
$Response | ConvertTo-Json | Write-Host

# 3. Update student
$Body = @{
    fullName = "Hoàng Văn Test Updated"
    email = "hoang.updated@example.com"
    dateOfBirth = "2005-01-15"
    classId = 2
} | ConvertTo-Json

$Response = Invoke-RestMethod -Uri "https://localhost:7001/api/students/1" `
  -Method PUT `
  -ContentType "application/json" `
  -Body $Body `
  -SkipCertificateCheck
$Response | ConvertTo-Json | Write-Host

# 4. Delete student
$Response = Invoke-RestMethod -Uri "https://localhost:7001/api/students/1" `
  -Method DELETE `
  -SkipCertificateCheck
$Response | ConvertTo-Json | Write-Host
```

---

## HTTP Status Codes Reference

| Code | Status | Meaning |
|------|--------|---------|
| 200 | OK | Request successful |
| 201 | Created | Resource created successfully |
| 400 | Bad Request | Invalid request data or business logic error |
| 404 | Not Found | Resource not found |
| 500 | Internal Server Error | Server error |

---

## Common Test Scenarios

### Test 1: Create Full Workflow
```
1. GET /api/classes → See existing classes
2. POST /api/students → Create new student in class 1
3. GET /api/students/4 → Verify student created
4. PUT /api/students/4 → Update student info
5. GET /api/students/4 → Verify update
6. DELETE /api/students/4 → Delete student
7. GET /api/students/4 → Verify deleted (404)
```

### Test 2: Error Handling
```
1. GET /api/students/999 → Should return 404
2. POST /api/students with classId=999 → Should return 400 (Class not found)
3. POST /api/classes with empty name → Should return 400 (Validation error)
```

### Test 3: Data Integrity
```
1. Create student in Class 10A
2. Delete Class 10A
3. Verify student is also deleted (CASCADE DELETE)
```

---

## Tips for Testing

1. **Always use HTTPS** for localhost testing (--insecure flag in curl)
2. **Check response headers** for Location and Content-Type
3. **Validate data** matches what you sent
4. **Test error cases** (invalid IDs, missing fields)
5. **Use Postman Collection** for easier testing workflow
6. **Save test results** for documentation

---

**Happy Testing! 🎉**
