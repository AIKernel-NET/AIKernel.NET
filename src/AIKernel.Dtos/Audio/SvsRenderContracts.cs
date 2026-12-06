// Preserve the public CLR names used by previously compiled engine adapters.
namespace AIKernel.Providers.Svs;

/// <summary>A continuous interval in seconds. A rest has no MIDI pitch or mora.</summary>
public sealed record SvsNote(double Start, double End, int? Midi, string? Mora, double Tempo);

/// <summary>An operator-reviewed, immutable singer registration. The manifest digest pins all model assets.</summary>
public sealed record SvsSinger(string Id, string Revision, string BankDirectory, string ManifestSha256,
    bool DevelopmentApproved, bool CommercialApproved, string LicenseRecord);

/// <summary>Resolved score and staging destination for a cancellable synthesis job.</summary>
public sealed record SvsRenderRequest(IReadOnlyList<SvsNote> Notes, SvsSinger Singer, int Seed, string OutputPath);

/// <summary>Execution provenance reported by the actual renderer.</summary>
public sealed record SvsRenderResult(string Engine, string SingerId, string Revision, int Seed);
