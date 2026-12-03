---
title: "Manage model placement and memory budgets in configuration with AIKernel.Hosting.DenseModels"
lang: en
description: "Configure the model root, SSD or RAM placement and cache budget for the same chat application. Start the host with an admitted configuration, run inference, then change the budget and restart to compare settings without editing application code."
category: docs
source: "maintained-guide"
generated: false
version: "0.3.1"
updated: "2026-12-03"
---

# Manage model placement and memory budgets in configuration

[Build a searchable knowledge database from your documents](../tutorials/local-knowledge-db.md)

`AIKernel.Hosting.DenseModels`

Configure the model root, SSD or RAM placement and cache budget for the same chat application. Start the host with an admitted configuration, run inference, then change the budget and restart to compare settings without editing application code.

## What to try and what to check

The [model-budget walkthrough](https://aikernel.net/tutorials/dotnet-model-budgets/) records a reply containing 東京 with both 128 MiB and 192 MiB cache settings. It also exercises startup rejection for a model path outside the configured root.

## Install this release

NuGet release `0.3.1`. Run this in the target .NET project.

```console
dotnet add package AIKernel.Hosting.DenseModels --version 0.3.1
```

[NuGet release page](https://www.nuget.org/packages/AIKernel.Hosting.DenseModels/0.3.1)

## Try the published release

Set BONSAI_GGUF to the checkpoint and BONSAI_PROFILE to its registration JSON. Allocate a 128 MiB weight cache and a 256 MiB runtime reserve, then inspect the opened session's cache capacity.

Use the .NET 10 SDK. In an empty directory run `dotnet new console -f net10.0` and add the package with the command above. Replace `Program.cs` with the code below and run `dotnet run`.

[Prepare the checkpoint and registration profile](https://aikernel.net/tutorials/dotnet-model-budgets/)

```csharp
using AIKernel.Hosting;
using AIKernel.Kernel.Inference;

const long MiB = 1L << 20;
var model = Path.GetFullPath(Environment.GetEnvironmentVariable("BONSAI_GGUF")!);
var config = new DenseModelConfiguration {
    ModelRoot = Path.GetDirectoryName(model)!, SwapDirectory = Path.GetFullPath("swap"),
    Budget = new ModelTierBudget { RamBytes = 1536 * MiB, SsdBytes = 512 * MiB, VramBytes = 0, NpuBytes = 0 },
    Models = [new DenseModelSource {
        ModelId = "bonsai-1.7b", ModelFile = Path.GetFileName(model), DownloadDirectory = ".",
        RegistrationFile = Environment.GetEnvironmentVariable("BONSAI_PROFILE")!,
        WeightCacheBytes = 128 * MiB, RuntimeReserveBytes = 256 * MiB, VramBytes = 0,
        CpuThreads = 4, ContextTokens = 256, MaxOutputTokens = 12
    }]
};
using var catalog = DenseModelCatalog.Open(config);
var session = catalog.GetSession("bonsai-1.7b");
Console.WriteLine($"cache_MiB={session.WeightCacheCapacityBytes / MiB}, vram_bytes={catalog.Budget.VramBytes}");
```

**Observed output**

```text
cache_MiB=128, vram_bytes=0
```

## Related packages and walkthroughs

- [AIKernel.Hosting](https://aikernel.net/docs/package-guides/nuget-aikernel-hosting/)
- [AIKernel.Providers.LocalLlm](https://aikernel.net/docs/package-guides/nuget-aikernel-providers-localllm/)
- [Run the model-budget walkthrough](https://aikernel.net/tutorials/dotnet-model-budgets/)

[Package use cases](https://aikernel.net/docs/package-guides/)
