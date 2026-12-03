---
title: "出典付きでローカル文書を検索する（AIKernel.Providers.DocumentSearch）"
lang: ja
description: "Markdown やテキストの文書と公開範囲を設定し、目的に合わせてキーワード、ベクトル、グラフ検索を選びます。見つけた文章の抜粋と出典を回答画面に渡せるため、利用者は回答の根拠を原文で確認できます。"
category: docs
source: "maintained-guide"
generated: false
version: "0.3.0.1"
updated: "2026-12-03"
---

# 出典付きでローカル文書を検索する

[手元の資料からナレッジDBを作る](../tutorials/local-knowledge-db-jp.md)

`AIKernel.Providers.DocumentSearch`

Markdown やテキストの文書と公開範囲を設定し、目的に合わせてキーワード、ベクトル、グラフ検索を選びます。見つけた文章の抜粋と出典を回答画面に渡せるため、利用者は回答の根拠を原文で確認できます。

## 試し方と結果の見方

既知の一文を検索し、返った抜粋を元ファイルと照合します。以下の例は指定フォルダーの文書をキーワードで検索します。冒頭のナレッジDBガイドは、DocumentSearch の dev ソースを使って元の資料をE5で索引化します。

## 導入する版

NuGet の公開版 `0.3.0.1`。対象の .NET プロジェクト内で実行します。

```console
dotnet add package AIKernel.Providers.DocumentSearch --version 0.3.0.1
```

[NuGet の配布ページ](https://www.nuget.org/packages/AIKernel.Providers.DocumentSearch/0.3.0.1)

## 公開版で確認した実行例

空の .NET 10 コンソールプロジェクトで上記パッケージを追加します。プロジェクト直下の documents ディレクトリに、次の UTF-8 ファイルを作成してください。

| ファイル | 先頭行 |
| --- | --- |
| documents/policy.md | Backup retention is 30 days. |
| documents/menu.md | Lunch starts at noon. |

Program.cs を次の内容に置き換え、プロジェクト直下で dotnet run を実行します。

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

検索語を含むファイル名・行番号と該当行が返りました。

```text
policy.md#L1  Backup retention is 30 days.
```

## 組み合わせて使う

- [AIKernel.Providers.Embedding](nuget-aikernel-providers-embedding-jp.md)
- [AIKernel.Providers.Reranker](nuget-aikernel-providers-reranker-jp.md)

[パッケージ別ユースケース](https://aikernel.net/docs/package-guides/index-jp/)
