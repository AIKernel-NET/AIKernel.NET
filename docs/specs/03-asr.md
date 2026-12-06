# 03 ASR（音声文字起こし）Provider 仕様

作成： 2026-11-23（0.4.0 ローカル候補。2026-12-06 に A-02／A-03／A-04 を確定）
前提： `00-common-foundation.md`
根拠： ABI 設計メモ §3（バッチ＋ストリーミング／VAD／チャンク単位のトークン出力フック）、確定版指示書 フェーズ4（日英 WAV、区間ごとの開始・終了時刻とテキスト、whisper.cpp による CPU 実装、入力上限とキャンセルの検証）

---

## 1. 概要と位置づけ

### 1.1 何のための Provider か
音声を文字に変換する。
- **バッチ変換**： 音声ファイル1本 → 全文テキスト＋区間（Segment）ごとの開始時刻・終了時刻・テキスト
- **ストリーミング**： 音声を小分けに受け取りながら、途中結果・確定区間・発話区間（VAD）の通知を逐次返す（Voice Agent Pipeline を見据えた先行投資）

### 1.2 位置づけ
- 確定版指示書のフェーズ4（ローカル音声文字起こし Provider）と同一対象。ABI 設計メモにより、ストリーミング／VAD の先行投資が加わった
- 既存 TTS Provider（`AIKernel.Providers.Tts` 0.1.4、NuGet 公開済み）と対になる。録音の文字起こしから読み上げまで同じ SDK で扱える
- 字幕編集やワークフローは利用側（TheoriaCast 等）に置く。本 Provider は字幕形式（SRT 等）への変換を行わない
- 最初の実装は `whisper.cpp` を使う CPU 実装（確定版指示書）

### 1.3 利用側の想定
- TheoriaCast の素材（録音）の文字起こし → 字幕編集（利用側）
- 将来の Voice Agent Pipeline（マイク入力 → 逐次文字起こし → 応答 → TTS）

### 1.4 既存契約との関係
AIKernel.NET には `IAudioProvider`（`CaptureAudioAsync(AisthesisRequest)` → `AisthesisSnapshot`、「行動を決定せず聴覚的意味材料を感覚スナップショットとして取得」）がある。ASR をこの Aisthesis 系に接続するか、独立した Provider 種別とするかは未決（A-01）。本書は独立した種別として記述する。

---

## 2. ABI 定義

### 2.1 音声入力

```csharp
namespace AIKernel.Dtos.Providers.SpeechRecognition;

/// バッチ変換の入力。
public abstract record AudioSource
{
    private protected AudioSource() { }

    /// メモリ上の音声ファイル。MediaType は "audio/wav" 等。
    public sealed record Bytes(ReadOnlyMemory<byte> Data, string MediaType) : AudioSource;

    /// ストリーム（大きなファイル向け）。Provider は読み終えても Dispose しない（所有は呼び出し側）。
    public sealed record FromStream(Stream Content, string MediaType) : AudioSource;
}

/// ストリーミング入力の PCM 形式。Provider が受け付ける形式は Descriptor で申告する。
public sealed record PcmFormat
{
    public required int SampleRate { get; init; }
    public required int Channels { get; init; }
    /// "s16le", "f32le" 等。
    public required string SampleFormat { get; init; }
}

/// ストリーミング入力の1チャンク。
public sealed record AudioChunk
{
    /// PcmFormat に従う生データ。
    public required ReadOnlyMemory<byte> Data { get; init; }
}
```

### 2.2 バッチ変換

