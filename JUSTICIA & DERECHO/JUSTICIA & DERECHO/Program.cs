using JUSTICIA___DERECHO.DAO;
using JUSTICIA___DERECHO.Repositorio;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
//Inyección de Dependencias
builder.Services.AddScoped<IRegistro, RegistroDAO>();
builder.Services.AddScoped<ISeguimiento, SeguimientoDAO>();
builder.Services.AddScoped<IDocumento, DocumentoDAO>();
builder.Services.AddScoped<IAlerta, AlertaDAO>();

/*// 2. Configurar sesiones (para mantener login)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});*/

// 4. Agregar HttpContextAccessor para acceder al contexto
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

// IMPORTANTE: El orden importa
app.UseSession();
app.UseAuthorization();

//Modifcar ruta
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
