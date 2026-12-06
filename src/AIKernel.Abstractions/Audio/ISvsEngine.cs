// Preserve the public CLR names used by previously compiled engine adapters.
namespace AIKernel.Providers.Svs;

/// <summary>Renders a PCM24 master to the private staging path and reports its identity.</summary>
public interface ISvsEngine
{
    /// <summary>Indicates whether the engine can start a job.</summary>
    bool IsAvailable { get; }
    /// <summary>Finishes writing the staged master before returning. Cancellation must stop the worker.</summary>
    Task<SvsRenderResult> RenderAsync(SvsRenderRequest request, CancellationToken token);
}
