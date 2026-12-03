---
title: "設定ファイルでモデル配置とメモリ予算を管理する（AIKernel.Hosting.DenseModels）"
lang: ja
description: "同じチャットアプリで、モデルのルート、SSD・RAM の配置、キャッシュ予算を設定ファイルから与えます。起動時の検査を通った構成で推論し、予算を変えて再起動すれば、アプリを書き換えずに設定差を比較できます。"
category: docs
source: "maintained-guide"
generated: false
version: "0.3.1"
updated: "2026-12-03"
---

# 設定ファイルでモデル配置とメモリ予算を管理する

[手元の資料からナレッジDBを作る](../tutorials/local-knowledge-db-jp.md)

`AIKernel.Hosting.DenseModels`

同じチャットアプリで、モデルのルート、SSD・RAM の配置、キャッシュ予算を設定ファイルから与えます。起動時の検査を通った構成で推論し、予算を変えて再起動すれば、アプリを書き換えずに設定差を比較できます。

## 試し方と結果の見方

[モデル予算の検証例](https://aikernel.net/tutorials/dotnet-model-budgets-jp/)では 128 MiB と 192 MiB の設定で「東京」を含む応答を確認しています。モデルのルート外を指定した場合は、起動時に拒否されるケースも再現できます。

## 導入する版

NuGet の公開版 `0.3.1`。対象の .NET プロジェクト内で実行します。

```console
dotnet add package AIKernel.Hosting.DenseModels --version 0.3.1
```

[NuGet の配布ページ](https://www.nuget.org/packages/AIKernel.Hosting.DenseModels/0.3.1)

## 公開版で試す

BONSAI_GGUF に GGUF のパス、BONSAI_PROFILE に登録 JSON のパスを設定します。128 MiB の重みキャッシュと256 MiB のランタイム予約を指定し、カタログで開いたセッションの実際の容量を確認します。

必要なものは .NET 10 SDK です。空のディレクトリで `dotnet new console -f net10.0` を実行し、上記のパッケージを追加します。次のコードで `Program.cs` を置き換え、`dotnet run` を実行してください。

[モデルと登録プロファイルの準備](https://aikernel.net/tutorials/dotnet-model-budgets-jp/)

```csharp
using AIKernel.Hosting;
using AIKernel.Kernel.Inference;

const long MiB = 1L << 20;
var model = Path.GetFullPath(Environment.GetEnvironmentVariable("BONSAI_GGUF")!);
var config = new DenseModelConfiguration {
    ModelRoot = Path.GetDirectoryName(model)!, SwapDirectory = Path.GetFullPath("swap"),
    Budget = new ModelTierBudget { RamBytes = 1536 * MiB, SsdBytes = 512 * MiB, VramBytes = 0, NpuBytes = 0 },
    Models = [new DenseModelSource {
        ModelId = "bonsai-1.7b", ModelFile = Path.GetFileName(model), DownloadDirectory = ".",
        RegistrationFile = Environment.GetEnvironmentVariable("BONSAI_PROFILE")!,
        WeightCacheBytes = 128 * MiB, RuntimeReserveBytes = 256 * MiB, VramBytes = 0,
        CpuThreads = 4, ContextTokens = 256, MaxOutputTokens = 12
    }]
};
using var catalog = DenseModelCatalog.Open(config);
var session = catalog.GetSession("bonsai-1.7b");
Console.WriteLine($"cache_MiB={session.WeightCacheCapacityBytes / MiB}, vram_bytes={catalog.Budget.VramBytes}");
```

**実行結果**

```text
cache_MiB=128, vram_bytes=0
```

## 組み合わせて使う

- [AIKernel.Hosting](https://aikernel.net/docs/package-guides/nuget-aikernel-hosting-jp/)
- [AIKernel.Providers.LocalLlm](https://aikernel.net/docs/package-guides/nuget-aikernel-providers-localllm-jp/)
- [設定と出力をサンプルで照合する](https://aikernel.net/tutorials/dotnet-model-budgets-jp/)

[パッケージ別ユースケース](https://aikernel.net/docs/package-guides/index-jp/)
