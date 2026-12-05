# Provider Placement ABI v1

This package adds capability and placement contracts under `AIKernel.Dtos.Providers` and `AIKernel.Abstractions.Providers`. Package 0.4.0 targets .NET 11 and depends on AIKernel.Dtos 0.4.0. The placement wire schema remains at version 1. Reference `AIKernel.Kernel.ProviderPlacement` for placement and score validation.

Register a provider and its model IDs for each node. Send the registry snapshot separately from the node's capability and load observation. Refresh both every 10 seconds. The scheduler excludes snapshots older than 30 seconds and nodes without the requested provider and model. Schema version 1 is retained for compatible additions.

The v1 worker contract pulls work and input from a central API and submits results to that API. Payload references contain a SHA-256 digest and a byte count. The receiving side validates both before accepting the payload. Worker identities, credentials and device selectors stay in the host. Claims are opaque and scoped to the worker and job.
