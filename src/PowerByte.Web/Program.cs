using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Localization.Routing;
using Microsoft.Extensions.Options;
using PowerByte.Web.Services;
using PowerByte.Web.Data;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Configuración de localización
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

// Add SEO Service
builder.Services.AddScoped<ISeoService, SeoService>();

// Add Email Service
builder.Services.AddScoped<IEmailService, EmailService>();

// Add Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=Data/powerbyte.db"));

builder.Services.AddControllersWithViews()
    .AddViewLocalization()
    .AddDataAnnotationsLocalization();

// Configuración de culturas soportadas (solo español e inglés)
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new[]
    {
        new CultureInfo("es"),
        new CultureInfo("en")
    };

    options.DefaultRequestCulture = new RequestCulture("es");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;

    // Limpiar providers existentes y agregar solo el que necesitamos
    options.RequestCultureProviders.Clear();
    options.RequestCultureProviders.Add(new RouteDataRequestCultureProvider
    {
        RouteDataStringKey = "culture",
        UIRouteDataStringKey = "culture"
    });
});

var app = builder.Build();

// Configuración de middlewares
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// IMPORTANTE: UseRouting debe ir ANTES de UseRequestLocalization
app.UseRouting();

// Security headers at response level (avoid meta-equivalents)
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";
    context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
    await next();
});

// Configurar localización DESPUÉS del enrutamiento
var locOptions = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(locOptions.Value);

// Middleware para debug (opcional)
app.Use(async (context, next) =>
{
    var rqf = context.Features.Get<IRequestCultureFeature>();
    var culture = rqf?.RequestCulture?.UICulture?.Name ?? "null";
    var routeData = context.Request.RouteValues;
    var cultureFromRoute = routeData["culture"]?.ToString() ?? "no-culture";

    Console.WriteLine($"🌐 Culture from route: {cultureFromRoute}");
    Console.WriteLine($"🌐 Culture detected: {culture}");
    Console.WriteLine($"🌐 URL: {context.Request.Path}");

    await next();
});

app.UseAuthorization();

// Configuración de rutas SEO (usando XmlController para evitar layout)
app.MapControllerRoute(
    name: "sitemap",
    pattern: "sitemap.xml",
    defaults: new { controller = "Xml", action = "Sitemap" });

app.MapControllerRoute(
    name: "robots",
    pattern: "robots.txt",
    defaults: new { controller = "Xml", action = "Robots" });

// Configuración de rutas (solo español e inglés)
app.MapControllerRoute(
    name: "localized",
    pattern: "{culture:alpha:length(2)}/{controller=PowerByte}/{action=Index}/{id?}",
    constraints: new { culture = @"^(es|en)$" });

// Rutas específicas para SEO (SPA routes)
app.MapControllerRoute(
    name: "about",
    pattern: "about",
    defaults: new { controller = "PowerByte", action = "Index" });

app.MapControllerRoute(
    name: "services", 
    pattern: "services",
    defaults: new { controller = "PowerByte", action = "Index" });

app.MapControllerRoute(
    name: "portfolio",
    pattern: "portfolio", 
    defaults: new { controller = "PowerByte", action = "Index" });

app.MapControllerRoute(
    name: "contact",
    pattern: "contact",
    defaults: new { controller = "PowerByte", action = "Index" });

// Ruta por defecto que redirige a la cultura por defecto
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=PowerByte}/{action=Index}/{id?}",
    defaults: new { culture = "es" });

app.Run();