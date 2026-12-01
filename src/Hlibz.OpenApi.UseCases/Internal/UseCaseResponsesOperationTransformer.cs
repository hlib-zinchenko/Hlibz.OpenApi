using System.Globalization;

using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Hlibz.OpenApi.UseCases.Internal;

/// <summary>
/// Documents what a use case can fail with outside its handler on every operation whose handler
/// takes the handler of a use case (as <see cref="IUseCaseCatalog"/> says): the <c>400</c> an
/// invalid use case is answered with, when it can fail validation, and a response per status the
/// ambient errors its filters declare go out with (<c>409</c> for <see cref="ConcurrencyConflict"/>),
/// each unless the operation already documents that status.
/// </summary>
/// <param name="settings">The options.</param>
/// <param name="document">The document's options, for the body its errors use.</param>
internal sealed class UseCaseResponsesOperationTransformer(UseCaseOpenApiOptions settings, OpenApiOptions document)
    : IOpenApiOperationTransformer
{
    private const string SchemaIdKey = "x-schema-id";
    private const string ValidationStatusCode = "400";

    public async Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.Description.ActionDescriptor.EndpointMetadata.OfType<MethodInfo>().FirstOrDefault()
                is not { } handler
            || context.ApplicationServices.GetService<IUseCaseCatalog>() is not { } catalog
            || UseCaseOf(handler, catalog) is not { } useCase)
        {
            return;
        }

        if (useCase.CanFailValidation && operation.Responses?.ContainsKey(ValidationStatusCode) != true)
        {
            (Type type, string? contentType) = Body(context, settings.ValidationResponseType);
            await AddAsync(
                    operation,
                    context,
                    ValidationStatusCode,
                    type,
                    contentType,
                    settings.ValidationDescription,
                    cancellationToken)
                .ConfigureAwait(false);
        }

        foreach (IGrouping<int, ErrorDescriptor> status in FilterErrorsOf(useCase, catalog)
            .Select(ErrorDescriptor.For)
            .GroupBy(error => settings.StatusCodeOf(error.Status)))
        {
            string key = status.Key.ToString(CultureInfo.InvariantCulture);
            if (operation.Responses?.ContainsKey(key) == true)
            {
                continue;
            }

            (Type type, string? contentType) = Body(context, settings.ErrorResponseType ?? settings.ValidationResponseType);
            await AddAsync(
                    operation,
                    context,
                    key,
                    type,
                    contentType,
                    string.Join(" ", status.Select(error => $"{error.Message} (`{error.Code}`)")),
                    cancellationToken)
                .ConfigureAwait(false);
        }
    }

    /// <summary>
    /// The errors the filters add: everything <see cref="IUseCaseCatalog.ErrorsOf"/> lists but the
    /// handler's declared errors (documented by the endpoint's result type) and
    /// <see cref="ValidationFailed"/> (the <c>400</c>).
    /// </summary>
    private static IEnumerable<Type> FilterErrorsOf(UseCaseDescriptor useCase, IUseCaseCatalog catalog)
    {
        HashSet<Type> declared = useCase.ErrorSetType is { } errorSet
            ? [.. ErrorSetDescriptor.For(errorSet).ErrorTypes, typeof(ValidationFailed)]
            : [typeof(ValidationFailed)];
        return catalog.ErrorsOf(useCase).Where(error => !declared.Contains(error));
    }

    /// <summary>
    /// The use case a handler runs: its first parameter that is a use case's handler interface
    /// (its own, or the closed <c>IUseCaseHandler&lt;...&gt;</c>), each of which belongs to
    /// exactly one handler, since a handler handles exactly one use case.
    /// </summary>
    private static UseCaseDescriptor? UseCaseOf(MethodInfo handler, IUseCaseCatalog catalog) =>
        handler
            .GetParameters()
            .Select(static parameter => parameter.ParameterType)
            .Where(static type => type != typeof(IUseCaseHandler) && typeof(IUseCaseHandler).IsAssignableFrom(type))
            .Select(type => catalog.UseCases.FirstOrDefault(useCase => type.IsAssignableFrom(useCase.HandlerType)))
            .FirstOrDefault(static useCase => useCase is not null);

    private static async Task AddAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        string statusCode,
        Type responseType,
        string? contentType,
        string description,
        CancellationToken cancellationToken)
    {
        OpenApiSchema schema = await context
            .GetOrCreateSchemaAsync(responseType, parameterDescription: null, cancellationToken)
            .ConfigureAwait(false);
        OpenApiResponse response = new() { Description = description };
        response.Content = With(response.Content, contentType ?? AnsweredContentType(context), new OpenApiMediaType
        {
            Schema = Reference(schema, context.Document),
        });
        operation.Responses ??= [];
        operation.Responses[statusCode] = response;
    }

    private static string AnsweredContentType(OpenApiOperationTransformerContext context) =>
        context.ApplicationServices.GetService<IProblemDetailsService>() is null
            ? "application/json"
            : "application/problem+json";

    private static IOpenApiSchema Reference(OpenApiSchema schema, OpenApiDocument? document)
    {
        if (document is null
            || schema.Metadata?.TryGetValue(SchemaIdKey, out object? value) != true
            || value is not string id)
        {
            return schema;
        }

        if (document.Components?.Schemas?.ContainsKey(id) != true)
        {
            document.AddComponent(id, schema);
        }

        return new OpenApiSchemaReference(id, document);
    }

    /// <summary>
    /// Puts <paramref name="value"/> into <paramref name="content"/>, creating it if needed.
    /// Generic so it compiles against Microsoft.OpenApi 2.x and 3.x.
    /// </summary>
    private static IDictionary<string, T> With<T>(IDictionary<string, T>? content, string key, T value)
    {
        IDictionary<string, T> result = content ?? new Dictionary<string, T>(StringComparer.Ordinal);
        result[key] = value;
        return result;
    }

    /// <summary>
    /// The body and content type of an error response: the configured type, else the document's
    /// error body, else <see cref="HttpValidationProblemDetails"/>; a <see langword="null"/>
    /// content type follows <see cref="IProblemDetailsService"/>.
    /// </summary>
    private (Type Type, string? ContentType) Body(OpenApiOperationTransformerContext context, Type? configured)
    {
        if (configured is not null)
        {
            return (configured, settings.ValidationContentType);
        }

        return document.ErrorBodyOf(context) is { } body
            ? (body.Type, settings.ValidationContentType ?? body.ContentType)
            : (typeof(HttpValidationProblemDetails), settings.ValidationContentType);
    }
}
