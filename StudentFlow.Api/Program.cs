using Microsoft.EntityFrameworkCore;
using StudentFlow.Domain.Entities;
using StudentFlow.Infrastructure.Data;
using StudentFlow.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("front", policy => policy
        .WithOrigins("https://localhost:7170", "http://localhost:5170")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var databasePath = Path.Combine(builder.Environment.ContentRootPath, "studentflow.db");
builder.Services.AddDbContext<StudentContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

var app = builder.Build();

app.UseCors("front");
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.MapControllers();

// Для учебного проекта создаем БД автоматически при первом запуске.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudentContext>();
    await db.Database.EnsureCreatedAsync();

    if (!await db.Students.AnyAsync())
    {
        db.Students.AddRange(
            new Student {
                FullName = "Александра Морозова", Phone = "+7 (921) 555-12-34",
                Email = "a.morozova@example.com", BirthDate = new DateTime(2005, 4, 12),
                PreviousEducation = "Среднее общее", PreviousInstitution = "Школа № 214",
                Faculty = "Информационных технологий", Specialty = "Прикладная информатика",
                GroupName = "ИТ-21", Course = 2, StudyForm = "Очная",
                AdmissionDate = new DateTime(2024, 9, 1), Status = "Обучается"
            },
            new Student {
                FullName = "Даниил Волков", Phone = "+7 (911) 222-45-67",
                Email = "d.volkov@example.com", BirthDate = new DateTime(2004, 11, 3),
                PreviousEducation = "Среднее профессиональное", PreviousInstitution = "Колледж связи",
                Faculty = "Информационных технологий", Specialty = "Информационные системы",
                GroupName = "ИС-31", Course = 3, StudyForm = "Очная",
                AdmissionDate = new DateTime(2022, 9, 1), Status = "Обучается"
            },
            new Student {
                FullName = "Екатерина Смирнова", Phone = "+7 (900) 333-88-10",
                Email = "e.smirnova@example.com", BirthDate = new DateTime(2003, 7, 21),
                PreviousEducation = "Среднее общее", PreviousInstitution = "Гимназия № 8",
                Faculty = "Дизайна", Specialty = "Графический дизайн",
                GroupName = "ДЗ-41", Course = 4, StudyForm = "Заочная",
                AdmissionDate = new DateTime(2021, 9, 1), Status = "Академический отпуск"
            }
        );
        await db.SaveChangesAsync();
    }
}

app.Run();
