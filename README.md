# EdificioReservas

**Estado:** 65% en desarrollo — App funcional, sin Docker ni deploy

App web Blazor Server para reserva de espacios comunes en un edificio residencial.
Login simple por número de apartamento + PIN, sin necesidad de email ni registro previo.

---

## Features

| Feature | Estado |
|---------|--------|
| Login/registro automático por apartamento + PIN | ✅ Implementado |
| Reservar espacios (Churrasquera, Salón Comunal) | ✅ Implementado |
| Ver y cancelar mis reservas | ✅ Implementado |
| Validación de solapamiento de horarios | ✅ Implementado |
| Cambio de contraseña (PIN) | ✅ Implementado |
| Notificaciones por email al reservar/cancelar | ✅ Implementado (opcional) |
| Autenticación segura (PBKDF2 hash) | ✅ Implementado |
| Panel de administración | ❌ Pendiente |
| Notificaciones en tiempo real | ❌ Pendiente |
| Deploy en contenedor | ❌ Pendiente |

---

## Tech Stack

| Capa | Tecnologías |
|------|-------------|
| **Framework** | .NET 8, Blazor Server |
| **Base de datos** | SQLite (EF Core, auto-creada al iniciar) |
| **Autenticación** | Cookies HTTP-only, PBKDF2 para hashing de PINs |
| **Email** | SMTP (Gmail compatible) |
| **UI** | Blazor Components, CSS |

---

## Quickstart

### Local (sin Docker)

```bash
git clone <repo>
cd EdificioReservas/EdificioReservas

dotnet restore
dotnet run
```

- La base de datos SQLite se crea automáticamente en la primera ejecución.
- Acceder: https://localhost:5001 (o http://localhost:5000)
- Primera vez: ingresá número de apartamento (ej: "101") + PIN → se crea tu cuenta automáticamente.

### Notificaciones por email (opcional)

Editar `appsettings.json`:

```json
"Email": {
  "SmtpHost": "smtp.gmail.com",
  "SmtpPort": "587",
  "SmtpUser": "tu-email@gmail.com",
  "SmtpPassword": "tu-contrasena-de-aplicacion"
}
```

Sin esta configuración, la app funciona igual sin enviar emails.

---

## Estructura del Código

```
EdificioReservas/
├── Models/          # Entidades: User, Resource, Reservation, ReservationStatus
├── Data/            # AppDbContext (EF Core + SQLite)
├── Services/        # AuthService, ReservationService, EmailService, AuthState
├── Pages/           # Páginas Blazor: Login, Home, Resource, MyReservations, ChangePassword
├── Shared/          # Componentes compartidos: MainLayout, NavMenu, RedirectToLogin
└── wwwroot/         # Archivos estáticos (CSS)
```

**Arquitectura:** Monolítica (Blazor Server) — lógica, UI y datos en un solo proyecto.

---

## Flujo de uso

1. `/login` → ingresar apartamento + PIN
2. Primera vez: se crea cuenta automáticamente
3. Seleccionar recurso desde Home
4. Elegir fecha y turno disponible (Turno 1: 12-16hs, Turno 2: 18-23hs)
5. Confirmar reserva
6. Ver y cancelar en "Mis Reservas"

---

## Aprendizajes Clave

1. **Blazor Server vs React** — Componentes C# que mantienen estado en servidor via SignalR. Sin JavaScript para la lógica, todo en C#.
2. **SQLite con EF Core** — Base de datos en un archivo, ideal para proyectos pequeños. Sin servidor de BD separado.
3. **PBKDF2 para hashing** — Alternativa a BCrypt nativa de .NET, más fácil de configurar en proyectos simples.
4. **AuthState como servicio** — Patrón para manejar sesión de usuario en Blazor (equivalente al Context de React).

---

## Problemas Conocidos / Pendiente

- [ ] Docker Compose para deploy
- [ ] Panel de admin para gestionar todas las reservas
- [ ] Soporte para más de 2 recursos/espacios
- [ ] La ruta de `reservas.db` en el README está hardcodeada a un path local

---

## Contacto

**Juan Constantin** — Junior Full-Stack Developer | ORT Uruguay  
📧 juanconstantinb@gmail.com  
💼 Disponibilidad: Part-time 4-6 hs/día
