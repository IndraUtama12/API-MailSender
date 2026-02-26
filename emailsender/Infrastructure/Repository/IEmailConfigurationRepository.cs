using emailsender.Domain;

namespace emailsender.Infrastructure.Repository
{
    public interface IEmailConfigurationRepository
    {
        Task<EmailConfiguration> GetActiveAsync(CancellationToken cancellationToken = default);
    }
}
