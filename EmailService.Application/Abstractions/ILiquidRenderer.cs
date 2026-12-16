using EmailService.Domain.enums;

namespace EmailService.Application.Abstractions;

public interface ILiquidRenderer
{
    Task<string> RenderStringAsync(
        string template,
        Dictionary<string, object> model);

    Task<string> RenderTemplateAsync(
        EmailTemplate template,
        Dictionary<string, object> model);

    Task<string> RenderLayoutAsync(
        Dictionary<string, object> model);
}