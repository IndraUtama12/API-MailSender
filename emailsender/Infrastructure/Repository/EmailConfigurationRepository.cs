using emailsender.Domain;
using Microsoft.EntityFrameworkCore;

namespace emailsender.Infrastructure.Repository
{
    public class EmailConfigurationRepository : IEmailConfigurationRepository
    {
        private readonly EmailDbContext _context;

        public EmailConfigurationRepository(EmailDbContext context)
        {
            _context = context;
        }

        public async Task<EmailConfiguration> GetActiveAsync(CancellationToken cancellationToken = default)
        {
            // mengambil konfigurasi email yang aktif
            return await _context.EmailConfigurations.AsNoTracking().FirstOrDefaultAsync(x => x.IsActive, cancellationToken);
        }
    }
}