```csharp
namespace AIKernel.Dtos.Providers.SpeechRecognition;

public sealed record TranscriptionRequest
{
    public required AudioSource Audio { get; init; }

    /// 使用するモデル。null は Provider の既定モデル。
    public string? ModelId { get; init; }

    /// BCP 47 の言語タグ（"ja", "en" 等）。null は言語自動判定（非対応なら A-05）。
    public string? Language { get; init; }

    /// タイムスタンプの粒度。null は Segment。
    public TimestampGranularity? Timestamps { get; init; }

    /// 発話区間検出の使い方（§2.4）。null は Provider 既定。
    public VadMode? Vad { get; init; }

    /// External VAD の場合に、利用側（または VAD Provider）が検出した発話区間を渡す。
    public IReadOnlyList<SpeechRegion>? SpeechRegions { get; init; }
}

public enum TimestampGranularity
{
    /// タイムスタンプを返さない（全文テキストのみ）。
    None,
    /// 区間ごと（フェーズ4の必須要件）。
    Segment,
    /// 単語（トークン）ごと。申告時のみ。
    Word
}

public sealed record TranscriptionWord
{
    public required string Text { get; init; }
    public required TimeSpan Start { get; init; }
    public required TimeSpan End { get; init; }
}

public sealed record TranscriptionSegment
{
    /// 0 起点の連番。
    public required int Index { get; init; }
    /// 音声先頭からの時刻。Start < End、Segment 間で Start は単調非減少。
    public required TimeSpan Start { get; init; }
    public required TimeSpan End { get; init; }
    public required string Text { get; init; }
    /// Timestamps=Word のときのみ非 null。
    public IReadOnlyList<TranscriptionWord>? Words { get; init; }
}

public sealed record TranscriptionResult
{
    public required string ProviderId { get; init; }
    public required string ModelId { get; init; }
    /// 実際に使った言語（指定または判定結果）。判定できない場合は null。
    public string? Language { get; init; }
    /// 入力音声の長さ。
    public required TimeSpan Duration { get; init; }
    /// Segments の Text を連結した全文（連結規則は A-07）。
    public required string Text { get; init; }
    /// Timestamps=None のときは空。
    public required IReadOnlyList<TranscriptionSegment> Segments { get; init; }
}
```

### 2.3 ストリーミング（チャンク単位のトークン出力フック）

チャンク単位のトークン出力フックは、.NET の非同期列挙（`IAsyncEnumerable<T>`）で表す。利用側は `await foreach` で途中結果を逐次受け取る。イベントは音声の順序で列挙し、列挙の中止とキャンセルを実行側へ伝播する。

```csharp
namespace AIKernel.Dtos.Providers.SpeechRecognition;

public sealed record StreamingTranscriptionOptions
{
    public string? ModelId { get; init; }
    public string? Language { get; init; }
    /// 入力チャンクの形式。Descriptor の AcceptedPcmFormats のいずれか。
    public required PcmFormat Format { get; init; }
    public VadMode? Vad { get; init; }
    /// 確定前の途中結果（Partial）を通知するか。null は Provider 既定。
    public bool? EmitPartials { get; init; }
}

/// ストリーミングで返すイベント。
public abstract record TranscriptionEvent
{
    private protected TranscriptionEvent() { }

    /// 入力ストリーム先頭からの時刻。
    public required TimeSpan Offset { get; init; }

    /// 確定前の途中結果（後続イベントで置き換わり得る）。チャンク単位のトークン出力フックに相当。
    public sealed record Partial(string Text) : TranscriptionEvent;

    /// 確定した区間。以後変更されない。
    public sealed record SegmentFinalized(TranscriptionSegment Segment) : TranscriptionEvent;

    /// VAD による発話開始・終了（Vad が Off 以外のとき）。
    public sealed record SpeechStarted : TranscriptionEvent;
    public sealed record SpeechEnded : TranscriptionEvent;

    /// 入力終了後、すべての区間を確定し終えたことを示す最後のイベント。
    public sealed record Completed(TimeSpan Duration) : TranscriptionEvent;
}
```

### 2.4 VAD（発話区間検出）連携

```csharp
namespace AIKernel.Dtos.Providers.SpeechRecognition;

public enum VadMode
{
    /// VAD を使わない（入力全体を発話として扱う）。
    Off,
    /// Provider（またはモデル）内蔵の VAD を使う。申告時のみ。
    BuiltIn,
    /// 外部で検出した発話区間（SpeechRegions）を使う。ストリームでは並行する非同期区間列を受け取る。未対応の実装は明示的に拒否する。
    External
}

public sealed record SpeechRegion(TimeSpan Start, TimeSpan End);
```

