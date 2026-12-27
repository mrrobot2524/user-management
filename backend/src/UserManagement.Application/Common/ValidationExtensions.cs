

using System.Diagnostics.Contracts;
using System.Text.Json;

using ErrorOr;

using FluentValidation;

namespace UserManagement.Application.Common;

internal static class ValidationExtensions
{
    public static List<Error> GetErrors<T>(this IValidator<T> validator, T instance)
    {
        return validator.Validate(instance).Errors
            .Select(failure => Error.Validation(
                JsonNamingPolicy.CamelCase.ConvertName(failure.PropertyName),
                failure.ErrorMessage))
            .ToList();
    }
}