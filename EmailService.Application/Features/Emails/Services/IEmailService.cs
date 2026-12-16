using EmailService.Application.Features.Emails.Dtos;

namespace EmailService.Application.Features.Emails.Services;

public interface IEmailService
{
    Task SendAsync(EmailRequest request);
}