VAD は独立した `IVoiceActivityDetector` とする。`DetectAsync` は音声チャンク列と PCM 形式を受け、音声先頭を原点とする確定区間の非同期列を返す。ASR のバッチ契約では引き続き `SpeechRegions` を使う。ストリームで External が未実装の場合は入力列を読む前に `provider.unsupported_option` を返す。

### 2.5 インターフェース

```csharp
namespace AIKernel.Abstractions.Providers;

public interface ISpeechTranscriptionProvider
{
    Task<TranscriptionResult> TranscribeAsync(
        TranscriptionRequest request,
        CancellationToken cancellationToken = default);
}

public interface IStreamingSpeechTranscriptionProvider
{
    /// audio の列挙が終わると、残りを確定して Completed を返し、列挙を終える。
    IAsyncEnumerable<TranscriptionEvent> TranscribeStreamingAsync(
        IAsyncEnumerable<AudioChunk> audio,
        StreamingTranscriptionOptions options,
        IAsyncEnumerable<SpeechRegion>? speechRegions = null,
        CancellationToken cancellationToken = default);
}

/// 互換合成インターフェース。ストリーミングは別 capability として任意実装。
public interface ISpeechRecognitionProvider :
    IProvider,
    ISpeechTranscriptionProvider,
    IProviderCapabilityDescriptorSource
{
}
```

ストリーミング非対応の Provider は `IStreamingSpeechTranscriptionProvider` を**実装しない**（実装して即失敗する形にもしない）。Descriptor の `Modes` に `Streaming` を含めない。利用側は型判定と Descriptor の両方で判別できる。

---

## 3. Capability Descriptor への申告項目（ASR 固有）

```csharp
namespace AIKernel.Dtos.Providers.SpeechRecognition;

public sealed record SpeechRecognitionCapabilityExtension : ProviderCapabilityExtension
{
    /// 対応言語（BCP 47）。フェーズ4の初版は少なくとも "ja", "en"。
    public required IReadOnlyList<string> Languages { get; init; }

    /// 言語自動判定に対応するか。
    public required bool SupportsLanguageDetection { get; init; }

    /// 対応するタイムスタンプ粒度。Segment は必須。
    public required IReadOnlyList<TimestampGranularity> TimestampGranularities { get; init; }

    /// バッチ入力で受け付ける MediaType（初版は "audio/wav"）。
    public required IReadOnlyList<string> AcceptedMediaTypes { get; init; }

    /// ストリーミング入力で受け付ける PCM 形式。ストリーミング非対応なら空。
    public IReadOnlyList<PcmFormat> AcceptedPcmFormats { get; init; } = [];

    /// 対応する VAD モード。Off は必須。
    public required IReadOnlyList<VadMode> VadModes { get; init; }

    /// ストリーミングで Partial を出せるか。
    public bool SupportsPartials { get; init; }

    /// バッチ入力の最大長（音声の長さ）。null は申告なし。値は実装時の検証で決める（A-06）。
    public TimeSpan? MaxAudioDuration { get; init; }
}
```

共通 Descriptor（00 §2.2）側で申告する項目：
- `Kind = SpeechRecognition`
- `InputModalities = [Audio]`
- `Modes`： `Single`（バッチ変換）、ストリーミング対応なら `Streaming`
- `Limits`： `MaxRequestBytes`（バッチ入力のバイト上限）
- `Precisions`、`Memory`、`ExecutionTargets`（Cpu 必須）

Scheduler 向けの拡張機能名：

| 機能名 | 条件 |
|---|---|
| `asr.streaming` | ストリーミング呼び出し |
| `asr.timestamp.word` | `Timestamps = Word` |
| `asr.language_detection` | `Language = null` |
| `asr.vad.builtin` | `Vad = BuiltIn` |
| `asr.vad.external` | `Vad = External` |

