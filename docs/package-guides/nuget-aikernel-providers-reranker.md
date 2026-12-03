---
title: "Reorder retrieved passages by relevance to the question with AIKernel.Providers.Reranker"
lang: en
description: "Provision the pinned mMARCO MiniLM ONNX model and tokenizer. Send a query and candidate passages to the CPU cross-encoder. It scores all candidates before returning the requested TopK, making it suitable for a second retrieval stage."
category: docs
source: "maintained-guide"
generated: false
version: "0.3.0.1"
updated: "2026-12-03"
---

# Reorder retrieved passages by relevance to the question

[Build a searchable knowledge database from your documents](../tutorials/local-knowledge-db.md)

`AIKernel.Providers.Reranker`

Provision the pinned mMARCO MiniLM ONNX model and tokenizer. Send a query and candidate passages to the CPU cross-encoder. It scores all candidates before returning the requested `TopK`, making it suitable for a second retrieval stage.

## What to try and what to check

Use each zero-based result index to recover the original passage and its citation. Scores are raw model-specific values, so start by comparing ranks among candidates for the same query.

## Install this release

NuGet release `0.3.0.1`. Run this in the target .NET project.

```console
dotnet add package AIKernel.Providers.Reranker --version 0.3.0.1
```

[NuGet release page](https://www.nuget.org/packages/AIKernel.Providers.Reranker/0.3.0.1)

## Try the published release

Set RERANKER_DIR to the supported MiniLM directory containing model.onnx and tokenizer.json. Score two candidates against a query and use the top index to recover the original text.

Use the .NET 10 SDK. In an empty directory run `dotnet new console -f net10.0` and add the package with the command above. Replace `Program.cs` with the code below and run `dotnet run`.

[Model files](https://huggingface.co/cross-encoder/mmarco-mMiniLMv2-L12-H384-v1/blob/1427fd652930e4ba29e8149678df786c240d8825/onnx/model.onnx) · [Tokenizer](https://huggingface.co/cross-encoder/mmarco-mMiniLMv2-L12-H384-v1/blob/1427fd652930e4ba29e8149678df786c240d8825/tokenizer.json)

```csharp
using AIKernel.Providers.Reranker;
using AIKernel.Dtos.Providers.Reranking;

await using var provider = new LocalRerankerProvider(new LocalRerankerSettings {
    ModelDirectory = Environment.GetEnvironmentVariable("RERANKER_DIR"), CpuThreads = 2
});
await provider.InitializeAsync();
var request = new RerankRequest { Query = "What is the capital of France?", TopK = 1,
    Candidates = [new("Copper conducts electricity."), new("Paris is the capital of France.")] };
var result = await provider.RerankAsync(request);
Console.WriteLine(request.Candidates[result.Scores.Items[0].Index].Text);
```

**Observed output**

```text
Paris is the capital of France.
```

## Related packages and walkthroughs

- [AIKernel.Contracts.Reranking](https://aikernel.net/docs/package-guides/nuget-aikernel-contracts-reranking/)
- [AIKernel.Providers.DocumentSearch](nuget-aikernel-providers-documentsearch.md)

[Package use cases](https://aikernel.net/docs/package-guides/)
