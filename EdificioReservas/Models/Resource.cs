using System.ComponentModel.DataAnnotations;

namespace EdificioReservas.Models;

public class Resource
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    // Navegación
    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}

