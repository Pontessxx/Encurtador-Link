namespace Encurtador.Domain.Entities;

public class ShortUrl
{
    public ShortUrl(string shortCode, string longUrl, DateTime createdAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(shortCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(longUrl);

        ShortCode = shortCode;
        LongUrl = longUrl;
        CreatedAt = createdAt;
    }

    public string ShortCode { get; private set; } = null!;
    public string LongUrl { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }}