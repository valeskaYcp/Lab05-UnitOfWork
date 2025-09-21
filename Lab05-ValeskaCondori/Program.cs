using Lab05_ValeskaCondori.Models;
using Lab05_ValeskaCondori.Repositories.Implementations;
using Lab05_ValeskaCondori.Repositories.Interfaces;
using Lab05_ValeskaCondori.Services;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// PostgreSQL
builder.Services.AddDbContext<AcademicoDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//UnitOfWork
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

//Servicio
builder.Services.AddScoped<MatriculaService>();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Servicios de Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers();

var app = builder.Build();

// Activar Swagger en entorno de desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();