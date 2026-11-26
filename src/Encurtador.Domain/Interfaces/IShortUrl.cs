namespace Encurtador.Domain.Interfaces;

public interface IShortUrl
{
    Task<bool> AddAsync( ShortUrl shortUrl);
    Task<ShortUrl?> GetByShortCodeAsync(string shortCode);
}
