namespace Encurtador.Application.Services;

public interface IUrlShortService
{
    Task<Result<UrlShortResponse>> ShortenAsync(UrlShortRequest request);

    Task<Result<UrlShortResponse>> ResolveAsync(string shortCode);
}
