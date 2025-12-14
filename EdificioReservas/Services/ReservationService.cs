using EdificioReservas.Data;
using EdificioReservas.Models;
using Microsoft.EntityFrameworkCore;

namespace EdificioReservas.Services;

public class ReservationService
{
    private readonly AppDbContext _context;
    private readonly EmailService _emailService;

    public ReservationService(AppDbContext context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    // Turnos fijos
    public class TimeSlot
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
    }

    public static List<TimeSlot> GetTimeSlots()
    {
        return new List<TimeSlot>
        {
            new TimeSlot { Id = 1, Name = "Turno 1: 12:00-16:00", StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(16, 0, 0) },
            new TimeSlot { Id = 2, Name = "Turno 2: 18:00-23:00", StartTime = new TimeSpan(18, 0, 0), EndTime = new TimeSpan(23, 0, 0) }
        };
    }

    // Obtener disponibilidad de un recurso en una fecha
    public async Task<Dictionary<int, bool>> GetAvailabilityAsync(int resourceId, DateTime date)
    {
        var slots = GetTimeSlots();
        var availability = new Dictionary<int, bool>();

        // Obtener reservas activas del día
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);

        var activeReservations = await _context.Reservations
            .Where(r => r.ResourceId == resourceId
                     && r.Status == ReservationStatus.Active
                     && r.Start < endOfDay
                     && r.End > startOfDay)
            .ToListAsync();

        foreach (var slot in slots)
        {
            var slotStart = startOfDay.Add(slot.StartTime);
            var slotEnd = startOfDay.Add(slot.EndTime);

            // Verificar si hay conflicto
            var hasConflict = activeReservations.Any(r =>
                r.Start < slotEnd && r.End > slotStart);

            availability[slot.Id] = !hasConflict;
        }

        return availability;
    }

    // Crear reserva
    public async Task<(bool Success, string Message, Reservation? Reservation)> CreateReservationAsync(
        int resourceId, int userId, DateTime date, int timeSlotId)
    {
        var slots = GetTimeSlots();
        var slot = slots.FirstOrDefault(s => s.Id == timeSlotId);

        if (slot == null)
        {
            return (false, "Turno inválido", null);
        }

        var start = date.Date.Add(slot.StartTime);
        var end = date.Date.Add(slot.EndTime);

        // Validar que no haya solapes
        var hasConflict = await _context.Reservations
            .AnyAsync(r => r.ResourceId == resourceId
                        && r.Status == ReservationStatus.Active
                        && r.Start < end
                        && r.End > start);

        if (hasConflict)
        {
            return (false, "El horario seleccionado ya está ocupado", null);
        }

        var reservation = new Reservation
        {
            ResourceId = resourceId,
            UserId = userId,
            Start = start,
            End = end,
            Status = ReservationStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        // Cargar datos para el email
        await _context.Entry(reservation).Reference(r => r.Resource).LoadAsync();
        await _context.Entry(reservation).Reference(r => r.User).LoadAsync();

        // Enviar email de confirmación si el usuario tiene email
        if (!string.IsNullOrEmpty(reservation.User.Email))
        {
            _ = Task.Run(async () =>
            {
                await _emailService.SendReservationConfirmationAsync(
                    reservation.User.Email,
                    reservation.User.Apartment,
                    reservation.Resource.Name,
                    reservation.Start,
                    reservation.End,
                    reservation.Code
                );
            });
        }

        return (true, "Reserva creada exitosamente", reservation);
    }

    // Obtener reservas de un usuario
    public async Task<List<Reservation>> GetUserReservationsAsync(int userId)
    {
        return await _context.Reservations
            .Include(r => r.Resource)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.Start)
            .ThenByDescending(r => r.Status == ReservationStatus.Active ? 0 : 1)
            .ToListAsync();
    }

    // Cancelar reserva (solo si es del usuario)
    public async Task<(bool Success, string Message)> CancelReservationAsync(int reservationId, int userId)
    {
        var reservation = await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == reservationId);

        if (reservation == null)
        {
            return (false, "Reserva no encontrada");
        }

        if (reservation.UserId != userId)
        {
            return (false, "No puedes cancelar reservas de otros usuarios");
        }

        if (reservation.Status == ReservationStatus.Cancelled)
        {
            return (false, "La reserva ya está cancelada");
        }

        reservation.Status = ReservationStatus.Cancelled;
        await _context.SaveChangesAsync();

        // Cargar datos para el email
        await _context.Entry(reservation).Reference(r => r.Resource).LoadAsync();
        await _context.Entry(reservation).Reference(r => r.User).LoadAsync();

        // Enviar email de cancelación si el usuario tiene email
        if (!string.IsNullOrEmpty(reservation.User.Email))
        {
            _ = Task.Run(async () =>
            {
                await _emailService.SendReservationCancellationAsync(
                    reservation.User.Email,
                    reservation.User.Apartment,
                    reservation.Resource.Name,
                    reservation.Start,
                    reservation.End,
                    reservation.Code
                );
            });
        }

        return (true, "Reserva cancelada exitosamente");
    }

    // Obtener todas las reservas de un recurso en una fecha (para mostrar disponibilidad)
    public async Task<List<Reservation>> GetResourceReservationsByDateAsync(int resourceId, DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);

        return await _context.Reservations
            .Include(r => r.User)
            .Where(r => r.ResourceId == resourceId
                     && r.Start < endOfDay
                     && r.End > startOfDay
                     && r.Status == ReservationStatus.Active)
            .OrderBy(r => r.Start)
            .ToListAsync();
    }
}

