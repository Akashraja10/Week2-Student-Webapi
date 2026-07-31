using StudentApi.Models;
using StudentApi.Repositories;
using StudentApi.Repositories.Interfaces;
using StudentApi.Services;
using StudentApi.Services.Interfaces;
using StudentApi.Strategies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IRepository<Student>, InMemoryRepository<Student>>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<PercentageGradeStrategy>();
builder.Services.AddScoped<GpaGradeStrategy>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
