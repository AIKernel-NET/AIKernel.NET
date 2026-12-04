namespace AIKernel.Contracts.PackageManagement;

/// <summary>Supported sources for package metadata and artifacts.</summary>
public enum PackageSourceKind
{
    /// <summary>A product's JSON catalog at an operator-registered HTTPS URL.</summary>
    ProductCatalog,
    /// <summary>A NuGet feed with NuGet identifier and version rules.</summary>
    NuGet,
    /// <summary>A Python package index with Python identifier and version rules.</summary>
    PyPi
}

/// <summary>Source kind plus the configured catalog or feed identifier.</summary>
public sealed record PackageSourceId(PackageSourceKind Kind, string Id);

/// <summary>Exact source-qualified package identity with version normalized by its source.</summary>
public sealed record PackageIdentity(PackageSourceId Source, string Id, string Version);

/// <summary>Product catalog registration. Id is unique in the operator's configured package store.</summary>
public sealed record PackageRepository(string Id, Uri CatalogUri);

/// <summary>Supported version selections. Each source applies its own comparison and normalization rules.</summary>
public abstract record PackageVersionRequest
{
    private PackageVersionRequest() { }

    /// <summary>One exact version. A prerelease can be specified explicitly.</summary>
    public sealed record Exact(string Version) : PackageVersionRequest;

    /// <summary>The highest eligible stable version. This is the proposed meaning of CLI 'last'.</summary>
    public sealed record LatestStable : PackageVersionRequest;

    /// <summary>A dependency range in the specified source's syntax.</summary>
    public sealed record Range(string Constraint) : PackageVersionRequest;
}

/// <summary>A package requirement. Only an unqualified product root request can omit its source.</summary>
public sealed record PackageRequirement(string Id, PackageVersionRequest Version, PackageSourceId? Source);

/// <summary>Compatibility target for choosing assets, including the Python wheel tag preference order.</summary>
public sealed record PackageTarget
{
    /// <summary>Runtime identifier such as win-x64.</summary>
    public required string RuntimeIdentifier { get; init; }

    /// <summary>Consumer TFM, if the target has a .NET runtime.</summary>
    public string? TargetFramework { get; init; }

    /// <summary>Python runtime version used to evaluate package requirements, if applicable.</summary>
    public string? PythonVersion { get; init; }

    /// <summary>Supported wheel tags in descending preference order.</summary>
    public IReadOnlyList<string> PythonWheelTags { get; init; } = [];
}

/// <summary>Expected digest and location of one compatible packaged artifact.</summary>
public sealed record PackageArtifact
{
    /// <summary>Absolute HTTPS URI subject to repository and transport policy.</summary>
    public required Uri Uri { get; init; }

    /// <summary>Expected SHA-256, normalized to 64 lower-case hexadecimal digits.</summary>
    public required string Sha256 { get; init; }

    /// <summary>Transport format used by the source, such as zip, nupkg or wheel.</summary>
    public required string Format { get; init; }

    /// <summary>Expected encoded length, if the source specifies it.</summary>
    public long? SizeBytes { get; init; }
}

/// <summary>One catalog-listed version and its exact artifact. Dependencies must specify their source.</summary>
public sealed record ProductPackageVersion(
    string Version, IReadOnlyList<PackageRequirement> Dependencies, PackageArtifact Artifact);

/// <summary>A dotted product package ID and its separately versioned releases.</summary>
public sealed record ProductPackage(string Id, IReadOnlyList<ProductPackageVersion> Versions);

/// <summary>Catalog revision accepted from a registered repository.</summary>
public sealed record ProductPackageCatalog
{
    /// <summary>Version of the JSON schema accepted by the reader.</summary>
    public required int SchemaVersion { get; init; }

    /// <summary>Publisher's catalog revision. It is separate from both schema and package versions.</summary>
    public required string CatalogVersion { get; init; }

    /// <summary>SHA-256 of the exact catalog bytes read.</summary>
    public required string CatalogSha256 { get; init; }

    /// <summary>Repository whose registered URI supplied the catalog bytes.</summary>
    public required PackageRepository Repository { get; init; }

    /// <summary>Validated packages and their version lists.</summary>
    public required IReadOnlyList<ProductPackage> Packages { get; init; }
}

/// <summary>Origin of the expected SHA-256, obtained before reading the artifact.</summary>
public enum PackageDigestSource
{
    /// <summary>Verified schema data from the registered product catalog.</summary>
    ProductCatalog,
    /// <summary>Digest metadata from the configured package index.</summary>
    FeedMetadata,
    /// <summary>A digest pinned in an operator-approved manifest for this exact source and artifact.</summary>
    OperatorManifest
}

/// <summary>The immutable source metadata used to select a package and verify its artifact.</summary>
public sealed record PackageProvenance
{
    /// <summary>Exact source-qualified package and version.</summary>
    public required PackageIdentity Package { get; init; }

    /// <summary>Registered catalog URI or configured feed URI.</summary>
    public required Uri SourceUri { get; init; }

    /// <summary>Expected content identity and artifact location.</summary>
    public required PackageArtifact Artifact { get; init; }

    /// <summary>Authority that published the expected digest.</summary>
    public required PackageDigestSource DigestSource { get; init; }

    /// <summary>Credential-free reference identifying the metadata or manifest used to obtain the digest.</summary>
    public required string DigestReference { get; init; }

    /// <summary>Publisher revision, required for product catalog artifacts.</summary>
    public string? CatalogVersion { get; init; }

    /// <summary>SHA-256 of the catalog bytes, required for product catalog artifacts.</summary>
    public string? CatalogSha256 { get; init; }
}

/// <summary>A compatible artifact and its dependencies for the requested target.</summary>
public sealed record PackageCandidate(PackageProvenance Provenance, IReadOnlyList<PackageRequirement> Dependencies);

/// <summary>Exact dependencies in installation order, dependencies before dependents.</summary>
public sealed record PackageResolution(
    PackageIdentity Root, PackageTarget Target, IReadOnlyList<PackageCandidate> Packages);

/// <summary>A verified artifact in the shared content-addressed cache.</summary>
public sealed record CachedPackageArtifact(string Sha256, long SizeBytes, string VfsPath);

/// <summary>Durable installation identity, available even when not mounted.</summary>
public sealed record InstalledPackage(
    string InstallationId, PackageProvenance Provenance, IReadOnlyList<string> DependencyInstallationIds,
    DateTimeOffset InstalledAt);

/// <summary>A live mapping from a normalized logical VFS path to one verified installation.</summary>
public sealed record PackageMountReceipt(
    string MountId, string LogicalPath, InstalledPackage Installation, DateTimeOffset MountedAt);
