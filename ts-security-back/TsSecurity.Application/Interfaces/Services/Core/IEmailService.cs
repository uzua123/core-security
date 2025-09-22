using TsSecurity.Application.DTOs.Email;

namespace TsSecurity.Application.Interfaces.Services.Core
{
    public interface IEmailService
    {
        Task<bool> SendMailAsync(EmailDto email, CancellationToken cancellationToken);
        Task<bool> SendMailAsync2(EmailDto email, CancellationToken cancellationToken);

    }
}
