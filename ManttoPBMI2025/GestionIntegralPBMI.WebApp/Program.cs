using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GestionIntegralPBMI.Infraestructure.Data;
using GestionIntegralPBMI.Core.Entities;
using GestionIntegralPBMI.WebApp;
using GestionIntegralPBMI.WebApp.Helper;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddProjectServices();

builder.Services.AddIdentity<CustomUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // No requiere confirmaci�n de email
})
    .AddEntityFrameworkStores<AppDbContext>() // <--- ESTA L�NEA ES NECESARIA
    .AddErrorDescriber<CustomIdentityErrorDescriber>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login"; // Ruta correcta para el login
    options.AccessDeniedPath = "/Auth/AccessDenied"; // Opcional: ruta para acceso denegado
});

builder.Services.AddScoped(typeof(GestionIntegralPBMI.Infraestructure.Services.IGenericService<>), typeof(GestionIntegralPBMI.Infraestructure.Services.GenericService<>));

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

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
