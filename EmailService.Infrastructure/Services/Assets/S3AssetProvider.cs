using EmailService.Application.Abstractions;
using EmailService.Infrastructure.Configurations;
using Microsoft.Extensions.Options;

namespace EmailService.Infrastructure.Services.Assets;

public class S3AssetProvider(
    IOptions<S3Options> options) : IAssetProvider
{
    private readonly S3Options _options = options.Value;

    public string GetUrl(string assetName)
    {
        return $"{_options.BaseUrl}/{assetName}";
    }
}