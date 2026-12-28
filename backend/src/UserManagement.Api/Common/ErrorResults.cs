using ErrorOr;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace UserManagement.Api.Common;

internal static class ErrorResults
{
    public static ActionResult ToProblem(this ControllerBase controller, List<Error> errors)
    {
        if (errors.All(error => error.Type == ErrorType.Validation))
        {
            var modelState = new ModelStateDictionary();
            foreach (var error in errors)
            {
                modelState.AddModelError(error.Code, error.Description);
            }

            return controller.ValidationProblem(modelState);
        }

        var first = errors[0];
        return controller.Problem(
            statusCode: ToStatusCode(first.Type),
            title: first.Description,
            extensions: new Dictionary<string, object?> { ["code"] = first.Code });
    }

    private static int ToStatusCode(ErrorType type)
    {
        return type switch
        {
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}