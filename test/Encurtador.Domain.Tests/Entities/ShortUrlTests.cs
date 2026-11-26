namespace Encurtador.Domain.Tests.Entities;

public class ShortUrlTests
{
    [Fact]
    public void Constructor_WithValidValues_SetsProperties()
    {
        var createdAt = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        var shortUrl = new ShortUrl("abc123", "https://example.com", createdAt);

        Assert.Equal("abc123", shortUrl.ShortCode);
        Assert.Equal("https://example.com", shortUrl.LongUrl);
        Assert.Equal(createdAt, shortUrl.CreatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithBlankShortCode_Throws(string? shortCode)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(
            () => new ShortUrl(shortCode!, "https://example.com", DateTime.UtcNow));

        Assert.Equal("shortCode", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithBlankLongUrl_Throws(string? longUrl)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(
            () => new ShortUrl("abc123", longUrl!, DateTime.UtcNow));

        Assert.Equal("longUrl", exception.ParamName);
    }
}
