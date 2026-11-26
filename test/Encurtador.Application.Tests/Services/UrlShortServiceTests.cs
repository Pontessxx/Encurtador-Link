namespace Encurtador.Application.Tests.Services;

public class UrlShortServiceTests
{
    private readonly IShortUrl _repository = Substitute.For<IShortUrl>();
    private readonly IShortCodeGenerator _generator = Substitute.For<IShortCodeGenerator>();
    private readonly UrlShortService _service;

    public UrlShortServiceTests()
    {
        _generator.GenerateAsync().Returns("abc123");
        _repository.AddAsync(Arg.Any<ShortUrl>()).Returns(true);
        _service = new UrlShortService(_repository, _generator);
    }

    [Theory]
    [InlineData("http://example.com")]
    [InlineData("https://example.com/path?q=1")]
    public async Task ShortenAsync_WithValidUrl_SavesAndReturnsShortUrl(string longUrl)
    {
        var before = DateTime.UtcNow;

        var result = await _service.ShortenAsync(new UrlShortRequest { LongUrl = longUrl });

        Assert.True(result.IsSuccess);
        Assert.Equal("abc123", result.Value.ShortCode);
        Assert.Equal(longUrl, result.Value.LongUrl);
        Assert.InRange(result.Value.CreatedAt, before, DateTime.UtcNow);
        await _repository.Received(1).AddAsync(
            Arg.Is<ShortUrl>(s => s.ShortCode == "abc123" && s.LongUrl == longUrl));
    }

    [Fact]
    public async Task ShortenAsync_TrimsUrl()
    {
        var result = await _service.ShortenAsync(
            new UrlShortRequest { LongUrl = "  https://example.com  " });

        Assert.True(result.IsSuccess);
        Assert.Equal("https://example.com", result.Value.LongUrl);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("example.com")]
    [InlineData("/relative/path")]
    [InlineData("ftp://example.com")]
    [InlineData("javascript:alert(1)")]
    public async Task ShortenAsync_WithInvalidUrl_ReturnsErrorWithoutSaving(string? longUrl)
    {
        var result = await _service.ShortenAsync(new UrlShortRequest { LongUrl = longUrl! });

        Assert.Equal(UrlShortErrors.InvalidUrl, result.Error);
        await _generator.DidNotReceive().GenerateAsync();
        await _repository.DidNotReceive().AddAsync(Arg.Any<ShortUrl>());
    }

    [Fact]
    public async Task ShortenAsync_WhenCodeAlreadyExists_Throws()
    {
        _repository.AddAsync(Arg.Any<ShortUrl>()).Returns(false);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ShortenAsync(new UrlShortRequest { LongUrl = "https://example.com" }));
    }

    [Fact]
    public async Task ResolveAsync_WhenFound_ReturnsShortUrl()
    {
        var shortUrl = new ShortUrl("abc123", "https://example.com", DateTime.UtcNow);
        _repository.GetByShortCodeAsync("abc123").Returns(shortUrl);

        var result = await _service.ResolveAsync("abc123");

        Assert.True(result.IsSuccess);
        Assert.Equal(shortUrl.ShortCode, result.Value.ShortCode);
        Assert.Equal(shortUrl.LongUrl, result.Value.LongUrl);
        Assert.Equal(shortUrl.CreatedAt, result.Value.CreatedAt);
    }

    [Fact]
    public async Task ResolveAsync_WhenMissing_ReturnsNotFound()
    {
        _repository.GetByShortCodeAsync("missing").Returns((ShortUrl?)null);

        var result = await _service.ResolveAsync("missing");

        Assert.Equal(UrlShortErrors.NotFound, result.Error);
    }
}
