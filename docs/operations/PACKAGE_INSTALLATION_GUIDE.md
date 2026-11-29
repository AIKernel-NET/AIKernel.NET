---
title: "AIKernel Package Installation Guide"
description: "Restore the seven frozen 0.3.0 packages from a local feed and look up the versions of other Providers and Python packages."
updated: 2026-11-29
published: 2026-06-16
version: "0.3.0"
status: "Active"
issuer: ai-kernel@aikernel.net
maintainer: "Takuya (AIKernel Project Maintainer)"
---

# AIKernel Package Installation Guide

The seven packages below were verified together at 0.3.0. Registration on NuGet.org is pending. See the [migration notes from 0.1.4](../overview/upgrade-0-3-0.md) for the VFS and evaluation API changes.

| Package | Target version | Purpose |
| --- | --- | --- |
| `AIKernel.Enums` | 0.3.0 | Shared enums |
| `AIKernel.Dtos` | 0.3.0 | Data transfer objects |
| `AIKernel.Abstractions` | 0.3.0 | Interfaces and VFS contracts |
| `AIKernel.Common` | 0.3.0 | Common types, including results |
| `AIKernel.Core` | 0.3.0 | Runtime |
| `AIKernel.Kernel` | 0.3.0 | Kernel and inference APIs |
| `AIKernel.Providers.LocalLlm` | 0.3.0 | Local inference Provider |

## NuGet Packages

Add the directory containing the seven frozen nupkg files to your solution’s `NuGet.Config` as a package source. Keep a source for third-party dependencies. If you use Package Source Mapping, map the seven package IDs to the local source. From the directory containing your .NET 10 project, run the following commands.

```console
dotnet --list-sdks
dotnet add package AIKernel.Core --version 0.3.0
dotnet list package --include-transitive
```

Check that `AIKernel.Core` resolves to 0.3.0. If your solution uses Central Package Management, check the corresponding `PackageVersion` in `Directory.Packages.props`. If restore fails, check which feed serves `AIKernel.*` and run `dotnet nuget list source` before changing versions.

