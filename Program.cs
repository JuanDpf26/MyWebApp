using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyWebApp.Data;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------
// Configurar la base de datos
// ----------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ----------------------------
// Configurar ASP.NET Core Identity
// ----------------------------
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // Cambia a true si quieres correo confirmado
})
.AddEntityFrameworkStores<ApplicationDbContext>();

// ----------------------------
// Agregar Razor Pages
// ----------------------------
builder.Services.AddRazorPages();

var app = builder.Build();

// ----------------------------
// Configurar pipeline HTTP
// ----------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ----------------------------
// Habilitar autenticación y autorización
// ----------------------------
app.UseAuthentication(); // obligatorio antes de UseAuthorization
app.UseAuthorization();

// ----------------------------
// Mapear Razor Pages
// ----------------------------
app.MapRazorPages();

app.Run();


