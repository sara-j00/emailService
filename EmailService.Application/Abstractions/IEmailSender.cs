using EmailService.Application.Features.Emails.Dtos;

namespace EmailService.Application.Abstractions;

public interface IEmailSender
{
    Task SendAsync(EmailMessage message);
}