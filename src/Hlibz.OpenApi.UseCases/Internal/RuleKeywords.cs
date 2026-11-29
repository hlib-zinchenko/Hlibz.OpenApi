using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Hlibz.OpenApi.UseCases.Internal;

/// <summary>
/// Writes a rule's <see cref="RuleDescription.Keywords"/> into an <see cref="OpenApiSchema"/>:
/// an <c>x-</c> keyword as an extension, a keyword the schema models into its property. Any other
/// keyword throws: <see cref="OpenApiSchema.UnrecognizedKeywords"/> is written wrapped in an
/// <c>unrecognizedKeywords</c> object rather than beside the schema's own keywords, which no
/// JSON Schema reader understands.
/// </summary>
internal static class RuleKeywords
{
    /// <summary>The keywords <see cref="Write"/> takes besides <c>x-</c> ones.</summary>
    public static readonly IReadOnlyList<string> Supported =
    [
        "pattern", "format", "minLength", "maxLength", "minItems", "maxItems", "uniqueItems",
        "minProperties", "maxProperties", "minimum", "maximum", "exclusiveMinimum",
        "exclusiveMaximum", "multipleOf", "const", "enum", "dependentRequired", "readOnly",
        "writeOnly", "deprecated",
    ];

    private const string ExtensionPrefix = "x-";

    /// <summary>Writes one keyword into the schema, replacing what it holds.</summary>
    /// <param name="schema">The schema.</param>
    /// <param name="keyword">The JSON Schema keyword.</param>
    /// <param name="value">Its value.</param>
    /// <exception cref="InvalidOperationException">
    /// The keyword is not an <c>x-</c> one or one of <see cref="Supported"/>, or its value doesn't
    /// fit it.
    /// </exception>
    public static void Write(OpenApiSchema schema, string keyword, JsonNode? value)
    {
        if (keyword.StartsWith(ExtensionPrefix, StringComparison.Ordinal))
        {
            schema.Extensions ??= new Dictionary<string, IOpenApiExtension>(StringComparer.Ordinal);
            schema.Extensions[keyword] = new JsonNodeExtension(
                value?.DeepClone() ?? throw Invalid(keyword, value, "a JSON value"));
            return;
        }

        switch (keyword)
        {
            case "pattern":
                schema.Pattern = Text(keyword, value);
                break;
            case "format":
                schema.Format = Text(keyword, value);
                break;
            case "minLength":
                schema.MinLength = Integer(keyword, value);
                break;
            case "maxLength":
                schema.MaxLength = Integer(keyword, value);
                break;
            case "minItems":
                schema.MinItems = Integer(keyword, value);
                break;
            case "maxItems":
                schema.MaxItems = Integer(keyword, value);
                break;
            case "uniqueItems":
                schema.UniqueItems = Boolean(keyword, value);
                break;
            case "minProperties":
                schema.MinProperties = Integer(keyword, value);
                break;
            case "maxProperties":
                schema.MaxProperties = Integer(keyword, value);
                break;
            case "minimum":
                schema.Minimum = Number(keyword, value);
                break;
            case "maximum":
                schema.Maximum = Number(keyword, value);
                break;
            case "exclusiveMinimum":
                schema.ExclusiveMinimum = Number(keyword, value);
                break;
            case "exclusiveMaximum":
                schema.ExclusiveMaximum = Number(keyword, value);
                break;
            case "multipleOf":
                schema.MultipleOf = decimal.Parse(Number(keyword, value), CultureInfo.InvariantCulture);
                break;
            case "const":
                schema.Const = value is JsonValue scalar && scalar.TryGetValue(out string? text)
                    ? text
                    : value?.ToJsonString() ?? "null";
                break;
            case "enum":
                schema.Enum = value is JsonArray items
                    ? [.. items.Select(item => item?.DeepClone() ?? throw Invalid(keyword, value, "an array of values"))]
                    : throw Invalid(keyword, value, "an array");
                break;
            case "dependentRequired":
                schema.DependentRequired = DependentRequired(keyword, value);
                break;
            case "readOnly":
                schema.ReadOnly = Boolean(keyword, value);
                break;
            case "writeOnly":
                schema.WriteOnly = Boolean(keyword, value);
                break;
            case "deprecated":
                schema.Deprecated = Boolean(keyword, value);
                break;
            default:
                throw new InvalidOperationException(
                    $"A rule's keyword '{keyword}' can't be written into an OpenAPI schema: Microsoft.OpenApi "
                    + "has no property for it, and writes its UnrecognizedKeywords inside an "
                    + "'unrecognizedKeywords' object, which JSON Schema readers don't understand. Use an "
                    + $"'x-' keyword, or one of: {string.Join(", ", Supported)}.");
        }
    }

    private static string Text(string keyword, JsonNode? value) =>
        value is JsonValue scalar && scalar.TryGetValue(out string? text)
            ? text
            : throw Invalid(keyword, value, "a string");

    private static int Integer(string keyword, JsonNode? value) =>
        value is JsonValue scalar && scalar.GetValueKind() == JsonValueKind.Number && scalar.TryGetValue(out int number)
            ? number
            : throw Invalid(keyword, value, "an integer");

    private static bool Boolean(string keyword, JsonNode? value) =>
        value is JsonValue scalar && scalar.TryGetValue(out bool flag)
            ? flag
            : throw Invalid(keyword, value, "true or false");

    private static string Number(string keyword, JsonNode? value) =>
        value is JsonValue scalar && scalar.GetValueKind() == JsonValueKind.Number
            ? scalar.ToJsonString()
            : throw Invalid(keyword, value, "a number");

    private static Dictionary<string, HashSet<string>> DependentRequired(string keyword, JsonNode? value)
    {
        if (value is not JsonObject properties)
        {
            throw Invalid(keyword, value, "an object of property name arrays");
        }

        Dictionary<string, HashSet<string>> required = new(StringComparer.Ordinal);
        foreach ((string property, JsonNode? names) in properties)
        {
            required[property] = names is JsonArray array
                ? [.. array.Select(name => Text(keyword, name))]
                : throw Invalid(keyword, value, "an object of property name arrays");
        }

        return required;
    }

    private static InvalidOperationException Invalid(string keyword, JsonNode? value, string expected) =>
        new($"A rule's keyword '{keyword}' must be {expected}, not {value?.ToJsonString() ?? "null"}.");
}
