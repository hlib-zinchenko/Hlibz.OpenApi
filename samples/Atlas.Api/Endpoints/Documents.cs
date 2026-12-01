using Hlibz.OpenApi;

namespace Atlas.Api.Endpoints;

/// <summary>
/// The sample's OpenAPI documents, one per endpoint group name and one of every endpoint.
/// Program.cs registers them with <c>AddOpenApiDocuments</c> and hands the same list to ReDoc's
/// picker.
/// </summary>
public static class Documents
{
    /// <summary>The endpoint group name of every public group.</summary>
    public const string PublicGroup = "Locations";

    /// <summary>The endpoint group name of the admin API.</summary>
    public const string AdminGroup = "LocationsAdmin";

    public static readonly OpenApiDocumentDefinition Public =
        new("locations", PublicGroup, "Atlas");

    public static readonly OpenApiDocumentDefinition Admin =
        new("locations-admin", AdminGroup, "Atlas (Admin)");

    // Both groups in one document, for a client generator that wants the whole API.
    public static readonly OpenApiDocumentDefinition Everything =
        new("locations-all", Title: "Atlas (all)") { EveryEndpoint = true };

    public static IReadOnlyList<OpenApiDocumentDefinition> All { get; } = [Public, Admin, Everything];
}
