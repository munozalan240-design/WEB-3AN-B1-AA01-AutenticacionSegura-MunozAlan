using AutenticacionSegura.Datos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutenticacionSegura.Servicios;

var builder = WebApplication.CreateBuilder(args);

// ===== PRESENTACIÓN: MVC + protección antiforgery en todos los POST =====
builder.Services.AddControllersWithViews(opciones =>
    opciones.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// ===== DATOS: conexión a SQL Server =====
builder.Services.AddDbContext<ContextoBD>(opciones =>
    opciones.UseSqlServer(builder.Configuration.GetConnectionString("ConexionBD")));

// ===== SEGURIDAD: Identity (usuarios, roles, hash PBKDF2, tokens, bloqueo) =====
builder.Services.AddIdentity<Usuario, IdentityRole>(opciones =>
{
    // Correo único
    opciones.User.RequireUniqueEmail = true;

    // Política de contraseña
    opciones.Password.RequiredLength = 8;
    opciones.Password.RequireDigit = true;
    opciones.Password.RequireUppercase = true;
    opciones.Password.RequireLowercase = true;
    opciones.Password.RequireNonAlphanumeric = true;

    // Bloqueo temporal: 5 intentos fallidos = 5 minutos bloqueado
    opciones.Lockout.MaxFailedAccessAttempts = 5;
    opciones.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    opciones.Lockout.AllowedForNewUsers = true;

    opciones.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ContextoBD>()
.AddDefaultTokenProviders()
.AddErrorDescriber<ErroresIdentityEspanol>();

// Capa de negocio
builder.Services.AddScoped<IServicioCuenta, ServicioCuenta>();
builder.Services.AddScoped<IServicioPerfil, ServicioPerfil>();
builder.Services.AddScoped<IServicioAdministracion, ServicioAdministracion>();
// Infraestructura de correo (credenciales en User Secrets)
builder.Services.Configure<ConfiguracionCorreo>(builder.Configuration.GetSection("Correo"));
builder.Services.AddScoped<IServicioCorreo, ServicioCorreoSmtp>();

// El enlace de recuperación de contraseña vence en 30 minutos
builder.Services.Configure<DataProtectionTokenProviderOptions>(opciones =>
    opciones.TokenLifespan = TimeSpan.FromMinutes(30));

// Si el admin cambia el rol o deshabilita a alguien, se aplica en máximo 1 minuto
builder.Services.Configure<SecurityStampValidatorOptions>(opciones =>
    opciones.ValidationInterval = TimeSpan.FromMinutes(1));

// ===== Cookie de sesión segura =====
builder.Services.ConfigureApplicationCookie(opciones =>
{
    opciones.Cookie.Name = "AA01.Sesion";
    opciones.Cookie.HttpOnly = true;                           // JavaScript no puede leerla
    opciones.Cookie.SecurePolicy = CookieSecurePolicy.Always;  // solo viaja por HTTPS
    opciones.Cookie.SameSite = SameSiteMode.Lax;               // protege contra CSRF
    opciones.ExpireTimeSpan = TimeSpan.FromDays(7);            // duración de "Recordarme"
    opciones.SlidingExpiration = true;
    opciones.LoginPath = "/Cuenta/IniciarSesion";
    opciones.LogoutPath = "/Cuenta/CerrarSesion";
    opciones.AccessDeniedPath = "/Cuenta/AccesoDenegado";
});

var app = builder.Build();
// Crear roles y admin inicial (seeding)
using (var alcance = app.Services.CreateScope())
{
    await InicializadorBD.InicializarAsync(alcance.ServiceProvider, app.Configuration);
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();   // 1° ¿quién eres?
app.UseAuthorization();    // 2° ¿qué puedes hacer?

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();