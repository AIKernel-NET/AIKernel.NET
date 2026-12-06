using System.Security.Claims;
using AIKernel.Abstractions.Capabilities;

namespace AIKernel.Providers.Cosmos;

/// <summary>Creates caller-bound scene sessions and reports backend readiness.</summary>
public interface ISceneService : IAsyncDisposable
{
    /// <summary>Binds a scene session to the authenticated principal for media registration and subsequent scene operations.</summary>
    ISceneSession OpenSession(ClaimsPrincipal authenticatedCaller);
    /// <summary>Checks backend availability and reports whether the deployment identity has been verified.</summary>
    ValueTask<SceneReadiness> ProbeAsync(CancellationToken cancellationToken = default);
    /// <summary>Revokes a caller's request, terminating outstanding work logically or withdrawing proposals from a retained completed result.</summary>
    void RevokeRequestAuthorization(string callerId, string requestId);
    /// <summary>Acknowledges that backend work has stopped so the service can recover from quarantine and recheck readiness.</summary>
    void ConfirmBackendQuiescent();
}

/// <summary>Provides caller-bound access to scene operations and registration of the frames they reference.</summary>
public interface ISceneSession : ICapabilityModuleInvoker
{
    /// <summary>Validates the upload against its registration and returns an expiring handle for the caller's requests.</summary>
    Task<SceneMediaReceipt> RegisterMediaAsync(SceneMediaRegistration registration, Stream data,
        CancellationToken cancellationToken = default);
}

/// <summary>Derives scene permissions from a principal authenticated by the hosting application.</summary>
public interface ISceneAuthorizer
{
    /// <summary>Returns the caller's policy revision, scope, and permitted actors, targets, and actions.</summary>
    SceneGrant Authorize(ClaimsPrincipal authenticatedCaller);
}

/// <summary>Analyzes registered frames and reports the deployment identity and cancellation state of the inference backend.</summary>
public interface ISceneReasonerBackend
{
    /// <summary>Identity used to associate inference results and readiness evidence with this deployment.</summary>
    SceneBackendIdentity Identity { get; }
    /// <summary>Reports whether the backend can serve a request and whether its deployment is verified.</summary>
    ValueTask<SceneReadiness> ProbeAsync(CancellationToken cancellationToken);
    /// <summary>Runs inference on the resolved frames and returns raw output for service-side validation.</summary>
    Task<SceneBackendReply> AnalyzeAsync(SceneBackendInput input, CancellationToken cancellationToken);
    // Return "unsupported", "requested", or "confirmed". A request/HTTP abort
    // is not proof that GPU work has stopped; AnalyzeAsync must settle as well.
    /// <summary>Requests cancellation of a backend job and reports <c>unsupported</c>, <c>requested</c>, or <c>confirmed</c>. The analysis task must also settle.</summary>
    ValueTask<string> RequestCancellationAsync(string requestId, CancellationToken cancellationToken);
}

/// <summary>Provides deployment observations used to verify a reasoner's reported model and runtime.</summary>
public interface ISceneDeploymentEvidenceSource
{
    /// <summary>Reads the deployment identity, observation time, expiry, and state used by readiness checks.</summary>
    ValueTask<SceneDeploymentEvidence> ReadAsync(CancellationToken cancellationToken);
}
