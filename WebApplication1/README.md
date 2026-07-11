# EduSystem.CleanApi 🎓🛡️

[![.NET 10.0](https://img.shields.io/badge/.NET-10.0-blue.svg)](https://dotnet.microsoft.com/download)
[![Architecture: Clean](https://img.shields.io/badge/Architecture-Clean-brightgreen.svg)]()
[![Database: SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red.svg)]()
[![Auth: JWT + Identity](https://img.shields.io/badge/Auth-JWT%20%2B%20Identity-orange.svg)]()

A clean architecture, production-ready ASP.NET Core 10.0 Web API for managing an educational portal. It integrates **ASP.NET Core Identity** for authentication and authorization, utilizing decoupled service and data access layers.

---

## 🏛️ Architecture Overview

The system is built following **SOLID design principles** and a clean, layered architectural pattern:

```mermaid
graph TD
    Controllers[API Controllers] --> Services[Service Interfaces / DTOs]
    Services --> UoW[Unit of Work / Repositories]
    UoW --> EFContext[Entity Framework Core DbContext]
    EFContext --> SQL[SQL Server]
```

- **API Layer**: Controllers handle incoming requests and map them to DTOs. They depend *only* on service interfaces.
- **Service Layer**: Decouples business logic from data access. Performs DTO transformations and utilizes FluentValidation rules.
- **Repository / Infrastructure Layer**: Implements a generic repository pattern and a Unit of Work to manage transaction scopes.

---

## 🛠️ Technology Stack

- **Core Framework**: .NET 10.0
- **Data Access**: Entity Framework Core 10.0
- **Database**: Microsoft SQL Server
- **Identity & Auth**: ASP.NET Core Identity + JWT Bearer Tokens
- **Object Mapping**: AutoMapper
- **Request Validation**: FluentValidation (Auto-Validation enabled)
- **Logging**: Serilog (Console & Rolling daily files)
- **API Documentation**: Swagger / Swashbuckle UI

---

## 📁 Folder Structure

```
WebApplication1/
│
├── Configuration/          # AppSettings & custom configurations
├── Controllers/            # API endpoints (Auth, Students, Instructors, Courses, etc.)
├── DTOs/                   # Request & Response DTOs per business entity
│   ├── Auth/
│   ├── Course/
│   ├── Department/
│   └── ...
├── Extensions/             # Dependency Injection & Middleware extension configurations
├── Mapping/                # AutoMapper profile definitions
├── Middleware/             # Global Exception Handling Middleware
├── Models/                 # Database entities (AppUser, Student, Course, etc.) & DbContext
├── Repositories/           # Generic Repository & Unit of Work implementations
├── Services/               # Decoupled business logic service layers
└── Validation/             # FluentValidation rule definitions
```

---

## 🔑 Seeding & Default Credentials

The database is automatically seeded with default Identity roles and a default Administrator account during initial migration setup:

- **Seeded Roles**: `admin`, `student`, `instructor`
- **Default Admin Username**: `admin`
- **Default Admin Password**: `AdminPassword123!`

---

## 🚀 Getting Started

### 1. Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server LocalDB or Local Express instance

### 2. Connection Settings
Configure your environment variables (or `.env` file) in the project root:
```env
DATA_BASE_CONNECTION_STRNIG=Server=(localdb)\mssqllocaldb;Database=JwtWithIdentity;Trusted_Connection=True;MultipleActiveResultSets=true
JWT_SECRET=your_super_secret_jwt_key_with_at_least_32_characters
```

### 3. Update Database
Apply the database migrations to create the tables:
```bash
dotnet ef database update
```

### 4. Run the Application
Start the development server:
```bash
dotnet run
```

Access Swagger UI at:  
👉 **`https://localhost:7132/swagger/index.html`**

---

## 📡 API Endpoints Summary

### Authentication & Registration
- `POST /api/Auth/register` - Registers a new Student record.
- `POST /api/Auth/register-instructor` - Registers an Instructor (Admin only).
- `POST /api/Auth/login` - Authenticates a user and returns a JWT token.

### Student Management
- `GET /api/Students` - Retrieves list of students (Admin/Instructor).
- `GET /api/Students/{id}` - Retrieves individual student details.
- `PUT /api/Students/{id}` - Updates a student's profile (Authorized user/Admin).
- `POST /api/Students/{id}/enroll` - Enrolls a student in a Course (Student/Admin).

### Instructor & Grading
- `GET /api/Instructors` - Retrieves list of instructors.
- `POST /api/Instructors/{id}/grade` - Instructors assign/update course grades.

### Course Catalog
- `GET /api/Courses` - Retrieves all courses.
- `GET /api/Courses/top/{count}` - Retrieves top-performing courses by student enrollment size.
