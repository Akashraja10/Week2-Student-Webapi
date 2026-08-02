# Week 2 – ASP.NET Core Web API Fundamentals

# Day 1 – Project Anatomy & Routing

## Objective

Understand the structure of an ASP.NET Core Web API project and how an HTTP request reaches a controller.

---

# Concepts Learned

## 1. What is a Web API?

A Web API exposes HTTP endpoints that clients (browser, mobile apps, Postman, etc.) can call to perform operations such as retrieving, creating, updating, or deleting data.

Example:

GET /api/students

returns a list of students.

---

## 2. Project Anatomy

### Controllers

- Entry point for HTTP requests.
- Acts as the receptionist of the application.
- Delegates work to the Service layer.
- Should not contain business logic.

---

### Program.cs

Program.cs is the entry point of the ASP.NET Core application.

Execution Flow:

1. CreateBuilder()
2. Register Services
3. Build()
4. Configure Middleware
5. Run()

---

### appsettings.json

Stores application configuration.

Examples:

- Connection Strings
- Logging
- JWT Configuration
- External API Keys

Avoid hardcoding configuration values inside the application.

---

### launchSettings.json

Used only during local development.

Contains:

- Launch URL
- HTTP/HTTPS ports
- Environment (Development)
- Browser launch settings

This file is not used in Production deployments.

---

### StudentApi.http

Allows sending HTTP requests directly from Visual Studio for quick API testing.

---

## 3. Middleware Pipeline

Every HTTP request passes through middleware before reaching the controller.

Request Flow:

Client

?

Middleware 1

?

Middleware 2

?

Controller

?

Response

?

Middleware

?

Client

Middleware executes in the order it is registered.

The response travels back in reverse order.

---

## 4. Dependency Injection Registration

Registering a service:

builder.Services.AddSingleton<IStudentService, StudentService>();

does not create an object immediately.

It simply tells ASP.NET Core:

"If someone requests IStudentService, provide StudentService."

Object creation happens only when required.

---

# Project Structure

StudentApi

- Controllers
- Properties
- Program.cs
- appsettings.json
- appsettings.Development.json
- StudentApi.http
- StudentApi.csproj

---

# Key Learnings

- Controllers should remain thin.
- Business logic belongs in Services.
- Configuration belongs in appsettings.json.
- Program.cs builds and configures the application.
- Middleware processes every request.
- Service registration is not object creation.

---

# Notes

Q. Why should controllers be thin?

A.

Controllers should only receive requests, validate input, call the appropriate service, and return HTTP responses. Business logic should be placed inside the Service layer.

---

Q. What is Program.cs?

A.

Program.cs is the entry point of an ASP.NET Core application. It registers services, configures middleware, builds the application, and starts listening for HTTP requests.

---

Q. What is appsettings.json?

A.

It stores configuration values such as connection strings, logging settings, JWT configuration, and API keys.

---

Q. What is Middleware?

A.

Middleware is a software component that processes every incoming HTTP request before it reaches the controller and every outgoing response before it reaches the client.

## Task 2.2 – Controllers & Routing

Created a StudentsController inheriting from ControllerBase.
Used [ApiController] to enable Web API features such as automatic model validation.
Used [Route("api/[controller]")] for attribute routing.
Implemented two GET endpoints:
GET /api/students – Returns all students.
GET /api/students/{id} – Returns a student by ID.
Returned responses using IActionResult, allowing the API to send appropriate HTTP status codes (200 OK and 404 Not Found).
Used Ok() for successful responses and NotFound() when a student was not found.

## Task 2.3 – Repository Pattern & Dependency Injection

### Objective
Refactored the API to use a layered architecture with Repository and Service patterns.

### What I implemented
- Created a generic `IRepository<T>` interface.
- Implemented `InMemoryRepository<T>` for in-memory data storage.
- Introduced an `IEntity` interface to enable generic repository operations using a common `Id` property.
- Created `IStudentService` and `StudentService` to encapsulate business operations.
- Registered dependencies using ASP.NET Core Dependency Injection:
  - `AddSingleton` for the repository.
  - `AddScoped` for the service.
- Refactored `StudentsController` to use constructor injection and delegate all work to the service.

### Key Learnings
- Controllers should remain thin and contain no business logic.
- Services contain business rules and coordinate operations.
- Repositories are responsible only for data access.
- Dependency Injection promotes loose coupling and makes implementations easily replaceable.
- Generic repositories reduce code duplication and improve reusability.

## Task 2.4 – CRUD Endpoints

### Objective
Implemented complete CRUD operations for the Student API using the Service and Repository layers.

### Endpoints Implemented
- GET /api/students
- GET /api/students/{id}
- POST /api/students
- PUT /api/students/{id}
- DELETE /api/students/{id}

### Key Learnings
- Controllers should delegate all work to the service layer.
- POST and PUT accept request bodies using model binding.
- DELETE typically requires only the resource identifier.
- REST APIs identify resources through URLs rather than action names.
- `Ok()`, `NotFound()`, `BadRequest()`, and `NoContent()` are helper methods that generate appropriate HTTP responses.


## Task 2.5 – HTTP Status Codes

| HTTP Verb             |     Success Status |                              Failure Status |
| --------------------- | -----------------: | ------------------------------------------: |
| GET /students         |         **200 OK** |                                           - |
| GET /students/{id}    |         **200 OK** |                           **404 Not Found** |
| POST /students        |    **201 Created** | (Will add **400 Bad Request** in Task 2.6) |
| PUT /students/{id}    | **204 No Content** |                           **400** / **404** |
| DELETE /students/{id} | **204 No Content** |                           **404 Not Found** |


