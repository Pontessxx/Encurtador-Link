namespace Encurtador.WebApi.Tests.Extensions;

public class ErrorResultExtensionTests
{
    private sealed class TestController : ControllerBase;

    [Theory]
    [InlineData(ErrorType.Validation, 400)]
    [InlineData(ErrorType.NotFound, 404)]
    [InlineData((ErrorType)999, 500)]
    public void ToError_MapsErrorTypeToStatusCode(ErrorType type, int expectedStatus)
    {
        var result = new TestController().ToError(new Error(type, "message"));

        Assert.Equal(expectedStatus, result.StatusCode);
        Assert.Equal("message", Assert.IsType<ErrorResponse>(result.Value).Message);
    }
}
