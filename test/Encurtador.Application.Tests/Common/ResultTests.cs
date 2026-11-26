namespace Encurtador.Application.Tests.Common;

public class ResultTests
{
    [Fact]
    public void Success_HasValueAndNoError()
    {
        var result = Result<string>.Success("ok");

        Assert.True(result.IsSuccess);
        Assert.Equal("ok", result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_HasErrorAndNoValue()
    {
        var result = Result<string>.Failure(UrlShortErrors.NotFound);

        Assert.False(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Equal(UrlShortErrors.NotFound, result.Error);
    }
}
