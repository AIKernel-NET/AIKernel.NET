namespace AIKernel.Providers.Cosmos;

/// <summary>Describes one actor in the captured scene so that observations and proposed actions can refer to a specific asset revision.</summary>
/// <param name="ActorId">Identifier used to match this actor across the request, grant, and model output.</param>
/// <param name="AssetRevision">Revision of the actor asset at capture; it must match the revision in the caller's grant.</param>
/// <param name="Activity">Activity label supplied with the actor at capture time.</param>
/// <param name="Visible">Whether the caller reported the actor as visible in the snapshot.</param>
/// <param name="Facing">Reported facing direction, or <c>unknown</c> if unavailable.</param>
/// <param name="SpeakerState">Reported speaking state, or <c>unknown</c> if unavailable.</param>
public sealed record SceneActor(string ActorId, long AssetRevision, string Activity, bool Visible,
    string Facing = "unknown", string SpeakerState = "unknown");
/// <summary>Identifies an object that may be referenced by an observation or as the destination of a proposed action.</summary>
/// <param name="TargetId">Identifier that must be present in the caller's authorized targets.</param>
/// <param name="Kind">Caller-supplied category of the target in the snapshot.</param>
public sealed record SceneTarget(string TargetId, string Kind);
/// <summary>Restricts a proposed action to the actors and targets listed for that action.</summary>
/// <param name="ActionId">Action identifier to match against the caller's grant.</param>
/// <param name="ActorIds">Actors from the current snapshot that may perform the action.</param>
/// <param name="TargetIds">Targets from the current snapshot to which the action may be directed.</param>
public sealed record SceneAction(string ActionId, IReadOnlyList<string> ActorIds, IReadOnlyList<string> TargetIds);
/// <summary>Refers to registered image bytes and binds them to a frame in the request.</summary>
/// <param name="MediaId">Handle returned when the caller registered the image.</param>
/// <param name="FrameId">Identifier observations cite as evidence for this frame.</param>
/// <param name="MimeType">Media type recorded at registration and checked when resolving the handle.</param>
/// <param name="Width">Width in stored image pixels.</param>
/// <param name="Height">Height in stored image pixels.</param>
/// <param name="OffsetMs">Milliseconds relative to the snapshot; earlier frames have negative offsets and the final frame has offset zero.</param>
public sealed record SceneMediaReference(string MediaId, string FrameId, string MimeType,
    int Width, int Height, int OffsetMs);
/// <summary>Submits a bounded snapshot for scene analysis, with the actor catalog and action choices available to the reasoner.</summary>
/// <param name="SchemaVersion">Wire schema used to interpret the request.</param>
/// <param name="RequestId">Caller-scoped key used to correlate analysis, status, cancellation, and retries.</param>
/// <param name="SessionEpoch">Generation of the caller's session to which the snapshot belongs.</param>
/// <param name="SnapshotId">Capture identifier shared by the request and all registered frames.</param>
/// <param name="CaptureSource">Identifier of the capture source used to verify the frame registrations.</param>
/// <param name="CapturedAtUtc">Caller-clock UTC capture time used to determine observation freshness.</param>
/// <param name="MaxObservationAgeMs">Oldest acceptable observation, in milliseconds from capture.</param>
/// <param name="RemainingBudgetMs">Milliseconds of processing time still available when submitting the request.</param>
/// <param name="SceneRevision">Revision of the scene state represented by this capture.</param>
/// <param name="LayoutRevision">Revision of the layout under which the scene was captured.</param>
/// <param name="CameraId">Camera or view associated with the captured frames.</param>
/// <param name="PolicyRevision">Policy version to check against the authenticated caller's grant.</param>
/// <param name="PermissionScope">Scope under which the caller requests analysis.</param>
/// <param name="Mode">Analysis mode requested by the caller, such as <c>shadow</c>.</param>
/// <param name="Media">Registered frames in increasing offset order, ending at the snapshot time.</param>
/// <param name="Actors">Actor identities, revisions, and states against which the output is checked.</param>
/// <param name="Targets">Targets that observations and proposed actions may identify.</param>
/// <param name="AllowedActions">Action choices with their eligible actors and targets.</param>
/// <param name="MaxProposals">Maximum number of proposed actions requested; zero allows observations alone.</param>
public sealed record SceneRequest(string SchemaVersion, string RequestId, string SessionEpoch,
    string SnapshotId, string CaptureSource, DateTimeOffset CapturedAtUtc,
    int MaxObservationAgeMs, int RemainingBudgetMs, long SceneRevision, long LayoutRevision,
    string CameraId, string PolicyRevision, string PermissionScope, string Mode,
    IReadOnlyList<SceneMediaReference> Media, IReadOnlyList<SceneActor> Actors,
    IReadOnlyList<SceneTarget> Targets, IReadOnlyList<SceneAction> AllowedActions, int MaxProposals);

