namespace Hlibz.OpenApi;

/// <summary>
/// One OpenAPI document registered by
/// <see cref="OpenApiDocumentsServiceCollectionExtensions.AddOpenApiDocuments"/>, holding the
/// endpoints of one group, or every endpoint (<see cref="EveryEndpoint"/>).
/// </summary>
/// <param name="Name">
/// The document name, as in <c>AddOpenApi(name)</c> and its URL (<c>/openapi/{name}.json</c>),
/// e.g. <c>"locations-admin"</c>.
/// </param>
/// <param name="GroupName">
/// The endpoint group name the document holds, as set by <c>WithGroupName(...)</c> (minimal APIs)
/// or <c>[ApiExplorerSettings(GroupName = ...)]</c> (controllers), e.g. <c>"LocationsAdmin"</c>.
/// Defaults to <paramref name="Name"/>. Leave it out for a document of
/// <see cref="EveryEndpoint"/>.
/// </param>
/// <param name="Title">
/// The document's title (<c>info.title</c>), also a good label for a document picker such as
/// ReDoc's, e.g. <c>"Locations (Admin)"</c>. Defaults to ASP.NET Core's own title.
/// </param>
public sealed record OpenApiDocumentDefinition(
    string Name,
    string? GroupName = null,
    string? Title = null)
{
    /// <summary>
    /// Gets a value indicating whether the document holds every endpoint, whatever its group
    /// name, or none: a combined document next to the per-group ones (as
    /// <c>ShouldInclude = _ =&gt; true</c> does), e.g.
    /// <c>new("all", Title: "Locations (all)") { EveryEndpoint = true }</c>.
    /// </summary>
    public bool EveryEndpoint { get; init; }

    /// <summary>
    /// Gets the endpoint group name the document holds: <see cref="GroupName"/>, or
    /// <see cref="Name"/> when that isn't set.
    /// </summary>
    public string EffectiveGroupName => GroupName ?? Name;
}
