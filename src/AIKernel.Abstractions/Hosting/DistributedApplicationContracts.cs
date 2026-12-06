using System.Text.Json;
using AIKernel.Dtos.Hosting;

namespace AIKernel.Abstractions.Hosting;

/// <summary>Supplies HTTP route descriptors and handles the operations to which those routes are mapped.</summary>
public interface IApiEndpointProvider
{
    /// <summary>Routes the host can register, with the operation and caller scope for each.</summary>
    IEnumerable<ApiEndpoint> Endpoints { get; }
    /// <summary>Dispatches the matched operation with the HTTP input and authenticated caller, returning the response for the host to write.</summary>
    ValueTask<ApiResponse> InvokeAsync(string operationId, ApiInvocation request, CancellationToken cancellationToken);
}

/// <summary>Advertises application operations as MCP tools and handles their JSON arguments.</summary>
public interface IMcpToolProvider
{
    /// <summary>Tool descriptors used for discovery, scope checks, and dispatch.</summary>
    IEnumerable<McpOperation> Tools { get; }
    /// <summary>Invokes the operation behind the selected tool and returns its JSON result for the authenticated caller.</summary>
    ValueTask<JsonElement> CallAsync(string operationId, JsonElement input, RequestIdentity caller, CancellationToken cancellationToken);
}

/// <summary>Authenticates a presented bearer credential and supplies scopes for subsequent authorization.</summary>
public interface IRequestTokenValidator
{
    /// <summary>Returns the identity and scopes bound to the credential, or null if authentication fails.</summary>
    ValueTask<RequestIdentity?> ValidateAsync(string bearer, CancellationToken cancellationToken);
}

/// <summary>Persistent server identity and the credential issued to clients during export.</summary>
public interface IApplicationIdentity
{
    /// <summary>Persistent server identifier exported to clients and returned in heartbeats.</summary>
    string ServerId { get; }
    /// <summary>Retrieves the client bearer to include in an exported connection descriptor.</summary>
    ValueTask<string> GetClientTokenAsync(CancellationToken cancellationToken);
}

/// <summary>Reads and writes connection files and validates their credentials and advertised endpoints.</summary>
public interface IConnectionDescriptorProvider
{
    /// <summary>Validates a descriptor and returns the profile that may be shown without exposing its bearer token.</summary>
    ConnectionProfile Validate(ConnectionDescriptor descriptor);
    /// <summary>Reads a connection descriptor from the supplied stream and validates it before returning it.</summary>
    ConnectionDescriptor Read(Stream input);
    /// <summary>Writes a validated descriptor, including the credential the receiving client will use, to the specified path.</summary>
    void Export(string path, ConnectionDescriptor descriptor);
}

/// <summary>Stores imported server connections and the identity of the selected profile.</summary>
public interface IConnectionProfileStore
{
    /// <summary>Identifier of the selected server, or null when no server is selected.</summary>
    Guid? Selected { get; }
    /// <summary>Returns the registered profiles with display names and endpoints, excluding bearer tokens.</summary>
    IReadOnlyList<ConnectionProfile> List();
    /// <summary>Reads the supplied connection file and registers its server for subsequent selection and use.</summary>
    void Import(Stream descriptor);
    /// <summary>Makes an already registered server the active profile.</summary>
    void Select(Guid serverId);
    /// <summary>Raised after the registered connections or their selection have been updated.</summary>
    event Action? Changed;
}

/// <summary>Sends authenticated requests to a registered server using paths relative to its API.</summary>
public interface IConnectionClient
{
    /// <summary>Sends the method, relative path, and optional content and range to the specified profile and returns the HTTP response.</summary>
    Task<HttpResponseMessage> SendAsync(Guid serverId, HttpMethod method, string relativePath,
        HttpContent? body = null, string? range = null, CancellationToken cancellationToken = default);
    /// <summary>Relay an API-relative request, preserving negotiated media, byte ranges and protocol headers.</summary>
    Task<HttpResponseMessage> SendRequestAsync(Guid serverId, HttpRequestMessage request, CancellationToken cancellationToken = default);
}

/// <summary>Monitors registered connections and exposes the last known state of each server.</summary>
public interface IHeartbeatProvider
{
    /// <summary>Returns the latest observation for the server, or an unchecked observation before the first probe.</summary>
    HeartbeatObservation Get(Guid serverId);
    /// <summary>Raised when the monitor records an observation for a server.</summary>
    event Action<HeartbeatObservation>? Changed;
    /// <summary>Polls the registered profiles until cancellation and updates their heartbeat observations.</summary>
    Task MonitorAsync(CancellationToken cancellationToken);
}

/// <summary>Controls the lifetime of a listener exposing application operations over HTTP and MCP.</summary>
public interface IDistributedApplicationHost : IAsyncDisposable
{
    /// <summary>Actual bound listener URI, or null while the host is stopped.</summary>
    Uri? ListeningAddress { get; }
    /// <summary>Exports connection details and a client credential for the running listener.</summary>
    Task ExportConnectionAsync(CancellationToken cancellationToken = default);
    /// <summary>Starts the listener and makes the registered HTTP endpoints and MCP tools available.</summary>
    Task StartAsync(CancellationToken cancellationToken = default);
    /// <summary>Stops the listener and releases its hosting resources.</summary>
    Task StopAsync(CancellationToken cancellationToken = default);
}
