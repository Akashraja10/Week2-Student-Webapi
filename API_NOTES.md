# Day 1

## Program.cs

Program.cs is the entry point of an ASP.NET Core application.

Execution Flow

1. CreateBuilder()
2. Register Services
3. Build()
4. Configure Middleware
5. Run()

---

## Controller

Acts as the entry point for HTTP requests.

Should not contain business logic.

Delegates work to services.

---

## Middleware

Middleware processes every incoming HTTP request.

Request passes through middleware in order.

Response travels back in reverse order.