using AIKernel.Dtos.Providers.SpeechRecognition;

namespace AIKernel.Abstractions.Providers;

/// <summary>Progressive recognition on a caller-owned ordered PCM stream.</summary>
public interface IStreamingSpeechTranscriptionProvider
{
    /// <summary>Streams events. External VAD regions use the same input clock and must be ordered and disjoint.</summary>
    IAsyncEnumerable<TranscriptionEvent> TranscribeStreamingAsync(IAsyncEnumerable<AudioChunk> audio,
        StreamingTranscriptionOptions options, IAsyncEnumerable<SpeechRegion>? speechRegions = null,
        CancellationToken cancellationToken = default);
}

/// <summary>Detects speech independently of any recognition model.</summary>
public interface IVoiceActivityDetector
{
    /// <summary>Returns ordered and nonoverlapping finalized intervals on the PCM input clock.</summary>
    IAsyncEnumerable<SpeechRegion> DetectAsync(IAsyncEnumerable<AudioChunk> audio, PcmFormat format,
        CancellationToken cancellationToken = default);
}
