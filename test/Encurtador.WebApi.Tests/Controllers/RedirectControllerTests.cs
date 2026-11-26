namespace Encurtador.WebApi.Tests.Controllers;

public sealed class RedirectControllerTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public RedirectControllerTests() => _client = _factory.CreateApiClient();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Redirect_WhenFound_Returns302ToLongUrl()
    {
        _factory.Repository.GetByShortCodeAsync("abc123")
            .Returns(new ShortUrl("abc123", "https://example.com/page", DateTime.UtcNow));

        var response = await _client.GetAsync("/abc123");

        Assert.Equal(HttpStatusCode.Found, response.StatusCode);
        Assert.Equal("https://example.com/page", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Redirect_WhenMissing_Returns404()
    {
        _factory.Repository.GetByShortCodeAsync("missing").Returns((ShortUrl?)null);

        var response = await _client.GetAsync("/missing");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.Equal(UrlShortErrors.NotFound.Message, body?.Message);
    }

    [Theory]
    [InlineData("/favicon.ico")]
    [InlineData("/abc-123")]
    public async Task Redirect_WithNonAlphanumericCode_DoesNotQueryRepository(string path)
    {
        var response = await _client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await _factory.Repository.DidNotReceive().GetByShortCodeAsync(Arg.Any<string>());
    }
}
