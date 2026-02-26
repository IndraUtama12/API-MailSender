using emailsender.Domain;

namespace emailsender.Infrastructure.Repository
{
    public interface IEmailLogRepository
    {
        Task AddAsync(EmailLog log, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
