namespace Encurtador.Application.Services;

public interface IUrlShortService
{
    Task<UrlShortResponse> ShortenAsync(UrlShortRequest request);

    Task<UrlShortResponse> ResolveAsync(string shortCode);
}
