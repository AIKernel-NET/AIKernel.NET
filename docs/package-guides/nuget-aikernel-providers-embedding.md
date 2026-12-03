---
title: "Encode documents and queries into vectors on the CPU with AIKernel.Providers.Embedding"
lang: en
description: "Place the pinned multilingual-e5-small ONNX model and tokenizer in one directory. Encode documents and a query with their respective purposes to produce 384-dimensional vectors locally."
category: docs
source: "maintained-guide"
generated: false
version: "0.3.0.1"
updated: "2026-12-03"
---

# Encode documents and queries into vectors on the CPU

[Build a searchable knowledge database from your documents](../tutorials/local-knowledge-db.md)

`AIKernel.Providers.Embedding`

Place the pinned multilingual-e5-small ONNX model and tokenizer in one directory. Encode documents and a query with their respective purposes to produce 384-dimensional vectors locally.

## What to try and what to check

Check the length of each vector and compare query-to-document similarities. The linked walkthrough includes documents on different topics so you can inspect which one ranks first.

## Install this release

NuGet release `0.3.0.1`. Run this in the target .NET project.

```console
dotnet add package AIKernel.Providers.Embedding --version 0.3.0.1
```

[NuGet release page](https://www.nuget.org/packages/AIKernel.Providers.Embedding/0.3.0.1)

## Try the published release

Point EMBEDDING_DIR at the E5 directory containing model.onnx and tokenizer.json. Encode one sentence and check the vector dimension and L2 norm.

Use the .NET 10 SDK. In an empty directory run `dotnet new console -f net10.0` and add the package with the command above. Replace `Program.cs` with the code below and run `dotnet run`.

[Model files](https://huggingface.co/intfloat/multilingual-e5-small/tree/614241f622f53c4eeff9890bdc4f31cfecc418b3/onnx)

```csharp
using AIKernel.Providers.Embedding;
using AIKernel.Dtos.Providers.Embedding;

await using var provider = new LocalEmbeddingProvider(new LocalEmbeddingSettings {
    ModelDirectory = Environment.GetEnvironmentVariable("EMBEDDING_DIR"), CpuThreads = 2
});
await provider.InitializeAsync();
var result = await provider.GenerateEmbeddingsAsync(new EmbeddingRequest {
    ModelId = "intfloat/multilingual-e5-small", Normalize = true, Purpose = EmbeddingPurpose.Query,
    Inputs = [new EmbeddingInput.Text("Where is the railway station?")]
}, CancellationToken.None);
var vector = result.Items.Single().Dense!;
Console.WriteLine($"dimensions={vector.Length}, norm={Math.Sqrt(vector.Sum(x => (double)x*x)):F3}");
```

**Observed output**

```text
dimensions=384, norm=1.000
```

## Related packages and walkthroughs

- [AIKernel.Contracts.Embedding](https://aikernel.net/docs/package-guides/nuget-aikernel-contracts-embedding/)
- [AIKernel.Providers.DocumentSearch](nuget-aikernel-providers-documentsearch.md)
- [Retrieve documents with CPU embeddings](https://aikernel.net/tutorials/dotnet-local-embeddings/)

[Package use cases](https://aikernel.net/docs/package-guides/)
