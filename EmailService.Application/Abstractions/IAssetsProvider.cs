namespace EmailService.Application.Abstractions;

public interface IAssetProvider
{
    string GetUrl(string assetName);
}