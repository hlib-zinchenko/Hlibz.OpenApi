using System.Runtime.CompilerServices;

namespace Hlibz.OpenApi;

/// <summary>
/// Says which body a document's operations answer errors with, so packages that document error
/// responses agree without referencing each other: Hlibz.OpenApi.Results' <c>AddResults()</c>
/// sets it, Hlibz.OpenApi.UseCases' <c>AddUseCases()</c> reads it, in either order.
/// </summary>
public static class ErrorBodyOptionsExtensions
{
    private static readonly ConditionalWeakTable<OpenApiOptions, Func<OpenApiOperationTransformerContext, OpenApiErrorBody?>> Bodies = [];

    /// <summary>
    /// Sets the body each operation of the document answers errors with, replacing what was set.
    /// </summary>
    /// <param name="options">The document's options.</param>
    /// <param name="bodyOf">The body of an operation, or <see langword="null"/> when it isn't
    /// known (the transformer's own default applies).</param>
    /// <returns>The same <paramref name="options"/>, for chaining.</returns>
    public static OpenApiOptions UseErrorBody(
        this OpenApiOptions options,
        Func<OpenApiOperationTransformerContext, OpenApiErrorBody?> bodyOf)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(bodyOf);
        Bodies.AddOrUpdate(options, bodyOf);
        return options;
    }

    /// <summary>
    /// Sets the body every operation of the document answers errors with, replacing what was set.
    /// </summary>
    /// <param name="options">The document's options.</param>
    /// <param name="type">The body's type.</param>
    /// <param name="contentType">Its content type.</param>
    /// <returns>The same <paramref name="options"/>, for chaining.</returns>
    public static OpenApiOptions UseErrorBody(
        this OpenApiOptions options,
        Type type,
        string contentType = "application/json")
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentType);
        OpenApiErrorBody body = new(type, contentType);
        return options.UseErrorBody(_ => body);
    }

    /// <summary>
    /// Gets the body an operation answers errors with, as <see cref="UseErrorBody(OpenApiOptions, Func{OpenApiOperationTransformerContext, OpenApiErrorBody?})"/>
    /// set it. For a transformer that documents an error response, at transform time, so it
    /// doesn't depend on the order the document's transformers were added in.
    /// </summary>
    /// <param name="options">The document's options.</param>
    /// <param name="context">The operation.</param>
    /// <returns>The body, or <see langword="null"/> when none is set or it isn't known.</returns>
    public static OpenApiErrorBody? ErrorBodyOf(this OpenApiOptions options, OpenApiOperationTransformerContext context)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(context);
        return Bodies.TryGetValue(options, out Func<OpenApiOperationTransformerContext, OpenApiErrorBody?>? bodyOf)
            ? bodyOf(context)
            : null;
    }
}
