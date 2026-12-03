---
title: "Build a searchable knowledge database from your own documents"
lang: en
description: "Register a SafeTensors model, index your passages, retrieve and rerank sources, generate an answer, and verify a rebuild."
category: tutorials
source: "maintained-guide"
generated: false
updated: "2026-12-04"
---

# Build a searchable knowledge database from your own documents

Start with passages you control. Look up a question, inspect the original passages and their source IDs, then use those passages to answer locally. The example includes eight English and Japanese passages. It can run retrieval independently while you prepare a generation model. [日本語](local-knowledge-db-jp.md) · [Runnable project and source documents](../../samples/LocalRetrieval/)

## 1. Register the generation model

Install Git, Python 3.12 and the .NET 10 SDK. Check out the dev branches of AIKernel.NET, AIKernel.Core and AIKernel.Providers as sibling directories. Run the commands below from their parent directory. The project builds the new import and index features from source and references the released E5 and reranker packages.

Download the original GPT-OSS 20B snapshot at revision `6cee5e81ee83917806bbde320786a8fb61efebee`. Keep the configuration, tokenizer files, shard index and all SafeTensors shards together. [Upstream snapshot](https://huggingface.co/openai/gpt-oss-20b/tree/6cee5e81ee83917806bbde320786a8fb61efebee)

```powershell
git clone https://github.com/ggml-org/llama.cpp converter
git -C converter checkout f727eab9afb29fbf6a8a0f1aed30c369a1949bbc
py -3.12 -m venv .venv
.venv/Scripts/python -m pip install -r converter/requirements/requirements-convert_hf_to_gguf.txt
.venv/Scripts/python AIKernel.Core/tools/local-llm/register_snapshot.py models/gpt-oss-20b imports/gpt --converter converter --model-id openai/gpt-oss-20b --revision 6cee5e81ee83917806bbde320786a8fb61efebee
```

On Linux or macOS use `python3.12 -m venv .venv` and `.venv/bin/python`. The importer checks the tensor-to-shard mapping and records the source hashes, converter revision and converted checkpoint hash in `profile.json`. Keep it beside `weights.gguf`. Allow room for the source, conversion scratch and output. During inference the Kernel pages encoded weights from SSD to host RAM. The example requests a 7,000,000,000-byte process resident-memory budget and a 2,000,000,000-byte weight cache.

Set `AIKERNEL_RAM_BYTES` and `AIKERNEL_WEIGHT_CACHE_BYTES` to positive integer byte counts to change the resident limit and weight cache. Dense models reread layers evicted between tokens, so a small cache can substantially increase run time.

### Define the matrices

A profile maps each source tensor to an input role of the architecture. Inspect the proposed bindings before converting the weights.

```powershell
.venv/Scripts/python AIKernel.Core/tools/local-llm/register_snapshot.py models/gpt-oss-20b matrices.json --describe
```

Each key is an original tensor name. Its value records the architecture input name (`role`), source dimensions in axis order (`shape`) and storage type (`dtype`). Standard names work with the generated bindings. If a compatible model uses different names, edit the roles and pass `--definition matrices.json` to the import command. The declared dimensions must match the physical source tensor. Missing tensors, duplicate roles and inconsistent shapes or types stop registration. A different computation graph requires a compatible `IModelRegistration` implementing its operations and tokenizer.

The tensor key joins a logical definition (role, shape and type) to a separate location table (shard, absolute file offset and byte length). Re-sharding changes the table while preserving the definition. The Kernel assigns resident addresses when it pages weights into memory.

### Switch the generation model

| Official model | Source revision | Source tensors |
| --- | --- | ---: |
| openai/gpt-oss-20b | 6cee5e81ee83917806bbde320786a8fb61efebee | 459 |
| google/gemma-4-E2B-it | 4adf15748de9e1a0097b6274cee9c15836c41c37 | 2,011 |
| elyza/Llama-3-ELYZA-JP-8B | e6c316496ee7d9a11710c50229e8cb39b6b0a4a3 | 291 |

Use the same command with the corresponding input directory, output directory, ID and revision. For Gemma 4, use a dedicated converter environment and run `python -m pip install transformers==5.5.0` after installing the converter requirements. Version 4.57.6 raised `'list' object has no attribute 'keys'` when loading the official tokenizer's additional tokens. The import records all source weights and the guide runs the text graph. For example, GPT-OSS `model.layers.0.self_attn.q_proj.weight` is a `BF16` matrix of shape `[4096, 2880]`. Expert layers have additional roles and axes.

During import, the tool checks the source shard locations and passes the selected role names to the converter. At runtime Hosting.DenseModels checks the converted file digest and Kernel validates the tensors for the selected graph. The recorded roles and locations describe the original source layout. Keep the receipt and weights under operator control, and reimport from the source definition when changing a binding.

Register a custom graph under its architecture name and pass the dictionary to `DenseModelCatalog.Open(configuration, architectures, cancellationToken)`.

## 2. Register sources and build the collection

Each entry in `corpus.json` has a stable source ID and an original passage. For your own material, split on meaningful boundaries and retain qualifications, dates and enough context to interpret each passage. Keep the source-to-hash registration in `recipe.json` alongside the original data.

Put `onnx/model.onnx` and `onnx/tokenizer.json` from the pinned E5 revision in `models/e5/`. Put `onnx/model.onnx` and the root `tokenizer.json` from the pinned reranker revision in `models/ranker/`. Both providers check the files on startup. [E5 model files](https://huggingface.co/intfloat/multilingual-e5-small/tree/614241f622f53c4eeff9890bdc4f31cfecc418b3/onnx) · [Reranker model files](https://huggingface.co/cross-encoder/mmarco-mMiniLMv2-L12-H384-v1/tree/1427fd652930e4ba29e8149678df786c240d8825)

```csharp
var model = new VectorModel("intfloat/multilingual-e5-small",
    "614241f622f53c4eeff9890bdc4f31cfecc418b3", 384);
var recipe = new VectorBuildRecipe(model, "One UTF-8 JSON value per chunk; passage/query prefixes; L2 normalization; FP32 ONNX; CPU threads=2; exact cosine; ordinal ID ties.",
    corpus.Select(p => VectorSource.FromText(p.Key, p.Value)).ToArray());
await LocalVectorCollection.BuildAsync(index, recipe, model, Read, Passage);
```

In the sample, `Read` resolves an ID to original text and `Passage` requests a normalized E5 embedding with `EmbeddingPurpose.Document`. Each index row holds a source reference and quantized coordinates. The symmetric scale is the largest absolute component divided by 127. Divide by that scale and round each coordinate to the nearest integer, with ties to even. Search compares the FP32 query with every quantized passage using cosine similarity. This local implementation is for small collections. A query takes time proportional to the number of passages times their dimension.

## 3. Retrieve original passages, rerank and answer

```powershell
dotnet run --project AIKernel.NET/samples/LocalRetrieval -c Release -p:UseAIKernelContractSource=false -p:UseReleasedCore=true -- models/e5 models/ranker work/index "What is the capital of France?" imports/gpt/profile.json openai/gpt-oss-20b 6cee5e81ee83917806bbde320786a8fb61efebee
```

The MSBuild properties control transitive dependencies. `UseAIKernelContractSource=false` selects the released provider contracts. `UseReleasedCore=true` selects the released `AIKernel.Core` dependency of Kernel. Kernel itself, Hosting.DenseModels and DocumentSearch build from the sibling dev checkouts.

The first run builds the index. Later runs reopen it with the recorded recipe. Omit the final three arguments to run retrieval and reranking alone. The following excerpt shows how the runnable project resolves a question to a source.

```csharp
var collection = LocalVectorCollection.Open(index, recipe, encoder);
var query = await Embed(question, EmbeddingPurpose.Query, default);
var hits = await collection.SearchAsync(encoder, query, 4, Read);
var ranked = await ranker.RerankAsync(new RerankRequest {
    Query = question, Candidates = hits.Select(h => new RerankCandidate(h.Text)).ToArray(),
    TopK = 2
});
var best = hits[ranked.Scores.Items[0].Index];
```

E5 supplies the query prefix. Each hit resolves back to the original text, which must match the registered hash. The cross-encoder scores each question–passage pair. Its returned index addresses the original candidate array. The program uses that index to carry the source ID and text of the two best passages into generation.

## 4. Rebuild and measure retrieval quality

Set `AIKERNEL_VERIFY_REBUILD=1` and run the same command. The program recomputes a second index from the sources and recipe, then compares IDs, scores and source text for six questions. It also compares the top three against an unquantized FP32 cosine baseline and counts correct top-one sources. A different model ID, revision, dimension or source hash invalidates the corresponding operation. Changing the encoder changes the coordinate space and requires re-embedding the documents.

To explicitly replace an index from the original passages, set `AIKERNEL_REBUILD_INDEX=1`. A failed build preserves the last completed file.

## How retrieval-augmented generation works

RAG is a design that couples retrieval with generation. The original data and the recipe are authoritative. The vector database links a search to the original context and can be reconstructed like a relational database index. A quantized embedding resembles a hashed index key in that both derive a key from content. An ordinary hash index supports equality lookup. The embedding supplies a key for approximate semantic matching by distance, so unrelated passages can be near each other and rounding can change a close ranking. The separate SHA-256 digest verifies source identity.

| Stage | What affects quality |
| --- | --- |
| Split the source | Separating a claim from its conditions or a negation can reverse the meaning of a passage. |
| Embed | Evaluate the model on the actual languages and domain. Apply the passage and query prefixes to the appropriate inputs. |
| Build the index | Record source identity, hashes, model, revision, dimension and build settings. Measure the effect of quantization on near ties. |
| Retrieve | A small candidate set may omit the correct source, leaving nothing for the reranker to recover. Use a deterministic tie break. |
| Rerank | The scores are model-specific raw logits. Evaluate ranking on candidate passages from representative questions. |
| Generate | A generator can make a claim its retrieved evidence does not support. Return source references and allow abstention. |

The current reranker returns scores, original candidate indices and an optional count limit. For distribution-based selection, request all scores and apply a measured policy in the calling application. A threshold two standard deviations above the candidate mean can select no items, particularly with small candidate sets. Similarity and distance also have opposite preferred directions.

A future graph could represent each source passage and its quantized embedding on one node. Vector search would locate entry nodes and the graph would expand their relationships. Edges could retain embedding distance for neighborhood selection relative to a measured distribution. Edge distances and cross-encoder logits are different quantities and require separate evaluation.