/// <summary>Identifies the capture context that must match when the service resolves a registered frame.</summary>
/// <param name="SessionEpoch">Session generation that owns the capture.</param>
/// <param name="SnapshotId">Identifier assigned to this capture.</param>
/// <param name="CaptureSource">Source that produced the frame sequence.</param>
/// <param name="CapturedAtUtc">UTC time reported by the caller for the capture.</param>
/// <param name="SceneRevision">Scene-state revision at capture.</param>
/// <param name="LayoutRevision">Layout revision at capture.</param>
/// <param name="CameraId">Camera or view from which the snapshot was taken.</param>
public sealed record SceneSnapshot(string SessionEpoch, string SnapshotId, string CaptureSource,
    DateTimeOffset CapturedAtUtc, long SceneRevision, long LayoutRevision, string CameraId);
/// <summary>Supplies provenance, image dimensions, and an expiry alongside the frame bytes uploaded by a caller.</summary>
/// <param name="Snapshot">Capture context to bind to the uploaded bytes.</param>
/// <param name="FrameId">Frame identifier later referenced by the analysis request.</param>
/// <param name="OffsetMs">Milliseconds from the snapshot time to this frame; zero identifies the current frame.</param>
/// <param name="MimeType">Declared format checked against the image data.</param>
/// <param name="Width">Expected stored image width in pixels.</param>
/// <param name="Height">Expected stored image height in pixels.</param>
/// <param name="ContentHash">Expected content digest checked against the uploaded bytes.</param>
/// <param name="ExpiresAtUtc">UTC deadline supplied for retaining the registered frame.</param>
public sealed record SceneMediaRegistration(SceneSnapshot Snapshot, string FrameId, int OffsetMs,
    string MimeType, int Width, int Height, string ContentHash, DateTimeOffset ExpiresAtUtc);
/// <summary>Returns the handle and lifetime of a frame accepted by the media store.</summary>
/// <param name="MediaId">Store-issued handle to use in a scene request.</param>
/// <param name="ContentHash">Verified digest of the stored frame bytes.</param>
/// <param name="SizeBytes">Number of encoded bytes accepted for the frame.</param>
/// <param name="ExpiresAtUtc">UTC time at which the registration expires.</param>
public sealed record SceneMediaReceipt(string MediaId, string ContentHash, int SizeBytes, DateTimeOffset ExpiresAtUtc);
/// <summary>Locates a rectangle in normalized stored-image coordinates, measured from the top-left corner.</summary>
/// <param name="X">Horizontal position of the left edge, increasing to the right.</param>
/// <param name="Y">Vertical position of the top edge, increasing downwards.</param>
/// <param name="Width">Positive fraction of the image width, with the right edge at or before one.</param>
/// <param name="Height">Positive fraction of the image height, with the bottom edge at or before one.</param>
public sealed record SceneRegion(double X, double Y, double Width, double Height);
/// <summary>Associates a reasoner's finding with the frames that support it and, optionally, an image region.</summary>
/// <param name="ObservationId">Identifier that a model proposal can cite as supporting evidence.</param>
/// <param name="ActorId">Actor in the request to which the finding applies, if identified.</param>
/// <param name="TargetId">Target in the request to which the finding applies, if identified.</param>
/// <param name="ReasonCode">Protocol reason for the finding, such as <c>motion_observed</c> or <c>unknown</c>.</param>
/// <param name="Unknown">True when the reason is <c>unknown</c>; such a finding cannot support an action proposal.</param>
/// <param name="EvidenceFrameIds">Distinct input frame identifiers supporting the finding; a motion finding requires at least two.</param>
/// <param name="Region">Optional rectangle locating the evidence in normalized image coordinates.</param>
public sealed record SceneObservation(string ObservationId, string? ActorId, string? TargetId,
    string ReasonCode, bool Unknown, IReadOnlyList<string> EvidenceFrameIds, SceneRegion? Region = null);
