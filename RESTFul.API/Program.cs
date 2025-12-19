using Microsoft.EntityFrameworkCore;
using Npgsql;
using RESTFul.Infrastructure;
using RESTFul.Infrastructure.Data;
using RESTFul.Infrastructure.Repositories;
using RESTFul.Domain.Entities;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddOpenApi();

// Choose database provider
var useInMemory = builder.Configuration.GetValue<bool>("UseInMemoryDatabase");
if (useInMemory)
{
    builder.Services.AddDbContext<Context>(options =>
        options.UseInMemoryDatabase("RestfulDb"));
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("Database")
        ?? throw new InvalidOperationException("Connection string 'Database' not found.");

    builder.Services.AddDbContext<Context>(options =>
        options.UseNpgsql(connectionString));
}

// Register repositories
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<ISpecialtyRepository, SpecialtyRepository>();
builder.Services.AddScoped<IFacultyRepository, FacultyRepository>();
builder.Services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
builder.Services.AddScoped<IAcademicPerformanceRepository, AcademicPerformanceRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Initialization (Migrations + Seed Data)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    try
    {
        var context = services.GetRequiredService<Context>();

        if (useInMemory)
        {
            context.Database.EnsureCreated();
            logger.LogInformation("In-memory database created.");
        }
        else
        {
            context.Database.Migrate();
            logger.LogInformation("Database migrations applied successfully.");
        }

        // seed database with test data
        DbInitializer.Initialize(context);
        logger.LogInformation("Database seeded successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while initializing the database.");
        // Не выбрасываем исключение (throw), чтобы приложение не упало, а продолжило работать
        // (хотя бы попыталось)
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowBlazor");

// app.UseHttpsRedirection(); // Можно закомментировать для локальной разработки, если есть проблемы с сертификатами

app.UseAuthorization();

app.MapControllers();

app.Run();
