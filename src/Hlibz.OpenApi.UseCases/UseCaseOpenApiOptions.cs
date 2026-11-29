using Microsoft.AspNetCore.Http;

namespace Hlibz.OpenApi;

/// <summary>Options for <see cref="UseCaseOpenApiOptionsExtensions.AddUseCases"/>.</summary>
public sealed class UseCaseOpenApiOptions
{
    /// <summary>
    /// Gets or sets the type of the <c>400</c> body an invalid use case is answered with. Defaults to
    /// <see cref="HttpValidationProblemDetails"/>; set the one your app writes, such as Hlibz.Results'
    /// <c>ErrorResponse</c>.
    /// </summary>
    public Type ValidationResponseType { get; set; } = typeof(HttpValidationProblemDetails);

    /// <summary>
    /// Gets or sets the content type of the <c>400</c> body. Defaults to <see langword="null"/>:
    /// <c>application/problem+json</c> when the app registers an <c>IProblemDetailsService</c>,
    /// <c>application/json</c> otherwise.
    /// </summary>
    public string? ValidationContentType { get; set; }

    /// <summary>
    /// Gets or sets the <c>400</c>'s description. Defaults to "The request didn't pass validation.".
    /// </summary>
    public string ValidationDescription { get; set; } = "The request didn't pass validation.";

    /// <summary>
    /// Gets or sets the type of the body the ambient errors filters declare are answered with
    /// (<c>AddUseCaseFilter&lt;TFilter&gt;(errors)</c>, such as <c>409 concurrency_conflict</c>).
    /// Defaults to <see langword="null"/>: <see cref="ValidationResponseType"/>.
    /// </summary>
    public Type? ErrorResponseType { get; set; }

    /// <summary>
    /// Gets or sets the HTTP status code each <see cref="ResultStatus"/> goes out with, for the
    /// errors filters declare. Defaults to Hlibz.Results.AspNetCore's defaults (<c>Conflict</c>
    /// 409, <c>Forbidden</c> 403, ...); set it to match <c>ResultHttpOptions.StatusCodes</c> if you
    /// changed those.
    /// </summary>
    public Func<ResultStatus, int> StatusCodeOf { get; set; } = DefaultStatusCodeOf;

    /// <summary>Hlibz.Results.AspNetCore's default status codes.</summary>
    /// <param name="status">The result status.</param>
    /// <returns>Its HTTP status code.</returns>
    public static int DefaultStatusCodeOf(ResultStatus status) => status switch
    {
        ResultStatus.NotFound => StatusCodes.Status404NotFound,
        ResultStatus.Unauthorized => StatusCodes.Status401Unauthorized,
        ResultStatus.Forbidden => StatusCodes.Status403Forbidden,
        ResultStatus.Conflict => StatusCodes.Status409Conflict,
        ResultStatus.Unavailable => StatusCodes.Status503ServiceUnavailable,
        ResultStatus.TooManyRequests => StatusCodes.Status429TooManyRequests,
        _ => StatusCodes.Status400BadRequest,
    };
}
