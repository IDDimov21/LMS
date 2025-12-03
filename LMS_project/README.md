# Learning Management System (LMS)

A complete C# ASP.NET Core 8 Web Application that works like a simplified Moodle for teachers and students.

## Project Structure

### LMS.sln
The main solution file containing four projects:

- **LMS.PLL** (Presentation Layer) - ASP.NET Core Web App (MVC)
- **LMS.BLL** (Business Logic Layer) - Business logic and services
- **LMS.DAL** (Data Access Layer) - Data repositories and JSON file storage
- **LMS.Models** (Entities/Shared Library) - Entity classes shared across layers

## Features

### Authentication & Roles
- Login and Registration pages
- Role-based authorization (Teacher vs. Student)
- Secure password storage using BCrypt

### Teacher Features
- Create and manage courses (with unique course keys)
- Upload PDF or text materials
- Add assignments/exercises
- Grade student submissions
- View enrolled students and their performance

### Student Features
- Join courses using course keys
- View all enrolled courses on Dashboard
- Access uploaded materials
- Submit assignments
- View grades and progress per course

### Dashboard
- **Teachers**: Overview of all their courses, students, and pending submissions
- **Students**: List of enrolled courses, grades, and progress tracking

## Technical Stack

- **Language**: C# (.NET 8)
- **Framework**: ASP.NET Core MVC
- **UI**: Razor Views with Bootstrap
- **Storage**: JSON files (users.json, courses.json, etc.)
- **Authentication**: Custom authentication with BCrypt password hashing
- **Dependency Injection**: Built-in .NET Core DI container

## Getting Started

### Prerequisites
- .NET 8 SDK
- JetBrains Rider (or Visual Studio)

### Running the Application

1. Open `LMS.sln` in JetBrains Rider
2. Restore NuGet packages
3. Set `LMS.PLL` as the startup project
4. Run the application (F5)

The application will start and create necessary JSON data files automatically.

### Sample Data
The application will create sample users and data for testing:

**Teacher Account:**
- Email: teacher@lms.com
- Password: Teacher123!

**Student Account:**
- Email: student@lms.com  
- Password: Student123!

## Architecture

### Data Access Layer (DAL)
- JSON-based repositories for data persistence
- Generic repository pattern
- Automatic file creation and management

### Business Logic Layer (BLL)
- Service classes for business logic
- User authentication and authorization
- Course and enrollment management
- Assignment and submission handling

### Presentation Layer (PLL)
- MVC controllers for different user roles
- Razor views with Bootstrap styling
- Role-based navigation and authorization filters

## Key Classes

### Models
- `User`: User information and roles
- `Course`: Course details and metadata
- `Enrollment`: Student-course relationships
- `Material`: Course materials and files
- `Assignment`: Assignments and due dates
- `Submission`: Student assignment submissions

### Services
- `AuthService`: Authentication and user management
- `CourseService`: Course creation and management
- `EnrollmentService`: Student enrollment handling
- `MaterialService`: File and material management
- `AssignmentService`: Assignment management
- `SubmissionService`: Submission and grading

## Security Features
- Password hashing using BCrypt
- Session-based authentication
- Role-based authorization filters
- Input validation on all forms

## Future Enhancements
- File upload functionality for course materials
- Email notifications
- Advanced grading features
- API endpoints for mobile applications
- Migration to Entity Framework Core with SQL Server

## License
This project is for educational purposes.