**whisper.cpp や使用モデルのストリーミング可否・単語タイムスタンプ可否・内蔵 VAD の有無は本書で断定しない。** 実装時に確認した事実だけを申告する（A-08）。

---

## 4. リクエストで制御できる項目と既定値

| 項目 | 指定なし（null）のとき | 指定時の規則 |
|---|---|---|
| `ModelId` | Provider の既定モデル | 未登録なら `provider.model_not_registered` |
| `Language` | 言語自動判定 | `Languages` に無い言語は `asr.unsupported_language`。自動判定非対応で null の場合は A-05 |
| `Timestamps` | `Segment` | 申告していない粒度は `provider.unsupported_option` |
| `Vad` | Provider 既定（既定値は A-09） | 申告していないモードは `provider.unsupported_option` |
| `SpeechRegions` | なし | `Vad = External` のときのみ必須。それ以外で指定したら `provider.invalid_request`。区間が音声の長さを超える・逆順・重複は `provider.invalid_request` |
| `EmitPartials`（ストリーミング） | Provider 既定 | `SupportsPartials=false` で true は `provider.unsupported_option` |
| `Format`（ストリーミング） | 必須 | `AcceptedPcmFormats` に無い形式は `provider.unsupported_format` |

---

## 5. エラー仕様

00 §5 の共通規則に従う。

| 状況 | コード |
|---|---|
| モデル未登録 | `provider.model_not_registered` |
| 操作が未実装 | `provider.not_implemented` |
| WAV 以外など未対応の MediaType、未対応の PCM 形式 | `provider.unsupported_format` |
| 音声のデコード失敗（壊れたファイル、ヘッダー不整合） | `asr.decode_failed` |
| 対応していない言語 | `asr.unsupported_language` |
| 申告していない粒度・VAD モード・Partial | `provider.unsupported_option` |
| `MaxAudioDuration`／`MaxRequestBytes` 超過 | `provider.input_limit_exceeded` |
| `SpeechRegions` の不正、`Vad` と `SpeechRegions` の矛盾 | `provider.invalid_request` |
| 時刻の逆転・音声長超過など不正な出力 | `provider.invalid_output` |
| キャンセル | `OperationCanceledException` |

ストリーミング固有の規則：
- 入力上限（ストリーミング時の最大長は A-06）を超えた時点で、列挙を `ProviderOperationException`（`provider.input_limit_exceeded`）で終える。それまでに返した `SegmentFinalized` は有効
- キャンセル時は列挙を `OperationCanceledException` で終える。`Completed` は返さない（`Completed` の受信が「最後まで処理した」ことの唯一の証拠）
- 入力の列挙側で例外が起きた場合、その例外を内側に持つ `ProviderOperationException`（`provider.execution_failed`）で終える

禁止事項：
- 無音・認識不能の音声に対し、架空のテキストを返さない。発話が無い場合は「Segments が空・Text が空」の結果を**成功**として返す（これは失敗の代用ではなく正しい結果）。ただし、デコードやモデル実行が失敗した場合に空の結果を返すことは禁止
- ストリーミング非対応の Provider が、ストリーミング呼び出しを内部でバッファしてバッチ処理し、ストリーミング対応を装うことの可否は A-10（決まるまでは禁止）

---

## 6. 受け入れ条件（実機確認）

確定版指示書フェーズ4に基づき、実機で whisper.cpp の CPU 実装を使って確認する。

