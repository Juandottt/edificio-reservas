namespace EdificioReservas.Services;

public class AuthState
{
    public int? UserId { get; private set; }

    public bool IsAuthenticated => UserId.HasValue;

    public void Login(int userId) => UserId = userId;

    public void Logout() => UserId = null;
}