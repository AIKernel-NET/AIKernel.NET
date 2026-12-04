namespace AIKernel.Contracts.SceneControl;

/// <summary>Stable identity, version and source of an asset. It contains no platform-native path.</summary>
public sealed record SceneAssetReference(string SourceId, string AssetId, string Version);

/// <summary>Observations for one file in a versioned asset.</summary>
public sealed record SceneAssetFile(string RelativePath, long SizeBytes, DateTimeOffset UpdatedAt, string? Sha256);

/// <summary>One discovered asset with the metadata needed to validate it at selection time.</summary>
public sealed record SceneAsset(
    SceneAssetReference Reference, string Format, DateTimeOffset UpdatedAt, IReadOnlyList<SceneAssetFile> Files);

/// <summary>Discovery in one permitted source, with optional format and page cursor.</summary>
public sealed record SceneAssetQuery(string SourceId, string? Format, int Limit, string? Cursor = null);

/// <summary>A successful page, including an empty page. Entries are ordered by decreasing update time, then by identity.</summary>
public sealed record SceneAssetPage(IReadOnlyList<SceneAsset> Assets, string? NextCursor);

/// <summary>Read-only provider contract for asset lookup. Product selection policy lives with the caller.</summary>
public interface ISceneAssetCatalogProvider
{
    /// <summary>Lists assets in the requested source, with source and format failures distinct from an empty result.</summary>
    ValueTask<SceneResult<SceneAssetPage>> FindAsync(
        SceneAssetQuery query, CancellationToken cancellationToken = default);

    /// <summary>Observes the files of a registered asset ID and returns the actual observed version for comparison.</summary>
    ValueTask<SceneResult<SceneAsset>> ObserveAsync(
        SceneAssetReference registeredAsset, CancellationToken cancellationToken = default);
}

/// <summary>A renderer's report about the versions and input channels it has actually applied.</summary>
public sealed record SceneRendererReport(
    string RendererId, string SceneId, string AppliedRevision, DateTimeOffset ObservedAt,
    IReadOnlyDictionary<string, SceneAssetReference> AppliedAssets, IReadOnlyList<string> SupportedChannels,
    string ConnectionId, long Sequence, IReadOnlyList<string> DiagnosticCodes);

/// <summary>Freshness of an authorized renderer source, as evaluated by the host.</summary>
public enum SceneObservationFreshness
{
    /// <summary>No accepted report is available.</summary>
    Missing,
    /// <summary>The latest accepted report is within the host's freshness limit.</summary>
    Current,
    /// <summary>The latest accepted report is older than the host's freshness limit.</summary>
    Stale
}

/// <summary>Current observational state. Host receipt time and renderer observation time are distinct.</summary>
public sealed record SceneRendererObservation(
    SceneObservationFreshness Freshness, DateTimeOffset? ReceivedAt, SceneRendererReport? Report);

/// <summary>Observes renderer state without writing the scene or claiming that mutations were rendered.</summary>
public interface ISceneRendererStatusProvider
{
    /// <summary>Accepts reports from the authorized renderer and rejects mismatched or out-of-order state.</summary>
    ValueTask<SceneResult<SceneRendererObservation>> ObserveAsync(
        SceneRendererReport report, CancellationToken cancellationToken = default);

    /// <summary>Reads the latest state for a known renderer and scene, including no report or a stale report.</summary>
    ValueTask<SceneResult<SceneRendererObservation>> GetAsync(
        string rendererId, string sceneId, CancellationToken cancellationToken = default);
}
