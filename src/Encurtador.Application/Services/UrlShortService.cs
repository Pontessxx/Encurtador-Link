namespace Encurtador.Application.Services;

public class UrlShortService : IUrlShortService
{
    private readonly IShortUrl _shortUrlRepository;

    public UrlShortService(IShortUrl shortUrlRepository)
    {
        _shortUrlRepository = shortUrlRepository;
    }

    public async Task<UrlShortResponse> ShortenAsync(UrlShortRequest request)
    {
        var longUrl = request.LongUrl?.Trim() ?? string.Empty;

        if (!Uri.TryCreate(longUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new InvalidUrlException("The provided URL is invalid. Use a full http or https URL.");

        // TODO: gerar o short code, criar o ShortUrl e persistir com _shortUrlRepository.AddAsync.
        throw new NotImplementedException("Short code generation was removed.");
    }

    public async Task<UrlShortResponse> ResolveAsync(string shortCode)
    {
        var shortUrl = await _shortUrlRepository.GetByShortCodeAsync(shortCode)
                       ?? throw new ShortUrlNotFoundException("Link not found.");

        return ToResponse(shortUrl);
    }

    private static UrlShortResponse ToResponse(ShortUrl shortUrl) => new()
    {
        LongUrl = shortUrl.LongUrl,
        ShortCode = shortUrl.ShortCode,
        CreatedAt = shortUrl.CreatedAt
    };
}
