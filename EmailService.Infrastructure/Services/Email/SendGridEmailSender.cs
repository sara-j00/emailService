using EmailService.Application.Abstractions;
using EmailService.Application.Features.Emails.Dtos;
using EmailService.Infrastructure.Configurations;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace EmailService.Infrastructure.Services.Email;

public class SendGridEmailSender(
    IOptions<SendGridOptions> options) : IEmailSender
{
    private readonly SendGridOptions _options = options.Value;

    public async Task SendAsync(EmailMessage message)
    {
        var client = new SendGridClient(_options.ApiKey);

        var from = new EmailAddress(
            _options.FromEmail,
            _options.FromName);


        var to = new EmailAddress(
            message.To);


        var email =
            MailHelper.CreateSingleEmail(
                from,
                to,
                message.Subject,
                null,
                message.HtmlBody);


        var response =
            await client.SendEmailAsync(email);


        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"SendGrid failed with status {response.StatusCode}");
        }
    }
}