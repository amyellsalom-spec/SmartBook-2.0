using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using SmartBook.Application.Interfaces;
using SmartBook.Domain.Entities;

namespace SmartBook.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendVerificationEmailAsync(string email, string token)
        {
            var verificationUrl = $"{_configuration["App:BaseUrl"]}/api/auth/confirm-email?token={token}";
            var subject = "Verifica tu cuenta - SmartBook CDI CECAR";
            var body = GetEmailTemplate("Verifica tu cuenta",
                $"Haga clic en el siguiente enlace para verificar su cuenta: <a href='{verificationUrl}'>Verificar Cuenta</a>",
                "Este enlace expirará en 1 hora.");

            await SendEmailAsync(email, subject, body);
        }

        public async Task SendWelcomeEmailAsync(string email, string nombres)
        {
            var subject = "Bienvenido a SmartBook CDI CECAR";
            var body = GetEmailTemplate("¡Bienvenido!",
                $"Su cuenta ha sido verificada exitosamente.<br>Ahora puede acceder al sistema de inventario SmartBook.",
                $"¡Bienvenido, {nombres}!");

            await SendEmailAsync(email, subject, body);
        }

        public async Task SendPasswordResetEmailAsync(string email, string token)
        {
            var resetUrl = $"{_configuration["App:BaseUrl"]}/reset-password?token={token}";
            var subject = "Restablecer Contraseña - SmartBook CDI CECAR";
            var body = GetEmailTemplate("Restablecer Contraseña",
                $"Haga clic en el siguiente enlace para restablecer su contraseña: <a href='{resetUrl}'>Restablecer Contraseña</a>",
                "Este enlace expirará en 1 hora.");

            await SendEmailAsync(email, subject, body);
        }

        public async Task SendPasswordChangedNotificationAsync(string email)
        {
            var subject = "Contraseña Actualizada - SmartBook CDI CECAR";
            var body = GetEmailTemplate("Contraseña Actualizada",
                "Su contraseña ha sido cambiada exitosamente.",
                "Si no realizó este cambio, por favor contacte al administrador.");

            await SendEmailAsync(email, subject, body);
        }

        public async Task SendSaleConfirmationEmailAsync(string email, string nombres, Venta venta)
        {
            var detallesHtml = string.Join("", venta.VentasDetalles.Select(d => $@"
                <tr>
                    <td>{d.Libro.Nombre}</td>
                    <td>{d.Unidades}</td>
                    <td>${d.PrecioUnitario:N0}</td>
                    <td>${d.Subtotal:N0}</td>
                </tr>"));

            var subject = "Confirmación de Compra - SmartBook CDI CECAR";
            var body = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #2c3e50; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; }}
                        .table {{ width: 100%; border-collapse: collapse; }}
                        .table th, .table td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
                        .table th {{ background-color: #f2f2f2; }}
                        .total {{ font-weight: bold; font-size: 1.2em; }}
                        .footer {{ background-color: #f8f9fa; padding: 20px; text-align: center; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>SmartBook CDI CECAR</h1>
                        </div>
                        <div class='content'>
                            <h2>Confirmación de Compra</h2>
                            <p>Estimado(a) {nombres},</p>
                            <p>Su compra ha sido procesada exitosamente.</p>
                            
                            <h3>Detalles de la Venta:</h3>
                            <table class='table'>
                                <thead>
                                    <tr>
                                        <th>Libro</th>
                                        <th>Cantidad</th>
                                        <th>Precio Unitario</th>
                                        <th>Subtotal</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {detallesHtml}
                                </tbody>
                            </table>
                            
                            <p class='total'>Total: ${venta.Total:N0}</p>
                            <p>Número de Recibo: {venta.NumeroReciboPago}</p>
                            <p>Fecha: {venta.Fecha:dd/MM/yyyy HH:mm}</p>
                        </div>
                        <div class='footer'>
                            <p>Centro de Idiomas - Corporación Universitaria del Caribe CECAR</p>
                        </div>
                    </div>
                </body>
                </html>";

            await SendEmailAsync(email, subject, body);
        }

        private string GetEmailTemplate(string title, string content, string additionalInfo = "")
        {
            return $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; }}
                        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
                        .header {{ background-color: #2c3e50; color: white; padding: 20px; text-align: center; }}
                        .content {{ padding: 20px; }}
                        .button {{ background-color: #3498db; color: white; padding: 12px 24px; text-decoration: none; border-radius: 4px; }}
                        .footer {{ background-color: #f8f9fa; padding: 20px; text-align: center; }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>SmartBook CDI CECAR</h1>
                        </div>
                        <div class='content'>
                            <h2>{title}</h2>
                            <p>{content}</p>
                            {(string.IsNullOrEmpty(additionalInfo) ? "" : $"<p>{additionalInfo}</p>")}
                        </div>
                        <div class='footer'>
                            <p>Centro de Idiomas - Corporación Universitaria del Caribe CECAR</p>
                        </div>
                    </div>
                </body>
                </html>";
        }

        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                // En desarrollo, solo escribir en consola
                Console.WriteLine($"=== EMAIL SIMULADO ===");
                Console.WriteLine($"Para: {toEmail}");
                Console.WriteLine($"Asunto: {subject}");
                Console.WriteLine($"Contenido: {body}");
                Console.WriteLine($"======================");

                // En producción, configurar SMTP real
                /*
                var smtpServer = _configuration["Email:SmtpServer"];
                var smtpPort = int.Parse(_configuration["Email:SmtpPort"]!);
                var smtpUsername = _configuration["Email:Username"];
                var smtpPassword = _configuration["Email:Password"];
                var fromEmail = _configuration["Email:FromEmail"];

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail!),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(toEmail);

                using var smtpClient = new SmtpClient(smtpServer, smtpPort)
                {
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                    EnableSsl = true
                };

                await smtpClient.SendMailAsync(mailMessage);
                */
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending email: {ex.Message}");
            }
        }
    }
}