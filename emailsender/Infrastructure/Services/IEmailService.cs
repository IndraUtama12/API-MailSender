using emailsender.Dtos;

namespace emailsender.Infrastructure.Services
{
    public interface IEmailService
    {
        // Mengirim email berdasarkan request dan mencatat log ke database
        Task SendEmailAsync(EmailRequestDto request, CancellationToken cancellationToken = default);
        Task<(bool IsValid, string? ErrorMessage)> ValidateSmtpConfigurationAsync(CancellationToken cancellationToken = default);
    }
}
