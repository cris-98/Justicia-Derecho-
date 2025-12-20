using System;
using JUSTICIA___DERECHO.DAO;
using JUSTICIA___DERECHO.Repositorio;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Registrar caché en memoria (necesario para la sesión)
builder.Services.AddDistributedMemoryCache();

// Configurar sesiones
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

//Inyección de Dependencias
builder.Services.AddScoped<IRegistro, RegistroDAO>();
builder.Services.AddScoped<ISeguimiento, SeguimientoDAO>();
builder.Services.AddScoped<IDocumento, DocumentoDAO>();
builder.Services.AddScoped<IAlerta, AlertaDAO>();

// Otros servicios...
builder.Services.AddHttpContextAccessor();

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

// El orden importa: UseSession antes de UseAuthorization y antes de endpoints
app.UseSession();
app.UseAuthorization();

//Modifcar ruta
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
