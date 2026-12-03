---
title: "手元の資料からナレッジDBを作り、出典を確かめて回答する"
lang: ja
description: "元のSafeTensorsからモデルを登録し、原文を索引化して、検索・再順位付け・回答・再構築を確認する。"
category: tutorials
source: "maintained-guide"
generated: false
updated: "2026-12-04"
---

# 手元の資料からナレッジDBを作り、出典を確かめて回答する

資料を一度登録しておくと、質問に近い原文を取り出し、その原文を根拠にローカルモデルで回答できます。この例は8件の短い日英の資料を使います。まず「フランスの首都」に該当する原文と出典IDを表示し、モデルを指定した実行ではその原文を使って回答します。[English](local-knowledge-db.md) · [実行コードとサンプル資料](../../samples/LocalRetrieval/)

## 1. モデルを登録する

.NET 10 SDK、Python 3.12、Gitを用意し、AIKernel.NET、AIKernel.Core、AIKernel.Providers の dev を同じ親ディレクトリに配置します。以下のコマンドはその親ディレクトリで実行します。新しい登録機能と索引はソースからビルドします。E5とランカーはサンプルが指定する公開パッケージを使います。

公式のモデル配布元で版を固定し、config.json、tokenizer.json、トークナイザーの設定、SafeTensorsの全シャード、分割モデルの索引を同じディレクトリに保存します。例のモデルは GPT-OSS 20B、版は `6cee5e81ee83917806bbde320786a8fb61efebee` です。[元の重み](https://huggingface.co/openai/gpt-oss-20b/tree/6cee5e81ee83917806bbde320786a8fb61efebee)

```powershell
git clone https://github.com/ggml-org/llama.cpp converter
git -C converter checkout f727eab9afb29fbf6a8a0f1aed30c369a1949bbc
py -3.12 -m venv .venv
.venv/Scripts/python -m pip install -r converter/requirements/requirements-convert_hf_to_gguf.txt
.venv/Scripts/python AIKernel.Core/tools/local-llm/register_snapshot.py models/gpt-oss-20b imports/gpt --converter converter --model-id openai/gpt-oss-20b --revision 6cee5e81ee83917806bbde320786a8fb61efebee
```

Linux・macOS で仮想環境を作るには `python3.12 -m venv .venv` を実行し、以後は `.venv/bin/python` を使います。

登録ツールがテンソルとシャードの対応を照合し、入力ファイルのSHA-256、変換器の版、生成した重みのSHA-256を `profile.json` に記録します。実行には同じフォルダーの `weights.gguf` を使います。変換には元データ・一時ファイル・出力を同時に置ける空き容量が必要です。推論は重みをSSDからCPUのRAMキャッシュへ読み込みます。サンプルのプロセス常駐量の設定は70億バイト、重みキャッシュは20億バイトです。

常駐予算と重みキャッシュはそれぞれ環境変数 `AIKERNEL_RAM_BYTES`、`AIKERNEL_WEIGHT_CACHE_BYTES` でバイト単位の正の整数に変更できます。大きな全結合モデルはキャッシュから追い出された層をトークンごとに読み直すため、小さな予算では実行時間が長くなります。

### 行列の定義を編集する

プロファイルには、元の各テンソルをどのアーキテクチャの役割に接続するかを記録します。次のコマンドで重みを変換する前に定義を出力できます。

```powershell
.venv/Scripts/python AIKernel.Core/tools/local-llm/register_snapshot.py models/gpt-oss-20b matrices.json --describe
```

各キーは元のテンソル名で、値に `role`（変換器がそのアーキテクチャで使うテンソル名）、`shape`（元の軸順と次元）、`dtype`（格納型）があります。標準名なら自動定義をそのまま使えます。互換モデルで名前だけが異なる場合は `role` を修正し、登録コマンドに `--definition matrices.json` を追加します。定義に書く形状は元テンソルの形状と一致する必要があります。形状・型・網羅性が実体と異なる場合や役割が重複する場合は登録で拒否します。演算グラフ自体が異なるモデルには、その演算とトークナイザーを実装する互換の `IModelRegistration` が必要です。

同じテンソルキーが、論理定義（役割・形状・型）と配置表（シャード名、ファイル先頭からのバイト位置、長さ）を結びます。シャードを組み直すと配置表は変わりますが、論理定義は再利用できます。推論時の常駐アドレスはKernelがページの読み込み時に解決します。

### モデルを替える

| 公式モデル | 元の版 | 元テンソル数 |
| --- | --- | ---: |
| openai/gpt-oss-20b | 6cee5e81ee83917806bbde320786a8fb61efebee | 459 |
| google/gemma-4-E2B-it | 4adf15748de9e1a0097b6274cee9c15836c41c37 | 2,011 |
| elyza/Llama-3-ELYZA-JP-8B | e6c316496ee7d9a11710c50229e8cb39b6b0a4a3 | 291 |

モデルを替える場合は、入力フォルダー、出力フォルダー、ID、版を表の組に合わせて変更します。Gemma 4のテキスト経路には、変換器の依存関係を導入した専用仮想環境で追加して `python -m pip install transformers==5.5.0` を実行します。4.57.6では公式トークナイザーの追加トークン設定を読む際に `'list' object has no attribute 'keys'` が発生しました。各プロファイルには元のマルチモーダル重みも記録しますが、ガイドが呼ぶのはテキスト生成です。例えばGPT-OSSの `model.layers.0.self_attn.q_proj.weight` は `BF16` の `[4096, 2880]` です。expertを持つ層には、これとは別の役割と軸があります。

登録時にツールが元のシャードと配置表を照合し、指定した役割名を変換器に渡します。推論時はHosting.DenseModelsが変換済みファイルのSHA-256を照合し、Kernelが演算グラフのテンソルを検査します。役割・配置表は元データへ遡るための記録です。登録後はプロファイルと重みを同じ管理者のもとに置き、対応を変更するときは元の定義から再登録します。

カスタムグラフはアーキテクチャ名をキーとする辞書に登録し、`DenseModelCatalog.Open(configuration, architectures, cancellationToken)` に渡します。

## 2. 資料と埋め込みモデルを登録し、コレクションを作る

サンプルの `corpus.json` は出典IDと原文、`recipe.json` は構築記録です。自分の資料を使う場合は、前後の意味を保てる単位に分割し、各断片に安定したIDを付けます。同じIDに異なる本文を割り当てるときは、構築記録も更新します。

E5は `intfloat/multilingual-e5-small` の版 `614241f622f53c4eeff9890bdc4f31cfecc418b3` の `onnx/model.onnx` と `onnx/tokenizer.json` を `models/e5/` に置きます。ランカーは下記の版の `onnx/model.onnx` とルートの `tokenizer.json` を `models/ranker/` に置きます。どちらも初期化時にファイルのハッシュを検証します。[E5](https://huggingface.co/intfloat/multilingual-e5-small/tree/614241f622f53c4eeff9890bdc4f31cfecc418b3/onnx) · [ランカー](https://huggingface.co/cross-encoder/mmarco-mMiniLMv2-L12-H384-v1/tree/1427fd652930e4ba29e8149678df786c240d8825)

```csharp
var model = new VectorModel("intfloat/multilingual-e5-small",
    "614241f622f53c4eeff9890bdc4f31cfecc418b3", 384);
var recipe = new VectorBuildRecipe(model, "One UTF-8 JSON value per chunk; passage/query prefixes; L2 normalization; FP32 ONNX; CPU threads=2; exact cosine; ordinal ID ties.",
    corpus.Select(p => VectorSource.FromText(p.Key, p.Value)).ToArray());
await LocalVectorCollection.BuildAsync(index, recipe, model, Read, Passage);
```

`Read` はIDから原文を読み、`Passage` は `EmbeddingPurpose.Document` で正規化したE5ベクトルを返します。構築記録は原文と一緒に保管します。索引には原文IDと量子化ベクトルを格納します。各ベクトルの絶対最大値を127で割った尺度で各成分を割り、最も近い整数へ丸めます。ちょうど中間なら偶数を選びます。検索はFP32の質問と量子化された各文書のコサイン類似度を全件計算します。小規模なローカルコレクション向けで、検索時間は件数と次元数の積に比例します。

## 3. 質問から原文を引き、その出典で回答する

```powershell
dotnet run --project AIKernel.NET/samples/LocalRetrieval -c Release -p:UseAIKernelContractSource=false -p:UseReleasedCore=true -- models/e5 models/ranker work/index "What is the capital of France?" imports/gpt/profile.json openai/gpt-oss-20b 6cee5e81ee83917806bbde320786a8fb61efebee
```

2つのMSBuild設定は依存関係に適用されます。`UseAIKernelContractSource=false` は Providers が公開版の契約を使う指定、`UseReleasedCore=true` は Kernel 内部が参照する基盤パッケージ `AIKernel.Core` の指定です。Kernel、Hosting.DenseModels、DocumentSearch 自体は隣接する dev ソースからビルドします。

初回に索引を生成します。次回は同じ構築記録で開きます。検索・再順位付けまでを試す場合は、最後の3引数を省略します。次の抜粋は実行コードと同じ手順です。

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

E5が質問用の接頭辞を付けます。各ヒットは原文IDから本文を引き直し、登録時のハッシュを照合します。ランカーは質問と各候補の本文を対にして採点します。返る `Index` は候補配列の0起点の位置です。サンプルはこの位置で原文と出典を復元し、上位2件をモデルへ渡します。

## 4. 再構築と品質を確かめる

`AIKERNEL_VERIFY_REBUILD=1` を環境変数に設定して同じコマンドを実行すると、原文と構築記録から別の索引を再計算します。サンプルは6問について、再構築前後の出典・スコア・原文の一致、FP32を基準にした上位3件の重なり、正解出典が1位に来た数を検査します。モデル名・版・次元が異なる要求、原文のハッシュが変わった要求は拒否されます。モデルを変えると各座標が表す意味も変わるため、既存の文書すべてを新しいモデルで再埋め込みします。

元の資料から意図的に索引を張り直すときは `AIKERNEL_REBUILD_INDEX=1` を指定します。構築中にエラーが発生すれば、直前に完成した索引を引き続き使えます。

## 仕組みを理解する

RAG（検索拡張生成）は検索と生成を組み合わせる設計です。資料、索引、質問に対する生成結果の寿命は異なります。正本は資料と構築記録です。ベクターDBはRDBMSの索引と同様に作り直せます。量子化した埋め込みを「内容から導いた索引キー」と見ると、ハッシュ索引との共通点が分かります。ハッシュ索引はキーの等値で候補を引きます。ここでのキーは近さで候補を集めるため、意味の違う文章も近くに来たり、正しい原文の順位が量子化で変わったりします。出典の同一性の照合には別途SHA-256を使います。

| 段階 | 品質を確かめる観点 |
| --- | --- |
| 分割 | 否定、適用条件、日付を対象から切り離すと、断片だけでは逆の意味に読める。 |
| 埋め込み | 言語、分野、質問・本文の用途に適したモデルを選び、代表質問で正解の順位を測る。 |
| 索引構築 | 出典、版、次元、構築条件を固定する。量子化誤差で近接した候補の順序が変わり得る。 |
| 検索 | 候補数が少なすぎると、後段で正解を取り戻せない。同点では出典IDで順序を固定する。 |
| 再順位付け | 生のスコアはモデル固有のロジット。確率として読まず、候補集合上の順位を検証する。 |
| 生成 | モデルは取得できた資料からも支持されない回答を作り得る。出典を提示し、根拠不足なら回答を保留する。 |

現在のランカー契約は順位・生スコア・元の位置と件数制限 `TopK` を提供します。候補分布を基に選別したい場合は、すべてのスコアを取得し、呼び出し側で実測した分布と目的に合わせて決めます。例えば平均より2標準偏差以上を選ぶ規則では、候補が少ないと1件も通らないことがあります。距離と関連度では「良い側」の向きも違います。

グラフとの組み合わせは将来の設計です。索引が関連する資料への入口を選び、グラフはその資料を起点に関係をたどります。ノードに原文と量子化した埋め込みを対応付け、辺に関係と埋め込み間の距離を保持すれば、同じノード集合で入口の検索と関係の展開ができます。辺の距離の分布から抽出範囲を決める案は、ランカーのスコア分布とは別に評価する必要があります。