| What you want to build | Add |
| --- | --- |
| A console sample using the runtime | `AIKernel.Core` 0.3.0 (local feed) |
| An application using .NET Generic Host | [AIKernel.Hosting 0.1.4](https://www.nuget.org/packages/AIKernel.Hosting/0.1.4) |
| One application service exposed over HTTP and MCP | [AIKernel.Providers.Distributed 0.1.4](https://www.nuget.org/packages/AIKernel.Providers.Distributed/0.1.4) with Hosting |

## Provider versions by task

Configure any model or native runtime required by the Provider in your host. NuGet normally restores the shared contracts as dependencies. Check each Provider's NuGet dependencies if your project pins a contract directly in `Directory.Packages.props`.

| Task | NuGet package | Task-specific shared contract |
| --- | --- | --- |
| Local chat generation | `AIKernel.Providers.LocalLlm` 0.3.0 (local feed) | — |
| Text embeddings | [AIKernel.Providers.Embedding 0.1.4](https://www.nuget.org/packages/AIKernel.Providers.Embedding/0.1.4) | [AIKernel.Contracts.Embedding 0.1.4](https://www.nuget.org/packages/AIKernel.Contracts.Embedding/0.1.4) |
| Rerank search results | [AIKernel.Providers.Reranker 0.1.4](https://www.nuget.org/packages/AIKernel.Providers.Reranker/0.1.4) | [AIKernel.Contracts.Reranking 0.1.4](https://www.nuget.org/packages/AIKernel.Contracts.Reranking/0.1.4) |
| Transcribe WAV audio | [AIKernel.Providers.Stt 0.1.4](https://www.nuget.org/packages/AIKernel.Providers.Stt/0.1.4) | [AIKernel.Contracts.SpeechRecognition 0.1.4](https://www.nuget.org/packages/AIKernel.Contracts.SpeechRecognition/0.1.4) |
| Synthesize speech | [AIKernel.Providers.Tts 0.1.4](https://www.nuget.org/packages/AIKernel.Providers.Tts/0.1.4) | — |
| Retrieve documents with citations | [AIKernel.Providers.DocumentSearch 0.1.4](https://www.nuget.org/packages/AIKernel.Providers.DocumentSearch/0.1.4) | — |
| Stylize images and remove backgrounds | [AIKernel.Providers.Image 0.3.0](https://www.nuget.org/packages/AIKernel.Providers.Image/0.3.0) | [AIKernel.Contracts.Images 0.3.0](https://www.nuget.org/packages/AIKernel.Contracts.Images/0.3.0) |
| Edit images with FLUX.2 klein 4B | [AIKernel.Providers.Flux 0.1.5](https://www.nuget.org/packages/AIKernel.Providers.Flux/0.1.5) | [AIKernel.Contracts.Images 0.1.5](https://www.nuget.org/packages/AIKernel.Contracts.Images/0.1.5) |
| Run FLUX.2 klein 4B with CUDA | [AIKernel.Providers.Flux.Cuda 0.1.5](https://www.nuget.org/packages/AIKernel.Providers.Flux.Cuda/0.1.5) | [AIKernel.Contracts.Images 0.1.5](https://www.nuget.org/packages/AIKernel.Contracts.Images/0.1.5) |
| Connect a Cosmos runtime | [AIKernel.Providers.Cosmos 0.1.4](https://www.nuget.org/packages/AIKernel.Providers.Cosmos/0.1.4) | — |
| Select a Provider placement target | [AIKernel.Providers.ProviderPlacement 0.1.4](https://www.nuget.org/packages/AIKernel.Providers.ProviderPlacement/0.1.4) | [AIKernel.Contracts.ProviderPlacement 0.1.4](https://www.nuget.org/packages/AIKernel.Contracts.ProviderPlacement/0.1.4) |

A Provider's initial release uses the SDK version `0.1.4`. Module-only updates increment the fourth component, for example `0.1.4.1` and `0.1.4.2`. Some image and WebGPU packages were published under other versions, which are shown in the tables.

For other providers and dependencies, see the [module map](../architecture/module-map.md) or the [published NuGet packages](https://www.nuget.org/profiles/AIKernel-NET).

## Add WebGPU

Choose the provider that fits your host. Both use .NET 10 and support the AIKernel 0.1.4 SDK.

| Host | Package | Use |
| --- | --- | --- |
| Native .NET | [AIKernel.Dawn.Provider 0.1.4](https://www.nuget.org/packages/AIKernel.Dawn.Provider/0.1.4) | Run `compute.vector_add` with D3D12 or Vulkan |
| Browser WebAssembly | [AIKernel.Wasm.WebGpuComputeProvider 0.1.5](https://www.nuget.org/packages/AIKernel.Wasm.WebGpuComputeProvider/0.1.5) | Upload pages of immutable OPFS weights into a WebGPU buffer |

```bash
dotnet add package AIKernel.Dawn.Provider --version 0.1.4
dotnet add package AIKernel.Wasm.WebGpuComputeProvider --version 0.1.5
```

Dawn was verified on Linux with Ubuntu 24.04 and a Vulkan driver. Serve the browser assets from localhost or HTTPS and use a dedicated worker. The [browser and WebGPU guide](../wasm/runtime.md) shows the prerequisites and how to verify execution.

## Use CUDA

For CUDA on Windows x64 and Linux x64, use the CUDA Driver bundled with `AIKernel.Kernel` 0.3.0. Its only native runtime prerequisite is the NVIDIA driver.

```bash
dotnet add package AIKernel.Kernel --version 0.3.0
```

`AIKernel.Cuda13.0` is the legacy LibTorch reference implementation through 0.1.3. Maintenance has ended.

## PyPI Packages

Use a virtual environment and run these commands with its Python interpreter.

```console
python -m pip install aikernel-net==0.1.4
python -m pip show aikernel-net
```

Check that `Version: 0.1.4` appears. The [aikernel-net project on PyPI](https://pypi.org/project/aikernel-net/0.1.4/) lists its Python requirements and available files. If pip reports no matching distribution, check the interpreter version and the configured package index.

## Historical Lines

| Version | When to consult it |
| --- | --- |
| 0.1.4 | Reproduce a 0.1.4 installation, including HTTP and MCP hosting and the standard CPU inference path. |
| 0.1.3 | Earlier configurations. See the [0.1.4 migration guide](../overview/upgrade-0-1-4.md). |
| 0.1.2 and earlier | Historical documentation for reproducing earlier deployments. |

When upgrading, update your directly referenced AIKernel packages together and check the versions of the resolved dependencies. For repository integration tests with local build packages, use a separate feed and a fresh package cache so that the packages under test are identifiable.

## Host configuration for 0.1.4

Configure a host principal, PDP, and Guard before using the `KernelRequest` entry point. Both `vfs.open` and `model.execute` require approval. For a file provider, set `CredentialValidator` and enable `AllowWrite` explicitly when writes are needed. Keep the physical VFS root and its directories under host control. For HTTP file providers, configure injected HTTP handlers with automatic redirects disabled. The built-in ROM verifier requires a SHA-256 pin over the complete ROM file keyed by its VFS path. Dynamic provider DLLs require a host-provisioned SHA-256 digest in `TrustedAssemblyDigests`.

List each destination the standard network provider may contact when registering it, for example `services.AddAIKernelStandardProviders("https://api.example.org")`. An empty list disables outbound requests through this provider. Include the port for nonstandard endpoints and use a separate `tcp://host:port` entry for raw TCP.
