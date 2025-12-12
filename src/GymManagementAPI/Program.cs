using GymManagementAPI.Data;
using GymManagementAPI.Repositories;
using GymManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register JSON data service
builder.Services.AddSingleton<JsonDataService>();

// Register repositories
builder.Services.AddSingleton<IMemberRepository, MemberRepository>();
builder.Services.AddSingleton<ITrainerRepository, TrainerRepository>();
builder.Services.AddSingleton<IWorkoutRepository, WorkoutRepository>();
builder.Services.AddSingleton<IEquipmentRepository, EquipmentRepository>();

// Реєстрація сервісів
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<ITrainerService, TrainerService>();
builder.Services.AddScoped<IWorkoutService, WorkoutService>();
builder.Services.AddScoped<IEquipmentService, EquipmentService>();

// HttpClient для Razor Pages
builder.Services.AddHttpClient();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// Swagger доступний в усіх середовищах для зручності
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Gym Management API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseStaticFiles(); // Для статичних файлів (CSS, JS)
app.UseCors("AllowAll");
app.UseRouting();
app.UseAuthorization();

// Map Razor Pages (має бути перед API контролерами)
app.MapRazorPages();

// Map API Controllers
app.MapControllers();

// API ендпоінт для інформації
app.MapGet("/api/info", () => new
{
    message = "Gym Management API",
    version = "1.0.0",
    endpoints = new
    {
        swagger = "/swagger",
        members = "/api/members",
        trainers = "/api/trainers",
        workouts = "/api/workouts",
        equipment = "/api/equipment"
    }
}).WithName("ApiInfo").WithTags("Info");

app.Run();

