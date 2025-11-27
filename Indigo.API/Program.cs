using Indigo.Application.Mapping;
using Indigo.Application.Services;
using Indigo.Application.Validators;
using Indigo.API.Middlewares;
using Indigo.Infrastructure.Data;
using Indigo.Infrastructure.Persistence;
using Indigo.Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FluentValidation.AspNetCore;
using Indigo.Application.Interfaces;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// DbContext InMemory
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("IndigoDb"));

// AutoMapper
builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

// Controllers
builder.Services.AddControllers();

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<UsuarioValidator>();

// DI
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<ILibroService, LibroService>();
builder.Services.AddScoped<IPrestamoService, PrestamoService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Global error handling middleware
builder.Services.AddSingleton<GlobalExceptionHandlerMiddleware>();

var app = builder.Build();

// Seed
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    SeedData.Seed(ctx);
}

// Middleware pipeline
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Make the implicit Program class public so tests can reference it
public partial class Program { }
