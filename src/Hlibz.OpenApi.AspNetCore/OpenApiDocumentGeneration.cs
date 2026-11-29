namespace Hlibz.OpenApi;

/// <summary>
/// Tells the app whether it is running for real or for ASP.NET Core's build-time document
/// generation (<c>Microsoft.Extensions.ApiDescription.Server</c>).
/// </summary>
public static class OpenApiDocumentGeneration
{
    /// <summary>The entry assembly of the tool that writes the documents at build time.</summary>
    private const string GeneratorAssemblyName = "GetDocument.Insider";

    /// <summary>
    /// Gets a value indicating whether the app is running only so the build can write its OpenAPI
    /// documents: the tool runs <c>Main</c>, builds the host and reads the documents from its
    /// services, while the code after <c>Build()</c> keeps running. Skip there what needs the
    /// real environment, such as migrating a database or connecting to a broker.
    /// </summary>
    /// <example>
    /// <code>
    /// WebApplication app = builder.Build();
    /// if (!OpenApiDocumentGeneration.IsRunning)
    /// {
    ///     await app.MigrateDatabaseAsync();
    /// }
    /// </code>
    /// </example>
    public static bool IsRunning { get; } =
        string.Equals(
            System.Reflection.Assembly.GetEntryAssembly()?.GetName().Name,
            GeneratorAssemblyName,
            StringComparison.Ordinal);
}
