using Microsoft.EntityFrameworkCore;
using EdificioReservas.Models;

namespace EdificioReservas.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Resource> Resources { get; set; }
    public DbSet<Reservation> Reservations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User: Apartment único
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Apartment)
            .IsUnique();

        // Resource: Name único
        modelBuilder.Entity<Resource>()
            .HasIndex(r => r.Name)
            .IsUnique();

        // Reservation: índices para búsquedas eficientes
        modelBuilder.Entity<Reservation>()
            .HasIndex(r => new { r.ResourceId, r.Start, r.End });

        modelBuilder.Entity<Reservation>()
            .HasIndex(r => new { r.UserId, r.Status });
    }
}

