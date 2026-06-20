# Microsoft_DotnetProject

**Project: Building a Simple API with Copilot**

This repository contains a simple ASP.NET Core Web API for managing users.

**GitHub Repository:** https://github.com/islamashraful07/Microsoft_DotnetProject

---

## Assignment Requirements — Completed

I have completed all five points for this peer-graded assignment:

### 1. GitHub Repository (5 pts) — Done

I created a public GitHub repository for this project:

https://github.com/islamashraful07/Microsoft_DotnetProject

### 2. CRUD Endpoints for Users (5 pts) — Done

The API includes full CRUD endpoints for managing users:

| Method | Endpoint           | Description      |
|--------|--------------------|------------------|
| GET    | `/api/users`       | Get all users    |
| GET    | `/api/users/{id}`  | Get user by ID   |
| POST   | `/api/users`       | Create a user    |
| PUT    | `/api/users/{id}`  | Update a user    |
| DELETE | `/api/users/{id}`  | Delete a user    |

### 3. Used Copilot to Debug Code (5 pts) — Done

I used GitHub Copilot to help debug this project. For example, Copilot helped me:

- Fix validation error responses so invalid requests return `400 Bad Request` with clear field errors
- Correct middleware order so request logging runs before authentication
- Fix duplicate email validation on PUT updates (excluding the current user ID)

### 4. Validation for Valid User Data (5 pts) — Done

The API validates user input before processing:

- **Name:** required, 2–100 characters
- **Email:** required, valid email format, must be unique
- **Age:** required, between 1 and 120

Invalid data returns `400 Bad Request` with validation details. Duplicate emails return `409 Conflict`.

Validation is implemented in `UserApi/Models/` (Data Annotations) and `UserApi/Validation/ValidationHelper.cs`.

### 5. Middleware — Logging & Authentication (5 pts) — Done

Two middleware components are implemented in `UserApi/Middleware/`:

- **RequestLoggingMiddleware** — logs each request method, path, status code, and response time
- **ApiKeyMiddleware** — protects API routes using the `X-Api-Key` header

Public routes (`/health`, `/swagger`) do not require an API key.
