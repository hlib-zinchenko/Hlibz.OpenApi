namespace Hlibz.OpenApi;

/// <summary>
/// The body an operation answers errors with: what a transformer documents when it adds an error
/// response itself, such as Hlibz.OpenApi.UseCases' <c>400</c>. Set per document with
/// <see cref="ErrorBodyOptionsExtensions.UseErrorBody(OpenApiOptions, Func{OpenApiOperationTransformerContext, OpenApiErrorBody?})"/>.
/// </summary>
/// <param name="Type">The body's type, such as Hlibz.Results' <c>ErrorResponse</c>.</param>
/// <param name="ContentType">Its content type, such as <c>application/json</c>.</param>
public sealed record OpenApiErrorBody(Type Type, string ContentType);
