namespace Encurtador.Domain.Entities;

public class ShortUrl
{
    public string ShortCode { get; private set; } = null!;
    public string LongUrl { get; private set; } = null!;
    public bool IsCustom { get; private set; }
    public DateTime CreatedAt { get; private set; }}