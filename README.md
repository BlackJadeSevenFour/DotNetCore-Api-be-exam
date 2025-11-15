# Exam Management API

A comprehensive Exam/Question management API built with ASP.NET Core and MongoDB.

## Features

- **RESTful Design**: Follows REST principles with proper HTTP methods and status codes
- **Full CRUD Operations**: Create, Read, Update, Delete operations
- **Repository Pattern**: Clean separation of concerns with repository and service layers
- **DTOs**: Data Transfer Objects for secure data transfer
- **AutoMapper**: Automatic object mapping between entities and DTOs
- **FluentValidation**: Comprehensive input validation
- **MongoDB**: NoSQL database with automatic running number management
- **Swagger/OpenAPI**: Interactive API documentation
- **Global Exception Handling**: Centralized error handling middleware
- **CORS Support**: Cross-Origin Resource Sharing configuration

## API Endpoints

### Exams

| Method | Endpoint | Description | Parameters |
|--------|----------|-------------|------------|
| GET | `/api/exams` | Get all exams | None |
| GET | `/api/exams/{id}` | Get exam by ID | `id` (ObjectId) |
| GET | `/api/exams/number/{number}` | Get exam by number | `number` (int) |
| POST | `/api/exams` | Create new exam | Exam data in body |
| PUT | `/api/exams/{id}` | Update exam | `id` (ObjectId), Exam data in body |
| DELETE | `/api/exams/{id}` | Delete exam by ID | `id` (ObjectId) |
| DELETE | `/api/exams/number/{number}` | Delete exam by number (auto-reorder) | `number` (int) |
| GET | `/api/exams/count/total` | Get exam count | None |

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- MongoDB
- Visual Studio 2022 or VS Code

### Installation

1. Clone or download the project
2. Navigate to the project directory
3. Restore dependencies:
   ```bash
   dotnet restore
   ```
4. Run the application:
   ```bash
   dotnet run
   ```

### Running the API

The API will start on `https://localhost:7000` and `http://localhost:5000`.

#### Swagger UI
Open your browser and navigate to:
- `https://localhost:7000` (for HTTPS)
- `http://localhost:5000` (for HTTP)

This will open the Swagger UI where you can explore and test all API endpoints.


