using EmailService.Domain.enums;

namespace EmailService.Application.Features.Emails.Dtos;

public class EmailRequest
{
    public required string To { get; set; }

    public EmailTemplate Template { get; set; }

    public EmailLanguage Language { get; set; }

    public Dictionary<string, object> Data { get; set; } = new();
}