1. **日本語 WAV**： 日本語の発話を含む WAV を入力し、区間ごとの開始時刻・終了時刻・テキストが返る。テキストが発話内容を書き起こしている（評価方法は A-11）
2. **英語 WAV**： 英語でも 1 と同様
3. **時刻の妥当性**： 全区間で `Start < End`、`Start` が単調非減少、`End ≤ Duration`。`Duration` が入力の実際の長さと一致
4. **言語**： `Language` 指定時は結果の `Language` が一致する。自動判定を申告している場合は、日英それぞれで正しい言語が返る
5. **入力上限**： `MaxAudioDuration`／`MaxRequestBytes` を超える音声が `provider.input_limit_exceeded` で失敗する（上限値自体の決定は A-06）
6. **キャンセル**： 長い音声の変換中にキャンセルし、`OperationCanceledException` で終わる。whisper.cpp のネイティブ処理が中断され、プロセスが CPU を使い続けない（中断までの許容時間は A-12）
7. **異常系**： 未対応形式（WAV 以外）が `provider.unsupported_format`、壊れた WAV が `asr.decode_failed`、未登録モデルが `provider.model_not_registered` で失敗する
8. **無音**： 無音の WAV で、Segments が空の成功結果が返る（架空テキストが出ない）
9. **ストリーミング**（申告時のみ）： WAV をチャンクに分けて入力し、`SegmentFinalized` が逐次届き、最後に `Completed` が届く。確定区間の連結がバッチ変換の結果と同じ形（区間の数・時刻の整合）になる（内容の一致度は A-11）
10. **VAD**（申告時のみ）： 発話と無音を交互に含む音声で `SpeechStarted`／`SpeechEnded` が発話区間に対応して届く。`External` では渡した区間の外の音声から区間が生成されない
11. **CPU 保証**： GPU の無いノードで 1〜8 が通る（フェーズ4の初版は CPU 実装のみ）
12. **TTS との往復**（任意の確認）： `AIKernel.Providers.Tts` で生成した音声を本 Provider で文字起こしし、元の文と対応するテキストが返る

---

## 7. 未決事項（著者判断が必要）

| ID | 論点 | 補足 |
|---|---|---|
| A-01 | 既存 `IAudioProvider`（Aisthesis）との関係 | ASR を感覚スナップショット（`AisthesisSnapshot`）の生成源として接続するか、独立種別のままにするか |
| A-05 | 言語自動判定非対応のときの `Language = null` | 失敗にするか、Provider 既定言語で処理するか |
| A-06 | 入力上限の値 | バッチの最大音声長・最大バイト数、ストリーミングの最大継続時間。確定版指示書は「入力上限を検証する」とのみあり、値は無い。実測に基づいて決める |
| A-07 | 全文 `Text` の連結規則 | 日本語（区切りなし）と英語（空白区切り）で連結方法が違う。Provider が言語に応じて連結するか、利用側に任せるか |
| A-08 | whisper.cpp で初版に申告する機能 | ストリーミング・単語タイムスタンプ・内蔵 VAD・言語自動判定のうち、どれを初版で実装・申告するか（実装時に whisper.cpp の機能を確認したうえで） |
| A-09 | `Vad` の既定値 | Off か、BuiltIn 対応時は BuiltIn か |
| A-10 | ストリーミングの擬似実装 | バッファしてバッチ処理する形を「ストリーミング対応」として申告してよいか（Partial なし・遅延ありを明示すれば可、とするか） |
| A-11 | 文字起こし品質の判定 | 受け入れ条件 1・2・9 の「書き起こしている」をどう判定するか（目視確認、誤り率のしきい値等）。テスト用音声の用意 |
| A-12 | キャンセルの応答時間 | キャンセル要求から停止までの許容時間（資料に数値なし） |
| A-13 | 使用モデルとライセンス | whisper.cpp で使うモデル（サイズ）の選定と、配布時の `THIRD_PARTY_NOTICES` への記載内容 |
| A-14 | 話者分離・句読点 | 話者ラベル（ダイアライゼーション）を将来 Segment に持たせるか。句読点の有無を制御項目にするか。資料には記載がない |
| A-15 | Provider ID と パッケージ名 | `asr.local`／`stt.local` 等の命名、パッケージ名（TTS の `AIKernel.Providers.Tts` と対にするなら `AIKernel.Providers.Stt` 等） |

## 2026-12-06 確定事項

- A-02　独立した VAD Provider 契約を定義する。
- A-03　音声と外部区間は別々の非同期列とし、初版の External ストリーミングは明示的に拒否できる。
- A-04　逐次結果は `IAsyncEnumerable<TranscriptionEvent>` で返す。

