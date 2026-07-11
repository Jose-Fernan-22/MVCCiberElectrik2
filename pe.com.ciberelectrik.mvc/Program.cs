using Microsoft.EntityFrameworkCore;
using pe.com.ciberelectrik.mvc.Models.db;

var builder = WebApplication.CreateBuilder(args);

// Servicio MVC
builder.Services.AddControllersWithViews();

// Configuracion de la sesion
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromSeconds(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

//registramos la cadena de  conexion
builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")
            );
    }
    );
//fin de la configuracion de la cadena de conexion
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
//Css , Js, Images
app.UseStaticFiles();

app.UseRouting();
//para poder usar session 
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    //define que vista inicia al ejecutar la aplicacion, en este caso es la vista Index del controlador Home
    pattern: "{controller=Inicio}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
