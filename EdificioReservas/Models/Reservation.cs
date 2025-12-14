using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EdificioReservas.Models;

public class Reservation
{
    public int Id { get; set; }

    [Required]
    public int ResourceId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public DateTime Start { get; set; }

    [Required]
    public DateTime End { get; set; }

    [Required]
    public ReservationStatus Status { get; set; } = ReservationStatus.Active;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navegación
    [ForeignKey(nameof(ResourceId))]
    public Resource Resource { get; set; } = null!;

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    // Propiedades calculadas
    [NotMapped]
    public string Code => $"RES-{Id:D6}";
}

