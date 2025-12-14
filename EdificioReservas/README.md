# Sistema de Reservas de Espacios Comunes

Sistema simple de reservas para espacios comunes de un edificio desarrollado con .NET 8 y Blazor Server.

## Características

- **Autenticación simple**: Solo Apartamento + PIN (sin nombre, sin email requerido)
- **Registro automático**: La primera vez que ingresas con un apartamento, se crea tu cuenta
- **Cambio de contraseña**: Puedes cambiar tu PIN desde el menú
- **Dos recursos**: Churrasquera y Salón Comunal
- **Turnos fijos**:
  - Turno 1: 12:00-16:00
  - Turno 2: 18:00-23:00
- **Validación de solapes**: No permite reservas que se superpongan
- **Gestión de reservas**: Ver, crear y cancelar reservas propias
- **Notificaciones por email**: (Opcional) Recibe emails al crear o cancelar reservas

## Requisitos

- .NET 8 SDK
- SQLite (se crea automáticamente el archivo `reservas.db`)

## Instalación y Configuración

1. **Restaurar paquetes NuGet**:
```bash
cd EdificioReservas/EdificioReservas
dotnet restore
```

2. **Crear la base de datos**:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

O simplemente ejecutar la aplicación (el seed inicial creará la base de datos si no existe):
```bash
dotnet run
```

3. **Acceder a la aplicación**:
   - Abre tu navegador en `https://localhost:5001` o `http://localhost:5000`
   - La primera vez que ingreses con un apartamento (ej: "101", "102", "201"), se creará automáticamente el usuario

## Base de Datos

### Ubicación
- **Archivo SQLite**: `reservas.db`
- **Ruta completa**: `C:\Users\juanc\OneDrive\Desktop\proyectoApto\EdificioReservas\EdificioReservas\reservas.db`
- Se crea automáticamente al ejecutar la aplicación por primera vez

### Estructura
- **Users**: Apartamento (único), Email (opcional), PIN hasheado
- **Resources**: Nombre del recurso (Churrasquera, Salón Comunal)
- **Reservations**: Reservas con fecha, horario, estado (Active/Cancelled), código único

### Ver los datos
Puedes abrir el archivo `reservas.db` con cualquier visor de SQLite:
- [DB Browser for SQLite](https://sqlitebrowser.org/)
- Extensiones de VS Code: "SQLite Viewer"
- Herramientas online

## Configuración de Email (Opcional)

Para recibir notificaciones por email cuando creas o cancelas una reserva:

1. Edita `appsettings.json` y completa la sección `Email`:
```json
"Email": {
  "SmtpHost": "smtp.gmail.com",
  "SmtpPort": "587",
  "SmtpUser": "tu-email@gmail.com",
  "SmtpPassword": "tu-contraseña-de-aplicacion",
  "FromEmail": "tu-email@gmail.com",
  "FromName": "Sistema de Reservas"
}
```

2. **Para Gmail**:
   - Ve a tu cuenta de Google → Seguridad
   - Activa la verificación en 2 pasos
   - Genera una "Contraseña de aplicación"
   - Usa esa contraseña en `SmtpPassword`

3. **Agregar email a tu cuenta**:
   - Una vez logueado, puedes editar tu perfil para agregar tu email
   - O agregarlo directamente en la base de datos

**Nota**: Si no configuras el email, la aplicación funcionará igual pero no enviará notificaciones.

## Uso

### Login/Registro
1. Ve a `/login`
2. Ingresa tu **Apartamento** (ej: "101", "102", "201", "202")
3. Ingresa tu **PIN**
4. Si es la primera vez, se creará tu cuenta automáticamente
5. Haz clic en "Entrar"

### Cambiar Contraseña
1. Ve a "Cambiar Contraseña" desde el menú
2. Ingresa tu apartamento, PIN actual y nuevo PIN
3. Confirma el nuevo PIN

### Crear una Reserva
1. Desde la página de inicio, selecciona un recurso (Churrasquera o Salón Comunal)
2. Selecciona una fecha
3. Elige un turno disponible
4. Haz clic en "Confirmar Reserva"
5. Si tienes email configurado, recibirás una confirmación

### Ver Mis Reservas
1. Ve a "Mis Reservas" desde el menú
2. Verás todas tus reservas (activas primero)
3. Puedes cancelar reservas activas haciendo clic en "Cancelar"
4. Si tienes email configurado, recibirás una notificación de cancelación

## Estructura del Proyecto

```
EdificioReservas/
├── Models/              # Entidades: User, Resource, Reservation
├── Data/                # DbContext y configuración de EF Core
├── Services/            # AuthService, ReservationService, EmailService
├── Pages/               # Páginas Blazor: Login, Home, Resource, MyReservations, ChangePassword
├── Shared/              # Componentes compartidos: Layout, NavMenu
└── wwwroot/             # Archivos estáticos (CSS, JS)
```

## Seguridad

- Los PINs se almacenan como hash usando PBKDF2 (Rfc2898DeriveBytes)
- Las sesiones se gestionan con cookies HTTP-only
- Solo puedes cancelar tus propias reservas
- Validación de solapes para evitar conflictos

## Notas

- La base de datos SQLite se crea automáticamente en la raíz del proyecto como `reservas.db`
- Los recursos iniciales (Churrasquera y Salón Comunal) se crean automáticamente al iniciar
- Las reservas canceladas no bloquean disponibilidad
- El email es opcional: si no lo configuras, la app funciona igual
