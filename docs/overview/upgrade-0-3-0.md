---
title: "Moving from 0.1.4 to 0.3.0"
lang: en
description: "Update the seven frozen packages, migrate VFS callers to capability interfaces, and capture a governance trace for a proposal."
category: docs
source: "maintained-guide"
generated: false
documentation_target: "0.3.0"
updated: "2026-11-29"
---

# Moving from 0.1.4 to 0.3.0

The seven packages below were verified together at 0.3.0. Registration on NuGet.org is pending.

| Package | Target version | Purpose |
| --- | --- | --- |
| `AIKernel.Enums` | 0.3.0 | Shared enums |
| `AIKernel.Dtos` | 0.3.0 | Data transfer objects |
| `AIKernel.Abstractions` | 0.3.0 | Interfaces and VFS contracts |
| `AIKernel.Common` | 0.3.0 | Common types, including results |
| `AIKernel.Core` | 0.3.0 | Runtime |
| `AIKernel.Kernel` | 0.3.0 | Kernel and inference APIs |
| `AIKernel.Providers.LocalLlm` | 0.3.0 | Local inference Provider |

## Update package references

If you have the frozen nupkg files, add their directory to your project's NuGet sources and keep a source for third-party dependencies enabled. Set the packages you reference directly from the table to 0.3.0 in your project file or in `Directory.Packages.props`. An application that references LocalLlm also restores the six foundation packages transitively.

```console
dotnet restore
dotnet list package --include-transitive
```

Check that every package you use from the table resolves to 0.3.0. If you use a lock file, review the changes and repeat the restore with `dotnet restore --locked-mode`. See the [installation guide](../operations/PACKAGE_INSTALLATION_GUIDE.md) for the package commands.

## Migrate VFS sessions

`IVfsProvider.OpenSessionAsync` returns `Task<IVfsSessionHandle>`. Update variables and return types that used `IVfsSession`, and dispose the handle with `await using`. Access operations through the capability interfaces in `AIKernel.Vfs`. For example, a read-only caller can check whether a path exists:

```csharp
using AIKernel.Vfs;

static async Task<bool> PathExistsAsync(
    IVfsProvider provider, IVfsCredentials credentials, string path)
{
    await using var handle = await provider.OpenSessionAsync(credentials);
    if (handle is IReadableVfsSession reader)
        return await reader.ExistsAsync(path);

    throw new NotSupportedException("This session does not support reading.");
}
```

Check for `IWritableVfsSession` before writing, `IDeletableVfsSession` before deleting, `INavigableVfsSession` before opening a directory, and `IQueryableVfsSession` before querying. Custom providers and test doubles should expose `SessionId`, implement only the capabilities they support, and release session-owned resources in `DisposeAsync()`.

## Capture a proposal evaluation

The final freeze added one public member, `BonsaiCtgCouncilEvaluator.EvaluateProposalTraceAsync` in `AIKernel.Kernel`, and removed none compared with the preceding candidate. The VFS handle change affects applications upgrading across the longer interval from 0.1.4.

To correlate an evaluation with its inputs and replay, pass a `CouncilEvaluationRequest`, the proposal string, `BonsaiCtgEvidenceRequirements`, and a host-owned private directory as `evidenceRoot`. A `CancellationToken` is optional. The return type is `Task<Result<GovernanceTrace>>`. A completed denial also produces a trace, so check the decision before acting on the proposal. An incomplete evaluation returns a failure result. Cancellation and storage errors propagate to the caller.
