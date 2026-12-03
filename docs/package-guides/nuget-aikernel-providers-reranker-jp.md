---
title: "取得済みの候補を質問との関連度で並べ替える（AIKernel.Providers.Reranker）"
lang: ja
description: "指定版の mMARCO MiniLM ONNX モデルとトークナイザーを用意し、質問と候補文を CPU 上のクロスエンコーダーに渡します。全候補を採点してから TopK 件を返すため、検索後の絞り込みに使えます。"
category: docs
source: "maintained-guide"
generated: false
version: "0.3.0.1"
updated: "2026-12-03"
---

# 取得済みの候補を質問との関連度で並べ替える

[手元の資料からナレッジDBを作る](../tutorials/local-knowledge-db-jp.md)

`AIKernel.Providers.Reranker`

指定版の mMARCO MiniLM ONNX モデルとトークナイザーを用意し、質問と候補文を CPU 上のクロスエンコーダーに渡します。全候補を採点してから `TopK` 件を返すため、検索後の絞り込みに使えます。

## 試し方と結果の見方

結果のゼロ始まりのインデックスで元の候補を参照し、出典を表示します。スコアはモデル固有の生の値なので、まず同じ質問の候補間で順位を比較します。

## 導入する版

NuGet の公開版 `0.3.0.1`。対象の .NET プロジェクト内で実行します。

```console
dotnet add package AIKernel.Providers.Reranker --version 0.3.0.1
```

[NuGet の配布ページ](https://www.nuget.org/packages/AIKernel.Providers.Reranker/0.3.0.1)

## 公開版で試す

RERANKER_DIR に対応する MiniLM の model.onnx と tokenizer.json を配置します。候補2件を質問との関連度で再評価し、返った番号から最上位の原文を取り出します。

必要なものは .NET 10 SDK です。空のディレクトリで `dotnet new console -f net10.0` を実行し、上記のパッケージを追加します。次のコードで `Program.cs` を置き換え、`dotnet run` を実行してください。

[モデル配布元](https://huggingface.co/cross-encoder/mmarco-mMiniLMv2-L12-H384-v1/blob/1427fd652930e4ba29e8149678df786c240d8825/onnx/model.onnx) · [トークナイザー](https://huggingface.co/cross-encoder/mmarco-mMiniLMv2-L12-H384-v1/blob/1427fd652930e4ba29e8149678df786c240d8825/tokenizer.json)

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

**実行結果**

```text
Paris is the capital of France.
```

## 組み合わせて使う

- [AIKernel.Contracts.Reranking](https://aikernel.net/docs/package-guides/nuget-aikernel-contracts-reranking-jp/)
- [AIKernel.Providers.DocumentSearch](nuget-aikernel-providers-documentsearch-jp.md)

[パッケージ別ユースケース](https://aikernel.net/docs/package-guides/index-jp/)
