using SmartBook.Domain.Entities;

namespace SmartBook.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendVerificationEmailAsync(string email, string token);
        Task SendWelcomeEmailAsync(string email, string nombres);
        Task SendPasswordResetEmailAsync(string email, string token);
        Task SendPasswordChangedNotificationAsync(string email);
        Task SendSaleConfirmationEmailAsync(string email, string nombres, Venta venta);
    }
}