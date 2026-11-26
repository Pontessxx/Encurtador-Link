namespace Encurtador.Application.Common;

public static class UrlShortErrors
{
    public static readonly Error InvalidUrl =
        new(ErrorType.Validation, "The provided URL is invalid. Use a full http or https URL.");

    public static readonly Error NotFound =
        new(ErrorType.NotFound, "Link not found.");
}
