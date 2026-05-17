# AGENTS.md

.NET 10 SDK wrapping the [GLS Netherlands REST API](https://api-portal.gls.nl/apis). Distributed as the `GlsNetherlands` NuGet package.

## Solution layout

Note the double-nested folder: repo root → `GlsNetherlands/` → `GlsNetherlands.sln`.

- `GlsNetherlands/` — the library (target of the NuGet package).
- `GlsNetherlands.Example/` — console menu in `Program.cs` that runs one example per service call. Add a numbered entry there when introducing a new service method.
- `GlsNetherlands.Tests/` — NUnit 4 tests. No mocking library: tests inject a `TestHelpers/TestHttpMessageHandler` (captures `LastRequest`/`LastRequestBody`, returns a canned `(HttpStatusCode, string)`).

## Architecture

`GlsNetherlandsApi` is the only public entry point. It owns one `HttpClient` and lazily constructs services via `field ??= new XxxService(...)` (C# `field` keyword). Each service inherits `Services/ServiceBase`, which centralizes:

- JSON: Newtonsoft, `CamelCaseNamingStrategy` + `NullValueHandling.Ignore` (so request DTOs use `string?`/nullable types and unset fields are omitted on the wire).
- HTTP: `GetApiResult<T>` for POST-with-response, `CallApi` for fire-and-forget. Non-2xx → `UnauthorizedException` (401), `TooManyRequestsException` (429), else `HttpRequestException`. Error body is parsed into `LastErrors` before throwing.
- Credentials: services receive `username`/`password` in ctor and inject them onto each request DTO (see `LabelService.CreateLabelAsync`). Do not require callers to set them.

`LabelService` additionally requires `CustomerNo`. The `GlsNetherlandsApi.LabelService` getter throws `CustomerNumberUnknownException` if it's null — callers run `await api.ReloadCustomerNoAsync()` first (which calls `LoginService.ValidateLoginAsync()` and caches the first `ApiCustomerNo`).

## Conventions
~~~~
- **Namespaces mirror folders.** Requests in `Models/Requests`, responses in `Models/Responses` (prefixed `Api...ResponseObject`, inherit from `ApiResponseObject` for shared `Error`/`Errors`). Plain DTOs go directly in `Models/`. Service interfaces in `Services/Interfaces/I{Name}Service.cs`.
- **Enums:** decorate with `[JsonConverter(typeof(StringEnumConverter))]` at the type, and every value with `[EnumMember(Value = "...")]`. Do **not** use `[JsonProperty]` on enum members — it is ignored by `StringEnumConverter`. Example: `Models/ShipType.cs`, `Models/TrackingLinkType.cs`.
- **Request DTOs:** every property `[JsonProperty("camelCase")]`, optional fields nullable. Enum properties additionally carry `[JsonConverter(typeof(StringEnumConverter))]` (see `CreateLabelRequest.cs`).
- **Endpoint strings** live inline in service methods (e.g. `"Label/Create?api-version=1.0"`); base URLs only in `Endpoints/{Production,Test}Endpoints.cs`, selected by the `test` ctor flag.
- File headers start with a UTF-8 BOM and use file-scoped namespaces.

## Adding a new API call

1. Add request DTO to `Models/Requests/` and response DTO (`Api...ResponseObject : ApiResponseObject`) to `Models/Responses/`.
2. Add method to `Services/Interfaces/I{Name}Service.cs` and implement on `Services/{Name}Service.cs`, injecting `Username`/`Password` (and `CustomerNo` if applicable) onto the request.
3. If a new service: expose lazily on `GlsNetherlandsApi` using `field ??= ...`.
4. Add an `IExample` under `GlsNetherlands.Example/Examples/` and wire a new case in `Program.cs`.
5. Add NUnit tests using `TestHttpMessageHandler` — verify endpoint + method, that credentials/`customerNo` are injected, and that response JSON deserializes correctly. See `LabelServiceTests.cs`.

## Build / test

From `GlsNetherlands/`:

```
dotnet build GlsNetherlands.sln --nologo
dotnet test GlsNetherlands.Tests/GlsNetherlands.Tests.csproj --nologo -v q
```

`NU1900` warnings about Azure DevOps NuGet feeds are environmental and can be ignored.
