# Changelog

1llum1n4t1s.NAudio の fork 固有変更を記録します。形式は
[Keep a Changelog](https://keepachangelog.com/ja/1.1.0/)、versioning は
[Semantic Versioning](https://semver.org/lang/ja/) に準拠します。

本家 NAudio の変更履歴は [RELEASE_NOTES.md](RELEASE_NOTES.md) に残し、fork の NuGet package と
GitHub Release にはこの `CHANGELOG.md` を使用します。

## [Unreleased]

## [4.0.12] - 2026-12-13

### Changed

- upstream NAudio `main` の `0776b81a` までを取り込みました。
- `MixingSampleProvider` が `Read` のたびに入力一覧の配列を確保しないようにしました。
- `SmbPitchShifter` が窓関数を FFT 長ごとに一度だけ計算するようにし、`SmbPitchShiftingSampleProvider` はモノラルでは右チャンネル用のシフターを作らないようにしました。出力は変わりません。
- `Pcm32BitToSampleProvider` の変換をベクトル化しました。出力は変わりません。
- `OffsetSampleProvider` が短い読み飛ばしで 1 秒分の作業配列を確保しないようにしました。
- `NAudio.Sampler` の `WaveSampleLoader.TryLoad` が、読み込んだサンプルをブロック単位で追加するようにしました。
- ドキュメントサイトのトップページ、PR テンプレート、`docfx` の編集リンクを fork の情報に合わせました。
- 各 package の pack 時に、公開済みの版（`4.0.11`。`NAudio.MacOS` は `4.0.11-preview.12`）との API 互換性を検証するようにしました（`EnablePackageValidation`）。既存の公開 API を消す・変える変更は pack が失敗します。基準版は restore 時に nuget.org から取得します。
- `WasapiRecorder.CaptureAsync` は MMCSS に登録しなくなりました。MMCSS はスレッド単位の登録ですが、非同期イテレーターは `await` の後に別のスレッドで再開されうるため、登録したスレッドと解除するスレッドが一致しないことがありました。`StartRecording` と `DataAvailable` の専用スレッドの経路は従来どおり MMCSS に登録します。

### Fixed

- `AiffFileWriter.WriteSample` の 16 bit 出力が、-1.0〜1.0 の範囲外の値で符号が反転することがある問題を修正しました（`WaveFileWriter` と同じく範囲内に丸めます）。
- `DirectSoundOut.Stop` が、再生スレッドの起動直後などに内部ロックを 50 ms 以内に取れないとき、停止要求を失って再生が続くことがある問題を修正しました。
- `WasapiRecorder.CaptureAsync` の内部の `await` が呼び出し元の同期コンテキスト（UI スレッドなど）へ戻っていた問題を修正しました。
- `ResamplerDmoStream` のコンストラクターが形式検証などで失敗したとき、作成済みの DMO（COM オブジェクト）が解放されない問題を修正しました。
- `NAudio.MacOS` の `PropertyListenerHandle` で、リスナーの登録が失敗したとき、内部の辞書に handler が残り続ける問題を修正しました。
- `WasapiOut` / `WasapiPlayer` の `Dispose` が、停止済みでも再生スレッドの終了（`PlaybackStopped` ハンドラーを含む）を待たずに返ることがある問題を修正しました。(#970, #1521)
- `WaveOut` / `WaveOutWindow` の `Stop()` の後にバッファーが再びデバイスへ積まれ、破棄時の解放に失敗することがある問題を修正しました。(#1515, #1516)
- 形式ヒントなしの MP4 / FLAC ストリームを Media Foundation へ渡すとき、末尾付近の偶然の一致で `audio/mp3` と誤判定されることがある問題を修正しました（Ogg・MP4・FLAC を先に判定し、MP3 は最後に調べます）。
- `ResamplerDmoStream` を破棄しても、内部の DMO（COM オブジェクト）がガベージコレクションまで解放されない問題を修正しました。

## [4.0.11] - 2026-11-15

### Added

- 新しいpackage `1llum1n4t1s.NAudio.Nam` を追加し、Neural Amp Modeler（`.nam`）のギター・アンプ／ペダルのキャプチャをリアルタイムeffectとして使えるようにしました。(#1498)
- `CabinetEffect`、`PartitionedConvolver` / `ConvolutionReverbEffect` のゼロレイテンシーモード、`WdlResamplerQuality`、`BufferedWaveProvider` / `MixingSampleProvider` の `CompleteAdding` とunderrun・破棄量のカウンターを追加しました。(#1491, #1492, #1498)

### Changed

- upstream NAudio `main` の `174bb499` までを取り込みました。forkのpackage構成、.NET 11のtarget framework、`NAudio.Asio` の `net11.0-windows` は維持しています。
- **破壊的変更:** `WaveFormat.FromFormatChunk`（`WaveFileReader.WaveFormat` などWAVのfmtチャンクを読む箇所を含む）が、常に `WaveFormatExtraData` を返すのをやめ、`WaveFormatExtensible` / `AdpcmWaveFormat` / `Gsm610WaveFormat` / `Mp3WaveFormat` など最も適切な型を返すようにしました。`WaveFormatExtraData` へのキャストは `WaveFormatExtensible` のパターンマッチか `AsStandardWaveFormat()` に置き換えてください。(#1497)
- **破壊的変更:** SFZの `#include` と `sample=` で、絶対パスとUNC・ネットワークパスを拒否するようにしました。相対パスは引き続き使えます。(#1501)
- `WdlResamplingSampleProvider` の既定をsinc補間に変更しました。従来の出力が必要な場合は `WdlResamplerQuality.Linear` を指定してください。(#1491)
- `NAudio.Asio` をNative AOTに対応させました。公開APIは変わりません。(#1487)
- previewの `NAudio.MacOS` で、Extended Audio File Servicesのreader/writer設定を生成時だけ設定できる（`init`）形にしました。(#1500)

### Fixed

- 奇数長のSSNDチャンク末尾のパディングを持たないAIFFを読めるようにし、MPEG-2.5 MP3のXing/Infoヘッダーを読むようにしました。(#1506, #1507, #1508)
- 壊れたSoundFont・WAVのcue・MP3の入力でメモリーを大量に確保したり想定外の例外を投げたりする問題と、WASAPI・DMO・VST3・macOSのネイティブバッファーの範囲外アクセスを修正しました。(#1501, #1502)
- `WasapiCapture` の開始に失敗した後、再試行できるようにしました。(#1493)

## [4.0.10] - 2026-11-15

### Fixed

- `BroadcastExtension.FormatOriginationDate` / `FormatOriginationTime` が現在のカルチャの暦や時刻区切りを使い、タイ語などの環境でBWFの `bext` 日付・時刻が仕様外の文字列になる問題を修正しました。
- `NAudio.WinForms` の `Pot` / `VolumeSlider` / `PanSlider` / `VolumeMeter` / `WaveformPainter` が描画用のペン・ブラシ・`StringFormat` をGCのファイナライズまで解放しなかった問題を修正し、`WaveViewer.StartPosition` の変更で再描画されるようにしました。

## [4.0.9] - 2026-11-12

### Changed

- 全shipping package、sample、test、CIの最小target frameworkを.NET 11へ更新しました。.NET 10のプロジェクトからは利用できなくなります。
- `MidiFile.Export` と `MidiEventCollection.PrepareForExport` で使うトラック内の安定ソートの最悪計算量をO(n²)からO(n log n)にし、`WaveFileWriter` の24-bit・32-bit書込みでサンプルごとの割り当てをなくしました。出力内容は変わりません。

### Fixed

- 負号がASCIIの `-` でないカルチャで、SFZの負の `note_offset` / `octave_offset` が無視されて0になる問題を修正しました。
- WAVの `cue ` チャンクの件数フィールドが実際のエントリ数と食い違う、または短すぎる場合に、`ReadCueList` が例外を投げたり位置0の偽のcueを返したりする問題を修正しました。
- `AlsaIn` が回復不能なエラーで停止した後に、再び録音を開始できない問題と、`AlsaIn` / `AlsaOut` の `CurrentLatency` が `Dispose` と競合して閉じたハンドルを使う問題を修正しました。
- macOSの `CoreAudioRecorder` で、デバイスのストリーム構成変更後の再開失敗が `RecordingStopped` で通知されない問題と、タイムスタンプの片方が無効なときに `CurrentLatency` が異常な値を返す問題を修正しました。

## [4.0.8] - 2026-10-19

### Added

- `WaveFileWriter.WriteSample` で通常の32-bit整数PCMを書き込めるようにし、チャンク識別子の変換にSpanを受け取るAPIを追加しました。

### Changed

- upstream NAudio `main` の `94bce725` までを取り込み、nullable参照型、Span処理、WAV・macOSのバッファ処理を更新しました。forkのpackage構成と.NET 10対応は維持しています。

### Fixed

- `WasapiRecorder` の録音再開と初期化失敗後の停止状態、Media Foundationのシーク後のフレーム位置、WinMM MIDIのバッファ・ハンドル寿命を修正しました。(#1478, #1484, #1488, #1490)

## [4.0.7] - 2026-10-10

### Added

- macOSのreader設定に `AllowNonPowerOfTwoBitDepths`、writerに `CreateToURL` / `CreateToFilePath` / `CreateToStream` を追加し、従来のAPI名も引き続き利用できるようにしました。(#1447)

### Changed

- upstream NAudio `main` の `603d4d24` までを取り込み、AIFFの読み書き、MIDI処理とmacOSのtutorialを更新しました。(#1447, #1449, #1453, #1455)

### Fixed

- `DirectSoundOut` が不正な `WAVEFORMATEX` を渡して再生に失敗する問題を修正しました。(#1456)
- macOSの `ExtendedAudioFileServicesReader` の破棄後に `CurrentTime` / `TotalTime` がnative例外を起こす問題を修正し、`ObjectDisposedException` を返すようにしました。(#1451)

## [4.0.6] - 2026-09-20

### Changed

- NuGet パッケージに同梱する SBOM の生成基盤を最新の安定版へ更新しました。

## [4.0.5] - 2026-09-18

### Changed

- 利用者向けの公開APIと動作を維持したまま、内部依存関係を最新の安定版へ更新しました。

## [4.0.4] - 2026-09-12

### Added

- preview の `1llum1n4t1s.NAudio.MacOS` を追加し、Core Audio の再生・録音と Audio Toolbox のfile I/Oを利用できるようにしました。(#1398, #1438)
- `WaveProviderBase<T>` と `SampleProviderBase<T>` を追加し、arrayを返すproviderを実装しやすくしました。(#1440)
- `AudioClient` と `WasapiPlayer` に、deviceが返す実際のclosest format型を取得する`IsFormatSupportedWithClosestMatch`を追加しました。

### Changed

- NuGet パッケージとドキュメントサイトのアイコンを他のライブラリと共通のデザインに統一しました。
- upstream NAudio `main` の `05bf609c` までを取り込み、Windows interopのNative AOT対応とtutorialを更新しました。

### Fixed

- Xing/Info headerを持つMP3で`Mp3FileReaderBase`のseek位置がずれる問題を修正しました。(#1419)
- 負のWAV chunk sizeを拒否し、不正な入力でparserが終了しない問題を修正しました。(#1428)
- sourceの`Read`が例外を投げた後に`WasapiPlayer`が再利用不能になる問題を修正しました。(#1442)
- `WaveOut.CurrentLatency`の監視と破棄が競合すると、解放済みnative headerを参照する問題を修正しました。

## [4.0.3] - 2026-08-30

### Fixed

- `WaveFileWriter.WriteSample` が範囲外のfloatを16-bit整数PCMへ書くと符号反転する問題を修正しました。
- `OffsetSampleProvider` のTimeSpan指定が長時間音源でsample数をオーバーフローする問題を修正しました。
- `FadeInOutSampleProvider` の0ミリ秒未満のsample数になるfadeでNaNを出力する問題を修正しました。
- `WaveFileReader` が末尾の不完全なsample frameを返す問題を修正しました。

## [4.0.2] - 2026-08-28

### Fixed

- `AudioFileReader(Stream)` が WAVEFORMATEXTENSIBLE の PCM / IEEE float WAV を不要な ACM 変換へ渡す問題を修正しました。
- `AudioFileReader` の初期化失敗時に、内部で作成した reader とファイルハンドルを解放しない問題を修正しました。
- `WaveMixerStream32` で入力が Read 中に自身を削除すると列挙例外になり、最長入力の削除後に AutoStop 読み込みが範囲外になる問題を修正しました。
- `WaveMixerStream32` の最初の入力を並行追加した際に、異なる形式を同時に受け入れる競合を修正しました。
- `WaveFormat.MarshalFromPtr` が宣言された拡張データ長を越えて native memory を読み取る問題を修正しました。
- `WaveFormatConversionStream` が 2 GiB を超える音源の長さとシーク位置を 32 bit に切り詰める問題を修正しました。

## [4.0.1] - 2026-08-26

### Changed

- 全shipping package、sample、test、CIの最小target frameworkを.NET 10へ統一しました。

### Fixed

- `WasapiRecorder` の開始処理中に停止・破棄すると、capture threadが停止要求を
  `Capturing` で上書きして`Dispose` / `DisposeAsync`が完了しない競合を修正しました。
- `WaveIn` と旧 `WasapiCapture` の開始直後に停止・破棄すると停止要求が上書きされる競合を修正しました。
- `WasapiRecorder.CaptureAsync` の実行中に破棄するとWASAPI資源が早期解放される競合を修正しました。
- 32,767 byteを超えるWAV `fmt`拡張データで後続chunkを正しく読めない問題を修正しました。

## [4.0.0] - 2026-08-26

### Added

- NAudio 3 の source-generated COM interop 上に、1.x 互換の
  `WasapiCapture.CreateForProcessCaptureAsync(int, bool)` を再実装しました。
- `WasapiCapture.CreateForProcessCaptureAsync`、`AudioClient` の非同期 activation、
  `WasapiRecorderBuilder.BuildAsync`、`WasapiPlayerBuilder.BuildAsync` に
  `CancellationToken` overload を追加しました。
- Process Loopback mode、HRESULT fallback、キャンセル、無効 PID を検証する単体テストを追加しました。
- Native AOT smoke test に Process Loopback の activation と録音開始・停止を追加しました。
- 旧 fork の `WasapiCapture.CapturePacketReceived`、`TotalPacketCount`、`SilentPacketCount` と
  `WasapiCapturePacketEventArgs` を再実装しました。
- Native AOT smoke test に、日本語ファイル名を含むM4Aのencode・file decode・WAV出力を追加しました。
- `SoundFont(Stream, bool leaveOpen)` を追加し、呼び出し元が stream ownership を選べるようにしました。

### Changed

- fork を upstream NAudio `main` の commit
  `97cb1c886d762c6985c2a58335d0d62790f1b0ff`（3.0.2 development line）上へ再構築しました。
- 単一 package 構成を NAudio 3 の13 package 構成へ移行し、NuGet ID を
  `1llum1n4t1s.NAudio.*` に統一しました。assembly 名と `NAudio.*` namespace は維持します。
- 最小 TFM を .NET 9 とし、core / MIDI / sampler / file package を cross-platform 化した
  upstream 3 の構成を採用しました。
- Process Loopback の推奨 API を
  `WasapiRecorderBuilder.WithProcessLoopback(...).BuildAsync(...)` に変更しました。
- Process Loopback activation は STA thread と `SynchronizationContext` に依存しない
  source-generated COM 経路へ変更しました。
- release workflow の NuGet 認証を fork の `NUGET_API_KEY` repository secret に変更し、
  公式 NAudio package ID へ公開できない構成にしました。
- README を fork 利用者向けに全面刷新し、変更履歴の正本を `CHANGELOG.md` へ移しました。
- NuGet の直接依存を最新安定版へ更新し、`System.Numerics.Tensors` と
  `System.ComponentModel.Composition` を10系へ移行しました。
- GitHub Actions を Node.js 24 対応の `checkout` v7、`setup-dotnet` v6、
  `upload-artifact` v7、`upload-pages-artifact` v5、`deploy-pages` v5へ更新しました。
- NuGet と GitHub Actions を毎週監視する Dependabot 設定を追加しました。

### Fixed

- capture callback 内から `WasapiCapture` / `WasapiRecorder` を破棄したとき、worker thread が
  自分自身を待機する deadlock と、WASAPI buffer 解放前の native resource 破棄を防止しました。
- Standard MIDI File の SysEx event を VLQ length に従って読み書きし、`F7` continuation と
  終端されていない packet を保持できるようにしました。
- 128 bytes 未満の短い有効な MP3 で ID3v1 tag 探索が負の位置へ seek する問題を修正しました。
- filename から不正な AIFF を開いたとき、constructor の例外経路で file handle が leak する問題を
  修正しました。
- RF64 の `ds64` chunk の最小長、stream 境界、table 長を検証し、不正な長さによる過大確保を
  防止するとともに、宣言された data 長を実際に読み取れる stream 範囲へ制限しました。
- `AudioFileReader` が stream 入力の RF64/WAVE を Media Foundation ではなく
  `WaveFileReader` で開くようにしました。
- `Marshal.GetExceptionForHR(S_FALSE)` が `null` を返したとき activation Task が完了せず
  hang する問題を、常に `COMException` を返す共通変換で修正しました。
- activation のキャンセルと native callback が競合したとき、呼び出し元へ渡らない COM object が
  leak する問題を修正しました。
- activation 初期化または `AudioClient` constructor が失敗したときの COM ownership を明確化し、
  二重解放と解放漏れを防止しました。
- `ProcessLoopbackMode` の native 値を Windows SDK と同じ
  `IncludeTargetProcessTree = 0` / `ExcludeTargetProcessTree = 1` として回帰テストしました。
- `WasapiRecorder.CaptureAsync` が WASAPI buffer を `yield` 中も保持し、silent packet を欠落させる
  問題を修正しました。
- WASAPI 初期化失敗後に capture state が `Starting` のまま残る問題を修正しました。
- `WaveOut` / `WaveIn` の破棄・再初期化時に worker thread の終了を待たず、buffer や native handle と
  競合する問題を修正しました。
- WASAPI の停止通知ハンドラー内から `Dispose` したとき、capture / playback worker が自分自身を
  `Join` して deadlock する問題を修正しました。
- track 冒頭の不正な MIDI running status を、`NullReferenceException` ではなく `FormatException` として
  報告するようにしました。
- `WaveFileWriter.WriteSample` / `WriteSamples` でも通常 RIFF の 4 GiB 上限を一貫して検査するようにしました。
- `MixingSampleProvider` が形式不一致や `null` の入力を内部リストへ残す問題を修正しました。
  入力の `Read` と `MixerInputEnded` は source list の lock 外で実行し、callback からの自己削除による
  リスト破損と、別 thread からの入力追加が外部 `Read` の完了待ちになる問題も防止しました。
- AIFF / AIFC の短すぎる `COMM` chunk を後続 chunk まで読み越す問題と、奇数長 `SSND` の
  pad byte を音声データとして数える問題を修正しました。
- `WaveFileReader` / `AiffFileReader` が負の `Position` を受け入れ、container header を音声として
  読める状態になる問題を修正しました。
- 17 bytes の WAV `fmt` chunk で `cbSize` を後続 chunk から読み越す問題を修正しました。
- SoundFont の必須 INFO / sample data / preset data chunk が欠落したとき、
  `NullReferenceException` ではなく `InvalidDataException` で原因を報告するようにしました。
- SoundFont の必須 `pdta` chunk、zone 範囲、instrument / sample 参照を読み込み時に検証し、
  壊れた SF2 を `IndexOutOfRangeException`、`OverflowException`、過大確保ではなく
  `InvalidDataException` として拒否するようにしました。

### Compatibility

- 1.x 互換 factory は 48 kHz / 16-bit / stereo format を維持します。
- 3.x は package / assembly 分割と upstream API modernization を含むため、1.x からの major migration です。
- 旧 fork の全 commit を機械的には移植せず、upstream 3 で置換済みかを確認して必要な差分だけを
  再実装しています。

### Validation

- Release solution build: warning 0 / error 0。
- 非 Integration test: 2,098 passed / 30 skipped / 0 failed。
- Grok audit 対象 test: 80 passed / 1 skipped / 0 failed。
- `win-x64` Native AOT publish と native EXE 実行に成功しました。
- Native AOT 上で Process Loopback、Core Audio callback、Media FoundationのM4A file decode、
  DirectSound を確認しました。
- 13個の NuGet package を pack し、内部依存がすべて `1llum1n4t1s.NAudio.*` を参照することを確認しました。

## Legacy 1.x history

1.0.49 以前の詳細な履歴は、移行前の
[RELEASE_NOTES.md](https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/blob/71007e4fd85d2de6cccb3ededed9a02871c889b4/RELEASE_NOTES.md)
を参照してください。

[Unreleased]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.11...HEAD
[4.0.11]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.10...v4.0.11
[4.0.10]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.9...v4.0.10
[4.0.9]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.8...v4.0.9
[4.0.8]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.7...v4.0.8
[4.0.7]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.6...v4.0.7
[4.0.6]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.5...v4.0.6
[4.0.5]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.4...v4.0.5
[4.0.4]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.3...v4.0.4
[4.0.3]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.2...v4.0.3
[4.0.2]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.1...v4.0.2
[4.0.1]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/v4.0.0...v4.0.1
[4.0.0]: https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/compare/71007e4fd85d2de6cccb3ededed9a02871c889b4...v4.0.0