/// <summary>Represents an action suggested by the model before catalog and evidence validation.</summary>
/// <param name="ActorId">Actor proposed to perform the action.</param>
/// <param name="AssetRevision">Actor revision to match against the submitted snapshot.</param>
/// <param name="ActionId">Requested catalog action suggested by the model.</param>
/// <param name="TargetId">Requested catalog target for the action.</param>
/// <param name="ObservationIds">Findings cited in support of this actor's proposed action.</param>
public sealed record SceneModelProposal(string ActorId, long AssetRevision, string ActionId,
    string TargetId, IReadOnlyList<string> ObservationIds);
/// <summary>Contains the structured model output that the service validates against the request.</summary>
/// <param name="Observations">Findings to check for valid reason codes, frame references, and regions.</param>
/// <param name="Proposals">Candidate actions to check against the catalog and supporting observations.</param>
public sealed record SceneModelResult(IReadOnlyList<SceneObservation> Observations,
    IReadOnlyList<SceneModelProposal> Proposals);
/// <summary>Returns a validated action suggestion that a consumer may consider until it expires.</summary>
/// <param name="ProposalId">Service-assigned identifier for this suggestion.</param>
/// <param name="ActorId">Actor authorized for the suggested action.</param>
/// <param name="AssetRevision">Revision of the actor for which the suggestion was produced.</param>
/// <param name="ActionId">Action in the submitted catalog that the service validated.</param>
/// <param name="TargetId">Target admitted for the specified action and actor.</param>
/// <param name="ObservationIds">Validated observations supporting the suggestion.</param>
/// <param name="ExpiresAtUtc">UTC deadline for using this suggestion.</param>
public sealed record SceneProposal(string ProposalId, string ActorId, long AssetRevision,
    string ActionId, string TargetId, IReadOnlyList<string> ObservationIds, DateTimeOffset ExpiresAtUtc);

/// <summary>Records the model and execution environment reported by a scene backend.</summary>
/// <param name="Backend">Name of the backend reporting the result.</param>
/// <param name="Model">Model identifier reported by the backend.</param>
/// <param name="Revision">Revision of the reported model.</param>
/// <param name="Precision">Numeric precision reported for this deployment.</param>
/// <param name="Runtime">Inference runtime used by the deployment.</param>
/// <param name="EndpointId">Identifier of the backend endpoint serving the request.</param>
/// <param name="GpuIds">GPU identifiers reported for the deployment.</param>
/// <param name="IsMock">Whether the backend identifies itself as a test double.</param>
/// <param name="ImageDigest">Optional deployment image digest used to compare the endpoint with deployment evidence.</param>
public sealed record SceneBackendIdentity(string Backend, string Model, string Revision,
    string Precision, string Runtime, string EndpointId, IReadOnlyList<string> GpuIds, bool IsMock, string? ImageDigest = null);
/// <summary>Reports whether the scene backend can accept inference and what evidence supports that state.</summary>
/// <param name="State">Readiness state, such as <c>ready</c>, <c>busy</c>, or <c>unavailable</c>.</param>
/// <param name="ReasonCode">Machine-readable explanation for the current state.</param>
/// <param name="DeploymentVerified">Whether deployment evidence has been verified for this backend.</param>
/// <param name="Provider">Identity of the backend to which the readiness result applies.</param>
/// <param name="RetryAfterMs">Suggested delay in milliseconds before another attempt, when available.</param>
public sealed record SceneReadiness(string State, string ReasonCode, bool DeploymentVerified,
    SceneBackendIdentity Provider, int? RetryAfterMs = null);
/// <summary>Reports elapsed processing stages and observation age in milliseconds.</summary>
/// <param name="QueueMs">Time spent waiting for inference admission.</param>
/// <param name="PreparationMs">Time spent preparing the model input.</param>
/// <param name="InferenceMs">Time spent in the backend inference stage.</param>
/// <param name="ValidationMs">Time spent validating the model output.</param>
/// <param name="ObservationAgeMs">Age of the captured observation when the service measured freshness.</param>
public sealed record SceneTimings(double QueueMs, double PreparationMs, double InferenceMs,
    double ValidationMs, double ObservationAgeMs);
