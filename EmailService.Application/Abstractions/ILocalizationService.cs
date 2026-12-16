using EmailService.Domain.enums;

namespace EmailService.Application.Abstractions;

public interface ILocalizationService
{
    Task<Dictionary<string, string>> GetAsync(
        EmailTemplate template,
        EmailLanguage language);
}