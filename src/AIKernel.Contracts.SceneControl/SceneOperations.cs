using System.Text.Json;

namespace AIKernel.Contracts.SceneControl;

/// <summary>Stable reasons for refusing a scene operation or source observation.</summary>
public enum SceneFailure
{
    /// <summary>Input is malformed or outside the permitted range.</summary>
    InvalidInput,
    /// <summary>The target or source does not exist.</summary>
    NotFound,
    /// <summary>The operation or asset format is unsupported.</summary>
    Unsupported,
    /// <summary>A required asset or source could not be read.</summary>
    SourceUnavailable,
    /// <summary>The source could be read but its file content or metadata is invalid.</summary>
    InvalidAsset,
    /// <summary>The expected scene revision or asset version no longer matches.</summary>
    StaleRevision,
    /// <summary>Current caller or host policy refuses the operation.</summary>
    PolicyDenied,
    /// <summary>The requested control is held by another owner or an operation is in progress.</summary>
    Conflict,
    /// <summary>The temporary control lease is expired or released.</summary>
    LeaseExpired,
    /// <summary>State could not be read or committed.</summary>
    StorageFailure
}

/// <summary>A committed scene result or a refusal with no successful mutation.</summary>
public abstract record SceneResult<T>
{
    private SceneResult() { }

    /// <summary>The successful outcome.</summary>
    public sealed record Succeeded(T Value) : SceneResult<T>;

    /// <summary>A stable error suitable for an HTTP or MCP adapter to map to its response.</summary>
    public sealed record Refused(SceneFailure Reason) : SceneResult<T>;
}

/// <summary>A scene revision maintained by the scene owner.</summary>
public sealed record SceneRevision(string SceneId, string Revision);

/// <summary>One persisted control with a versioned schema. Values are data, never executable expressions.</summary>
public sealed record SceneControlValue(string SchemaId, int SchemaVersion, string Name, JsonElement Value);

/// <summary>Registered model identity, asset version, display name and persistent controls.</summary>
public sealed record SceneModel(
    string ModelId, SceneAssetReference Asset, string DisplayName, IReadOnlyList<SceneControlValue> Controls);

/// <summary>Persisted scene content and its revision, independent of renderer observations and temporary leases.</summary>
public sealed record SceneSnapshot(
    SceneRevision Version, IReadOnlyList<SceneControlValue> Controls, IReadOnlyList<SceneModel> Models);

/// <summary>Change one schema-validated value on a scene or model. Null model ID targets the scene.</summary>
public sealed record SceneControlChange(string? ModelId, SceneControlValue Value);

/// <summary>Reads and updates a scene through a capability implemented by the scene owner.</summary>
/// <remarks>
/// Mutations check authorization, expected revision, asset identity and all inputs before commit.
/// A successful result records persisted state, independent of rendering. Cancellation before commit
/// throws OperationCanceledException. After commit, return the recorded outcome.
/// </remarks>
public interface ISceneControlCapability
{
    /// <summary>Reads the current persisted scene by its ID.</summary>
    ValueTask<SceneResult<SceneSnapshot>> GetAsync(
        string sceneId, CancellationToken cancellationToken = default);

    /// <summary>Applies the complete batch or refuses it without partial writes.</summary>
    ValueTask<SceneResult<SceneSnapshot>> ApplyAsync(
        SceneRevision expected, IReadOnlyList<SceneControlChange> changes, CancellationToken cancellationToken = default);

    /// <summary>Adds a validated asset as a new model with a new instance identity.</summary>
    ValueTask<SceneResult<SceneSnapshot>> ImportAsync(
        SceneRevision expected, SceneAssetReference asset, string displayName, CancellationToken cancellationToken = default);

    /// <summary>Updates the display name, retaining the model identity and references.</summary>
    ValueTask<SceneResult<SceneSnapshot>> RenameAsync(
        SceneRevision expected, string modelId, string displayName, CancellationToken cancellationToken = default);

    /// <summary>Removes the model subject to policy on references and active control.</summary>
    ValueTask<SceneResult<SceneSnapshot>> RemoveAsync(
        SceneRevision expected, string modelId, CancellationToken cancellationToken = default);

    /// <summary>Replaces the asset version while preserving the model identity, pose and existing references.</summary>
    ValueTask<SceneResult<SceneSnapshot>> ReloadAsync(
        SceneRevision expected, string modelId, SceneAssetReference asset, CancellationToken cancellationToken = default);
}