/// <summary>Returns the outcome of a scene analysis with capture provenance, validated evidence, and backend diagnostics.</summary>
/// <param name="SchemaVersion">Wire schema of the result.</param>
/// <param name="RequestId">Identifier of the request being answered.</param>
/// <param name="SessionEpoch">Session generation copied from the analyzed request.</param>
/// <param name="SnapshotId">Identifier of the capture whose frames were analyzed.</param>
/// <param name="Status">Machine-readable outcome of the analysis.</param>
/// <param name="AnalysisOnly">Whether this result is limited to analysis and suggestions.</param>
/// <param name="FreshnessVerified">Whether the service verified the freshness of the observation.</param>
/// <param name="ErrorCode">Protocol error associated with an unsuccessful result, when present.</param>
/// <param name="SceneRevision">Revision of the analyzed scene state.</param>
/// <param name="LayoutRevision">Revision of the analyzed layout.</param>
/// <param name="CameraId">Camera or view used for the analyzed capture.</param>
/// <param name="PolicyRevision">Revision of the policy associated with the request.</param>
/// <param name="CapturedAtUtc">UTC capture time associated with the analyzed snapshot.</param>
/// <param name="ExpiresAtUtc">UTC deadline after which consumers should discard the result.</param>
/// <param name="Observations">Findings with references to the input evidence.</param>
/// <param name="Proposals">Validated suggestions within the request's action catalog.</param>
/// <param name="Provider">Backend identity attached to the outcome.</param>
/// <param name="Timings">Measured processing stages and observation age.</param>
/// <param name="BackendCancellation">Reported backend cancellation state for the request.</param>
/// <param name="Mode">Mode under which analysis ran; defaults to <c>shadow</c>.</param>
/// <param name="RetryAfterMs">Optional delay in milliseconds before retrying.</param>
public sealed record SceneAnalysisResult(string SchemaVersion, string RequestId, string SessionEpoch,
    string SnapshotId, string Status, bool AnalysisOnly, bool FreshnessVerified, string? ErrorCode,
    long SceneRevision, long LayoutRevision, string CameraId, string PolicyRevision,
    DateTimeOffset CapturedAtUtc, DateTimeOffset ExpiresAtUtc,
    IReadOnlyList<SceneObservation> Observations, IReadOnlyList<SceneProposal> Proposals,
    SceneBackendIdentity Provider, SceneTimings Timings, string BackendCancellation,
    string Mode = "shadow", int? RetryAfterMs = null);

/// <summary>Describes the supported scene protocol, admission limits, and current backend availability.</summary>
/// <param name="CapabilityId">Capability identifier used for scene invocations.</param>
/// <param name="SchemaVersion">Wire schema for reading this catalog.</param>
/// <param name="PackageVersion">Version label advertised by the scene service in its catalog.</param>
/// <param name="Operations">Operation identifiers accepted by the scene session.</param>
/// <param name="RequestArgumentKey">Invocation argument containing the serialized request.</param>
/// <param name="ResultMetadataKey">Result metadata entry carrying the serialized response.</param>
/// <param name="ImageMimeTypes">Image formats accepted for frame registration.</param>
/// <param name="VideoSupported">Whether callers can submit encoded video.</param>
/// <param name="TimestampedImagesSupported">Whether callers can submit a sequence of timestamped images.</param>
/// <param name="Coordinates">Coordinate convention for spatial evidence in observations.</param>
/// <param name="MaxFrames">Maximum number of registered frames in one analysis request.</param>
/// <param name="MaxActors">Maximum number of actors in the request catalog.</param>
/// <param name="MaxProposals">Upper bound on the number of action suggestions a request may ask for.</param>
/// <param name="MaxImageBytes">Maximum encoded size of a single frame in bytes.</param>
/// <param name="MaxImagePixels">Maximum pixel count of a single frame.</param>
/// <param name="MaxStoredMediaBytes">Capacity in bytes for stored media.</param>
/// <param name="MaxRequestBytes">Maximum size of a serialized scene request in bytes.</param>
/// <param name="MaxResponseBytes">Maximum size of the response payload in bytes.</param>
/// <param name="MaxRunningPerCaller">Maximum running jobs admitted for one caller.</param>
/// <param name="MaxPendingPerCaller">Maximum pending jobs admitted for one caller.</param>
/// <param name="MaxConcurrentInference">Maximum inference jobs admitted to the backend concurrently.</param>
/// <param name="MaxJobs">Maximum number of jobs the service may retain.</param>
/// <param name="MaxObservationAgeMs">Maximum permitted observation age in milliseconds.</param>
/// <param name="MediaRetentionSeconds">Configured lifetime bound for registered media, in seconds.</param>
/// <param name="IdempotencyRetentionSeconds">Interval in seconds for retaining request identities for repeat calls.</param>
/// <param name="Readiness">Backend readiness reported when the catalog was read.</param>
/// <param name="ActiveInference">Number of active inferences when the catalog was read.</param>
/// <param name="Queued">Number of queued requests when the catalog was read.</param>
/// <param name="ExecutesActions">Whether this capability can apply suggested actions to a scene.</param>
/// <param name="MaxConcurrentUploads">Maximum number of frame uploads accepted concurrently.</param>
public sealed record SceneCapabilityCatalog(string CapabilityId, string SchemaVersion, string PackageVersion,
    IReadOnlyList<string> Operations, string RequestArgumentKey, string ResultMetadataKey,
    IReadOnlyList<string> ImageMimeTypes, bool VideoSupported, bool TimestampedImagesSupported, string Coordinates,
    int MaxFrames, int MaxActors, int MaxProposals, int MaxImageBytes, int MaxImagePixels, long MaxStoredMediaBytes,
    int MaxRequestBytes, int MaxResponseBytes, int MaxRunningPerCaller, int MaxPendingPerCaller,
    int MaxConcurrentInference, int MaxJobs, int MaxObservationAgeMs, double MediaRetentionSeconds,
    double IdempotencyRetentionSeconds, SceneReadiness Readiness, int ActiveInference, int Queued, bool ExecutesActions,
    int MaxConcurrentUploads = 2);

