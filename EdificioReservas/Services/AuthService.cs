using System.Security.Cryptography;
using EdificioReservas.Data;
using EdificioReservas.Models;
using Microsoft.EntityFrameworkCore;

namespace EdificioReservas.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly AuthState _authState;

    public AuthService(AppDbContext context, AuthState authState)
    {
        _context = context;
        _authState = authState;
    }

    private string HashPin(string pin)
    {
        const int saltSize = 16;
        const int iterations = 10000;
        const int hashSize = 32;

        using var rng = RandomNumberGenerator.Create();
        var salt = new byte[saltSize];
        rng.GetBytes(salt);

        using var pbkdf2 = new Rfc2898DeriveBytes(pin, salt, iterations, HashAlgorithmName.SHA256);
        var hash = pbkdf2.GetBytes(hashSize);

        return $"{iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    private bool VerifyPin(string pin, string pinHash)
    {
        var parts = pinHash.Split(':');
        if (parts.Length != 3) return false;

        var iterations = int.Parse(parts[0]);
        var salt = Convert.FromBase64String(parts[1]);
        var hash = Convert.FromBase64String(parts[2]);

        using var pbkdf2 = new Rfc2898DeriveBytes(pin, salt, iterations, HashAlgorithmName.SHA256);
        var testHash = pbkdf2.GetBytes(hash.Length);

        return hash.SequenceEqual(testHash);
    }

    public async Task<(bool Success, string Message, User? User)> LoginOrRegisterAsync(string apartment, string pin)
    {
        if (string.IsNullOrWhiteSpace(apartment) || string.IsNullOrWhiteSpace(pin))
            return (false, "Apartamento y PIN son requeridos", null);

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Apartment == apartment);

        if (user == null)
        {
            user = new User
            {
                Apartment = apartment.Trim(),
                PinHash = HashPin(pin),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
        else
        {
            if (!VerifyPin(pin, user.PinHash))
                return (false, "PIN incorrecto", null);
        }

        _authState.Login(user.Id);
        return (true, "Login exitoso", user);
    }

    public async Task<(bool Success, string Message)> ChangePasswordAsync(string apartment, string currentPin, string newPin)
    {
        if (string.IsNullOrWhiteSpace(apartment) || string.IsNullOrWhiteSpace(currentPin) || string.IsNullOrWhiteSpace(newPin))
            return (false, "Todos los campos son requeridos");

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Apartment == apartment);
        if (user == null) return (false, "Usuario no encontrado");

        if (!VerifyPin(currentPin, user.PinHash))
            return (false, "PIN actual incorrecto");

        user.PinHash = HashPin(newPin);
        await _context.SaveChangesAsync();

        return (true, "Contraseña actualizada exitosamente");
    }

    public int? GetCurrentUserId() => _authState.UserId;

    public async Task<User?> GetCurrentUserAsync()
    {
        var userId = _authState.UserId;
        if (userId == null) return null;

        return await _context.Users.FindAsync(userId.Value);
    }

    public bool IsAuthenticated() => _authState.IsAuthenticated;

    public void Logout() => _authState.Logout();
}
