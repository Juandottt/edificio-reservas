using EdificioReservas.Data;
using EdificioReservas.Models;
using EdificioReservas.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Configurar sesión
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(24);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Entity Framework con SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=reservas.db"));

// Servicios
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession(); // Debe ir antes de MapBlazorHub

app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// Seed inicial: crear recursos si no existen
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    // Aplicar migraciones pendientes
    try
    {
        db.Database.Migrate();
    }
    catch
    {
        // Si falla, crear la base de datos (para desarrollo)
        db.Database.EnsureCreated();
    }

    if (!db.Resources.Any())
    {
        db.Resources.AddRange(
            new Resource { Name = "Churrasquera" },
            new Resource { Name = "Salón Comunal" }
        );
        db.SaveChanges();
    }
}

app.Run();

