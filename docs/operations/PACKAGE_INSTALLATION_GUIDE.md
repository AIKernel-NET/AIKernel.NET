---
title: "AIKernel Package Installation Guide"
description: "Install the published AIKernel 0.3.x packages on .NET 10 and check their exact dependencies."
updated: 2026-11-30
published: 2026-06-16
version: "0.3.x"
status: "Active"
issuer: ai-kernel@aikernel.net
maintainer: "Takuya (AIKernel Project Maintainer)"
---

# AIKernel Package Installation Guide

The examples use the published base versions in the AIKernel 0.3.x series. Check the table for the provider you need. The [Quick Start](../overview/quick-start.md) and [migration guide](../overview/upgrade-0-1-4.md) document the previous 0.1.4 series.

## NuGet Packages

From the directory containing your .NET project, check that .NET 10 is available and add the runtime package.

```console
dotnet --list-sdks
dotnet add package AIKernel.Core --version 0.3.0
dotnet list package --include-transitive
```

Check that `AIKernel.Core` resolves to 0.3.0. If your solution uses Central Package Management, check the corresponding `PackageVersion` in `Directory.Packages.props`. If restore fails, check which feed serves `AIKernel.*` and run `dotnet nuget list source` before changing versions.

| What you want to build | Add |
| --- | --- |
| A console sample using the runtime | [AIKernel.Core 0.3.0](https://www.nuget.org/packages/AIKernel.Core/0.3.0) |
| An application using .NET Generic Host | [AIKernel.Hosting 0.3.1](https://www.nuget.org/packages/AIKernel.Hosting/0.3.1) |
| One application service exposed over HTTP and MCP | [AIKernel.Providers.Distributed 0.3.1](https://www.nuget.org/packages/AIKernel.Providers.Distributed/0.3.1) with Hosting |

## Published Provider versions by task

Configure any model or native runtime required by the Provider in your host. NuGet normally restores the shared contracts as dependencies. Check each Provider's NuGet dependencies if your project pins a contract directly in `Directory.Packages.props`.

| Task | NuGet package | Task-specific shared contract |
| --- | --- | --- |
| Local chat generation | [AIKernel.Providers.LocalLlm 0.3.0](https://www.nuget.org/packages/AIKernel.Providers.LocalLlm/0.3.0) | — |
| Text embeddings | [AIKernel.Providers.Embedding 0.3.0](https://www.nuget.org/packages/AIKernel.Providers.Embedding/0.3.0) | [AIKernel.Contracts.Embedding 0.3.0](https://www.nuget.org/packages/AIKernel.Contracts.Embedding/0.3.0) |
| Rerank search results | [AIKernel.Providers.Reranker 0.3.0](https://www.nuget.org/packages/AIKernel.Providers.Reranker/0.3.0) | [AIKernel.Contracts.Reranking 0.3.0](https://www.nuget.org/packages/AIKernel.Contracts.Reranking/0.3.0) |
| Transcribe WAV audio | [AIKernel.Providers.Stt 0.3.0](https://www.nuget.org/packages/AIKernel.Providers.Stt/0.3.0) | [AIKernel.Contracts.SpeechRecognition 0.3.0](https://www.nuget.org/packages/AIKernel.Contracts.SpeechRecognition/0.3.0) |
| Synthesize speech | [AIKernel.Providers.Tts 0.3.0](https://www.nuget.org/packages/AIKernel.Providers.Tts/0.3.0) | — |
| Retrieve documents with citations | [AIKernel.Providers.DocumentSearch 0.3.0](https://www.nuget.org/packages/AIKernel.Providers.DocumentSearch/0.3.0) | — |
| Stylize images and remove backgrounds | [AIKernel.Providers.Image 0.3.1](https://www.nuget.org/packages/AIKernel.Providers.Image/0.3.1) | [AIKernel.Contracts.Images 0.3.1](https://www.nuget.org/packages/AIKernel.Contracts.Images/0.3.1) |
| Edit images with FLUX.2 klein 4B | [AIKernel.Providers.Flux 0.3.1](https://www.nuget.org/packages/AIKernel.Providers.Flux/0.3.1) | [AIKernel.Contracts.Images 0.3.1](https://www.nuget.org/packages/AIKernel.Contracts.Images/0.3.1) |
| Run FLUX.2 klein 4B with CUDA | [AIKernel.Providers.Flux.Cuda 0.3.1](https://www.nuget.org/packages/AIKernel.Providers.Flux.Cuda/0.3.1) | [AIKernel.Contracts.Images 0.3.1](https://www.nuget.org/packages/AIKernel.Contracts.Images/0.3.1) |
| Connect a Cosmos runtime | [AIKernel.Providers.Cosmos 0.3.0](https://www.nuget.org/packages/AIKernel.Providers.Cosmos/0.3.0) | — |
| Select a Provider placement target | [AIKernel.Providers.ProviderPlacement 0.3.0](https://www.nuget.org/packages/AIKernel.Providers.ProviderPlacement/0.3.0) | [AIKernel.Contracts.ProviderPlacement 0.3.0](https://www.nuget.org/packages/AIKernel.Contracts.ProviderPlacement/0.3.0) |

Maintenance releases add a fourth component to the published base, for example 0.3.0.1 or 0.3.1.1. Install the exact dependencies of the release you select.

For other providers and dependencies, see the [module map](../architecture/module-map.md) or the [published NuGet packages](https://www.nuget.org/profiles/AIKernel-NET).

## Add WebGPU

Dawn is the native .NET provider in the 0.3.x series. The browser package is released separately. Follow its package version and dependencies.

| Host | Package | Use |
| --- | --- | --- |
| Native .NET | [AIKernel.Dawn.Provider 0.3.0](https://www.nuget.org/packages/AIKernel.Dawn.Provider/0.3.0) | Run `compute.vector_add` with D3D12 or Vulkan |
| Browser WebAssembly | [AIKernel.Wasm.WebGpuComputeProvider 0.1.5](https://www.nuget.org/packages/AIKernel.Wasm.WebGpuComputeProvider/0.1.5) | Upload pages of immutable OPFS weights into a WebGPU buffer |

```bash
dotnet add package AIKernel.Dawn.Provider --version 0.3.0
dotnet add package AIKernel.Wasm.WebGpuComputeProvider --version 0.1.5
```

Dawn was verified on Linux with Ubuntu 24.04 and a Vulkan driver. Serve the browser assets from localhost or HTTPS and use a dedicated worker. The [browser and WebGPU guide](../wasm/runtime.md) shows the prerequisites and how to verify execution.

## Use CUDA

For CUDA on Windows x64 and Linux x64, use the CUDA Driver bundled with `AIKernel.Kernel`. Its only native runtime prerequisite is the NVIDIA driver.

```bash
dotnet add package AIKernel.Kernel --version 0.3.0
```

`AIKernel.Cuda13.0` is the legacy LibTorch reference implementation through 0.1.3. Maintenance has ended.

## PyPI packages in the 0.1.4 series

Use a virtual environment and run these commands with its Python interpreter.

```console
python -m pip install aikernel-net==0.1.4
python -m pip show aikernel-net
```

Check that `Version: 0.1.4` appears. The [aikernel-net project on PyPI](https://pypi.org/project/aikernel-net/0.1.4/) lists its Python requirements and available files. If pip reports no matching distribution, check the interpreter version and the configured package index.

## Historical Lines

| Version | When to consult it |
| --- | --- |
| 0.3.x | Current .NET series with 0.3.0 and 0.3.1 base packages. |
| 0.1.4 | Legacy .NET instructions and the separately versioned PyPI wrapper. |
| 0.1.3 | Earlier configurations. See the [0.1.4 migration guide](../overview/upgrade-0-1-4.md). |
| 0.1.2 and earlier | Historical documentation for reproducing earlier deployments. |

When upgrading, update your directly referenced AIKernel packages together and check the versions of the resolved dependencies. For repository integration tests with local build packages, use a separate feed and a fresh package cache so that the packages under test are identifiable.

## Host configuration for 0.1.4

Configure a host principal, PDP, and Guard before using the `KernelRequest` entry point. Both `vfs.open` and `model.execute` require approval. For a file provider, set `CredentialValidator` and enable `AllowWrite` explicitly when writes are needed. Keep the physical VFS root and its directories under host control. For HTTP file providers, configure injected HTTP handlers with automatic redirects disabled. The built-in ROM verifier requires a SHA-256 pin over the complete ROM file keyed by its VFS path. Dynamic provider DLLs require a host-provisioned SHA-256 digest in `TrustedAssemblyDigests`.

List each destination the standard network provider may contact when registering it, for example `services.AddAIKernelStandardProviders("https://api.example.org")`. An empty list disables outbound requests through this provider. Include the port for nonstandard endpoints and use a separate `tcp://host:port` entry for raw TCP.