// Server UTC = caller UTC + Offset. Only the authenticated hosting adapter may
// supply a calibration. A request JSON cannot assert that its clock is trusted.
/// <summary>Describes a time calibration supplied by the authenticated host for checking the age of a caller's capture.</summary>
/// <param name="Offset">Difference to add to the caller's UTC time to obtain server UTC.</param>
/// <param name="Uncertainty">Uncertainty in the calibrated clock difference.</param>
/// <param name="ValidUntilUtc">UTC deadline after which the calibration cannot establish freshness.</param>
public sealed record SceneClockCalibration(TimeSpan Offset, TimeSpan Uncertainty, DateTimeOffset ValidUntilUtc);
/// <summary>Binds an authenticated caller to the policy, assets, and proposed actions authorized for scene analysis.</summary>
/// <param name="CallerId">Identity under which the service scopes registered media and requests.</param>
/// <param name="PermissionScope">Scope that the submitted request must match.</param>
/// <param name="PolicyRevision">Policy version against which the request is authorized.</param>
/// <param name="ActorRevisions">Actor identifiers mapped to the asset revisions the caller may submit.</param>
/// <param name="ActionIds">Action identifiers permitted by the caller's policy.</param>
/// <param name="TargetIds">Target identifiers permitted by the caller's policy.</param>
/// <param name="ClockCalibration">Optional host-provided calibration for freshness checks across clocks.</param>
public sealed record SceneGrant(string CallerId, string PermissionScope, string PolicyRevision,
    IReadOnlyDictionary<string, long> ActorRevisions, IReadOnlySet<string> ActionIds,
    IReadOnlySet<string> TargetIds, SceneClockCalibration? ClockCalibration = null);

/// <summary>Pairs the validated scene request with the resolved bytes for its registered input frames.</summary>
/// <param name="Request">Request describing the snapshot, frame order, and proposed-action limits.</param>
/// <param name="Images">Frame contents supplied to inference in request order.</param>
public sealed record SceneBackendInput(SceneRequest Request, IReadOnlyList<ReadOnlyMemory<byte>> Images);
/// <summary>Returns raw model output together with the identity of the backend that produced it.</summary>
/// <param name="ResultJson">Serialized model result awaiting schema, catalog, and evidence validation.</param>
/// <param name="Provider">Identity of the backend reporting the model output.</param>
public sealed record SceneBackendReply(string ResultJson, SceneBackendIdentity Provider);
/// <summary>Describes a time-bounded observation of a deployed model for comparison with a backend's reported identity.</summary>
/// <param name="Model">Model identifier in the deployment record.</param>
/// <param name="Revision">Model revision observed in the deployment.</param>
/// <param name="Precision">Numeric precision observed for the deployed model.</param>
/// <param name="Runtime">Runtime associated with the observed deployment.</param>
/// <param name="GpuIds">GPUs associated with the observed deployment.</param>
/// <param name="ImageDigest">Container image digest observed for this deployment.</param>
/// <param name="ObservedAtUtc">UTC time at which the deployment evidence was collected.</param>
/// <param name="ExpiresAtUtc">UTC time after which the evidence is stale.</param>
/// <param name="State">Deployment state recorded by the evidence source.</param>
public sealed record SceneDeploymentEvidence(string Model, string Revision, string Precision,
    string Runtime, IReadOnlyList<string> GpuIds, string ImageDigest,
    DateTimeOffset ObservedAtUtc, DateTimeOffset ExpiresAtUtc, string State);
