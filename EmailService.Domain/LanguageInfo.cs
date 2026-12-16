namespace EmailService.Domain;

public sealed record LanguageInfo(
    string Code,
    string Direction = "ltr"
    );