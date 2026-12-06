namespace AIKernel.Dtos.Providers.SpeechRecognition;

/// <summary>One contiguous block of raw audio in the declared PCM format.</summary>
public sealed record AudioChunk
{
    /// <summary>PCM bytes beginning immediately after the previous chunk.</summary>
    public required ReadOnlyMemory<byte> Data { get; init; }
}

/// <summary>Immutable options for a continuous, ordered PCM input.</summary>
public sealed record StreamingTranscriptionOptions
{
    /// <summary>Registered model or the configured default.</summary>
    public string? ModelId { get; init; }
    /// <summary>BCP 47 language tag, or automatic detection when supported.</summary>
    public string? Language { get; init; }
    /// <summary>Input PCM format as advertised by the provider.</summary>
    public required PcmFormat Format { get; init; }
    /// <summary>Voice activity detection mode.</summary>
    public VadMode? Vad { get; init; }
    /// <summary>Request provisional text before a segment is finalized.</summary>
    public bool? EmitPartials { get; init; }
}

/// <summary>Ordered recognition event on the input sample clock.</summary>
public abstract record TranscriptionEvent
{
    private protected TranscriptionEvent() { }
    /// <summary>Time relative to the first sample.</summary>
    public required TimeSpan Offset { get; init; }
    /// <summary>Provisional text for the current segment.</summary>
    public sealed record Partial(string Text) : TranscriptionEvent;
    /// <summary>Final text and timing for one immutable segment.</summary>
    public sealed record SegmentFinalized(TranscriptionSegment Segment) : TranscriptionEvent;
    /// <summary>Voice activity started.</summary>
    public sealed record SpeechStarted : TranscriptionEvent;
    /// <summary>Voice activity ended.</summary>
    public sealed record SpeechEnded : TranscriptionEvent;
    /// <summary>Terminal event after the last segment has been emitted.</summary>
    public sealed record Completed(TimeSpan Duration) : TranscriptionEvent;
}
