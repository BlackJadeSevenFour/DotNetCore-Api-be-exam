# Exam API Implementation Guide

## ภาพรวม
บริการ API ใหม่สำหรับจัดการข้อสอบ (Exams) พร้อมระบบ MongoDB ที่มีการจัดเรียง Running Number อัตโนมัติ

## โครงสร้างข้อมูล

### Exam Model
```csharp
{
  "id": "MongoDB ObjectId",
  "number": 1,
  "question": "ข้อคำถาม",
  "option1": "ตัวเลือก 1",
  "option2": "ตัวเลือก 2",
  "option3": "ตัวเลือก 3",
  "option4": "ตัวเลือก 4",
  "createdAt": "ISO DateTime",
  "updatedAt": "ISO DateTime"
}
```

## API Endpoints

### 1. Get All Exams
- **GET** `/api/exams`
- **ตัวอย่าง Response:**
```json
[
  {
    "id": "507f1f77bcf86cd799439011",
    "number": 1,
    "question": "What is the output of 2 + 2 * 3?",
    "option1": "8",
    "option2": "12",
    "option3": "10",
    "option4": "6",
    "createdAt": "2025-11-15T10:30:00Z",
    "updatedAt": "2025-11-15T10:30:00Z"
  }
]
```

### 2. Get Exam by ID
- **GET** `/api/exams/{id}`
- **Parameters:** `id` (MongoDB ObjectId)

### 3. Get Exam by Number
- **GET** `/api/exams/number/{number}`
- **Parameters:** `number` (integer)

### 4. Create New Exam (IT-08-2)
- **POST** `/api/exams`
- **Request Body:**
```json
{
  "question": "ข้อคำถาม",
  "option1": "ตัวเลือก 1",
  "option2": "ตัวเลือก 2",
  "option3": "ตัวเลือก 3",
  "option4": "ตัวเลือก 4"
}
```
- **ระบบจะกำหนด Running Number อัตโนมัติ**

### 5. Update Exam
- **PUT** `/api/exams/{id}`
- **Request Body:** เดียวกับ Create

### 6. Delete Exam by ID
- **DELETE** `/api/exams/{id}`
- **หลังลบ System จะทำการ Reorder Running Number อัตโนมัติ**

### 7. Delete Exam by Number (IT-08-1 Delete Button)
- **DELETE** `/api/exams/number/{number}`
- **ตัวอย่าง:** ลบข้อสอบ 2 → ข้อ 3 จะกลายเป็นข้อ 2 (Reorder)

### 8. Get Exam Count
- **GET** `/api/exams/count/total`
- **Response:** `10`

## Features

### ✅ Running Number Management
- ✓ Auto-increment เมื่อสร้างข้อสอบใหม่
- ✓ Auto-reorder เมื่อลบข้อสอบ
- ✓ ตัวอย่าง: มี 1, 2, 3 → ลบ 2 → เหลือ 1, 2 (ข้อ 3 ถูกเปลี่ยนเป็น 2)

### ✅ Data Validation
- Question: Required, Max 500 characters
- Options (1-4): Required, Max 200 characters each

### ✅ MongoDB Integration
- Collection: `exams`
- ObjectId ใช้เป็น Primary Key
- Indexed สำหรับ performance

### ✅ Auto-seeding
- Database จะ seed ด้วยข้อสอบ 10 ข้อตัวอย่างในครั้งแรก

## Dependency Injection (Program.cs)

```csharp
// Repository
builder.Services.AddScoped<IExamRepository, MongoExamRepository>();

// Service
builder.Services.AddScoped<IExamService, MongoExamService>();

// Validators
builder.Services.AddScoped<IValidator<CreateExamDto>, CreateExamDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateExamDto>, UpdateExamDtoValidator>();
```

## Database Collections

### MongoDB Collections
- `exams` - ข้อสอบ (ใหม่)

## Files Created/Modified

### New Files
- `Models/Exam.cs` - Entity model
- `Dtos/ExamDto.cs` - DTO classes (Exam, CreateExam, UpdateExam)
- `Repositories/Interfaces/IExamRepository.cs` - Repository interface
- `Repositories/MongoExamRepository.cs` - Repository implementation
- `Services/Interfaces/IExamService.cs` - Service interface
- `Services/MongoExamService.cs` - Service implementation
- `Controllers/ExamsController.cs` - API controller
- `Validators/CreateExamDtoValidator.cs` - Validator
- `Validators/UpdateExamDtoValidator.cs` - Validator

### Modified Files
- `Data/MongoDbContext.cs` - เพิ่ม Exams collection
- `Mapping/AutoMapperProfile.cs` - เพิ่ม Exam mappings
- `Data/MongoDbSeeder.cs` - เพิ่มฟังก์ชัน GenerateMockExams
- `Program.cs` - เพิ่ม DI registrations

## Frontend Integration (IT-08-1 & IT-08-2)

### IT-08-1 (Display Exams)
```javascript
// Get all exams
GET /api/exams

// Delete exam by number
DELETE /api/exams/number/{number}
```

### IT-08-2 (Add Exam)
```javascript
// Create new exam
POST /api/exams
{
  "question": "...",
  "option1": "...",
  "option2": "...",
  "option3": "...",
  "option4": "..."
}
```

## Testing with Swagger

เข้าไปที่ `http://localhost:xxxx/swagger` เพื่อทดสอบ API endpoints

## Summary
✅ สร้าง Exam API ทั้งหมดพร้อม MongoDB
✅ Auto Running Number Management  
✅ Full CRUD Operations
✅ Input Validation
✅ Auto-seeding ข้อมูล 10 ข้อ
✅ พร้อมสำหรับ Frontend Integration
