using emailsender.Infrastructure;
using emailsender.Infrastructure.Repository;
using emailsender.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;

var builder = WebApplication.CreateBuilder(args);

// Tambahkan DbContext dengan koneksi ke SQL Server
// Catatan: koneksi tetap boleh di appsettings.json atau user-secrets,
// yang penting konfigurasi SMTP TIDAK di appsettings.
builder.Services.AddDbContext<EmailDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Registrasi repository ke DI container
builder.Services.AddScoped<IEmailConfigurationRepository, EmailConfigurationRepository>();
builder.Services.AddScoped<IEmailLogRepository, EmailLogRepository>();

// Registrasi service email ke DI container
builder.Services.AddScoped<IEmailService, EmailService>();

// Tambahkan controller (Web API)
builder.Services.AddControllers();

// Tambahkan Swagger jika perlu untuk testing
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Aktifkan Swagger di environment Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

