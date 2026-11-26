namespace Encurtador.Domain.Interfaces;

public interface IShortUrl
{
    Task<bool> AddAsync( shortUrl);
    Task<?> GetByShortCodeAsync(string shortCode);
}
