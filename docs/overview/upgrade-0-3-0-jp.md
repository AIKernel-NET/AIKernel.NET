---
title: "0.1.4 から 0.3.0 への移行"
lang: ja
description: "凍結7パッケージの参照を更新し、VFS セッションを能力別に扱い、提案の評価記録を取得します。"
category: docs
source: "maintained-guide"
generated: false
documentation_target: "0.3.0"
updated: "2026-11-29"
---

# 0.1.4 から 0.3.0 への移行

0.3.0 は、下表の7パッケージを同じ版で検証した凍結版です。NuGet.org への登録は準備中です。

| パッケージ | 対応版 | 用途 |
| --- | --- | --- |
| `AIKernel.Enums` | 0.3.0 | 共有の列挙型 |
| `AIKernel.Dtos` | 0.3.0 | データ転送型 |
| `AIKernel.Abstractions` | 0.3.0 | インターフェースと VFS の契約 |
| `AIKernel.Common` | 0.3.0 | 共通の結果型など |
| `AIKernel.Core` | 0.3.0 | ランタイム |
| `AIKernel.Kernel` | 0.3.0 | Kernel と推論 API |
| `AIKernel.Providers.LocalLlm` | 0.3.0 | ローカル推論 Provider |

## パッケージ参照を更新する

凍結済みの nupkg を持つ方は、そのフォルダーをプロジェクトの NuGet ソースに追加します。外部依存用のソースも有効にしてください。上の7件のうちアプリが直接使うものだけを `.csproj` または `Directory.Packages.props` で 0.3.0 にそろえます。LocalLlm を使うアプリでは、その依存として基盤6件も復元されます。

```console
dotnet restore
dotnet list package --include-transitive
```

一覧で、使用する対象パッケージの解決済みバージョンがすべて 0.3.0 になったことを確認します。ロックファイルを使う場合は、更新したロックの依存差分を確認し、`dotnet restore --locked-mode` で再現してください。具体的な追加コマンドは[パッケージ導入ガイド](../operations/PACKAGE_INSTALLATION_GUIDE-jp.md)にあります。

## VFS セッションを移行する

`IVfsProvider.OpenSessionAsync` の戻り値は `Task<IVfsSessionHandle>` です。以前の `IVfsSession` を変数や戻り値の型に使っている箇所を更新し、`await using` でハンドルを破棄します。必要な操作は `AIKernel.Vfs` の能力別インターフェースを通して呼び出します。例えば、読み取り専用の処理でパスの存在を調べるには次のようにします。

```csharp
using AIKernel.Vfs;

static async Task<bool> PathExistsAsync(
    IVfsProvider provider, IVfsCredentials credentials, string path)
{
    await using var handle = await provider.OpenSessionAsync(credentials);
    if (handle is IReadableVfsSession reader)
        return await reader.ExistsAsync(path);

    throw new NotSupportedException("This session does not support reading.");
}
```

書き込みは `IWritableVfsSession`、削除は `IDeletableVfsSession`、ディレクトリの取得は `INavigableVfsSession`、検索は `IQueryableVfsSession` を確認します。独自の Provider やテストダブルでは、`SessionId` を公開し、対応する能力だけを実装します。`DisposeAsync()` でセッションが所有するリソースを解放してください。

## 提案の評価記録を取得する

凍結直前の候補と最終版の公開 API を比較すると、追加は `AIKernel.Kernel` の `BonsaiCtgCouncilEvaluator.EvaluateProposalTraceAsync` 1件、削除は0件でした。VFS のハンドル変更は、これより前の 0.1.4 から移行する利用者に影響します。

評価した要求・提案とリプレイを照合したい場合は、`CouncilEvaluationRequest`、提案文字列、`BonsaiCtgEvidenceRequirements`、ホストが管理する非公開の保存先 `evidenceRoot` を渡します。任意で `CancellationToken` も指定できます。戻り値は `Task<Result<GovernanceTrace>>` です。拒否の判定も完了すれば記録されるため、記録の作成と提案の許可を区別してください。評価が未完了なら失敗結果が返り、キャンセルや保存エラーは呼び出し元に伝わります。
