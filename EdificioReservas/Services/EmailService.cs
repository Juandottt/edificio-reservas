using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace EdificioReservas.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<bool> SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            // Configuración desde appsettings.json
            var smtpHost = _configuration["Email:SmtpHost"] ?? "smtp.gmail.com";
            var smtpPort = int.Parse(_configuration["Email:SmtpPort"] ?? "587");
            var smtpUser = _configuration["Email:SmtpUser"];
            var smtpPassword = _configuration["Email:SmtpPassword"];
            var fromEmail = _configuration["Email:FromEmail"] ?? smtpUser;
            var fromName = _configuration["Email:FromName"] ?? "Sistema de Reservas";

            // Si no hay configuración, no enviar (modo desarrollo)
            if (string.IsNullOrEmpty(smtpUser) || string.IsNullOrEmpty(smtpPassword))
            {
                _logger.LogWarning("Email no configurado. Configura Email:SmtpUser y Email:SmtpPassword en appsettings.json");
                return false;
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(fromName, fromEmail));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = body
            };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(smtpUser, smtpPassword);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation($"Email enviado a {to}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error al enviar email a {to}");
            return false;
        }
    }

    public async Task SendReservationConfirmationAsync(string email, string apartment, string resourceName, DateTime start, DateTime end, string code)
    {
        var subject = $"Confirmación de Reserva - {code}";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <h2>Reserva Confirmada</h2>
                <p>Hola,</p>
                <p>Tu reserva ha sido confirmada:</p>
                <ul>
                    <li><strong>Apartamento:</strong> {apartment}</li>
                    <li><strong>Recurso:</strong> {resourceName}</li>
                    <li><strong>Fecha:</strong> {start:dd/MM/yyyy}</li>
                    <li><strong>Horario:</strong> {start:HH:mm} - {end:HH:mm}</li>
                    <li><strong>Código:</strong> {code}</li>
                </ul>
                <p>Gracias por usar el sistema de reservas.</p>
            </body>
            </html>";

        await SendEmailAsync(email, subject, body);
    }

    public async Task SendReservationCancellationAsync(string email, string apartment, string resourceName, DateTime start, DateTime end, string code)
    {
        var subject = $"Reserva Cancelada - {code}";
        var body = $@"
            <html>
            <body style='font-family: Arial, sans-serif;'>
                <h2>Reserva Cancelada</h2>
                <p>Hola,</p>
                <p>Tu reserva ha sido cancelada:</p>
                <ul>
                    <li><strong>Apartamento:</strong> {apartment}</li>
                    <li><strong>Recurso:</strong> {resourceName}</li>
                    <li><strong>Fecha:</strong> {start:dd/MM/yyyy}</li>
                    <li><strong>Horario:</strong> {start:HH:mm} - {end:HH:mm}</li>
                    <li><strong>Código:</strong> {code}</li>
                </ul>
                <p>Si tienes dudas, contacta a la administración.</p>
            </body>
            </html>";

        await SendEmailAsync(email, subject, body);
    }
}

