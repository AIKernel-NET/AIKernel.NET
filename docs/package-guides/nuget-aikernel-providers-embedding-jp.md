---
title: "文書と質問を CPU でベクトル化する（AIKernel.Providers.Embedding）"
lang: ja
description: "指定リビジョンの multilingual-e5-small ONNX モデルとトークナイザーを同じディレクトリに置きます。文書と質問をそれぞれの用途で渡すと、ホスト上で 384 次元のベクトルを得られます。"
category: docs
source: "maintained-guide"
generated: false
version: "0.3.0.1"
updated: "2026-12-03"
---

# 文書と質問を CPU でベクトル化する

[手元の資料からナレッジDBを作る](../tutorials/local-knowledge-db-jp.md)

`AIKernel.Providers.Embedding`

指定リビジョンの multilingual-e5-small ONNX モデルとトークナイザーを同じディレクトリに置きます。文書と質問をそれぞれの用途で渡すと、ホスト上で 384 次元のベクトルを得られます。

## 試し方と結果の見方

各入力に対する次元数を確認し、質問と文書の類似度を比較します。リンク先の例では、内容が異なる文書を用意してどれが上位になったかまで確認できます。

## 導入する版

NuGet の公開版 `0.3.0.1`。対象の .NET プロジェクト内で実行します。

```console
dotnet add package AIKernel.Providers.Embedding --version 0.3.0.1
```

[NuGet の配布ページ](https://www.nuget.org/packages/AIKernel.Providers.Embedding/0.3.0.1)

## 公開版で試す

EMBEDDING_DIR に E5 の model.onnx と tokenizer.json があるディレクトリを指定します。文を1件ベクトル化し、推論値の次元と L2 ノルムを確認します。

必要なものは .NET 10 SDK です。空のディレクトリで `dotnet new console -f net10.0` を実行し、上記のパッケージを追加します。次のコードで `Program.cs` を置き換え、`dotnet run` を実行してください。

[モデル配布元](https://huggingface.co/intfloat/multilingual-e5-small/tree/614241f622f53c4eeff9890bdc4f31cfecc418b3/onnx)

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

**実行結果**

```text
dimensions=384, norm=1.000
```

## 組み合わせて使う

- [AIKernel.Contracts.Embedding](https://aikernel.net/docs/package-guides/nuget-aikernel-contracts-embedding-jp/)
- [AIKernel.Providers.DocumentSearch](nuget-aikernel-providers-documentsearch-jp.md)
- [CPU の埋め込みで文書を探す](https://aikernel.net/tutorials/dotnet-local-embeddings-jp/)

[パッケージ別ユースケース](https://aikernel.net/docs/package-guides/index-jp/)
