namespace AIKernel.Contracts.PackageManagement;

/// <summary>Stable failure reasons for repository, resolution, cache and lifecycle operations.</summary>
public enum PackageFailure
{
    /// <summary>The request, catalog, artifact metadata or path is invalid.</summary>
    InvalidInput,
    /// <summary>No registered source, version or recorded state matches the request.</summary>
    NotFound,
    /// <summary>More than one registered repository matches an unqualified root package.</summary>
    AmbiguousSource,
    /// <summary>Version constraints conflict or the dependency graph contains a cycle.</summary>
    DependencyConflict,
    /// <summary>The catalog schema, package format or compatibility target is unsupported.</summary>
    Unsupported,
    /// <summary>Current operator or repository policy denies the operation.</summary>
    PolicyDenied,
    /// <summary>Required digest metadata is unavailable or the bytes do not match it.</summary>
    IntegrityFailure,
    /// <summary>A registered identity, installation or mount conflicts with existing state.</summary>
    StateConflict,
    /// <summary>A dependency, active capability or VFS handle still uses the state.</summary>
    InUse,
    /// <summary>A configured source was unavailable.</summary>
    SourceUnavailable,
    /// <summary>Verified content or authoritative state could not be read or persisted.</summary>
    StorageFailure,
    /// <summary>Registered sources disagree on the digest of the same package version.</summary>
    RepositoryHashConflict
}

/// <summary>One mutually exclusive operation outcome. Refusals identify the failing package when known.</summary>
/// <remarks>
/// State-changing operations authorize against current host state and commit atomically. Cancellation before
/// commit throws OperationCanceledException. After commit, return the recorded outcome.
/// </remarks>
public abstract record PackageResult<T>
{
    private PackageResult() { }

    /// <summary>Operation result, including any durable changes already committed.</summary>
    public sealed record Succeeded(T Value) : PackageResult<T>;

    /// <summary>The operation failed without publishing an installation or mount.</summary>
    public sealed record Refused(PackageFailure Reason, PackageIdentity? Package = null) : PackageResult<T>;
}

/// <summary>Edits and reads the operator's authoritative repository configuration in the VFS package store.</summary>
public interface IPackageRepositoryRegistry
{
    /// <summary>Validates and stores a unique repository identifier and HTTPS catalog URL.</summary>
    ValueTask<PackageResult<PackageRepository>> AddAsync(
        PackageRepository repository, CancellationToken cancellationToken = default);

    /// <summary>Lists registered product repositories.</summary>
    ValueTask<PackageResult<IReadOnlyList<PackageRepository>>> ListAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Removes the repository registration while retaining installed package provenance.</summary>
    ValueTask<PackageResult<PackageRepository>> RemoveAsync(
        string repositoryId, CancellationToken cancellationToken = default);
}

/// <summary>Reads product catalog metadata, without loading code or changing installation state.</summary>
public interface IProductPackageCatalogReader
{
    /// <summary>Returns a validated catalog and rejects invalid schema, duplicate identities and unqualified dependencies.</summary>
    ValueTask<PackageResult<ProductPackageCatalog>> ReadAsync(
        PackageRepository repository, CancellationToken cancellationToken = default);
}

/// <summary>Adapter for a configured package source; source adapters share the resolver and cache.</summary>
public interface IPackageSource
{
    /// <summary>The exact source whose metadata and artifacts this adapter can access.</summary>
    PackageSourceId Source { get; }

    /// <summary>Finds eligible versions for the requested source, package and target, with expected digests.</summary>
    ValueTask<PackageResult<IReadOnlyList<PackageCandidate>>> FindAsync(
        PackageRequirement requirement, PackageTarget target, CancellationToken cancellationToken = default);

    /// <summary>Opens bytes under current source policy. The caller owns the returned stream and must verify the bytes before use.</summary>
    ValueTask<PackageResult<Stream>> OpenArtifactAsync(
        PackageProvenance provenance, CancellationToken cancellationToken = default);
}

/// <summary>Builds a source-qualified install plan without running or installing packages.</summary>
public interface IPackageDependencyResolver
{
    /// <summary>Resolves eligible repositories in configured order and rejects conflicting digests, unresolved dependencies and cycles.</summary>
    ValueTask<PackageResult<PackageResolution>> ResolveAsync(
        PackageRequirement root, PackageTarget target, CancellationToken cancellationToken = default);
}

/// <summary>Shares verified artifact bytes across installations in the configured VFS package store.</summary>
public interface ISharedPackageCache
{
    /// <summary>Verifies the byte count (if declared) and SHA-256 before atomic cache admission by digest.</summary>
    /// <remarks>The caller retains stream ownership. Cache paths are logical VFS paths, not host paths.</remarks>
    ValueTask<PackageResult<CachedPackageArtifact>> StoreAsync(
        PackageProvenance provenance, Stream encodedArtifact, CancellationToken cancellationToken = default);

    /// <summary>Opens a verified cache hit for the expected artifact. Missing or invalid content is never returned.</summary>
    /// <remarks>The caller owns the returned stream.</remarks>
    ValueTask<PackageResult<Stream>> OpenReadAsync(
        PackageArtifact expectedArtifact, CancellationToken cancellationToken = default);
}

/// <summary>Owns the durable installation lifecycle independently of the mount table.</summary>
public interface IPackageInstaller
{
    /// <summary>Revalidates the plan, verifies every artifact and commits installation receipts in one step.</summary>
    /// <remarks>Failure leaves no new installation record. A verified cache entry may survive a failed install. Repeating a committed install returns the existing receipt.</remarks>
    ValueTask<PackageResult<InstalledPackage>> InstallAsync(
        PackageResolution resolution, CancellationToken cancellationToken = default);

    /// <summary>Lists durable receipts, including those without a corresponding mount.</summary>
    ValueTask<PackageResult<IReadOnlyList<InstalledPackage>>> ListAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Removes the installation only when it has no dependent installation or live mount.</summary>
    ValueTask<PackageResult<InstalledPackage>> RemoveAsync(
        string installationId, CancellationToken cancellationToken = default);
}

/// <summary>Owns the live VFS package mount table under the host's operator-configured namespace.</summary>
public interface IPackageMountTable
{
    /// <summary>Exposes a verified installation with its dependencies ready at an unused logical path as read-only VFS content.</summary>
    ValueTask<PackageResult<PackageMountReceipt>> MountAsync(
        string installationId, string logicalPath, CancellationToken cancellationToken = default);

    /// <summary>Lists live mounts and the installed artifacts each makes visible.</summary>
    ValueTask<PackageResult<IReadOnlyList<PackageMountReceipt>>> ListAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Removes the mapping only when no capability, dependent mount or open VFS handle pins it.</summary>
    /// <remarks>One host authority must serialize pin acquisition, release and unmount for the same mount.
    /// A lifecycle implementation and its mount table must share that authority.</remarks>
    ValueTask<PackageResult<PackageMountReceipt>> UnmountAsync(
        string mountId, CancellationToken cancellationToken = default);
}
