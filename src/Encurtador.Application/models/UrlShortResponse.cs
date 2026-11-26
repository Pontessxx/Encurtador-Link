namespace Encurtador.Application.Models;

public class UrlShortResponse
{
    public string LongUrl { get; set; } = string.Empty;
    public string ShortCode { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }}
