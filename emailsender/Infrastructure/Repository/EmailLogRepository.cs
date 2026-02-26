using emailsender.Domain;

namespace emailsender.Infrastructure.Repository
{
    public class EmailLogRepository : IEmailLogRepository
    {
        private readonly EmailDbContext _context;

        public EmailLogRepository(EmailDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(EmailLog log, CancellationToken cancellationToken = default)
        {
            // menambahkan log email ke database
            await _context.EmailLogs.AddAsync(log, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // menyimpan semua perubahan ke sql server
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