### Objective
Implemented RESTful status codes for CRUD operations.

### Status Codes Used
- GET ? 200 OK / 404 Not Found
- POST ? 201 Created using `CreatedAtAction`
- PUT ? 204 No Content / 404 Not Found
- DELETE ? 204 No Content / 404 Not Found

### Key Learnings
- REST APIs should communicate outcomes using appropriate HTTP status codes.
- `CreatedAtAction()` returns 201 Created along with a Location header pointing to the newly created resource.
- `NoContent()` is the preferred response for successful update and delete operations.

---

## Task 2.6 – Model Validation

### Objective
Implemented automatic model validation using Data Annotations and `[ApiController]`.

### Validation Attributes Used
- `[Required]`
- `[Range(5,100)]`
- `[EmailAddress]`

### Experiment
Removed `[ApiController]` and observed that invalid models reached the controller action. After adding it back, invalid requests automatically returned 400 Bad Request.

### Key Learnings
- Data Annotations define validation rules.
- `[ApiController]` automatically checks `ModelState` and returns 400 for invalid requests.
- Without `[ApiController]`, developers must manually validate `ModelState`.

### Task 2.7 – DTO Refactoring

### Objective
 Refactor the Student API to use Data Transfer Objects (DTOs) instead of exposing the Student entity directly.

### What I implemented
- Created StudentCreateDto, StudentUpdateDto, and StudentReadDto.
- Refactored Controller methods to accept DTOs for POST and PUT requests.
- Converted DTOs to Student entities before passing them to the service layer.
- Converted Student entities back to StudentReadDto before returning responses.
- Ensured internal fields (CreatedOn, IsDeleted) are not exposed to API consumers.

### Key Learnings
- DTOs act as a contract between the API and its consumers.
- Entities represent database/business objects, while DTOs represent request/response models.
- Different operations (Create, Update, Read) often require different DTOs because each operation has different data requirements.
- Mapping between DTOs and entities should be done in the Controller (or using a mapper library in larger applications).
- Returning DTOs instead of entities improves security by preventing exposure of internal properties.

### Best Practices Learned
- Do not expose entities directly from API endpoints.
- Use separate DTOs for Create, Update, and Read operations.
- Keep Controllers responsible for request/response mapping while Services focus on business logic.

### Task 2.8 – Strategy Pattern, Dependency Injection & Logging
### Objective
  Apply the Strategy Pattern in ASP.NET Core, register strategies using Dependency Injection, and implement structured logging.

### What I implemented
- Created IGradeStrategy interface.
- Implemented:
   PercentageGradeStrategy
   GpaGradeStrategy
- Registered both strategies in Program.cs.
- Injected the strategies into StudentService using Dependency Injection.
- Added CalculateGrade() to calculate student grades based on the selected strategy.
- Added Marks and TotalMarks properties to the Student model and related DTOs.
- Added a new endpoint to calculate grades using a query parameter (gradeType).
- Injected ILogger<StudentsController> into the controller.
- Logged:
   Student creation (LogInformation)
   Student not found scenarios (LogWarning)

### Key Learnings
- Strategy Pattern allows business logic to change without modifying existing code.
- Dependency Injection automatically creates and injects required services.
- Controllers should remain thin by delegating business logic to the Service layer.
- ASP.NET Core automatically provides ILogger<T> through Dependency Injection.
- Structured logging using placeholders (e.g., {StudentId}) produces cleaner and more searchable logs.

### Best Practices Learned
- Keep business logic inside the Service layer, not the Controller.
- Depend on abstractions (interfaces) rather than concrete implementations.
- Use Dependency Injection instead of manually creating objects with new.
- Log important application events such as resource creation and missing resources.
- Use Strategy Pattern when multiple interchangeable algorithms exist.

### Task 2.9 – Student Search API
### Objective
   Implement a search endpoint that filters students by name using LINQ in the Service layer while keeping the Controller free from business logic.

### What I implemented
- Added SearchStudents(string name) to IStudentService.
- Implemented case-insensitive name filtering using LINQ in StudentService.
- Added GET /api/students/search?name=... endpoint.
- Returned 200 OK with matching students.
- Returned an empty list ([]) when no students matched the search.
- Reused existing DTO mapping to keep the response consistent.

### Key Learnings
- Search logic belongs in the Service layer, not the Controller.
- LINQ provides a clean and readable way to filter collections.
- Search endpoints should return 200 OK even when no matching records are found.
- Controllers should remain thin by delegating filtering logic to the Service layer.

### Best Practices Learned
- Keep filtering and business rules inside the Service layer.
- Return an empty collection instead of 404 Not Found when no search results exist.
- Reuse mapping methods to avoid duplicate DTO conversion code.

### Task 2.10 – Stretch Goal (Teachers API)

## Status
Not Implemented (Stretch Task)

## Reason
Task 2.10 was marked as a stretch goal. Priority was given to completing all mandatory 
Week 2 deliverables, including:

Student CRUD API
DTO implementation
Repository Pattern
Strategy Pattern
Dependency Injection
Logging
Search API
Swagger documentation
Unit Testing

The Teachers API would follow the same architecture and implementation pattern as the Student API and can be added later without impacting the mandatory submission.

### Learning
A well-designed architecture allows new modules (such as Teachers) to be implemented by reusing the same Controller-Service-Repository pattern.
Prioritizing mandatory deliverables before optional enhancements is an important software delivery practice.