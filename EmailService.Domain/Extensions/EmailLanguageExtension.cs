namespace EmailService.Domain.enums;

public static class EmailLanguageExtensions
{
    public static LanguageInfo GetInfo(this EmailLanguage language)
    {
        return language switch
        {
            EmailLanguage.English => new LanguageInfo("en", "ltr"),
            EmailLanguage.Arabic => new LanguageInfo("ar", "rtl"),

            _ => throw new ArgumentOutOfRangeException(nameof(language))
        };
    }
}