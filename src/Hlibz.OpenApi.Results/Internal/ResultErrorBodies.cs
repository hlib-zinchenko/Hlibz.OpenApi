using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Hlibz.OpenApi.Results.Internal;

/// <summary>
/// The body Hlibz.Results answers an operation's errors with, for <see cref="ErrorBodyOptionsExtensions.UseErrorBody(OpenApiOptions, Func{OpenApiOperationTransformerContext, OpenApiErrorBody?})"/>:
/// the one its declared errors go out as, else the app's default (<see cref="ErrorResponse"/>, or
/// <see cref="ResultEnvelope"/> under <see cref="ResultHttpOptions.UseEnvelope"/>). None for an
/// envelope of the app's own, or one always sent as <c>200</c>.
/// </summary>
internal static class ResultErrorBodies
{
    private const string JsonContentType = "application/json";

    public static OpenApiErrorBody? Of(OpenApiOperationTransformerContext context)
    {
        ResultHttpOptions options = context.ApplicationServices
            .GetService<IOptions<ResultHttpOptions>>()?.Value ?? new ResultHttpOptions();
        DeclaredErrorResponse[] declared =
        [
            .. context.Description.ActionDescriptor.EndpointMetadata
                .OfType<DeclaredErrorsMetadata>()
                .SelectMany(metadata => metadata.Errors),
        ];

        Type? body = declared.Length > 0
            ? declared.Select(error => error.ResponseType).FirstOrDefault(type => type is not null)
            : DefaultBody(options);
        return body is null || (options.EnvelopeAlwaysOk && body == typeof(ResultEnvelope))
            ? null
            : new OpenApiErrorBody(body, JsonContentType);
    }

    private static Type? DefaultBody(ResultHttpOptions options)
    {
        if (!options.UseEnvelope)
        {
            return typeof(ErrorResponse);
        }

        return options.CreateEnvelope is null ? typeof(ResultEnvelope) : null;
    }
}
