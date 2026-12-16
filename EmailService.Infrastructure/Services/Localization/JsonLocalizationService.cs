using System.Text;
using System.Text.Json;
using EmailService.Application.Abstractions;
using EmailService.Domain.enums;

namespace EmailService.Infrastructure.Services.Localization;

public class JsonLocalizationService(string resourcesPath) : ILocalizationService
{
    public async Task<Dictionary<string, string>> GetAsync(
        EmailTemplate template,
        EmailLanguage language)
    {
        var languageInfo = language.GetInfo();

        var fileName =
            $"{template}.{languageInfo.Code}.json";


        var filePath =
            Path.Combine(
                resourcesPath,
                fileName);


        var json =
            await File.ReadAllTextAsync(filePath, Encoding.UTF8);


        var translations =
            JsonSerializer.Deserialize<Dictionary<string, string>>(json);


        return translations
            ?? throw new Exception("Invalid localization file");
    }
}