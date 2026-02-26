using emailsender.Domain;
using Microsoft.EntityFrameworkCore;

namespace emailsender.Infrastructure
{
    public class EmailDbContext : DbContext
    {
        public EmailDbContext(DbContextOptions<EmailDbContext> options) : base(options)
        {

        }
        //table konfigurasi email
        public DbSet<EmailConfiguration> EmailConfigurations { get; set; } = default!;
        //table log email
        public DbSet<EmailLog> EmailLogs { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //konfigurasi untuk EmailConfiguration
            modelBuilder.Entity<EmailConfiguration>(entity =>
            {
                entity.ToTable("EmailConfigurations");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Host).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Username).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Password).HasMaxLength(255).IsRequired();
            });

            //konfigurasi untuk EmailLog
            modelBuilder.Entity<EmailLog>(entity =>
            {
                entity.ToTable("EmailLogs");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.To).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Subject).HasMaxLength(255).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
