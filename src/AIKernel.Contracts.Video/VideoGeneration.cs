namespace AIKernel.Contracts.Video;

/// <summary>Generates a video asset using the model selected by the host.</summary>
public interface IVideoGenerationProvider
{
    /// <summary>Completes only after both the video and its provenance are available.</summary>
    ValueTask<VideoGenerationResult> GenerateAsync(VideoGenerationRequest request, CancellationToken cancellationToken = default);
}

/// <summary>Image inputs are encoded PNG or JPEG bytes. An absent image has zero length.</summary>
public sealed record VideoGenerationRequest
{
    /// <summary>Text conditioning for the video.</summary>
    public required string Prompt { get; init; }
    /// <summary>Nonnegative explicit random seed.</summary>
    public required long Seed { get; init; }
    /// <summary>Output frame width in pixels.</summary>
    public required int Width { get; init; }
    /// <summary>Output frame height in pixels.</summary>
    public required int Height { get; init; }
    /// <summary>Number of decoded frames.</summary>
    public required int Frames { get; init; }
    /// <summary>Playback frame rate.</summary>
    public required int FramesPerSecond { get; init; }
    /// <summary>Number of flow integration steps.</summary>
    public required int SamplingSteps { get; init; }
    /// <summary>Optional encoded start image.</summary>
    public ReadOnlyMemory<byte> StartFrame { get; init; }
    /// <summary>Optional encoded end image, for models that support it.</summary>
    public ReadOnlyMemory<byte> EndFrame { get; init; }
}

/// <summary>Published files from one completed generation in host-managed local storage.</summary>
public sealed record VideoGenerationResult
{
    /// <summary>Host-local path to the output video.</summary>
    public required string VideoPath { get; init; }
    /// <summary>Host-local path to the generation record.</summary>
    public required string ProvenancePath { get; init; }
    /// <summary>Lowercase SHA-256 of the encoded asset.</summary>
    public required string VideoSha256 { get; init; }
}
