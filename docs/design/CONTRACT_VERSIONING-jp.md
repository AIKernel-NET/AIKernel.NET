---
id: contract-versioning
title: "CONTRACT_VERSIONING — 契約（Interface/DTO/Enum）バージョニング方針"
created: 2026-05-01
updated: 2026-06-14
published: 2026-05-16
version: "0.1.1.1"
edition: "Draft"
status: "Refactor"
issuer: ai-kernel@aikernel.net
maintainer: "拓也（AIKernel プロジェクト メンテナー）"
tags:
- aikernel
- design
- contracts
- versioning
- governance
- japanese
---

# CONTRACT_VERSIONING — 契約（Interface/DTO/Enum）バージョニング方針

## 概要
本書は、AIKernel.NET の契約（Interface/DTO/Enum/Schema 等）のバージョニング方針を定義する。
AIKernel.NET は契約駆動を中核に据えるため、契約の互換性ルールは OS のガバナンスそのものである。

---

## 1. 適用範囲（What is a “Contract”）
本書でいう契約は、以下を含む：
- 公開 Interface（Core の抽象 API）
- 交換型（DTO）・列挙（Enum）
- JSON Schema 等の形式仕様（保存・通信のための固定点）
- 監査イベントや実行コンテキストの固定スキーマ（再現性の根拠）

---

## 2. バージョニングの基本方針（SemVer）
### 2.1 0.0.0 フェーズ（レビュー段階）
現段階はレビュー段階であり、契約・ドキュメントの version は 0.0.0 を用いる。
この期間は破壊的変更が起こりうるため、公開時点で「安定 API ではない」ことを明示する。

### 2.2 SemVer の扱い
以下は契約の互換性を分類するための区分です。公開 NuGet パッケージの採番は[開発ガイドラインのバージョニング規則](../guidelines/AIKERNEL_DEVELOPMENT_GUIDELINES-jp.md)に従います。

- **Major**：破壊的変更（Breaking Change）
- **Minor**：後方互換な追加（新機能の追加）
- **Patch**：バグ修正、コメント修正、ドキュメント修正など（互換性に影響しない）

---

## 3. 破壊的変更（Breaking Change）の定義
以下は破壊的変更として扱う：
- Interface のメソッド/プロパティの削除、シグネチャ変更
- 既存 public interface への member 追加
- DTO/Enum の削除、意味の変更、互換性を壊す変更
- Schema の必須項目追加（互換性を壊す）

原則：
- 破壊的変更は Issue/ADR とセットで理由・影響範囲・移行方針を残す。

---

## 4. 後方互換な変更（Non-breaking）のルール
以下は原則として後方互換な変更とみなす：
- DTO への **任意（optional）**フィールド追加
- Enum への値追加（ただし既存値の意味を変えない）
- 既存 API の横に新しい semantic interface を追加すること

注意：
- additive feature のために既存 public interface を直接変更してはならない。opt-in semantic interface を横追加し、継承・合成関係は operations docs に記載する。
- Interface 追加は実装側に影響するため、互換性影響を必ず明記する。
- 新規 domain enum は `Unknown = 0` を持ち、未知値は fail-closed に扱う。
- public contract XML documentation は inline `JA:` または `docs.en.xml` / `docs.ja.xml` ペア include によるバイリンガル形式とする。
- 互換 facade は、contract の新しい所有 package と禁止される依存方向を明記する。v0.0.3 の一時的な `AIKernel.Vfs` facade は v0.0.4 で削除され、利用側は `AIKernel.Abstractions` を直接参照する。
- v0.0.4 の `IKernelContextExecutor` / `IChatTurnVerificationResult` / `IChatTurnSemanticHasher` のような破壊的な interface 改名は、package 公開前に migration guide へ必ず記載する。
- v0.0.5 のように contract package から DTO、enum、例外実装を削除する contract-surface purity cleanup は破壊的変更として扱い、型の置換表を明示する。

---

## 5. 非推奨（Deprecation）ポリシー
- 破壊的変更の前に、可能なら非推奨（Obsolete）期間を設ける
- ドキュメントとコメントで代替手段を提示する
- 非推奨から削除までの移行は `MIGRATION_GUIDE`（operations）に集約する（作成予定）。

---

## 6. 契約の分類と責務（混在防止）
AIKernel は情報カテゴリ分離・コンテキスト隔離を思想の中心に置くため、契約も混在させない。
- 推論用（Orchestration）と表現用（Expression）と素材（Material）を同一契約に混ぜない
- 実装依存（例外スロー、特定アルゴリズム）を契約に混ぜない（実装側へ）
- `AIKernel.Abstractions` と `AIKernel.Contracts` は interface-only とする。DTO は `AIKernel.Dtos`、共有 enum primitive は `AIKernel.Enums`、runtime exception / result/failure adapter は `AIKernel.Core` や `AIKernel.Common` などの実装 package に置く。

---

## 7. リリース時に明示すべき情報（契約メタデータ）
各リリースで明示する：
- Contract version（SemVer）
- Breaking / Non-breaking の区分
- 影響範囲（どの Interface / DTO / Enum が変わったか）
- 移行の要点（運用側ドキュメントへリンク）

---

## 8. 関連ドキュメント
- `./DESIGN_INTENT-jp.md`
- `ARCHITECTURE_DECISIONS-jp.md`
- `EXTENSION_POINTS-jp.md`
- `../architecture/index-jp.md`
- `../guidelines/DOCUMENTATION_GUIDELINES-jp.md`
- `../operations/INTERFACE_EXTENSION_NAMING-v0.1.1.1-jp.md`
- `../operations/ENUM_HANDLING_POLICY-v0.1.1.1-jp.md`
- `../operations/XML_DOCUMENTATION_POLICY-v0.1.3-jp.md`
---

# 変更履歴
- v0.0.0 / v0.0.0.0: 初期ドラフト
- v0.0.1 (2026-05-06): ドキュメント規約に基づくバージョン更新
- v0.0.4 (2026-06-04): 曖昧な interface 改名と contract 抽出 release に関する方針を追加
- v0.0.5 (2026-06-05): interface-only package のための contract-surface purity cleanup 方針を追加
- v0.1.0 (2026-06-08): MemoryRegion、Control、routing、DynamicSLM、HATL、Capability contract の prototype validation contract ABI baseline を明示
- v0.1.1.1 (2026-06-14): additive semantic interface、fail-closed enum、バイリンガル XML documentation の互換性ルールを追加
