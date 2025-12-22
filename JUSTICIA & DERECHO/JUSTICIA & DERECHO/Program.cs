using JUSTICIA___DERECHO.DAO;
using JUSTICIA___DERECHO.Repositorio;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// =============================================
// CONFIGURAR SESIONES (NUEVO - REQUERIDO PARA LOGIN)
// =============================================
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tiempo de expiración de la sesión
    options.Cookie.HttpOnly = true; // Solo accesible por HTTP (no JavaScript)
    options.Cookie.IsEssential = true; // Esencial para el funcionamiento de la app
});

// =============================================
// REGISTRAR SERVICIOS DE REPOSITORIOS (DAOs)
// =============================================
builder.Services.AddScoped<IRegistro, RegistroDAO>();
builder.Services.AddScoped<ISeguimiento, SeguimientoDAO>();
builder.Services.AddScoped<IDocumento, DocumentoDAO>();
builder.Services.AddScoped<IAlerta, AlertaDAO>();
builder.Services.AddScoped<IUsuario, UsuarioDAO>(); // ← NUEVO: Servicio de Usuarios para Login
builder.Services.AddScoped<IHistorialCambio, HistorialCambioDAO>(); // ← NUEVO: Servicio de Historial de Cambios

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// =============================================
// HABILITAR SESIONES (NUEVO - IMPORTANTE)
// DEBE IR ANTES DE UseAuthorization()
// =============================================
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}"); // ← Ruta por defecto cambiada a Login

app.Run();