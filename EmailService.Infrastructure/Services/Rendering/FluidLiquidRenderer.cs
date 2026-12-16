using EmailService.Application.Abstractions;
using EmailService.Domain.enums;
using Fluid;

namespace EmailService.Infrastructure.Services.Rendering;

public class FluidLiquidRenderer(string templatesPath) : ILiquidRenderer
{
    private readonly FluidParser _parser = new FluidParser();

    public async Task<string> RenderStringAsync(
        string template,
        Dictionary<string, object> model)
    {
        var fluidTemplate =
            _parser.Parse(template);

        var context =
            new TemplateContext(model);

        return await fluidTemplate.RenderAsync(context);
    }


    public async Task<string> RenderTemplateAsync(
        EmailTemplate template,
        Dictionary<string, object> model)
    {
        var path =
            Path.Combine(
                templatesPath,
                $"{template}.liquid");

        Console.WriteLine(path);
        Console.WriteLine(File.Exists(path));
        Console.WriteLine(Directory.Exists(Path.GetDirectoryName(path)!));

        var content =
            await File.ReadAllTextAsync(path);


        return await RenderStringAsync(
            content,
            model);
    }


    public async Task<string> RenderLayoutAsync(
        Dictionary<string, object> model)
    {
        var path =
            Path.Combine(
                templatesPath,
                "Layouts",
                "Base.liquid");

        var content =
            await File.ReadAllTextAsync(path);


        return await RenderStringAsync(
            content,
            model);
    }
}