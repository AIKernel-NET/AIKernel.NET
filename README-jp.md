---
updated: 2026-11-29
published: 2026-06-16
version: "0.3.0"
edition: "Guide"
status: "Active"
issuer: ai-kernel@aikernel.net
maintainer: "拓也（AIKernel プロジェクト メンテナー）"
---

# AIKernel.NET

![AIKernel.NET Logo](docs/assets/aikernel-logo.png)

AIKernelは、AIアプリの実行条件、外部機能との接続、処理の記録を組み立てる.NET基盤です。このリポジトリは、部品同士で共有するインターフェース、DTO、列挙型などの契約を管理します。

実行基盤は **AIKernel.Core**、外部接続は **AIKernel.Providers** などに分かれています。最初はサンプルを動かし、必要な機能に応じてパッケージを選んでください。

## 初めての方へ

1. [AIKernelでできること](docs/overview/what-is-aikernel-jp.md)で用途をつかむ。
2. [最初のサンプルを動かす](docs/overview/quick-start-jp.md)。APIキーやGPUは不要です。
3. [出力とコードを読む](docs/tutorials/first-kernel-jp.md)。入力を変更して結果を比べます。

## やりたいことから探す

| 目的 | ガイド |
| --- | --- |
| 必要なパッケージを選ぶ | [構成と依存関係](docs/architecture/module-map-jp.md) |
| モデル・サービスを接続する | [Providerを選ぶ](docs/providers/provider-model-jp.md) |
| 起動・設定で困っている | [トラブル対応](docs/runtime/index-jp.md) |
| 型やメソッドを調べる | [APIリファレンス](https://aikernel.net/reference-ja/) |

[ガイド全体](docs/index-jp.md) · [AIアシスタントと開発する](https://aikernel.net/ai/) · [English](README.md)

0.1.3をお使いの方は、[0.1.4への移行ガイド](docs/overview/upgrade-0-1-4-jp.md)でモデルの選び方と更新後の確認手順を参照できます。[リリースノート](RELEASE_NOTES-ja.md)

---

## 0.3.0 対応パッケージ

基盤7パッケージの 0.3.0 は凍結済みで、NuGet.org への登録は準備中です。凍結済みの nupkg をローカルフィードに設定してから参照を更新してください。 [0.1.4 から 0.3.0 への移行](docs/overview/upgrade-0-3-0-jp.md)

## 0.1.3 の配布履歴

0.0.x の design / implementation phase と 0.1.0 prototype validation baseline は完了しました。
以下は 0.1.3 当時の配布構成です。

0.1.3 では、契約 package に加えて、実行可能な Core、外部 Capability module、
WASM runtime package、Tools、Demo / Control repository を公開 package family として
扱います。

過去の architecture document には元の 0.0.x / 0.1.0 front matter や prototype note が
残る場合があります。現在の導入例は[パッケージ導入ガイド](docs/operations/PACKAGE_INSTALLATION_GUIDE-jp.md)を参照してください。

---

## 0.1.3 リポジトリ横断整合

0.1.3 系では、Core、Providers、Cuda13.0、Control、Tools、Wasm、Demo、Doom を
同じローカル NuGet 開発パッケージ family として扱います。
Python / PyPI package は、明示的に予定された場合を除き、この更新ラインでは作成しません。

参照:

- [Development Notes](docs/development/index-ja.md)
- [Repository Alignment v0.1.1.1](docs/development/repository-alignment-v0.1.1.1-ja.md)
- [Concept Elevation Guidelines](docs/guidelines/concept-elevation-guidelines.md)
- [Concept Elevation Migration Notes](docs/migration/concept-elevation-v0.1.1.1.md)

---

## NuGet パッケージ一覧

AIKernel.NET は複数の独立した抽象レイヤーで構成されています。  
Enums・Dtos・Abstractions のバージョン欄には、ローカルフィードで使用する凍結版を示します。

| レイヤー | パッケージ | バージョン | リンク |
| --- | --- | --- | --- |
| コア型定義 | `AIKernel.Enums` | 0.3.0 | [0.1.4 から 0.3.0 への移行](docs/overview/upgrade-0-3-0-jp.md) |
| データモデル | `AIKernel.Dtos` | 0.3.0 | [0.1.4 から 0.3.0 への移行](docs/overview/upgrade-0-3-0-jp.md) |
| 契約 | `AIKernel.Contracts` | ![NuGet](https://img.shields.io/nuget/v/AIKernel.Contracts.svg) | [NuGet](https://www.nuget.org/packages/AIKernel.Contracts/) |
| 抽象レイヤー | `AIKernel.Abstractions` | 0.3.0 | [0.1.4 から 0.3.0 への移行](docs/overview/upgrade-0-3-0-jp.md) |

`v0.0.4` 以降、Vfs interface contract は `AIKernel.Abstractions` から公開されます。
公開 namespace は `AIKernel.Vfs` のまま維持しますが、個別の `AIKernel.Vfs` 互換 package/project は削除されました。

`v0.0.4` 以降、決定論的 DSL、DSL ROM、History ROM、Kernel clock contract も `AIKernel.Abstractions` / `AIKernel.Dtos` から公開されます。

`v0.1.0` 以降、`AIKernel.Abstractions` と `AIKernel.Contracts` は Interface のみを公開します。
DTO は `AIKernel.Dtos`、共有 Enum は `AIKernel.Enums` が所有します。

`v0.1.0` 以降、OS 非依存の MemoryRegion / MemoryMapper
contract は `AIKernel.Abstractions.Memory` が所有し、metadata は
`AIKernel.Dtos.Memory`、access-mode primitive は `AIKernel.Enums` が所有します。
Core / Kernel package は runtime 実装と adapter を提供します。

`v0.1.0` 以降、external Capability module contract は
`AIKernel.Abstractions.Capabilities`、`AIKernel.Dtos.Capabilities`、および `AIKernel.Enums` の capability module enum primitive として公開されます。
これらの contract は、contract package に runtime loading behavior を持ち込まずに、CLI executable、managed assembly、native ABI、DSL ROM、remote endpoint の capability 境界を区別します。

`v0.1.0` 以降、DynamicSLM Model ABI contract は
`AIKernel.Abstractions.DynamicSlm`、`AIKernel.Dtos.DynamicSlm`、および `AIKernel.Enums` の DynamicSLM enum primitive として公開されます。
これにより、Core / Provider 実装は contract package に runtime behavior を持ち込まずに、capability-modular SLM artifact、lineage 検証、payload loading、scheduling、differential distillation を実装できます。
重い differential distillation execution は background offload scheduler/service interface として表現し、load pipeline は teacher、remote、cached fallback path を通じて継続できます。
SeedSLM contract vocabulary は、strict output discipline、fail-closed delegation、ReplayLog-compatible thought artifact、resident SeedSLM / paged CapabilitySLM memory placement metadata を追加します。

`v0.1.0` 以降、HATL contract foundation も
`AIKernel.Abstractions.Hatl`、`AIKernel.Dtos.Hatl`、および `AIKernel.Enums` の HATL enum primitive として公開されます。
cryptographic runtime は意図的に外部に残し、AIKernel.RH ベース operator または監査済み module が提供できるようにします。

`v0.1.0` 以降、governance と semantic-compilation vocabulary には、Core 側 admission ReplayLog evidence のための `AdmissibilityReplayRecord`、`AdmissibilityGateKind`、`AdmissibilityDecisionKind`、`TaskCostClass`、`CriticalOperationRequirement`、`SemanticIrSlot` も含まれます。
Semantic Compilation DTO は、semantic state、Semantic IR element、governed circuit、prototype space、semantic distance report、deterministic synthesis descriptor、semantic transition の contract-only carrier を提供します。
Governance DTO には、semantic ellipsoid、convergence / anomaly score report、candidate action evaluation の trajectory governance carrier も含まれます。
Pre-inference admissibility contract は、critical-operation / computational-complexity gate interface、side-effect profile、model execution budget、fail-closed gate result を含みます。

---

設計思想は `docs/design/DESIGN_INTENT.md` を参照してください。  
実行契約および Spec Sheet は `docs/specs/index-jp.md` を参照してください。

---

## 実行例を試す

[Quick Start](docs/overview/quick-start-jp.md)に、取得から実行、出力の確認までの手順があります。[サンプル解説](docs/tutorials/first-kernel-jp.md)では実際のコードと出力を対応づけています。

Web APIや外部モデルを使う場合は、[Providerガイド](docs/providers/provider-model-jp.md)と[AIKernel.Demo](https://github.com/AIKernel-NET/AIKernel.Demo)で対象のホストを選んでください。基本サンプルは完全なKernel起動やLLM呼び出しを行うものではありません。

---

## 1. 目的

AIKernel.NET の目的は、AI アプリケーションを以下の性質で実行できる OS を提供することです。

- モデル名に依存しない能力ベース実行
- 推論の純度を最大化するカテゴリ分離
- 決定論的スケジューラと非決定論的 LLM のハイブリッド制御
- Deterministic Replay による再現性
- 署名付き PromptRules と監査ログによるガバナンス
- Provider をドライバ、Kernel を実行エンジンとする OS 的な拡張性

---

## 2. アーキテクチャ概要

AIKernel.NET は抽象契約を定義し、最小限の DTO と Enum を提供します。  
契約と実装を完全に分離することで、Core の純度を守り、実装の自由度を最大化します。

AIKernel は OS 的な多層アーキテクチャとして設計されています。

```text
Core         = syscall 層
Kernel       = AI OS の中核
Providers    = 脳のドライバ
VfsProviders = 外部データソース
Server       = 外部 API アダプタ
Hosting      = アプリケーション統合
Enterprise   = 運用拡張
```

---

## 3. ドキュメント構成

ドキュメントとソースの同期を維持するため、この README ではファイル単位の詳細列挙を行いません。

ドキュメントは次のカテゴリで構成されます。

| ディレクトリ | 役割 |
| --- | --- |
| `docs/architecture` | Why: 思想・不変条件・統治 |
| `docs/design` | How: 設計判断・実装方針 |
| `docs/specs` | What: 規範契約・受け入れ基準 |
| `docs/guidelines` | Rules: リポジトリ運用・寄稿規約 |
| `docs/operations` | Release、migration、package 公開運用 |
| `docs/papers` | DOI 付き AIKernel / AIOS 論文シリーズ |
| `docs/theory` | Paper / Spec 昇格前の研究ノート |

最新の構成と相互参照は、カテゴリ別 index を参照してください。

- `docs/architecture/index.md` / `docs/architecture/index-jp.md`
- `docs/design/index.md` / `docs/design/index-jp.md`
- `docs/specs/index.md` / `docs/specs/index-jp.md`
- `docs/guidelines/index.md` / `docs/guidelines/index-jp.md`
- `docs/operations/index.md` / `docs/operations/index-jp.md`
- `docs/papers/README.md`
- `docs/theory/README.md` / `docs/theory/README-jp.md`

---

## リポジトリマッピング

AIKernel は複数のリポジトリで構成されます。  
本リポジトリでは、全ソリューションで共有される契約レイヤーを管理します。

| リポジトリ | 役割 | 主なディレクトリ / プロジェクト例 | 生成アーティファクト | 主な依存先 |
| --- | --- | --- | --- | --- |
| **AIKernel.NET** | 共通契約レイヤー | `Contracts`, DTOs, Enums | NuGet 契約パッケージ | なし |
| **AIKernel.Core** | Core Platform | `Core/`, `Kernel/`, `Providers/`, `VfsProviders/`, `Server/`, `Hosting/` | NuGet ライブラリ | **AIKernel.NET** |
| **AIKernel.SDK** | 外部クライアントライブラリ | `AIKernel.SDK` | NuGet クライアントパッケージ | **AIKernel.NET**, **AIKernel.Core** |
| **AIKernel.Web** | 管理コンソール | `admin-web` | SPA ビルドアーティファクト | **AIKernel.NET**, **AIKernel.Core** |
| **AIKernel.Infra** | デプロイ定義・環境設定 | `terraform/`, `k8s/`, `helm/` | マニフェスト | 全リポジトリ参照 |
| **AIKernel.Tools** | 開発支援・CI テンプレート | `cli/`, `generators/`, `ci-templates/` | CLI バイナリ、CI テンプレート | 全リポジトリ参照 |
| **AIKernel.Docs** | ドキュメント集約 | `architecture/`, `runbooks/` | ドキュメントサイト | 全リポジトリ参照 |
| **AIKernel.Enterprise** | Enterprise 向けソリューション | `solutions/`, `services/`, `workers/`, `charts/` | プライベートコンテナイメージ、Helm チャート | **AIKernel.NET**, **AIKernel.Core**, **AIKernel.Infra** |

---

## 4. 設計原則

### 4.1 情報カテゴリ分離

情報カテゴリ分離は、AIKernel における最重要の設計原則です。

以下のカテゴリを単一コンテキストに混在させてはなりません。

- 推論（Orchestration）
- 表現（Expression）
- 素材（Material）
- 履歴（History）
- 文体（Style）

> LLM に渡す情報は単一コンテキストに混在させてはならない。  
> — `CATEGORY_SEPARATION_PRINCIPLES-jp.md`

---

### 4.2 前処理中心

プロンプトは「最後の整形」でしかありません。

> 推論精度を決めるのは前処理の構造化である。  
> — `PREPROCESSING_VS_PROMPTING.md`

---

### 4.3 Phase 1 Context Build としての Query Processing

Query の補間・分解・意味空間化・Query routing は、Phase 1 の前処理責務です。

AIKernel はこれらを Core の「知識検索」として扱いません。RAG は素材を供給しうる Provider または Pipeline 戦略であり、Core は ROM、CacheDB、Governance が関与する前に query intent を整えるための抽象契約を保持します。

Core 抽象:

- `IQueryAugmentor`
- `IQueryDecomposer`
- `IEmbeddingProvider`
- `IQueryRouter`
- `QueryPart`

---

### 4.4 Attention 汚染防止

例・RAG 素材・履歴を混ぜると、推論が壊れる可能性があります。

> attention が表面構造に吸われると推論は停止する。  
> — `ATTENTION_POLLUTION_THEORY.md`

---

### 4.5 LLM は提案者、PDP が決定者

LLM は suggestor です。  
最終判断は Policy Decision Point（PDP）が行います。

---

### 4.6 署名統治と Fail-Closed

プロンプトはコード実行と同等の権限を持ちます。

AIKernel は承認・署名済みのプロンプトのみを実行し、改ざんや未承認署名者を検知した場合は即時停止します。

検証シーケンス:

```text
IPromptRepository
-> IPromptVerifier
-> ISignatureTrustStore
-> IPromptValidator
-> ExecutionPipeline
```

詳細仕様:

- `docs/specs/02.SIGNED_PROMPT_GOVERNANCE_SPEC-jp.md`

---

### 4.7 関係指向データ構造（ROM）

AIKernel は、知識を線形テキストではなく「関係性」の集合として扱います。

Relation-Oriented Markdown（ROM）は、AIKernel における知識資産の正準表現です。

- `YAML`: エンティティのメタデータとアイデンティティを定義します。
- `Headings`: セマンティックカテゴリとコンテキストスコープを定義します。
- `Bullets`: 事実（Facts）および属性（Properties）を宣言的に記述します。
- `Links`（`[[id]]`）: 知識グラフにおけるエッジ（関係性）を表現します。
- `Semantic Hash`: 記述順序に依存しない正規化ハッシュにより、署名検証の堅牢性を高めます。

ROM により、人間が書いたメモはそのまま LLM が推論可能な知識基盤へ変換できます。

---

### 4.8 思考の Git 管理（ConversationStore）

AI との対話は、線形ログではなく、木構造の Git コミットとして管理されます。

これにより、以下をネイティブにサポートします。

- 推論の分岐探索
- ブランチ探索
- 特定時点への復元

---

## 5. Kernel

Kernel は AIKernel の中核であり、OS のカーネルに相当します。

主な構成要素は以下の通りです。

- TaskManager: 決定論的スケジューラ
- LlmController: 非決定論的推論コントローラー
- ProviderRouter: 能力ベースの脳選択
- RagEngine: 素材化エンジン
- PipelineExecutor: DAG 実行
- RulesEngine: PromptRules 評価
- IPromptVerifier / IPromptValidator: Fail-Closed を実現する実行時署名検証
- ISignatureTrustStore: 信頼済み署名者および失効状態を管理する信頼アンカー

---

## 6. Provider

Provider はモデル名ではなく **Capability** を宣言します。

例:

- chat
- embedding
- query-augmentation
- query-decomposition
- query-routing
- multimodal
- reasoning
- vector-search
- streaming

Provider は SDK により拡張可能です。

---

## 7. Vfs Provider

Git などのストレージシステムは、外部データソースとして扱います。

これらは Model Provider ではなく、Vfs Provider として分類されます。

---

## 8. Server

Server レイヤーは、AIKernel を OpenAI 互換 API として公開します。

---

## 9. Hosting

Hosting レイヤーは、アプリケーション統合機能を提供します。

- Dependency Injection
- 既定パイプライン
- 設定
- アプリケーション起動統合

---

## 10. Enterprise

Enterprise 拡張には以下が含まれます。

- SIEM 連携
- マルチテナント対応
- SLO ダッシュボード

---

## 11. ライセンス / 貢献

- AIKernel.NET は契約・仕様リポジトリであり、MIT License で公開されます。
- AIKernel.NET は実装を含まないため特許面のリスクがなく、MIT により標準化と相互運用性を最大化します。
- 論文および研究文書は、各 paper に明示されたライセンスに従います。
- コントリビューションは PR ベースです。
- Contracts と PromptRules の互換性を明示してください。
- 破壊的変更には移行ガイドを添付してください。
- コントリビュータは
  [AIKernel 開発ガイドライン](docs/guidelines/AIKERNEL_DEVELOPMENT_GUIDELINES-jp.md)
  および [AIKernel Development Guidelines](docs/guidelines/AIKERNEL_DEVELOPMENT_GUIDELINES.md)
  に従ってください。

---

## 12. 最後に

AIKernel.NET は「AI アプリケーションの OS」として、**構造的に正しく動く AI 実行基盤**を提供します。

AIKernel.NET は以下を軸に、AI アプリケーションの標準 OS を目指します。

- 情報カテゴリ分離
- 前処理中心設計
- ガバナンス
- 再現性
- 決定論的実行コンテキスト

実装時は、まず `docs/specs/index-jp.md` の読書順に沿って契約を固定し、次に `docs/design` で実装戦略を適用してください。
