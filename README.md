![Hlibz.OpenApi icon](https://raw.githubusercontent.com/hlib-zinchenko/Hlibz.OpenApi/main/docs/icon.png)

# Hlibz.OpenApi

[![CI](https://github.com/hlib-zinchenko/Hlibz.OpenApi/actions/workflows/ci.yml/badge.svg)](https://github.com/hlib-zinchenko/Hlibz.OpenApi/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](https://github.com/hlib-zinchenko/Hlibz.OpenApi/blob/main/LICENSE)<br>
[![Hlibz.OpenApi.AspNetCore](https://img.shields.io/nuget/v/Hlibz.OpenApi.AspNetCore?label=Hlibz.OpenApi.AspNetCore)](https://www.nuget.org/packages/Hlibz.OpenApi.AspNetCore)
[![downloads](https://img.shields.io/nuget/dt/Hlibz.OpenApi.AspNetCore?label=downloads)](https://www.nuget.org/packages/Hlibz.OpenApi.AspNetCore)<br>
[![Hlibz.OpenApi.UseCases](https://img.shields.io/nuget/v/Hlibz.OpenApi.UseCases?label=Hlibz.OpenApi.UseCases)](https://www.nuget.org/packages/Hlibz.OpenApi.UseCases)
[![downloads](https://img.shields.io/nuget/dt/Hlibz.OpenApi.UseCases?label=downloads)](https://www.nuget.org/packages/Hlibz.OpenApi.UseCases)<br>
[![Hlibz.OpenApi.Paging](https://img.shields.io/nuget/v/Hlibz.OpenApi.Paging?label=Hlibz.OpenApi.Paging)](https://www.nuget.org/packages/Hlibz.OpenApi.Paging)
[![downloads](https://img.shields.io/nuget/dt/Hlibz.OpenApi.Paging?label=downloads)](https://www.nuget.org/packages/Hlibz.OpenApi.Paging)<br>
[![Hlibz.OpenApi.Results](https://img.shields.io/nuget/v/Hlibz.OpenApi.Results?label=Hlibz.OpenApi.Results)](https://www.nuget.org/packages/Hlibz.OpenApi.Results)
[![downloads](https://img.shields.io/nuget/dt/Hlibz.OpenApi.Results?label=downloads)](https://www.nuget.org/packages/Hlibz.OpenApi.Results)

Transformers for [Microsoft.AspNetCore.OpenApi](https://learn.microsoft.com/aspnet/core/fundamentals/openapi/overview)
(`AddOpenApi()` / `MapOpenApi()`) that fill the gaps between what your API checks and what its
OpenAPI document says.

| Feature | Call | What it does |
|---|---|---|
| [XML documentation](#xml-documentation) | `AddXmlDocumentation()` | `<summary>` comments as descriptions, enum values, internal types and packages included. |
| [Self-describing rules](#self-describing-validation-rules) | `AddOpenApiRules()` | Custom validation attributes write their own schema keywords and text. |
| [Strongly-typed IDs](#strongly-typed-ids) | `AddStronglyTypedIds()` | `CountryId(Guid Value)` is published as `string`/`uuid`, not an object. |
| [Validation problems](#validation-problems) | `AddValidationProblems()` | The `400` that `AddValidation()` answers with, on exactly the operations it can come from. |
| [Security](#security) | `AddBearerSecurity()`, `AddSecurity(...)` | A lock on exactly the endpoints that require authorization. |
| [Description cleanup](#description-cleanup) | `AddDescriptionCleanup()` | "Gets or sets the name." reads "The name.". |
| [Several documents](#several-documents) | `services.AddOpenApiDocuments(...)` | One document per endpoint group, configured once. |
| [Typed errors](#typed-errors) | `AddResults()` | [Hlibz.Results](https://github.com/hlib-zinchenko/Hlibz.Results)' typed errors: each error an endpoint declares, with its code and the schema of its data. A package of its own: `Hlibz.OpenApi.Results`. |
| [Use cases](#use-cases) | `AddUseCases()` | [Hlibz.UseCases](https://github.com/hlib-zinchenko/Hlibz.UseCases)' rules and validation `400`s. A package of its own: `Hlibz.OpenApi.UseCases`. |
| [Paging](#paging) | `AddPaging()` | [Hlibz.Paging](https://github.com/hlib-zinchenko/Hlibz.Paging)'s `[SortableBy]`: what a sort string sorts by and its default. A package of its own: `Hlibz.OpenApi.Paging`. |

Targets .NET 11. .NET 10 apps stay on 1.x.

```bash
dotnet add package Hlibz.OpenApi.AspNetCore
```

```csharp
using Hlibz.OpenApi;

builder.Services.AddOpenApi("v1", options => options
    .AddXmlDocumentation()
    .AddOpenApiRules()
    .AddStronglyTypedIds()
    .AddValidationProblems()
    .AddBearerSecurity()
    .AddDescriptionCleanup());

app.MapOpenApi();
```

## A family of packages

Hlibz.OpenApi is one of five packages I build to set up new .NET APIs the way I want them:
[Hlibz.Results](https://github.com/hlib-zinchenko/Hlibz.Results),
[Hlibz.UseCases](https://github.com/hlib-zinchenko/Hlibz.UseCases),
[Hlibz.MinimalApi.Endpoints](https://github.com/hlib-zinchenko/Hlibz.MinimalApi.Endpoints),
**Hlibz.OpenApi** and [Hlibz.Paging](https://github.com/hlib-zinchenko/Hlibz.Paging). Each one works
on its own, and they work best together:
[Hlibz.Stack](https://github.com/hlib-zinchenko/Hlibz.Stack) is an API where all five meet, along
with [Hlibz.Redoc](https://github.com/hlib-zinchenko/Hlibz.Redoc) and
[Hlibz.McpDocs.AspNetCore](https://github.com/hlib-zinchenko/Hlibz.McpDocs.AspNetCore).

Because they follow what my projects need, new minor and major versions come often. When .NET gives
me a better way to do something, it goes into a new major straight away: Hlibz.Results 2.0 came a
week after 1.0, and the first 3.0 preview, built on C# 15 unions, nine days after 2.0. Breaking
changes only ever come in a major, its
[release notes](https://github.com/hlib-zinchenko/Hlibz.OpenApi/releases) list them first, and older
versions stay on NuGet, so read the notes before you move up a major.

You're welcome to use them, and to
[open an issue](https://github.com/hlib-zinchenko/Hlibz.OpenApi/issues) when something is wrong or
missing.

## XML documentation

`AddXmlDocumentation()` publishes XML `<summary>` comments as the descriptions of schemas, their
properties, enum values and `[AsParameters]` parameters. It reads them at runtime from the XML file next to
each assembly, so turn the file on in every project whose types you want described:

```xml
<GenerateDocumentationFile>true</GenerateDocumentationFile>
```

```csharp
/// <summary>Suggests a city for a <see cref="CountryDto"/>.</summary>
internal sealed class SuggestCityRequest
{
    /// <summary>Gets or sets the city's name, as it's written locally.</summary>
    public required string Name { get; init; }
}
```

Microsoft.AspNetCore.OpenApi has an XML comment generator of its own, which runs at compile time.
On a real API it misses a lot:

| | Its generator | `AddXmlDocumentation()` |
|---|---|---|
| Types from other projects and NuGet packages | skipped | described, from their XML files (packages': see below) |
| `<see cref="City.Name"/>` | "a `string` City.Name" | "City.Name" |
| A summary over several lines | keeps the line breaks | one line |
| An enum value's summary | skipped | in `x-enumDescriptions` |
| Runs when | the app references Microsoft.AspNetCore.OpenApi (directly, or through this package) and calls `AddOpenApi(name, ...)` itself | always |

- A record's `<param>` tag describes its positional property.
- A property whose schema becomes a component (a DTO, an enum) gets its summary next to its
  `$ref`, so it never lands on the component every other use shares.
- Each enum value's summary goes in `x-enumDescriptions` on the enum's schema, which ReDoc and
  Scalar show as a table of values. It's keyed as the schema lists the values: the JSON name
  (after `JsonStringEnumConverter`'s naming policy and `[JsonStringEnumMemberName]`), the number
  for an integer enum, or the declared name where a query parameter's schema lists those. Every
  value is listed, an undocumented one with an empty description, because ReDoc shows this list
  in place of `enum`. An enum with no value summaries gets none.
- `<remarks>` are never read by it.
- An explicit `[Description]` wins over the summary: on a type, a property, a record's constructor
  parameter or an `[AsParameters]` property, its text is the description (rule text still goes
  after it). Use it where readers need other words than the code's developers.
- It replaces the generator's descriptions wherever it has a summary, so both can be on. The
  generator still writes each operation's summary and description from its handler method's
  `<summary>` and `<remarks>` (a method, not a lambda, and not `private`);
  `AddXmlDocumentation()` leaves operations alone. (Endpoint classes from
  [Hlibz.MinimalApi.Endpoints](https://www.nuget.org/packages/Hlibz.MinimalApi.Endpoints) describe
  their operations themselves.)
- The rule text `AddOpenApiRules()` writes stays after the summary, whichever is registered first.
- The reader is [Hlibz.XmlDocs](https://github.com/hlib-zinchenko/Hlibz.XmlDocs), which
  [Hlibz.XmlDocs.AI](https://www.nuget.org/packages/Hlibz.XmlDocs.AI) also uses for MCP tool and
  AI function schemas: a property is described in the same words in both.

To describe types from NuGet packages too (an error body from a shared package, say), have the
build copy each package's XML file next to its DLL, in the app's project. `dotnet publish`
then ships them as well:

```xml
<CopyDocumentationFilesFromPackages>true</CopyDocumentationFilesFromPackages>
```

## Self-describing validation rules

DataAnnotations' own attributes (`[Required]`, `[MaxLength]`, `[Range]`, `[RegularExpression]`)
already reach the schema. A custom `ValidationAttribute` doesn't: the API enforces it, but the
document never mentions it. Implement `IOpenApiRule` and the attribute describes itself.
(With Hlibz.UseCases, implement its `IDescribedRule` instead: the same rule then reaches MCP
tool schemas too, through Hlibz.UseCases.Mcp, and [`AddUseCases()`](#use-cases) writes it here
exactly as an `IOpenApiRule`. `IOpenApiRule` is for an app whose rules only an OpenAPI document
publishes.)

```csharp
public sealed class StrongPasswordAttribute : ValidationAttribute, IOpenApiRule
{
    public override bool IsValid(object? value) =>
        value is string p && p.Any(char.IsUpper) && p.Any(char.IsLower) && p.Any(char.IsDigit);

    public void Describe(OpenApiSchema schema)
    {
        schema.Pattern = "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d).*$";
        RuleText.Add(schema, "Must contain a lowercase and an uppercase letter and a digit.");
    }
}

public sealed class ChangePassword
{
    /// <summary>The user's new password.</summary>
    [StrongPassword, MinLength(8)]
    public string Password { get; set; } = "";
}
```

```json
"password": {
  "minLength": 8,
  "pattern": "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d).*$",
  "type": "string",
  "description": "The user's new password.\n\nMust contain a lowercase and an uppercase letter and a digit.",
  "x-rules": ["Must contain a lowercase and an uppercase letter and a digit."]
}
```

- **Use a keyword when there is one.** If JSON Schema has a keyword for the rule (`pattern`,
  `not`, `uniqueItems`, `exclusiveMinimum`), set it, so client generators can enforce it. Add a
  sentence as well: a lookahead regex says little to a person.
- **`RuleText.Add`** appends the sentence to `description` (what ReDoc and Swagger UI show) as its
  own paragraph, and to `x-rules` (a list for tools). Adding the same sentence twice does nothing.
- **Where it works:** body properties, `[AsParameters]` properties and handler parameters. For a
  parameter, the sentence also goes in the parameter's own `description`, which is what UIs show
  for parameters. On an array parameter it describes the array, not its items.
- **Rules with no attribute of their own**, such as a cross-field check in
  `IValidatableObject.Validate`, take `[OpenApiRule("...")]` on the type (or on a property or
  parameter):

  ```csharp
  [OpenApiRule("End must not be earlier than Start.")]
  public sealed record DateRange(DateOnly Start, DateOnly End) : IValidatableObject { ... }
  ```

  An `[AsParameters]` type has no schema of its own, so its type-level rules go in the
  operation's description instead.

- **Positional records.** An attribute written on a record's constructor parameter,
  `record CreateCity([MaxLength(60)] string Name)`, sits on the parameter, not the property, and
  Microsoft.AspNetCore.OpenApi reads properties only. `AddOpenApiRules()` reads the parameter
  too: its `IOpenApiRule`s, and DataAnnotations' own `[Range]`, `[MinLength]`, `[MaxLength]`,
  `[Length]`, `[StringLength]`, `[RegularExpression]`, `[Url]` and `[Base64String]`, written as
  ASP.NET Core writes them on a property.

- **A property whose type is a component schema** (an enum, a DTO) is published as a `$ref`, and
  every other use shares that component. The rule's sentence goes next to the `$ref`, where the
  XML summary goes too. The rule's keywords are dropped, so they don't end up on the shared
  component.

The attributes still validate as usual, for example under .NET's `AddValidation()`.

**Rules from elsewhere.** Attributes that describe themselves through another library's
interface plug in as a source: a function from a type, property or parameter to the
`IOpenApiRule`s it carries. Their rules are written exactly as `IOpenApiRule` attributes are,
`$ref`s included. Each source is asked once per type, member and parameter. Calling
`AddOpenApiRules` again on the same document only adds sources; the rules are written once.

```csharp
options.AddOpenApiRules(rules => rules.Sources.Add(provider =>
    provider.GetCustomAttributes(inherit: true).OfType<IMyRule>().Select(MyRuleAdapter.Wrap)));
```

## Strongly-typed IDs

```csharp
[JsonConverter(typeof(CountryIdConverter))]   // writes the Guid itself
public readonly record struct CountryId(Guid Value);

builder.Services.AddOpenApi("v1", options => options.AddStronglyTypedIds());
```

Without this, an ID with a JSON converter gets an empty schema, and a route parameter is a bare
`string`. With it:

```json
"countryId":         { "type": "string", "format": "uuid" },
"previousCountryId": { "type": ["null", "string"], "format": "uuid" }
```

- The ID takes the schema of the type it wraps, so `int`, `long` and `string` IDs work too.
- IDs are inlined, not made into components, and `CountryId?` stays nullable. To keep the
  components, see below.
- Route and query parameters (`MapGet("countries/{id}", (CountryId id) => ...)`) are covered,
  and so are arrays of them in the query string (`?countryIds=...&countryIds=...`).
- The default rule matches a struct whose only public property is `Value` and which
  System.Text.Json writes as a single value. A struct with no converter is written as
  `{ "value": ... }`, which is what the API really sends, so it's left alone.

To use your own rule, return the wrapped type, or `null` for anything else:

```csharp
options.AddStronglyTypedIds(ids =>
    ids.ValueTypeOf = type => type.IsAssignableTo(typeof(IEntityId)) ? typeof(Guid) : null);
```

A rule attribute on an ID property works as on any other property. For example, a `[NotDefault]`
that writes `not: { const: "00000000-..." }` ends up on the inlined ID.

If generated clients already use the IDs' names (a `CountryId` type in TypeScript, say), keep
each ID a component of its own, now with the wrapped value's schema:

```csharp
options.AddStronglyTypedIds(ids => ids.AsComponents = true);
```

```json
"countryId":         { "$ref": "#/components/schemas/CountryId" },
"previousCountryId": { "oneOf": [{ "type": "null" }, { "$ref": "#/components/schemas/CountryId" }] },
"CountryId":         { "type": "string", "format": "uuid" }
```

Parameters stay inline. A rule on an ID property is then described next to its `$ref` in words
only, as on any other component property.

## Validation problems

.NET's validation (`builder.Services.AddValidation()`) checks minimal API parameters and answers
an invalid request with `400` and an `HttpValidationProblemDetails` body (an `errors` map from
field to messages). It doesn't add that response to the operation. `AddValidationProblems()`
does:

```csharp
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi("v1", options => options.AddValidationProblems());
```

```json
"400": {
  "description": "The request didn't pass validation.",
  "content": {
    "application/problem+json": {
      "schema": { "$ref": "#/components/schemas/HttpValidationProblemDetails" }
    }
  }
}
```

It goes on **exactly the operations that can answer with it**:

- ASP.NET Core validates the endpoint: `AddValidation()` is registered, the endpoint doesn't call
  `DisableValidation()`, and a handler parameter that isn't a service is one the validation
  covers. The transformer asks `ValidationOptions` the same question ASP.NET Core does.
- **and** that parameter has a rule to break: a validation attribute on it, on its type, or on a
  property or record parameter inside it, or an `IValidatableObject`. The validation generator
  also registers types with nothing to check, such as `record struct CityId(int Value)`, and
  validating those never fails.

An operation that already documents a `400` keeps it. When that `400` has the content type the
validation answers with (`ProducesValidationProblem()`, `ProducesProblem(400)` with problem
details on), it's left as it is; when it doesn't, the validation body is added beside it under its
own content type. So a typed error's `400` (`Produces<ErrorResponse>(400)`, or Hlibz.Results'
`WithResultResponses()`) doesn't hide the problem an invalid request gets.

The content type is the one the app answers with: `application/problem+json` when it calls
`AddProblemDetails()` (or registers another `IProblemDetailsService`), `application/json` when it
doesn't. If an `IProblemDetailsWriter` writes another shape, say so:

```csharp
options.AddValidationProblems(problems =>
{
    problems.ResponseType = typeof(ErrorResponse);
    problems.ContentType = "application/json";
    problems.Description = "One or more fields are invalid.";
});
```

## Security

```csharp
builder.Services.AddOpenApi("v1", options => options.AddBearerSecurity(bearer =>
{
    bearer.Description = "The access token from `POST /auth/login`.";
}));
```

This adds an HTTP bearer scheme to the document (named `Bearer`, format `JWT`; both can be
changed). It also adds a security requirement to **exactly the endpoints that require
authorization**, so ReDoc and Swagger UI put a lock on them. An endpoint requires authorization
when:

- it has authorization metadata (`[Authorize]`, `RequireAuthorization(...)`, on the endpoint or
  its group), **or** the app sets `AuthorizationOptions.FallbackPolicy`;
- **and** nothing makes it anonymous (`[AllowAnonymous]`, `AllowAnonymous()`).

Other schemes (API key, OAuth 2, OpenID Connect) go through `AddSecurity`. If you register
several, each one is listed as an alternative:

```csharp
options
    .AddBearerSecurity()
    .AddSecurity("ApiKey", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Name = "X-Api-Key",
    });
```

## Description cleanup

StyleCop wants property summaries to start with "Gets or sets ...", and XML summaries are
copied as written. `AddDescriptionCleanup()` removes that wording from schema, property and
parameter descriptions:

| Summary | Description |
|---|---|
| Gets or sets the most rows to return. | The most rows to return. |
| Gets the city's population. | The city's population. |
| Gets or sets a value indicating whether the order is paid. | Whether the order is paid. |

Operation summaries are left alone ("Gets the order." is a fine sentence for an endpoint). The
wording it removes is a list you can change (it starts as Hlibz.XmlDocs'
`AccessorWording.DefaultPrefixes`, which MCP tool schemas strip too):

```csharp
options.AddDescriptionCleanup(cleanup => cleanup.Prefixes.Add("Represents "));
```

## Several documents

On its own, `AddOpenApi(name)` puts every endpoint without a group name into every document.
`AddOpenApiDocuments` registers one document per endpoint group, applies one configure callback to
all of them, and returns the list it registered:

```csharp
IReadOnlyList<OpenApiDocumentDefinition> documents = builder.Services.AddOpenApiDocuments(
    [
        new("locations", GroupName: "Locations"),
        new("locations-admin", GroupName: "LocationsAdmin", Title: "Locations (Admin)"),
    ],
    (services, name, configure) => services.AddOpenApi(name, configure),
    options => options.AddOpenApiRules().AddStronglyTypedIds().AddBearerSecurity());

app.MapGroup("cities").WithGroupName("Locations")...;
app.MapGroup("admin/cities").WithGroupName("LocationsAdmin")...;
```

- Each document holds only the endpoints whose group name is its `GroupName`. `GroupName`
  defaults to the document name. Endpoints without a group name are in none of the documents.
  Controllers set the group with `[ApiExplorerSettings(GroupName = "...")]`.
- `Title` sets `info.title`.
- The `addOpenApi` callback is your own `AddOpenApi` call, written in your app so
  Microsoft.AspNetCore.OpenApi's XML comment generator can see it (it never rewrites a call made
  inside a library). Copy it as shown.
- The configure callback runs after the group filter, so it can override `ShouldInclude`. It can
  tell the documents apart by `options.DocumentName`.
- A definition with `EveryEndpoint = true` holds every endpoint, whatever its group name, or none:
  a combined document next to the per-group ones, for a client generator that wants the whole
  API. It names no `GroupName` (that throws at startup). Keep endpoints that aren't part of the
  API out of it with `ExcludeFromDescription()`.

  ```csharp
  new OpenApiDocumentDefinition("locations-all", Title: "Locations (all)") { EveryEndpoint = true },
  ```
- Two documents with the same name throw an exception at startup.

The returned list can feed a document picker, such as the one in
[Hlibz.Redoc.AspNetCore](https://www.nuget.org/packages/Hlibz.Redoc.AspNetCore):

```csharp
app.MapReDocDocuments([.. documents.Select(document => new ReDocDocument(document.Name, document.Title))]);
```

## Typed errors

`Hlibz.OpenApi.Results` documents the errors [Hlibz.Results](https://github.com/hlib-zinchenko/Hlibz.Results)
endpoints declare. An endpoint returning `Result<T, TError>`, `TError` a union of error records,
says exactly what it can fail with; this package shows each error with its code and its data, so
a client knows what to expect without calling the API.

```bash
dotnet add package Hlibz.OpenApi.Results
```

```csharp
[Error("atlas_1005", ResultStatus.Conflict, "The country still has cities.")]
public sealed record CountryHasCities(IReadOnlyList<CityId> CityIds) : Error;

public union DeleteCountryError(CountryNotFound, CountryHasCities);

builder.Services.AddResultErrorResponses();
builder.Services.AddOpenApi("v1", options => options.AddResults());

app.MapGroup("api/admin")
    .WithResultResponses()
    .MapDelete("countries/{id}", DeleteCountry); // returns Result<Unit, DeleteCountryError>
```

```json
"CountryHasCitiesErrorResponse": {
  "description": "The country still has cities.",
  "allOf": [
    { "$ref": "#/components/schemas/ErrorResponse" },
    {
      "type": "object",
      "required": ["code", "details"],
      "properties": {
        "code": { "type": "string", "enum": ["atlas_1005"] },
        "details": { "$ref": "#/components/schemas/CountryHasCities" }
      }
    }
  ]
}
```

- **One body per error.** Each declared error gets a component named after the error and the
  body (`CountryHasCitiesErrorResponse`): Hlibz.Results' `ErrorResponse` with `code` narrowed to
  the error's code and `details` to the error's own schema (left out for an error with no data),
  described by the error's message. The status code's response refers to it.
- **Several errors on one status code** are a `oneOf` of their bodies with a `discriminator` on
  `code`, so a generated client gets a type per error.
- **Endpoints that don't return the result.** A handler returning an `IResult` (a file, or a
  result it sends with `ToHttpResult()`) declares its set with Hlibz.Results'
  `.ProducesErrorSet<TErrorSet>()`, and is documented the same way; so is every set an endpoint
  declares, its handler's included.
- **Envelopes.** Under `WithResultEnvelopes()` each body narrows `ResultEnvelope` instead
  (`CountryHasCitiesResultEnvelope`).
- **Other packages' error responses.** `AddResults()` also says which body the document's
  errors use (`UseErrorBody`), so [`AddUseCases()`](#use-cases)' `400` and its filters' errors
  are `ErrorResponse` (or `ResultEnvelope`) too, whichever is added first.
- **Ambient errors on a shared status code.** Any endpoint can answer with the ambient errors
  (`ValidationFailed`, `Unauthorized`, `Forbidden`, `ConcurrencyConflict`, `RateLimited`,
  `Unavailable`), so a status code with declared errors lists the ones the app sends with it too
  (`ResultHttpOptions.StatusCodes`): a declared `400` is a `oneOf` with
  `ValidationFailedErrorResponse` (`code` and `validationErrors` required, named as the app's
  naming policy writes them: `validation_errors` in snake case), a declared `403` with
  `ForbiddenErrorResponse`, a declared `409` with `ConcurrencyConflictErrorResponse`. Without them a generated client
  would miss the codes validation and the authorization gate send.
- **The rest of the document applies.** The details schema is an ordinary component: XML
  summaries, strongly-typed IDs and rules describe it as they do any other, and an enum or an ID
  component (`AsComponents`) in it is a `$ref`, as everywhere else.
- **Left as they are:** a status code the endpoint documents itself
  (`Produces<ProblemDetails>(409)`); a status code only ambient errors are sent with (the
  error code catalog lists those); an envelope of the app's own (`CreateEnvelope`); errors sent as `200`
  (`EnvelopeAlwaysOk`).

It's released with Hlibz.OpenApi.AspNetCore, at the same version.

## Use cases

`Hlibz.OpenApi.UseCases` publishes what [Hlibz.UseCases](https://github.com/hlib-zinchenko/Hlibz.UseCases)'
use cases check: their rules, and the `400` an invalid one is answered with.

```bash
dotnet add package Hlibz.OpenApi.UseCases
```

```csharp
builder.Services.AddUseCases([typeof(CreateCityCommand).Assembly]);
builder.Services.AddOpenApi("v1", options => options
    .AddXmlDocumentation()
    .AddResults()      // Hlibz.OpenApi.Results: the 400 and the filters' errors use its ErrorResponse
    .AddUseCases());

app.MapPost("cities", async (CreateCityCommand command, ICreateCityCommandHandler handler) =>
    (await handler.HandleAsync(command)).ToHttpResult());
```

- **Rules.** Every `IDescribedRule` (a custom validation attribute) and `[RuleSummary]` becomes
  schema keywords plus a sentence in `description` and `x-rules`, on the property, record
  parameter, parameter or type it sits on. `AddUseCases()` turns on
  [`AddOpenApiRules()`](#self-describing-validation-rules) with them as a source, so they are
  written exactly as `IOpenApiRule`s are, and DataAnnotations on positional record parameters,
  the usual way to write a use case, are published too. A rule's other keywords
  (`RuleDescription.Keywords`) are written too: an `x-` keyword as an extension
  (`x-max-custom-costs: 50`, for a limit JSON Schema can't state), and `format`, `multipleOf`,
  `const`, `enum`, `minProperties`, `maxProperties`, `dependentRequired`, `readOnly`, `writeOnly`
  and `deprecated` into the schema, like the keywords `RuleDescription` has properties for. Any
  other keyword (`contains`, `if`, `propertyNames`, ...) fails the document: Microsoft.OpenApi
  has no property for it and writes the rest inside an `unrecognizedKeywords` object, which no
  JSON Schema reader understands. Hlibz.UseCases.Mcp writes every keyword into tool schemas.
- **The `400`.** An operation whose handler takes the handler of a use case that can fail
  validation (its own interface or `IUseCaseHandler<...>`, as the use case catalog says) gets a
  `400` with the body the document's errors use: Hlibz.Results' `ErrorResponse` (or
  `ResultEnvelope`) with [`AddResults()`](#typed-errors), in either order, else
  `HttpValidationProblemDetails`, unless you set `ValidationResponseType`. Another app sets its
  own body with `options.UseErrorBody(typeof(MyError))` (Hlibz.OpenApi.AspNetCore), or per
  operation with a `Func<OpenApiOperationTransformerContext, OpenApiErrorBody?>`. One that
  already documents a `400` keeps its own: with
  Hlibz.Results, a typed error's `400` lists `validation_failed` already
  ([`AddResults()`](#typed-errors)).
- **The filters' errors.** A filter registered with the ambient errors it can fail a use case
  with (`AddUseCaseFilter<TFilter>(errors)`, `AddConcurrencyConflictFilter()`) adds a response
  per status code they go out with to that use case's operations (`409` for
  `concurrency_conflict`), with the same body as the `400` unless you set `ErrorResponseType`,
  unless the operation documents that status already. `StatusCodeOf` maps a result
  status to its HTTP code: Hlibz.Results.AspNetCore's defaults, unless you changed them.
- **Only the HTTP contract is described.** A use case's rules reach the document on types the
  endpoint binds: bind the use case itself (as the body, or with `[AsParameters]`), or give it a
  record that is also the body (`UpdateCityCommand(int Id, CityChanges Changes)`).
- **Declared errors.** A handler returning `Result<T, TError>`
  (`IUseCaseHandler<TUseCase, TResult, TError>`, Hlibz.UseCases 2.0) declares its errors; return
  its result from the endpoint and [`AddResults()`](#typed-errors) documents each one, with its
  data, as for any other endpoint.

It's released with Hlibz.OpenApi.AspNetCore, at the same version.

## Paging

`Hlibz.OpenApi.Paging` describes the sort strings [Hlibz.Paging](https://github.com/hlib-zinchenko/Hlibz.Paging)'s
`[SortableBy]` checks.

```bash
dotnet add package Hlibz.OpenApi.Paging
```

```csharp
public sealed class OrdersQuery
{
    [FromQuery(Name = "sort")]
    [SortableBy(typeof(OrderDto), NamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower)]
    public string? Sort { get; init; }
}

builder.Services.AddOpenApi("v1", options => options.AddPaging());
```

```text
Sort by: id, customer_name, created_at. Comma-separated, each optionally followed by :asc
(the default) or :desc. Default: created_at:desc.
```

- **The sentence** goes in the `description` and `x-rules` of the property, record parameter or
  parameter `[SortableBy]` sits on, and into a query parameter's own description. `AddPaging()`
  turns on [`AddOpenApiRules()`](#self-describing-validation-rules) with `[SortableBy]` as a
  source, so it is written exactly as an `IOpenApiRule` is.
- **The default order** (`created_at:desc`) is the schema's `default`.
- **Names** follow the attribute's `NamingPolicy`, as its validation errors do.

Hlibz.Paging has no OpenAPI dependency: the attribute only validates, and this package reads it.
It's released with Hlibz.OpenApi.AspNetCore, at the same version.

## Documents at build time

Clients needn't wait for a running API to get the documents: ASP.NET Core's
`Microsoft.Extensions.ApiDescription.Server` writes them on every build, transformers and all.
Reference the version of your target framework's ASP.NET Core (its tool only runs apps of that
major) and set where they go:

```xml
<PropertyGroup>
  <OpenApiDocumentsDirectory>$(MSBuildProjectDirectory)/openapi</OpenApiDocumentsDirectory>
</PropertyGroup>
<ItemGroup>
  <PackageReference Include="Microsoft.Extensions.ApiDescription.Server" Version="11.0.0" PrivateAssets="all" />
</ItemGroup>
```

- Each document becomes `{Assembly}_{name}.json`; the sample's are the same JSON its
  `/openapi/{name}.json` serves, `AddOpenApiDocuments` and `AddXmlDocumentation()` included.
- It runs the app's `Main`, builds the host and reads the documents from its services; no server
  listens. Code before `Build()` runs (keep it free of what only exists in production, such as
  secrets), and so may code after it: skip what needs the real environment (a database
  migration, say) behind `OpenApiDocumentGeneration.IsRunning`.
- Only a project with one target framework writes them on build.
- Committing them makes an API change show in review, and CI can fail on stale ones with
  `git diff --exit-code` after the build, as this repository does for the sample.

## Performance and AOT

- **Cache the document.** Microsoft.AspNetCore.OpenApi builds the document again on every
  request to `MapOpenApi()`'s endpoint, running every transformer. The transformers here read
  each type's attributes and XML file once and keep them, but the document itself is the app's
  to cache: `builder.Services.AddOutputCache()`, `app.UseOutputCache()`,
  `app.MapOpenApi().CacheOutput()`, as the sample does.
- **Rules are shared.** Each `IOpenApiRule` attribute is read once and the same instance
  describes every schema it sits on, so `Describe` writes to the schema only.
- **Trimming and Native AOT.** The package is marked AOT-compatible. It reflects only on types
  ASP.NET Core hands it (parameter, property and validatable types), whose members the app's
  own binding, serialization and generated validation keep. `AddStronglyTypedIds`' default rule
  reads an ID's `Value` property; a `ValueTypeOf` of your own doesn't reflect at all.

## Limitations

- **.NET 11 only, from 2.0.** Hlibz.Results 3.0's typed errors are C# 15 unions, and
  Microsoft.AspNetCore.OpenApi 11 is built on Microsoft.OpenApi 3.x. Version 1.x supports .NET 10
  and 11.
- **XML documentation needs the XML files on disk.** `AddXmlDocumentation()` reads each one next
  to its assembly; a single-file publish has none to read, so its types go undescribed.
- **Swashbuckle.** Everything here plugs into Microsoft.AspNetCore.OpenApi's transformers.
  Swashbuckle uses filters instead, so a port would be a separate `Hlibz.OpenApi.Swashbuckle`
  package.

## Samples

[`samples/Atlas.Api`](samples/README.md) is a small geography API on plain minimal API endpoints
that uses every feature of Hlibz.OpenApi.AspNetCore and Hlibz.OpenApi.Results, rendered by
[Hlibz.Redoc.AspNetCore](https://www.nuget.org/packages/Hlibz.Redoc.AspNetCore): a public and an
admin document, IDs, rules, validation `400`s, typed errors, locks and cleaned-up descriptions,
with a `.http` file showing the API enforces what the documents say.

```bash
dotnet run --project samples/Atlas.Api   # then open http://localhost:5290/api-docs
```

## Versioning

Every package in this repository is released under one version, from one `vX.Y.Z` tag.
Microsoft.AspNetCore.OpenApi is declared as a minimum (11.0.0). A newer patch of it needs no new
release here: reference it in your app and NuGet uses it.

2.0 moved to .NET 11 only and added `Hlibz.OpenApi.Results`, for Hlibz.Results 3.0. .NET 10 apps
stay on 1.x.

Release notes: [GitHub Releases](https://github.com/hlib-zinchenko/Hlibz.OpenApi/releases).

## License

MIT
