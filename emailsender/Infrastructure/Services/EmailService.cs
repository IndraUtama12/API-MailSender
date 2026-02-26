using emailsender.Domain;
using emailsender.Dtos;
using emailsender.Infrastructure.Repository;
using MailKit.Security;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.Extensions.Logging;

namespace emailsender.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IEmailConfigurationRepository _configRepo;
        private readonly IEmailLogRepository _logRepo;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IEmailConfigurationRepository configRepo, IEmailLogRepository logRepo, ILogger<EmailService> logger)
        {
            _configRepo = configRepo;
            _logRepo = logRepo;
            _logger = logger;
        }

        public async Task SendEmailAsync(EmailRequestDto request, CancellationToken cancellationToken = default)
        {
            //ambil konfigurasi SMTP yang aktif dari database
            var config = await _configRepo.GetActiveAsync(cancellationToken);
            if (config == null)
            {
                throw new InvalidOperationException("Email configuration is not set in database.");
            }

            //siapkan entity log terlebih dahulu (akan diupdate statusnya nanti)
            var log = new EmailLog
            {
                To = request.To,
                Subject = request.Subject,
                Body = request.Body,
                SentAtUtc = DateTime.UtcNow
            };

            try
            {
                //bangun objek email menggunakan Mimekit
                var message = new MimeMessage();
                //dari : gunakan username sebagai alamat pengirim
                message.From.Add(new MailboxAddress("No Reply", config.Username));
                //ke : alamat tujuan dari request
                message.To.Add(MailboxAddress.Parse(request.To));
                message.Subject = request.Subject;

                // Body email sederhana (bisa diubah ke HTML jika diperlukan)
                message.Body = new TextPart("plain")
                {
                    Text = request.Body
                };

                // Mengirim email menggunakan MailKit SmtpClient
                using var smtp = new SmtpClient();

                // Jenis keamanan ditentukan dari flag EnableSsl
                var secureSocket = config.Port switch
                {
                    465 => SecureSocketOptions.SslOnConnect,
                    587 => SecureSocketOptions.StartTls,
                    _ => config.EnableSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTlsWhenAvailable
                };

                await smtp.ConnectAsync(config.Host, config.Port, secureSocket, cancellationToken);

                // Autentikasi ke server SMTP
                await smtp.AuthenticateAsync(config.Username, config.Password, cancellationToken);

                // Kirim email
                await smtp.SendAsync(message, cancellationToken);

                // Putuskan koneksi
                await smtp.DisconnectAsync(true, cancellationToken);

                // Jika berhasil, set log sukses
                log.IsSuccess = true;
                log.ErrorMessage = null;

                _logger.LogInformation("Email sent successfully to {To}", request.To);

            }
            catch (Exception ex)
            {

                // Jika gagal, set log gagal dan simpan pesan error
                log.IsSuccess = false;
                log.ErrorMessage = ex.Message;

                _logger.LogError(ex, "Failed to send email to {To}", request.To);

                // Tetap lempar kembali exception supaya controller tahu ada kegagalan
                throw;

            }
            finally
            {
                // Simpan log ke database apapun hasilnya (sukses/gagal)
                await _logRepo.AddAsync(log, cancellationToken);
                await _logRepo.SaveChangesAsync(cancellationToken);
            }
        }

             public async Task<(bool IsValid, string? ErrorMessage)> ValidateSmtpConfigurationAsync(CancellationToken cancellationToken = default)
        {
            var config = await _configRepo.GetActiveAsync(cancellationToken);
            if (config == null)
            {
                return (false, "Email configuration is not set in database.");
            }

            using var smtp = new SmtpClient();
            try
            {
                var secureSocket = config.Port switch
                {
                    465 => SecureSocketOptions.SslOnConnect,
                    587 => SecureSocketOptions.StartTls,
                    _ => config.EnableSsl ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTlsWhenAvailable
                };

                await smtp.ConnectAsync(config.Host, config.Port, secureSocket, cancellationToken);

                // authenticate using username + app password (or real password)
                await smtp.AuthenticateAsync(config.Username, config.Password, cancellationToken);

                // optional lightweight check
                await smtp.NoOpAsync(cancellationToken);

                await smtp.DisconnectAsync(true, cancellationToken);

                return (true, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "SMTP validation failed for host {Host}:{Port}", config.Host, config.Port);
                try
                {
                    if (smtp.IsConnected)
                    {
                        await smtp.DisconnectAsync(true, cancellationToken);
                    }
                }
                catch
                {
                    // ignore disconnect errors
                }

                return (false, ex.Message);
            } 

        }
    }
}
