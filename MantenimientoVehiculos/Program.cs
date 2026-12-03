using MantenimientoVehiculos.Data.Interfaces;
using MantenimientoVehiculos.Data.Repositories;
using MantenimientoVehiculos.Services.Implementations;
using MantenimientoVehiculos.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// 1. Agregar soporte para Controladores y Vistas
builder.Services.AddControllersWithViews();

// 2. Inyección de Dependencias - Repositorios (Capa Datos)
builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();
builder.Services.AddScoped<ITipoMantenimientoRepository, TipoMantenimientoRepository>();
builder.Services.AddScoped<IMantenimientoRepository, MantenimientoRepository>();

// 3. Inyección de Dependencias - Servicios (Capa Negocio)
builder.Services.AddScoped<IMantenimientoService, MantenimientoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

// NOTA: MapStaticAssets() es nuevo en .NET 9/10, si te da error de compilación puedes borrar esta línea o usar UseStaticFiles()
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();  