namespace Encurtador.Application.Services;

public class UrlShortService : IUrlShortService
{
    private readonly IShortUrl _shortUrlRepository;

    private readonly IShortCodeGenerator _shortCodeGenerator;

    public UrlShortService(IShortUrl shortUrlRepository, IShortCodeGenerator shortCodeGenerator)
    {
        _shortUrlRepository = shortUrlRepository;
        _shortCodeGenerator = shortCodeGenerator;
    }

    public async Task<Result<UrlShortResponse>> ShortenAsync(UrlShortRequest request)
    {
        var longUrl = request.LongUrl?.Trim() ?? string.Empty;

        if (!Uri.TryCreate(longUrl, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            return Result<UrlShortResponse>.Failure(UrlShortErrors.InvalidUrl);

        var shortCode = await _shortCodeGenerator.GenerateAsync();
        var shortUrl = new ShortUrl(shortCode, longUrl, DateTime.UtcNow);

        // Cada código vem de um ID único, então uma colisão é uma falha inesperada.
        if (!await _shortUrlRepository.AddAsync(shortUrl))
            throw new InvalidOperationException($"Short code '{shortCode}' already exists.");

        return Result<UrlShortResponse>.Success(ToResponse(shortUrl));
    }

    public async Task<Result<UrlShortResponse>> ResolveAsync(string shortCode)
    {
        var shortUrl = await _shortUrlRepository.GetByShortCodeAsync(shortCode);

        if (shortUrl is null)
            return Result<UrlShortResponse>.Failure(UrlShortErrors.NotFound);

        return Result<UrlShortResponse>.Success(ToResponse(shortUrl));
    }

    private static UrlShortResponse ToResponse(ShortUrl shortUrl) => new()
    {
        LongUrl = shortUrl.LongUrl,
        ShortCode = shortUrl.ShortCode,
        CreatedAt = shortUrl.CreatedAt
    };
}
