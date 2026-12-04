using AIKernel.Contracts.PackageManagement;
using AIKernel.Dtos.Capabilities;

namespace AIKernel.Contracts.CapabilityLifecycle;

/// <summary>An inert capability declaration in a mounted package.</summary>
public sealed record CapabilityRegistration
{
    /// <summary>Descriptor used by the existing capability registry and invoker.</summary>
    public required CapabilityModuleDescriptor Descriptor { get; init; }

    /// <summary>Live package mount and durable installation identity.</summary>
    public required PackageMountReceipt Mount { get; init; }

    /// <summary>Normalized relative path within the package mount for the capability ROM.</summary>
    public required string RomPath { get; init; }

    /// <summary>Normalized relative path within the mount for the declared execution artifact.</summary>
    public required string ImplementationPath { get; init; }

    /// <summary>Expected SHA-256 of the ROM from trusted package metadata.</summary>
    public required string RomSha256 { get; init; }

    /// <summary>Expected SHA-256 of the execution artifact from trusted package metadata.</summary>
    public required string ImplementationSha256 { get; init; }
}

/// <summary>The identity of recorded capability metadata, with no executable state.</summary>
public sealed record RegisteredCapability(string RegistrationId, CapabilityRegistration Declaration);

/// <summary>Records the observed artifact digests and the policy revision that allowed verification.</summary>
public sealed record VerifiedCapability
{
    /// <summary>Receipt identity bound to this registration, mount and policy revision.</summary>
    public required string VerificationId { get; init; }

    /// <summary>Exact registered declaration and its mount.</summary>
    public required RegisteredCapability Registration { get; init; }

    /// <summary>Canonical lower-case SHA-256 of the verified ROM.</summary>
    public required string RomSha256 { get; init; }

    /// <summary>Canonical lower-case SHA-256 of the verified implementation.</summary>
    public required string ImplementationSha256 { get; init; }

    /// <summary>Policy revision that accepted this descriptor, implementation and host.</summary>
    public required string PolicyRevision { get; init; }

    /// <summary>Recorded verification time in UTC.</summary>
    public required DateTimeOffset VerifiedAt { get; init; }
}

/// <summary>Provenance of an active invocation binding that pins its package mount.</summary>
public sealed record ActiveCapability(string ActivationId, VerifiedCapability Verification, DateTimeOffset ActivatedAt);

/// <summary>Current lifecycle state. Verification and active binding have separately recorded receipts.</summary>
public sealed record CapabilityLifecycleState(
    RegisteredCapability Registration,
    VerifiedCapability? Verification,
    ActiveCapability? Activation);

/// <summary>Reasons for refusing a capability lifecycle operation.</summary>
public enum CapabilityLifecycleError
{
    /// <summary>The descriptor, ROM, input or execution artifact format is invalid.</summary>
    InvalidDeclaration,
    /// <summary>The registration or activation does not exist.</summary>
    NotFound,
    /// <summary>The claim collides with existing registration or invocation state.</summary>
    Conflict,
    /// <summary>The package mount is missing, stale or unverified.</summary>
    MountUnavailable,
    /// <summary>A file differs from the trusted SHA-256.</summary>
    IntegrityMismatch,
    /// <summary>Policy or authorization prevents the operation.</summary>
    PolicyDenied,
    /// <summary>The runtime, ABI or required capability is unavailable.</summary>
    Unsupported,
    /// <summary>Verification no longer applies to the live mount, contents or policy.</summary>
    VerificationExpired,
    /// <summary>An in-flight invocation prevents a safe transition.</summary>
    InUse,
    /// <summary>State or content could not be read or durably updated.</summary>
    StorageFailure
}

/// <summary>One mutually exclusive outcome, with a stable reason on refusal.</summary>
public abstract record CapabilityLifecycleResult<T>
{
    private CapabilityLifecycleResult() { }

    /// <summary>The operation succeeded and any state transition was recorded.</summary>
    public sealed record Succeeded(T Value) : CapabilityLifecycleResult<T>;

    /// <summary>The operation was refused, without exposing a new invocation binding.</summary>
    public sealed record Refused(CapabilityLifecycleError Error) : CapabilityLifecycleResult<T>;
}

/// <summary>Controls capability lifecycle before exposing a binding through the existing invocation API.</summary>
/// <remarks>
/// Registration and verification cannot load or execute package code. Implementations verify all identities
/// and the live mount with authoritative state. Receipts supplied by a caller never confer authorization.
/// Cancellation before commit throws OperationCanceledException. After commit, return the recorded result.
/// </remarks>
public interface ICapabilityLifecycle
{
    /// <summary>Records a declaration against a live read-only package mount.</summary>
    ValueTask<CapabilityLifecycleResult<RegisteredCapability>> RegisterAsync(
        CapabilityRegistration declaration, CancellationToken cancellationToken = default);

    /// <summary>Checks manifest, content digests, compatibility, prerequisites and policy before recording verification.</summary>
    ValueTask<CapabilityLifecycleResult<VerifiedCapability>> VerifyAsync(
        string registrationId, CancellationToken cancellationToken = default);

    /// <summary>Rechecks the verification and mount, then binds invocation atomically under current policy.</summary>
    ValueTask<CapabilityLifecycleResult<ActiveCapability>> ActivateAsync(
        string verificationId, CancellationToken cancellationToken = default);

    /// <summary>Stops new invocations and removes the binding before releasing the mount pin.</summary>
    ValueTask<CapabilityLifecycleResult<CapabilityLifecycleState>> DeactivateAsync(
        string activationId, CancellationToken cancellationToken = default);

    /// <summary>Removes a declaration and its receipts after invocation has been deactivated.</summary>
    ValueTask<CapabilityLifecycleResult<RegisteredCapability>> UnregisterAsync(
        string registrationId, CancellationToken cancellationToken = default);

    /// <summary>Lists recorded declarations and their verification and activation state.</summary>
    ValueTask<CapabilityLifecycleResult<IReadOnlyList<CapabilityLifecycleState>>> ListAsync(
        CancellationToken cancellationToken = default);
}
