using StudentAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ── Services ────────────────────────────────────────────────
builder.Services.AddControllers();

// Assignment 1 – Writing and Enhancing API Code with Copilot
// Swagger / OpenAPI for interactive API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title       = "Student API",
        Version     = "v1",
        Description = "A simple Student Management API built with ASP.NET Core"
    });
});

var app = builder.Build();

// ── Middleware Pipeline (ORDER MATTERS) ──────────────────────

// 1. Global exception handler – must be first to catch all errors
app.UseGlobalExceptionHandler();

// 2. Request/response logger – logs every request with timing
app.UseRequestLogging();

// 3. Swagger UI (development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student API v1");
        c.RoutePrefix = string.Empty; // Swagger at root "/"
    });
}

// 4. HTTPS redirection
app.UseHttpsRedirection();

// 5. Auth middleware
app.UseAuthentication();
app.UseAuthorization();

// 6. Route to controllers
app.MapControllers();

app.Run();
