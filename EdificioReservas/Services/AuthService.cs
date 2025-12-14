using System.Security.Cryptography;
using EdificioReservas.Data;
using EdificioReservas.Models;
using Microsoft.EntityFrameworkCore;

namespace EdificioReservas.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuthService(AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }

    // Hash del PIN usando PBKDF2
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

        // Formato: iterations:salt:hash (en base64)
        return $"{iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    // Verificar PIN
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

    // Login o registro (solo apartamento + PIN)
    public async Task<(bool Success, string Message, User? User)> LoginOrRegisterAsync(string apartment, string pin)
    {
        if (string.IsNullOrWhiteSpace(apartment) || string.IsNullOrWhiteSpace(pin))
        {
            return (false, "Apartamento y PIN son requeridos", null);
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Apartment == apartment);

        if (user == null)
        {
            // Registro automático: solo crea el usuario con apartamento y PIN
            user = new User
            {
                Apartment = apartment,
                PinHash = HashPin(pin),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            SetUserSession(user.Id);
            return (true, "Usuario registrado exitosamente", user);
        }
        else
        {
            // Login: validar PIN
            if (!VerifyPin(pin, user.PinHash))
            {
                return (false, "PIN incorrecto", null);
            }

            SetUserSession(user.Id);
            return (true, "Login exitoso", user);
        }
    }

    // Cambiar contraseña
    public async Task<(bool Success, string Message)> ChangePasswordAsync(string apartment, string currentPin, string newPin)
    {
        if (string.IsNullOrWhiteSpace(apartment) || string.IsNullOrWhiteSpace(currentPin) || string.IsNullOrWhiteSpace(newPin))
        {
            return (false, "Todos los campos son requeridos");
        }

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Apartment == apartment);
        if (user == null)
        {
            return (false, "Usuario no encontrado");
        }

        // Verificar PIN actual
        if (!VerifyPin(currentPin, user.PinHash))
        {
            return (false, "PIN actual incorrecto");
        }

        // Actualizar con nuevo PIN
        user.PinHash = HashPin(newPin);
        await _context.SaveChangesAsync();

        return (true, "Contraseña actualizada exitosamente");
    }

    // Obtener usuario actual desde sesión
    public async Task<User?> GetCurrentUserAsync()
    {
        var userId = GetUserIdFromSession();
        if (userId == null) return null;

        return await _context.Users.FindAsync(userId);
    }

    // Logout
    public void Logout()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            httpContext.Session.Clear();
        }
    }

    // Verificar si está autenticado
    public bool IsAuthenticated()
    {
        return GetUserIdFromSession() != null;
    }

    // Gestión de sesión
    private void SetUserSession(int userId)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            httpContext.Session.SetInt32("UserId", userId);
        }
    }

    private int? GetUserIdFromSession()
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext != null)
        {
            return httpContext.Session.GetInt32("UserId");
        }
        return null;
    }
}

