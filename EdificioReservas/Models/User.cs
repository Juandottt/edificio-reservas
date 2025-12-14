using System.ComponentModel.DataAnnotations;

namespace EdificioReservas.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Apartment { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Email { get; set; } // Opcional para notificaciones

    [Required]
    public string PinHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navegación
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}

