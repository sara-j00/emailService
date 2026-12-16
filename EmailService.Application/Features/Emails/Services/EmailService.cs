using EmailService.Application.Abstractions;
using EmailService.Application.Features.Emails.Dtos;
using EmailService.Application.Options;
using EmailService.Domain.enums;
using Microsoft.Extensions.Options;

namespace EmailService.Application.Features.Emails.Services;

public class EmailService(
    IEmailSender emailSender,
    ILiquidRenderer renderer,
    ILocalizationService localization,
    IAssetProvider assetProvider,
    IOptions<EmailBrandingOptions> brandingOptions) : IEmailService
{
    private readonly EmailBrandingOptions _branding = brandingOptions.Value;

    public async Task SendAsync(EmailRequest request)
    {
        // 1. Raw translations - may contain {{ }} placeholders referencing Data
        var translations = await localization.GetAsync(request.Template, request.Language);

        // 2. Resolve those placeholders against runtime Data BEFORE merging.
        //    "أهلا {{UserName}}" + {UserName: "Ahmad"} -> "أهلا Ahmad"
        var resolvedTranslations = new Dictionary<string, object>();
        foreach (var (key, value) in translations)
            resolvedTranslations[key] = await renderer.RenderStringAsync(value, request.Data);

        // 3. Body model = business data + resolved translations (translations win on clash)
        var model = new Dictionary<string, object>(request.Data);
        foreach (var (key, value) in resolvedTranslations)
            model[key] = value;

        // 4. Render body
        var body = await renderer.RenderTemplateAsync(request.Template, model);

        // 5. Layout model - branding + direction, not email-specific
        var languageInfo = request.Language.GetInfo();
        var layoutModel = new Dictionary<string, object>
        {
            ["Body"] = body,
            ["LogoUrl"] = assetProvider.GetUrl(_branding.LogoAssetKey),
            ["CompanyName"] = _branding.CompanyName,
            ["Direction"] = languageInfo.Direction,
            ["Lang"] = languageInfo.Code
        };

        // 6. Inject body into shared layout
        var html = await renderer.RenderLayoutAsync(layoutModel);

        // 7. Subject was already resolved in step 2
        resolvedTranslations.TryGetValue("Subject", out var subjectValue);
        var subject = subjectValue as string ?? request.Template.ToString();

        // 8. Send
        await emailSender.SendAsync(new EmailMessage
        {
            To = request.To,
            Subject = subject,
            HtmlBody = html
        });
    }
}