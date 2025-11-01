using Microsoft.EntityFrameworkCore;
using TheatreSchedulerAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Register EF Core context
builder.Services.AddDbContext<TheatreContext>();
// Register controllers
builder.Services.AddControllers();

// Configure CORS to allow the Blazor client running on a different origin (e.g., localhost:5000)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Map controllers
app.MapControllers();

// Use CORS
app.UseCors();

app.MapGet("/", () => "Theatre Scheduler API is running.");

app.Run();
