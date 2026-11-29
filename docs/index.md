---
title: "Start using AIKernel"
lang: en
description: "Start with a runnable AIKernel sample, learn the concepts behind its output, and find guides for providers, packages, troubleshooting, and browser execution."
category: docs
source: "maintained-guide"
generated: false
release: "0.1.4"
documentation_target: "0.3.0"
updated: "2026-11-24"
---

# Start using AIKernel

Build with AIKernel by running one small sample, understanding its output, and then adding the models or execution environments your application needs.

## Start here

1. [What AIKernel helps you build](overview/what-is-aikernel.md): understand its purpose and boundaries.
2. [Run your first sample](overview/quick-start.md): begin without an API key or GPU.
3. [Read and change the sample](tutorials/first-kernel.md): connect the output to code.

## Find a task

| Your task | Guide |
| --- | --- |
| Update the seven foundation packages to 0.3.0 | [Moving from 0.1.4 to 0.3.0](overview/upgrade-0-3-0.md) |
| Try an existing 0.1.3 application with 0.1.4 | [Choose a model and verify your first reply](overview/upgrade-0-1-4.md) |
| Choose NuGet dependencies | [Package responsibilities](architecture/module-map.md) |
| Connect a model or service | [Choose a provider](providers/provider-model.md) |
| Fix setup or startup failures | [Configuration and troubleshooting](runtime/index.md) |
| Inspect state and records | [Use the tools](tools/tool-execution.md) |
| Run in a browser | [Wasm prerequisites](wasm/runtime.md) |
| Observe an existing application | [Doom demo guide](doom/demo-overview.md) |

## Understand or look up a detail

[Core concepts](concepts/index.md) explains the roles through one application. Use the [glossary](glossary/index.md) for unfamiliar words and [API Reference](/reference/) for exact types, methods, and packages.

Contributors can read the [development guidelines](guidelines/AIKERNEL_DEVELOPMENT_GUIDELINES.md). For research and design background, visit [papers](papers/12-canonical-trajectory-governance/README.md). Historical documents describe the versions recorded on those documents.

The onboarding example pins 0.1.4 and records the source revision and expected output. If you already use AIKernel, follow the [0.1.4 migration guide](overview/upgrade-0-1-4.md).
