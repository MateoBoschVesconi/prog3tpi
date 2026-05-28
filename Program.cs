using TP02.Data;
using TP02.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Registrar EF Core con PostgreSQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ← Esta es la única línea que cambia respecto al mock
builder.Services.AddScoped<IProfesorRepositorio, ProfesorRepositorioEF>();