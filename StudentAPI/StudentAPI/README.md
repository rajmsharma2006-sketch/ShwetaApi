# Student API – ASP.NET Core Web API

A complete Student Management REST API covering all three assignments:

---

## Assignments Covered

### ✅ Assignment 1 – Writing and Enhancing API Code with Copilot
- Full CRUD API for Student management
- Swagger / OpenAPI integrated (auto-generated interactive docs)
- Clean RESTful endpoints with proper HTTP status codes

### ✅ Assignment 2 – Debugging API Code with Copilot
- Global Exception Handling Middleware (`ExceptionHandlingMiddleware.cs`)
- Catches all unhandled errors and returns structured JSON error response
- Logs errors using built-in ILogger

### ✅ Assignment 3 – Implementing and Managing Middleware with Copilot
- Custom Request Logging Middleware (`RequestLoggingMiddleware.cs`)
- Logs every HTTP request: method, path, status code, and duration (ms)
- Middleware pipeline properly ordered in `Program.cs`

---

## Project Structure

```
StudentAPI/
├── Controllers/
│   └── StudentsController.cs     ← CRUD endpoints
├── Data/
│   └── StudentStore.cs           ← In-memory data store
├── Middleware/
│   ├── RequestLoggingMiddleware.cs    ← Logs requests + timing
│   └── ExceptionHandlingMiddleware.cs ← Global error handler
├── Models/
│   └── Student.cs                ← Student model
├── Program.cs                    ← App setup + middleware pipeline
├── appsettings.json
└── StudentAPI.csproj
```

---

## API Endpoints

| Method | Endpoint            | Description          |
|--------|---------------------|----------------------|
| GET    | /api/students       | Get all students     |
| GET    | /api/students/{id}  | Get student by ID    |
| POST   | /api/students       | Create new student   |
| PUT    | /api/students/{id}  | Update student       |
| DELETE | /api/students/{id}  | Delete student       |

---

## How to Run

```bash
cd StudentAPI
dotnet run
```

Then open: `http://localhost:5000` → Swagger UI will load automatically.

---

## Sample POST Body

```json
{
  "name": "Neha Singh",
  "email": "neha@example.com",
  "age": 21,
  "course": "Data Science"
}
```
