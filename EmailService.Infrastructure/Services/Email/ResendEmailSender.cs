using System.Net.Http.Headers;
using System.Net.Http.Json;
using EmailService.Application.Abstractions;
using EmailService.Application.Features.Emails.Dtos;
using Microsoft.Extensions.Configuration;

namespace EmailService.Infrastructure.Services.Email;

public class ResendEmailSender(
    HttpClient client,
    IConfiguration configuration) : IEmailSender
{
    public async Task SendAsync(EmailMessage message)
    {
        var apiKey = configuration["Resend:ApiKey"];
        var fromEmail = configuration["Resend:FromEmail"];
        var fromName = configuration["Resend:FromName"];

        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Resend:ApiKey is not configured.");

        if (string.IsNullOrWhiteSpace(fromEmail))
            throw new InvalidOperationException("Resend:FromEmail is not configured.");

        using var request = new HttpRequestMessage(
            HttpMethod.Post, "https://api.resend.com/emails");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = JsonContent.Create(new
        {
            from = string.IsNullOrWhiteSpace(fromName)
                ? fromEmail
                : $"{fromName} <{fromEmail}>",
            to = new[] { message.To },
            subject = message.Subject,
            html = message.HtmlBody
        });

        using var response = await client.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Resend failed with status {(int)response.StatusCode} ({response.StatusCode}). Check the Resend dashboard for details.",
                null,
                response.StatusCode);
        }
    }
}
