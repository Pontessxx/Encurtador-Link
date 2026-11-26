namespace Encurtador.WebApi.Tests.Controllers;

public sealed class UrlShortControllerTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _client;

    public UrlShortControllerTests()
    {
        _factory.Generator.GenerateAsync().Returns("abc123");
        _factory.Repository.AddAsync(Arg.Any<ShortUrl>()).Returns(true);
        _client = _factory.CreateApiClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Shorten_WithValidUrl_Returns201WithShortUrl()
    {
        var response = await _client.PostAsJsonAsync(
            "/v1/shorten", new UrlShortRequest { LongUrl = "https://example.com" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<UrlShortResponse>();
        Assert.NotNull(body);
        Assert.Equal("abc123", body.ShortCode);
        Assert.Equal("https://example.com", body.LongUrl);
    }

    [Fact]
    public async Task Shorten_WithInvalidUrl_Returns400()
    {
        var response = await _client.PostAsJsonAsync(
            "/v1/shorten", new UrlShortRequest { LongUrl = "not-a-url" });

        await AssertError(response, HttpStatusCode.BadRequest, UrlShortErrors.InvalidUrl.Message);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("")]
    [InlineData("{ invalid json")]
    public async Task Shorten_WithInvalidBody_Returns400(string json)
    {
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/v1/shorten", content);

        await AssertError(response, HttpStatusCode.BadRequest, "The request is invalid.");
    }

    [Fact]
    public async Task Shorten_WhenCodeAlreadyExists_Returns500()
    {
        _factory.Repository.AddAsync(Arg.Any<ShortUrl>()).Returns(false);

        var response = await _client.PostAsJsonAsync(
            "/v1/shorten", new UrlShortRequest { LongUrl = "https://example.com" });

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
    }

    private static async Task AssertError(HttpResponseMessage response, HttpStatusCode status, string message)
    {
        Assert.Equal(status, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ErrorResponse>();
        Assert.Equal(message, body?.Message);
    }
}
