namespace EasyChatz.Services;

/// <summary>
/// Converts a failed result between value types while preserving why it failed.
/// </summary>
public static class ResultExtensions
{
    /// <summary>Whether the result is success, created, or no content.</summary>
    /// <param name="result">The result to test.</param>
    /// <returns><see langword="true"/> for those three statuses.</returns>
    public static bool IsSuccessStatus(this IResult result) =>
        result.Status is ResultStatus.Ok or ResultStatus.Created or ResultStatus.NoContent;

    /// <summary>
    /// Re-shapes a failed <paramref name="result"/> as a <see cref="Result{TTo}"/>, carrying the
    /// status, error messages and validation errors across. Throws on a success, since there
    /// would be no value to carry.
    /// </summary>
    /// <typeparam name="TTo">The value type of the failure that is returned.</typeparam>
    /// <param name="result">A failed result.</param>
    /// <returns>The same failure, with no value.</returns>
    /// <exception cref="InvalidOperationException">The result succeeded.</exception>
    public static Result<TTo> To<TTo>(this IResult result)
    {
        if (result.IsSuccessStatus())
        {
            throw new InvalidOperationException(
                $"{nameof(To)} propagates failures; a successful result cannot be converted to " +
                $"Result<{typeof(TTo).Name}> without a projection.");
        }

        string[] errors = result.Errors?.ToArray() ?? [];

        return result.Status switch
        {
            ResultStatus.NotFound => Result<TTo>.NotFound(errors),
            ResultStatus.Forbidden => Result<TTo>.Forbidden(errors),
            ResultStatus.Unauthorized => Result<TTo>.Unauthorized(errors),
            ResultStatus.Invalid => Result<TTo>.Invalid([.. result.ValidationErrors ?? []]),
            ResultStatus.Conflict => Result<TTo>.Conflict(errors),
            ResultStatus.Unavailable => Result<TTo>.Unavailable(errors),
            ResultStatus.CriticalError => Result<TTo>.CriticalError(errors),
            _ => Result<TTo>.Error(new ErrorList(errors)),
        };
    }

    /// <summary>
    /// The first error, or the first validation message, or a sentence for the status when neither is set.
    /// </summary>
    /// <param name="result">The result to read.</param>
    /// <returns>Text a page can show.</returns>
    public static string GetDisplayMessage(this IResult result)
    {
        string? first = result.Errors?.FirstOrDefault();
        if (!string.IsNullOrWhiteSpace(first))
        {
            return first;
        }

        var validation = result.ValidationErrors?.FirstOrDefault();
        return validation is not null && !string.IsNullOrWhiteSpace(validation.ErrorMessage)
            ? validation.ErrorMessage
            : result.Status switch
            {
                ResultStatus.NotFound => EasyChatzText.Get(EasyChatzStrings.Errors.Gone),
                ResultStatus.Forbidden => EasyChatzText.Get(EasyChatzStrings.Errors.NoPermission),
                ResultStatus.Unauthorized => EasyChatzText.Get(EasyChatzStrings.Errors.SignIn),
                ResultStatus.Conflict => EasyChatzText.Get(EasyChatzStrings.Errors.ConflictGeneric),
                ResultStatus.Invalid => EasyChatzText.Get(EasyChatzStrings.Errors.InvalidValues),
                ResultStatus.Unavailable => EasyChatzText.Get(EasyChatzStrings.Errors.Unavailable),
                _ => EasyChatzText.Get(EasyChatzStrings.Errors.TryAgain),
            };
    }
}