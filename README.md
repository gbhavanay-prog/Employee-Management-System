# Employee Management System

## Project Overview

A full-stack Employee Management System developed using ASP.NET Core Web API, Entity Framework Core, SQL Server, and JavaScript.

This project demonstrates practical experience in backend development, RESTful API design, database integration, frontend development, and version control.

## Technologies Used

### Backend

- C#
- ASP.NET Core Web API
- Entity Framework Core
- LINQ
- REST APIs

### Frontend

- HTML5
- CSS3
- JavaScript
- Fetch API

### Database

- Microsoft SQL Server

### Development Tools

- Visual Studio
- Visual Studio Code
- Swagger
- Git and GitHub

## Implemented Features

- Add, view, update, and delete employees
- Employee data validation
- Duplicate email validation
- Employee management dashboard
- Active and inactive employee statistics
- Department-based filtering
- Status-based filtering
- Employee search functionality
- Server-side pagination
- Server-side sorting
- REST API integration
- Asynchronous database operations
- Dynamic frontend updates

## Project Architecture

Frontend (HTML, CSS, JavaScript)
|
v
ASP.NET Core Web API
|
v
Service Layer
|
v
Entity Framework Core
|
v
SQL Server Database

## Project Structure

- EmployeeManagement.API
  - Controllers
  - Models
  - DTOs
  - Services
  - Migrations

- EmployeeManagement.Frontend
  - index.html
  - employee.js
  - CSS

## Learning Objectives

- Build full-stack applications using .NET
- Understand RESTful API development
- Implement database operations using Entity Framework Core
- Apply separation of concerns
- Improve debugging and problem-solving skills
- Understand Git and GitHub version control

## Upcoming Enhancements

- Global exception handling
- Structured logging
- JWT authentication
- Role-based authorization
- Unit testing
- Azure cloud deployment

## Project Status

Currently under active development with continuous improvements and additional features.

## Developer

**Bhavana Yadav Gaddam**

Master's in Information Technology Student

Passionate about .NET development, backend engineering, cloud technologies, and building scalable applications.

## GitHub: https://github.com/gbhavanay-prog

## Application Screenshots

### Employee Dashboard

![Employee Dashboard](screenshots/dashboard.png)

### Add Employee

![Add Employee](screenshots/add-employee.png)

### Edit Employee

![Edit Employee](screenshots/edit-employee.png)

### Search and Filter

![Search and Filter](screenshots/search-filter.png)

### Swagger API Documentation

![Swagger API](screenshots/swagger-api.png)

---

## Authentication and Security

- JWT-based authentication
- Role-based authorization (Admin and User)
- Secure password hashing using ASP.NET Core Identity PasswordHasher
- Access token expiration and automatic renewal
- Refresh token rotation and revocation
- SHA-256 refresh token hashing
- Secure, HttpOnly and SameSite cookies
- CSRF protection
- Secure logout and session management

## Automated API Testing with Postman

The project includes an automated Postman collection for validating API functionality, authentication and authorization.

### Test Coverage

- Employee CRUD operations
- Admin and regular user authentication
- JWT token validation
- Unauthorized access rejection
- Role-based access restrictions
- Refresh token rotation
- Revoked refresh token replay protection
- Refresh requests after logout
- Automated test data creation and cleanup

### Running the Tests

1. Start the ASP.NET Core Web API.
2. Import the collection from the `Postman` directory.
3. Configure the following local environment variables:

| Variable         | Description                   |
| ---------------- | ----------------------------- |
| `base_url`       | Local API base URL            |
| `admin_email`    | Admin account email           |
| `admin_password` | Admin account password        |
| `user_email`     | Regular user account email    |
| `user_password`  | Regular user account password |

4. Open Postman Collection Runner.
5. Run the collection in its configured execution order.

Access tokens and temporary employee IDs are generated dynamically during execution.

Actual credentials and authentication tokens are excluded from the repository for security.

## Day 49 - Global Exception Handling and API Error Management

### Backend Improvements

- Implemented centralized exception handling using custom middleware.
- Standardized unexpected API errors using ASP.NET Core ProblemDetails.
- Added Trace ID support for error tracking and troubleshooting.
- Integrated Serilog for structured exception and request logging.
- Protected sensitive exception details from API consumers.

### Frontend Improvements

- Implemented reusable API error handling.
- Added support for JSON and plain-text error responses.
- Improved validation and duplicate email error messages.
- Added error notifications for dashboard and department requests.
- Preserved role-based access and CRUD functionality.
- Updated the employee API URL for same-origin deployment.

### API Testing

Verified the following HTTP status codes using Postman:

| Status Code | Description           |
| ----------- | --------------------- |
| 200         | Successful Request    |
| 400         | Bad Request           |
| 401         | Unauthorized          |
| 403         | Forbidden             |
| 404         | Not Found             |
| 409         | Conflict              |
| 500         | Internal Server Error |

### Frontend Testing

- Admin and User authentication
- Role-based UI permissions
- Employee CRUD operations
- Search, filtering and pagination
- Dashboard statistics
- Duplicate email error handling

### Technologies Used

- ASP.NET Core Web API
- C#
- ProblemDetails
- Custom Middleware
- Serilog
- JavaScript
- Postman
- Git and GitHub
