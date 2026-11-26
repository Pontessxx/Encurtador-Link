namespace Encurtador.WebApi.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}")]
public class UrlShortController : ControllerBase
{
    private readonly IUrlShortService _urlShortService;

    public UrlShortController(IUrlShortService urlShortService)
    {
        _urlShortService = urlShortService;
    }

    /// <summary>
    /// Creates a short link for the given URL.
    /// </summary>
    /// <param name="request">The request containing the long URL.</param>
    /// <returns>The created short link.</returns>
    /// <response code="201">Short link created.</response>
    /// <response code="400">Invalid request or invalid URL.</response>
    /// <response code="500">Unexpected error or could not generate a unique short code.</response>
    [HttpPost("shorten")]
    [ProducesResponseType(typeof(UrlShortResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Shorten([FromBody] UrlShortRequest request)
    {
        var result = await _urlShortService.ShortenAsync(request);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : this.ToError(result.Error);
    }

}
