using Microsoft.EntityFrameworkCore;
using Cidenet.Infraestructure.Persistencia.Context;

using Serilog;
using System;
using Cidenet.Application.Interfaces;
using Cidenet.Infrastructure.repositorios;
using Cidenet.Application.Interfaces;
using Cidenet.Application.Servicios;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// Configuración de la base de datos con Entity Framework Core y SQL Server
builder.Services.AddDbContext<CidenetDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("cadena")
    ));
// Inyección de dependencias para el repositorio de empleados
builder.Services.AddScoped<IEmpleadoRepositorio, EmpleadoRepositorio>();
// Inyección de dependencias para el servicio de empleados
builder.Services.AddScoped<IEmpleadoServicio, EmpleadoServicio>();


// Serilog
builder.Host.UseSerilog((context, config) =>
{
    config.ReadFrom.Configuration(context.Configuration);
});







var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Empleado}/{action=Index}/{id?}");

app.Run();
