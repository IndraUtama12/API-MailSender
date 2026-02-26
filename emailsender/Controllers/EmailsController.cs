using emailsender.Dtos;
using emailsender.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace emailsender.Controllers
{
    // Controller API untuk endpoint pengiriman email
    [ApiController]
    [Route("api/[controller]")]
    public class EmailsController : ControllerBase
    {
        private readonly IEmailService _emailService;

        // EmailService diinject melalui Dependency Injection
        public EmailsController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        // Endpoint POST api/emails/send untuk mengirim email
        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] EmailRequestDto request, CancellationToken cancellationToken)
        {
            // Validasi sederhana request (bisa diperluas dengan FluentValidation, dsb)
            if (string.IsNullOrWhiteSpace(request.To))
            {
                return BadRequest("Recipient email address is required.");
            }

            try
            {
                // Panggil service untuk mengirim email dan mencatat log
                await _emailService.SendEmailAsync(request, cancellationToken);

                // Jika berhasil, kembalikan status 200 OK
                return Ok(new { message = "Email sent successfully." });
            }
            catch (Exception ex)
            {
                // Jika gagal, kembalikan status 500 dan pesan error
                return StatusCode(500, new { message = "Failed to send email.", error = ex.Message });
            }
        }

        // Endpoint GET api/emails/validate untuk mengecek koneksi SMTP (connect + authenticate)
        [HttpGet("validate")]
        public async Task<IActionResult> Validate(CancellationToken cancellationToken)
        {
            var (isValid, error) = await _emailService.ValidateSmtpConfigurationAsync(cancellationToken);

            if (isValid)
            {
                return Ok(new { message = "SMTP connected and authenticated successfully." });
            }

            return StatusCode(500, new { message = "SMTP validation failed.", error });
        }
    }

}
