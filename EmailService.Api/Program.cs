using EmailService.Application.Abstractions;
using EmailService.Application.Features.Emails.Services;
using EmailService.Application.Options;
using EmailService.Infrastructure.Configurations;
using EmailService.Infrastructure.Services.Assets;
using EmailService.Infrastructure.Services.Localization;
using EmailService.Infrastructure.Services.Rendering;
using EmailService.Infrastructure.Services.Email;

var builder = WebApplication.CreateBuilder(args);

// Generate the API document consumed by Swagger UI.
builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.Configure<EmailBrandingOptions>(
    builder.Configuration.GetSection("EmailBranding"));

builder.Services.Configure<S3Options>(
    builder.Configuration.GetSection("S3"));

var templatesPath =
    Path.Combine(
        AppContext.BaseDirectory,
        "Templates");


builder.Services.AddSingleton<ILiquidRenderer>(
    _ => new FluidLiquidRenderer(templatesPath));

var resourcesPath =
    Path.Combine(
        AppContext.BaseDirectory,
        "Localization");

builder.Services.AddSingleton<ILocalizationService>(
    _ => new JsonLocalizationService(resourcesPath));

builder.Services.AddSingleton<IAssetProvider, S3AssetProvider>();

// ResendEmailSender reads the Resend section directly through IConfiguration.
builder.Services.AddHttpClient<IEmailSender, ResendEmailSender>();

builder.Services.AddScoped<IEmailService, EmailService.Application.Features.Emails.Services.EmailService>();

var app = builder.Build();

//app.UseHttpsRedirection();

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("../openapi/v1.json", "Email Service API v1");
});

app.MapControllers();

app.Run();
