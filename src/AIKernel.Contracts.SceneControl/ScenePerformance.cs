namespace AIKernel.Contracts.SceneControl;

/// <summary>A declared step of a stored action.</summary>
public abstract record SceneActionStep
{
    private SceneActionStep() { }

    /// <summary>Applies or transitions controls under the configured schema rules.</summary>
    public sealed record Apply(IReadOnlyList<SceneControlChange> Changes, TimeSpan Duration) : SceneActionStep;

    /// <summary>Waits before the next step.</summary>
    public sealed record Wait(TimeSpan Duration) : SceneActionStep;

    /// <summary>Repeats a bounded sequence of steps.</summary>
    public sealed record Repeat(int Count, IReadOnlyList<SceneActionStep> Steps) : SceneActionStep;

    /// <summary>Starts independent steps together. Conflicting writes must be refused during validation.</summary>
    public sealed record Parallel(IReadOnlyList<SceneActionStep> Steps) : SceneActionStep;
}

/// <summary>Definition whose revision is retained for the lifetime of a playback.</summary>
public abstract record SceneActionDefinition
{
    private SceneActionDefinition() { }

    /// <summary>A saved scene including its persistent input assignments.</summary>
    public sealed record Preset(SceneSnapshot Snapshot) : SceneActionDefinition;

    /// <summary>A validated action sequence.</summary>
    public sealed record Script(IReadOnlyList<SceneActionStep> Steps) : SceneActionDefinition;
}

/// <summary>A named definition saved at a particular revision.</summary>
public sealed record SceneAction(string ActionId, string Revision, string DisplayName, SceneActionDefinition Definition);

/// <summary>Observable states of an action execution.</summary>
public enum ScenePlaybackStatus
{
    /// <summary>Further steps may apply.</summary>
    Running,
    /// <summary>Every step finished.</summary>
    Completed,
    /// <summary>Stopped while retaining the last applied pose.</summary>
    Stopped,
    /// <summary>A step failed and further steps will not apply.</summary>
    Failed
}

/// <summary>The observed state of one playback of a fixed definition.</summary>
public sealed record ScenePlayback(
    string PlaybackId, string SceneId, string ActionId, string ActionRevision, ScenePlaybackStatus Status,
    IReadOnlyList<int> StepPath, int? Iteration, SceneFailure? Failure);

/// <summary>Stores and plays declarations for a scene across a versioned capability boundary.</summary>
public interface ISceneActionCapability
{
    /// <summary>Validates and stores a definition. An expected revision of null creates only.</summary>
    ValueTask<SceneResult<SceneAction>> SaveAsync(
        string sceneId, string actionId, string? expectedRevision, string displayName, SceneActionDefinition definition,
        CancellationToken cancellationToken = default);

    /// <summary>Lists saved presets and declarations.</summary>
    ValueTask<SceneResult<IReadOnlyList<SceneAction>>> ListAsync(
        string sceneId, CancellationToken cancellationToken = default);

    /// <summary>Starts the exact revision, refusing concurrent playback unless replacement is authorized and completed.</summary>
    ValueTask<SceneResult<ScenePlayback>> PlayAsync(
        SceneRevision expected, string actionId, string actionRevision, bool replace, CancellationToken cancellationToken = default);

    /// <summary>Returns the final observation after all later writes by that playback have stopped.</summary>
    ValueTask<SceneResult<ScenePlayback>> StopAsync(
        string playbackId, CancellationToken cancellationToken = default);

    /// <summary>Observes one playback by identity.</summary>
    ValueTask<SceneResult<ScenePlayback>> GetAsync(
        string playbackId, CancellationToken cancellationToken = default);

    /// <summary>Deletes only the exact stored revision. An active playback retains its captured definition.</summary>
    ValueTask<SceneResult<SceneAction>> DeleteAsync(
        string sceneId, string actionId, string expectedRevision, CancellationToken cancellationToken = default);
}

/// <summary>Exact scene instance and version of an asset controlled by a temporary lease.</summary>
public sealed record ScenePerformanceTarget(string SceneId, string ModelId, SceneAssetReference Asset);

/// <summary>Authority to control specified channels until an expiry time, bound to an authenticated owner.</summary>
public sealed record ScenePerformanceLease(
    string LeaseId, ScenePerformanceTarget Target, IReadOnlyList<string> Channels, DateTimeOffset ExpiresAt);

/// <summary>Controls temporary motion and expression while preserving persistent scene state.</summary>
/// <remarks>Caller identity comes from the host. A lease ID alone does not confer authority.</remarks>
public interface IScenePerformanceCapability
{
    /// <summary>Acquires permitted channels for this exact version and applies valid initial values atomically.</summary>
    ValueTask<SceneResult<ScenePerformanceLease>> BeginAsync(
        ScenePerformanceTarget target, IReadOnlyList<string> channels, IReadOnlyList<SceneControlValue> values,
        TimeSpan duration, CancellationToken cancellationToken = default);

    /// <summary>Atomically applies a valid frame. An update containing a previously granted, subsequently
    /// revoked channel is refused with Conflict; no part of the update takes effect.</summary>
    ValueTask<SceneResult<ScenePerformanceLease>> ApplyAsync(
        string leaseId, IReadOnlyList<SceneControlValue> values, CancellationToken cancellationToken = default);

    /// <summary>Extends a live lease without reapplying values or taking over channels changed by another owner.</summary>
    ValueTask<SceneResult<ScenePerformanceLease>> RenewAsync(
        string leaseId, TimeSpan duration, CancellationToken cancellationToken = default);

    /// <summary>Releases still-owned channels. Expiry and release preserve subsequent manual changes.</summary>
    ValueTask<SceneResult<ScenePerformanceLease>> ReleaseAsync(
        string leaseId, CancellationToken cancellationToken = default);
}

/// <summary>Optional read-only access to temporary controls for an authorized renderer.</summary>
/// <remarks>The host provides the scene and caller context. Expired and manually overridden channels
/// are excluded. Persistent controls continue to be available through ISceneControlCapability.</remarks>
public interface IScenePerformanceFrameReader
{
    /// <summary>Returns the currently owned transient values for one model in this scene.</summary>
    ValueTask<SceneResult<IReadOnlyList<SceneControlValue>>> ReadFrameAsync(
        string modelId, CancellationToken cancellationToken = default);
}
