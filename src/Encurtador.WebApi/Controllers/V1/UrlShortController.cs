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
        var response = await _urlShortService.ShortenAsync(request);
        return StatusCode(StatusCodes.Status201Created, response);
    }

    /// <summary>
    /// Gets the short link data for the given short code.
    /// </summary>
    /// <param name="shortCode">The short code.</param>
    /// <returns>The short link data.</returns>
    /// <response code="200">Short link found.</response>
    /// <response code="404">Link not found.</response>
    /// <response code="500">Unexpected error.</response>
    [HttpGet("list/{shortCode}")]
    [ProducesResponseType(typeof(UrlShortResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Resolve(string shortCode)
    {
        var response = await _urlShortService.ResolveAsync(shortCode);
        return Ok(response);
    }
}
