# AIKernel 0.4.0 パッケージ導入・マウント機構 第1段・第2段

2026-12-04。契約の承認資料。[実装指示書](https://drive.google.com/file/d/1ucAm1Jz8jKJZJYWwNAZkRp57QObhAJnf/view)

## 確認できたもの

### 第1段の棚卸し

NuGet.orgの配布アーカイブを取得し、.NET 10のDLL、同梱APIドキュメント、対象フレームワークと依存制約を照合した。比較に使ったソースは [AIKernel.NET `983f186`](https://github.com/AIKernel-NET/AIKernel.NET/tree/983f186c45f354fd6f6e67030699af17916feb78)、[Core `d3252c4`](https://github.com/AIKernel-NET/AIKernel.Core/tree/d3252c41089a8e73240974473f8887796cacefea)、[Tools `c9c9fef`](https://github.com/AIKernel-NET/AIKernel.Tools/tree/c9c9fefae504853c473fda69c0b29168861e4d61)、[Monolith `f36a97f`](https://github.com/AIKernel-NET/AIKernel.Monolith/tree/f36a97f9e97bfab48134f980d9a73d69305f9902)。

| 設計 | 0.3.xまたは現行ソースで確認した基盤 | 不足要素と実装先の案 |
| --- | --- | --- |
| 1. カタログ | CLIは既知のProviderをローカルのソース・ビルド成果物から探し、Providerマニフェストを配置する。 | 製品ごとのJSONカタログ、版と依存の宣言、検証済みカタログの出力を新設する。契約は `AIKernel.Contracts.PackageManagement`、読取・検証はCoreのパッケージ管理機能。 |
| 2. リポジトリ登録 | Monolithに設定ファイルを読み込む仕組みがある。 | 運用者が指定したVFS領域に追加・一覧・削除を永続化する。CLI操作はTools。Monolithのホスト構成が設定ファイルの正本を管理する。 |
| 3. 導入コマンド | NuGet配布の `aik install --help` は `aik install provider <name>` を表示。`aik install Example.Product:last` は対象不明として終了した。 | Toolsで名前と版を入力として解釈し、Coreの解決・導入を呼ぶ。既存のProvider操作は維持する。 |
| 4. 製品と付属ツール | NuGetの個別IDを持つパッケージを利用できる。たとえばDenseModelsはHostingとKernelを厳密な版で参照する。 | 製品IDの階層は命名規則で表し、導入関係は明示された依存だけで決める。親IDや同名の別フィードへの暗黙の依存を設けない。 |
| 5. 取得元と依存解決 | NuGetとPyPIにはそれぞれ公開版がある。既存CLIには三つの取得元にまたがる製品の依存解決がない。 | Provider側の取得アダプターを `IPackageSource` に接続し、Coreの共通リゾルバーで依存順を決める。NuGetとPyPIの版順序・互換条件は各取得元の規則を使う。 |
| 6. 共有キャッシュ | DenseModelsのキャッシュ設定は推論時のモデル重みを対象にする。 | Coreで共有キャッシュを内容SHA-256で管理する。導入記録が依存関係と来歴を保持し、キャッシュを再取得できるようにする。 |
| 7. VFS領域 | `IVfsProvider.OpenSessionAsync`、`IVfsSessionHandle` と読取・書込等の能力型を再利用できる。CoreとProviders.Standardにローカル実装がある。Monolithの旧 `MountTable` は設定・モデル・VFS・Capabilityのルートの対応を表示する。 | Monolithが起動引数で決まるパッケージ管理ルートを開き、CoreがVFS上のレジストリ、キャッシュ、導入記録、論理マウント表を管理する。 |
| 8. 導入・マウント | モデルには `DenseModelCatalog.Open/GetSession` がある。Capabilityは登録・解決・呼出契約と、Coreのメモリ登録・未配線時の拒否がある。旧Monolithには外部Capabilityの探索・バインド実装がある。現行Preview設定は `EnabledCapabilities` が空のときだけ受理する。 | 依存確認とSHA-256を経た導入、VFSへの読取専用マウント、Capabilityの登録・検証・有効化を順に行う。逆順の解除も可能にする。ライフサイクルは契約を新設し、実行時の公開は既存のレジストリとインボーカーにつなぐ。 |
| 9. 操作体系 | 既存の `aik monolith config` は設定を扱う入口となる。 | リポジトリ管理とinstall・mount・unmount・removeをToolsに配置する。設定と操作はそれぞれ設定ファイルとVFSの記録に反映する。 |
| 10. 完全性と来歴 | CoreにはProviderマニフェストとアセンブリの信頼済みダイジェストを扱う仕組みがある。NuGetの調査対象版が公表するパッケージハッシュはSHA-512。PyPIの調査対象wheelにはSHA-256がある。 | 取得前に信頼ポリシーに合う期待SHA-256を解決し、一致した内容だけを受理する。NuGetで期待SHA-256が得られない場合は、運用者が承認した固定マニフェストを使う案。欠落は拒否とする。 |
| 11. 版系列 | MonolithのPreviewソースは `1.0.0-preview.1` を指定している。MonolithのGitHub Releasesは0件で、NuGet.orgの `AIKernel.Monolith` の公開パッケージは確認できなかった。 | 新規共有契約の候補版を0.4.0とする。本体の版は第3段で0.0.0からの体系に合わせる案を確認する。既存パッケージは第3段で機能を拡張するものを0.4.0候補とし、依存の厳密な固定範囲を再検証する。 |
| 12. Capability優先 | Studioの全30操作は既存のHTTP・MCPの受付契約を使える設計。操作結果の主担当はCapabilityが20本。 | 汎用のライフサイクル契約を先に抽出し、シーン操作・演出・一時制御を任意の共有契約に置く。製品固有の状態合成と操作語彙はStudioが所有する。 |

配布版の照合先。[Abstractions 0.3.0](https://www.nuget.org/packages/AIKernel.Abstractions/0.3.0) · [Abstractions 0.3.0.1](https://www.nuget.org/packages/AIKernel.Abstractions/0.3.0.1) · [Dtos](https://www.nuget.org/packages/AIKernel.Dtos/0.3.0.1) · [Core](https://www.nuget.org/packages/AIKernel.Core/0.3.0.1) · [Kernel](https://www.nuget.org/packages/AIKernel.Kernel/0.3.0.1) · [Hosting](https://www.nuget.org/packages/AIKernel.Hosting/0.3.1.1) · [DenseModels](https://www.nuget.org/packages/AIKernel.Hosting.DenseModels/0.3.1) · [Tools.CLI](https://www.nuget.org/packages/AIKernel.Tools.CLI/0.3.0.1) · [Providers.Distributed](https://www.nuget.org/packages/AIKernel.Providers.Distributed/0.3.1.1) · [Providers.Standard](https://www.nuget.org/packages/AIKernel.Providers.Standard/0.3.0.1) · [NuGet API](https://learn.microsoft.com/en-us/nuget/api/registration-base-url-resource) · [PyPI 0.3.0.1](https://pypi.org/project/aikernel-net/0.3.0.1/)

### Studioから抽出する境界

現行devの対応表をコミット固定で照合した。全操作の受付と認証は `IApiEndpointProvider`、`IMcpToolProvider`、`IRequestTokenValidator`、実装の発見は `IProviderRegistry`／`IProviderCapabilitySource` と既存のCapability登録・呼出を使う。Cosmosの `ISceneService` と画像編集Providerはシーン制御の契約を持たない。[Studio対応表](https://github.com/egumaru/TheoriaCast/blob/b5863348882ad0781b1fe42465f2de044342706a/docs/studio/aikernel-mapping.md)

| MCP操作 | 対応表の分類 | 採用する責務 |
| --- | --- | --- |
| `model_catalog` | 2 | 素材Providerの一覧。空と取得失敗を区別。 |
| `model_files` | 2 | 素材Providerのファイル観測。現行版を照合できる情報を返す。 |
| `renderer_status` | 2 | 描画観測Providerの状態。適用版、鮮度、未接続。 |
| `model_import` | 3 | シーンへの素材登録。新しいモデルIDを持つ。 |
| `model_rename` | 3 | 同じモデルIDで表示名を更新。 |
| `model_remove` | 3 | 参照・制御中の状態を確認して削除。 |
| `model_reload` | 3 | ID、姿勢、参照を維持して素材を再読込。 |
| `model_compare` | 3 | 同じ登録契約で別のインスタンスIDを発行。比較UIは製品側。 |
| `scene_command` | 3 | スキーマと版で検証された状態変更。製品語彙の解釈はStudio。 |
| `preset_save` | 3 | 保存済みシーンと永続入力割当を定義に保持。 |
| `script_register` | 3 | 検証可能な手順列を登録。 |
| `action_list` | 3 | 保存定義を列挙。 |
| `action_play` | 3 | 指定版の単一再生と置換条件。 |
| `action_stop` | 3 | 後続書込を止め、到達した姿勢を保持。 |
| `playback_get` | 3 | 手順と反復、完了・停止・失敗を照会。 |
| `action_delete` | 3 | 登録定義を削除。進行中の版を保持。 |
| `performance_begin` | 3 | モデル版を確認し、一時制御を開始。 |
| `performance_renew` | 3 | 所有中の有効な制御を延長。 |
| `performance_release` | 3 | 所有中のチャネルを解放。 |
| `face_frame` | 3 | 表情チャネルのフレームを許可された版に適用。 |
| `face_renew` | 3 | 値を適用し直さず期限を延長。 |
| `mouth_frame` | 3 | 口チャネルのフレームを許可された版に適用。 |
| `mouth_release` | 3 | 自分の口チャネルだけを解放。 |
| `model_latest` | 4 | Studio。役割・衣装・優先順位による素材選択。 |
| `model_load_latest` | 4 | Studio。選択後に共有の登録・再読込を使用。 |
| `models_load_latest` | 4 | Studio。既定の組合せ、復元、一括ロード。 |
| `motion_list` | 4 | Studio。同梱モーションの語彙と尺。 |
| `motion_play` | 4 | Studio。製品モーションを共有の手順に変換。 |
| `scene_get` | 4 | Studio。シーン・観測・再生・進行を合成する応答。 |
| `command_list` | 4 | Studio。製品操作の語彙や制約の案内。 |

分類2の進行キューは30ツールとは別に記載されている。承認の文脈、配達済み発話数、再送判断が現在はStudioの進行台帳に結びつくため、別の利用例が確認できるまでは製品側に置く案とした。素材の探索と描画報告は製品ロジックから独立したProvider契約にした。起動・認証情報の運用、旧JSONの移行、ETag付きの条件付きHTTP、演出の採否、描画・配信の運用はStudioの責務とする。既存HTTP契約に汎用ヘッダーを追加する変更は、この着手範囲では必要ない。

### 第2段の契約一覧

| AIKernel.NETの候補パッケージ | インタフェース | 入力、出力、拒否条件と来歴 |
| --- | --- | --- |
| `AIKernel.Contracts.CapabilityLifecycle` | `ICapabilityLifecycle` | マウント済みの宣言を登録し、ROMと実行成果物を検証し、有効化。登録ID・検証ID・有効化ID、ポリシー改訂、時刻、ROMと実装のSHA-256を保持する。未検証、期限切れ、マウントやポリシーの不一致は拒否。無効化して呼出を解消した後に登録を削除できる。 |
| `AIKernel.Contracts.PackageManagement` | `IPackageRepositoryRegistry` | 登録IDとカタログURLの追加・一覧・削除。既存導入の来歴は保持。 |
| 同上 | `IProductPackageCatalogReader` | 登録済みリポジトリから検証済みカタログを返す。未知のスキーマ、重複ID・版、取得元のない依存を拒否。カタログ版と読み取ったバイト列のSHA-256を記録。 |
| 同上 | `IPackageSource` | 対象ランタイムに適合する、取得元と版を確定できる候補・依存・ダイジェストを返し、成果物をストリームとして取得。 |
| 同上 | `IPackageDependencyResolver` | 要求したID、版、対象実行環境から先に必要な依存を並べた確定計画を返す。解決不能、同名の曖昧さ、範囲の矛盾・循環を拒否。 |
| 同上 | `ISharedPackageCache` | SHA-256と宣言サイズを照合し、検証済みの共有データを取得。署名判断とは独立して欠落や不一致を拒否。 |
| 同上 | `IPackageInstaller` | 確定計画を再検証して導入を一括記録。取得元・カタログ版・成果物・選択版と依存の導入IDを保持。利用中の導入を削除しない。 |
| 同上 | `IPackageMountTable` | 導入IDを検証して読取専用の論理VFSパスにマウント、一覧、アンマウント。マウントID・導入ID・時刻を記録。Capability、依存マウント、VFSの利用中は解除を拒否。 |
| `AIKernel.Contracts.SceneControl` | `ISceneAssetCatalogProvider` | 許可された探索元の一覧と素材観測。素材ID、版、ファイルの状態を返し、取得失敗や不正な素材を返答上で区別。 |
| 同上 | `ISceneRendererStatusProvider` | 許可された接続から実際に適用したシーン・素材版、対応チャネル、診断コードを受理して照会。受信時刻と観測時刻、未報告・新鮮・古い報告を区別。 |
| 同上 | `ISceneControlCapability` | シーン読取、値の一括変更、追加・改名・再読込・削除。期待版、素材版、入力スキーマを確認し、保存した状態を返す。 |
| 同上 | `ISceneActionCapability` | スナップショット・宣言的手順を保存／一覧／削除し、指定した版を再生・停止・観測。再生中に定義を置き換えない。 |
| 同上 | `IScenePerformanceCapability` | 対象モデルと素材版、所有者、チャネル、期限を束縛したリースの開始・適用・延長・解放。版不一致、失効、権限の不一致を拒否する。 |

三つの契約プロジェクトを.NET 10ソリューションに追加した。Capability LifecycleはPackage Managementのマウント受領記録と、公開済みの `AIKernel.Dtos 0.3.0.1` の `CapabilityModuleDescriptor` を再利用する。初回のコンパイル対象を明示するため、この参照は第2段候補では固定した。第3段でDtosの参照を0.4.0系に上げる場合は公開API互換性とパッケージ依存を照合する。Package ManagementとScene Controlは個別に参照できる。

#### JSONと状態遷移の境界

- 製品カタログの文書項目は `schemaVersion`、`catalogVersion`、`packages`。各 `packages[]` は `id` と `versions`、各 `versions[]` は `version`、`dependencies`、`artifact`。依存は `id`、取得元の `kind` と `id`、版条件の種類と値を持つ。成果物は `url`、`sha256`、`format`、任意の `sizeBytes`。受理後のDTOには、運用者が登録したURLとカタログ自体のSHA-256も載せる。依存の元は `productCatalog`／`nuget`／`pypi`。各依存は対応するソースの版規則を使用する。
- 許可済みの取得元から決めた依存計画の全成果物を確認して導入を記録する。導入済みの依存と利用可能なマウントを確認して初めて読取専用の論理名を開く。導入しただけでは名前空間や呼出先に露出しない。キャッシュの共有キーはSHA-256で、導入の同一性には取得元・版・成果物・選択した依存も含める。
- 登録と検証では外部のCapabilityコードを実行しない。有効化時に、同じマウントと検証記録、実行成果物、現行ポリシーを再照合し、既存のインボーカーに結び付ける。記録の識別子だけを提示しても実行権限は得られない。呼出完了を待って無効化し、依存と利用中ハンドルがなければアンマウント・削除できる。
- 期待SHA-256は取得する成果物の外から与える。製品カタログ、準拠するフィードのメタデータ、承認済み固定マニフェストを区別し、出所を導入記録に含める。ダウンロードしたバイト列から初めて得たハッシュを期待値には使わない。署名による発行者認証は別の判断とする。
- 処理中の状態は利用者に公開しない。失敗やコミット前の取消で新規導入・マウント・有効化の記録を残さない。途中で確認済みとなったキャッシュのバイト列は再利用できる。

## 未確認・未検証のもの

第3段のCore・Provider・Monolith・aikの接続、JSONパーサー、アーカイブの展開と閲覧、Studioへの配線は実装前。第4段のWindows x64ゲートは次のとおり。

1. 製品カタログ、NuGet、PyPIを含む依存グラフを使い、リポジトリの追加から共有キャッシュ、導入、VFSでの読取、解除・削除までを確認する。二つの製品で同じ依存を共有し、導入前後のディスク配置と再取得回数で共有動作を確認する。
2. 異なるSHA-256、期待値欠落、ソース衝突、依存矛盾・循環、無効カタログ、キャンセル、不正なアーカイブ・論理パスを拒否する。再起動後も導入・記録が正しく復元され、途中失敗を成功として可視化しないことを確かめる。
3. 取得元・カタログ版・成果物・依存を記録から辿り、マウント失効、実行成果物差替え、呼出中の解除が想定どおり拒否されることを確認する。
4. 既存Monolithの起動と設定、CLIのProvider導入、HTTP／MCPと旧Capability呼出を回帰確認する。Studioは受け入れ時に全30本の操作名・入力、旧プロファイル復元、保存して復元した状態、再生停止・一時制御の失効を照合する。

## 著者判断が必要なもの

- 第2段の契約一覧と配置の承認。Studioは素材・描画・シーン・演出・一時制御を共有し、進行キューは当面Studio側で持つ案。設定ファイル、VFSのルートとマウント名前空間の具体名は実装前に確認する。
- 名前だけで複数の登録済みカタログに一致する場合は拒否し、明示した取得元で解決する案。登録順による優先は設けない。`last` は安定版の最新とし、プレリリース版は具体的な版の指定で扱う案。
- NuGetで期待SHA-256を取得できない場合に、運用者承認の固定マニフェストを使う案。カタログ・成果物署名の採否、0.4.0の公開時期と形、Monolith本体の版系列をAIKernelとそろえる時期は別途決定する。
