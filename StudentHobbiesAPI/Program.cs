using Microsoft.EntityFrameworkCore;
using StudentHobbiesAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

// Configure Entity Framework Core and SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure NSwag
builder.Services.AddOpenApiDocument(config =>
{
    config.Title = "Student Hobbies API";
    config.Version = "v1";
    config.Description = "API for managing student information and hobbies.";
});

var app = builder.Build();

// Enable NSwag
if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();