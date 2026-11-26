namespace Encurtador.WebApi.Controllers;

[ApiController]
[ApiVersionNeutral]
public class RedirectController : ControllerBase
{
    private readonly IUrlShortService _urlShortService;

    public RedirectController(IUrlShortService urlShortService)
    {
        _urlShortService = urlShortService;
    }

    /// <summary>
    /// Redirects the short code to the original URL.
    /// </summary>
    /// <param name="shortCode">The short code.</param>
    /// <returns>A redirect to the original URL.</returns>
    /// <response code="302">Redirects to the original URL.</response>
    /// <response code="404">Link not found.</response>
    /// <response code="500">Unexpected error.</response>
    // A restrição aceita só letras e números, então caminhos como /favicon.ico ficam de fora.
    [HttpGet("/{shortCode:regex(^[[a-zA-Z0-9]]+$)}")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RedirectToLongUrl(string shortCode)
    {
        var result = await _urlShortService.ResolveAsync(shortCode);
        return result.IsSuccess
            ? Redirect(result.Value.LongUrl)
            : this.ToError(result.Error);
    }
}
