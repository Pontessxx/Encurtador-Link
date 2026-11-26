namespace Encurtador.WebApi.Extensions;

public static class ErrorResultExtension
{
    public static ObjectResult ToError(this ControllerBase controller, Error error)
    {
        var status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status500InternalServerError
        };

        return controller.StatusCode(status, new ErrorResponse { Message = error.Message });
    }
}
