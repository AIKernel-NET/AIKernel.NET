using System.Text.Json;

namespace AIKernel.Dtos.Hosting;

/// <summary>Identifies an authenticated caller and the scopes used to authorize API routes and MCP tools.</summary>
/// <param name="CredentialId">Identifier of the credential accepted by the validator.</param>
/// <param name="Scopes">Scopes granted to this credential and checked before dispatch.</param>
public sealed record RequestIdentity(string CredentialId, IReadOnlySet<string> Scopes);
/// <summary>Maps an HTTP route to an application operation and declares its authorization and media requirements.</summary>
/// <param name="Method">HTTP verb matched by the route.</param>
/// <param name="Path">Route pattern on the host.</param>
/// <param name="OperationId">Identifier passed to the endpoint provider when the route is invoked.</param>
/// <param name="Scope">Scope the caller must hold to invoke this route.</param>
/// <param name="RequestContentType">Required request media type, or null to omit the route-specific media check.</param>
/// <param name="ResponseContentType">Default response media type when the invocation supplies no override.</param>
public sealed record ApiEndpoint(string Method, string Path, string OperationId, string Scope,
    string? RequestContentType = null, string? ResponseContentType = null);
/// <summary>Describes a tool presented to authorized MCP callers and maps it to a provider operation.</summary>
/// <param name="Name">Tool name used by MCP discovery and calls.</param>
/// <param name="Description">Human-readable explanation returned when the tool is listed.</param>
/// <param name="InputSchema">JSON schema advertised for tool arguments.</param>
/// <param name="OperationId">Identifier passed to the provider when this tool is called.</param>
/// <param name="Scope">Scope required to discover or invoke the tool.</param>
public sealed record McpOperation(string Name, string Description, JsonElement InputSchema, string OperationId, string Scope);
/// <summary>Carries the incoming HTTP data and authenticated identity to an application operation.</summary>
/// <param name="Body">Stream containing the incoming request body.</param>
/// <param name="RouteValues">Values captured from the matched route pattern.</param>
/// <param name="Query">Query-string values made available by the host.</param>
/// <param name="Range">Raw HTTP Range header when the client requests a partial representation.</param>
/// <param name="Caller">Identity established by the host before dispatch.</param>
public sealed record ApiInvocation(Stream Body, IReadOnlyDictionary<string,string> RouteValues,
    IReadOnlyDictionary<string,string> Query, string? Range, RequestIdentity Caller);
/// <summary>Describes the HTTP status, optional content, and headers returned by an application operation.</summary>
/// <param name="StatusCode">HTTP status selected by the operation.</param>
/// <param name="Json">Optional JSON payload written when no body stream is supplied.</param>
/// <param name="Body">Optional response stream; the host uses this in preference to the JSON payload.</param>
/// <param name="ContentType">Media type overriding the endpoint's response default.</param>
/// <param name="EnableRanges">Whether the host should process range requests for the streamed response.</param>
/// <param name="Location">Value to emit in the Location response header, if supplied.</param>
public sealed record ApiResponse(int StatusCode, JsonElement? Json = null, Stream? Body = null,
    string? ContentType = null, bool EnableRanges = false, string? Location = null);
/// <summary>Lists validated server addresses and identity without exposing the bearer credential.</summary>
/// <param name="ServerId">Persistent identifier used when selecting or contacting the server.</param>
/// <param name="Name">Display name used to identify this connection to a user.</param>
/// <param name="Service">Service identifier expected in the server's heartbeat.</param>
/// <param name="ApiUrl">Validated base URI for API-relative requests.</param>
/// <param name="McpUrl">Validated MCP endpoint for the same server.</param>
public sealed record ConnectionProfile(Guid ServerId, string Name, string Service, Uri ApiUrl, Uri McpUrl);
/// <summary>Carries the connection details and client bearer needed to import access to a server.</summary>
/// <param name="SchemaVersion">Connection file format version understood by the importer.</param>
/// <param name="Service">Service identifier checked when monitoring the imported profile.</param>
/// <param name="ServerId">Persistent server identity encoded as a string in the connection file.</param>
/// <param name="Name">Display name to store with the imported profile.</param>
/// <param name="ApiUrl">Advertised base API address to validate before import.</param>
/// <param name="McpUrl">Advertised MCP endpoint to validate against the base API address.</param>
/// <param name="Token">Client bearer credential used to authenticate requests to this server.</param>
public sealed record ConnectionDescriptor(int SchemaVersion, string Service, string ServerId,
    string Name, string ApiUrl, string McpUrl, string Token)
{
    /// <summary>Returns the service name and server identifier, omitting the bearer token.</summary>
    public override string ToString() => $"{Service} ({ServerId})";
}
/// <summary>Reports service identity and availability so a client can verify the endpoint behind a profile.</summary>
/// <param name="Service">Service identifier to compare with the imported profile.</param>
/// <param name="ServerId">Persistent server identifier to compare with the imported profile.</param>
/// <param name="Status">Reported availability; <c>online</c> indicates a live service.</param>
/// <param name="Utc">UTC timestamp reported by the responding service.</param>
public sealed record Heartbeat(string Service, string ServerId, string Status, DateTimeOffset Utc);
/// <summary>Records the latest local probe outcome and preserves the time of the most recent successful probe.</summary>
/// <param name="ServerId">Registered profile to which the observation belongs.</param>
/// <param name="State">Connection state derived from the probe.</param>
/// <param name="CheckedAt">UTC time of the last completed check, or null before a check completes.</param>
/// <param name="LastSuccess">UTC time of the most recent online observation, or null if none has succeeded.</param>
public sealed record HeartbeatObservation(Guid ServerId, ConnectionState State, DateTimeOffset? CheckedAt, DateTimeOffset? LastSuccess);
