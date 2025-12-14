using EdificioReservas.Data;
using EdificioReservas.Models;
using EdificioReservas.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =======================
// SERVICES
// =======================

builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Entity Framework con SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=reservas.db"));

// Servicios de la app (Scoped = por usuario/circuit)
builder.Services.AddScoped<AuthState>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<EmailService>();

var app = builder.Build();

// =======================
// MIDDLEWARE
// =======================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// ❌ NO Session
// ❌ NO HttpContext

app.MapRazorPages();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

// =======================
// SEED + MIGRATIONS
// =======================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Aplicar migraciones
    db.Database.Migrate();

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