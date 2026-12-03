---
title: "Search local documents and return evidence with each hit with AIKernel.Providers.DocumentSearch"
lang: en
description: "Configure a local Markdown or text collection and its publication scope. Choose keyword, vector or graph search as appropriate, and pass the excerpt and citation to the answer view so a reader can inspect the source."
category: docs
source: "maintained-guide"
generated: false
version: "0.3.0.1"
updated: "2026-12-03"
---

# Search local documents and return evidence with each hit

[Build a searchable knowledge database from your documents](../tutorials/local-knowledge-db.md)

`AIKernel.Providers.DocumentSearch`

Configure a local Markdown or text collection and its publication scope. Choose keyword, vector or graph search as appropriate, and pass the excerpt and citation to the answer view so a reader can inspect the source.

## What to try and what to check

Search for a known sentence and match the returned excerpt to its source file. The example below searches the configured directory by keyword. The knowledge database guide above builds the E5 collection from the DocumentSearch dev source.

## Install this release

NuGet release `0.3.0.1`. Run this in the target .NET project.

```console
dotnet add package AIKernel.Providers.DocumentSearch --version 0.3.0.1
```

[NuGet release page](https://www.nuget.org/packages/AIKernel.Providers.DocumentSearch/0.3.0.1)

## Example verified with the published release

In an empty .NET 10 console project, add the package above. Create these UTF-8 files in a documents directory at the project root.

| File | First line |
| --- | --- |
| documents/policy.md | Backup retention is 30 days. |
| documents/menu.md | Lunch starts at noon. |

Replace Program.cs with the following and run dotnet run from the project root.

```csharp
using AIKernel.Abstractions.Providers;
using AIKernel.Providers.DocumentSearch;

IRagSearchProvider search = new LocalDocumentSearchProvider(
    new DocumentSearchSettings { RootDirectory = "./documents" });
var hits = await search.SearchAsync("retention", topK: 3,
    cancellationToken: CancellationToken.None);
foreach (var hit in hits)
    Console.WriteLine($"{hit.Source}  {hit.RawData}");
```

The search returned the matching file, line number and excerpt.

```text
policy.md#L1  Backup retention is 30 days.
```

## Related packages and walkthroughs

- [AIKernel.Providers.Embedding](nuget-aikernel-providers-embedding.md)
- [AIKernel.Providers.Reranker](nuget-aikernel-providers-reranker.md)

[Package use cases](https://aikernel.net/docs/package-guides/)
