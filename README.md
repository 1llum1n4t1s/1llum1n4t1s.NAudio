# 1llum1n4t1s.NAudio

[![Build](https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/actions/workflows/build.yml)
[![NuGet](https://img.shields.io/nuget/v/1llum1n4t1s.NAudio)](https://www.nuget.org/packages/1llum1n4t1s.NAudio/)
[![License](https://img.shields.io/github/license/1llum1n4t1s/1llum1n4t1s.NAudio)](LICENSE)

1llum1n4t1s.NAudio は、[NAudio](https://github.com/naudio/NAudio) をベースに
Process Loopback Capture と Native AOT 対応を強化したフォークです。assembly 名と
`NAudio.*` namespace は本家との互換性を維持し、NuGet package ID だけを
`1llum1n4t1s.NAudio.*` に分離しています。

> [!IMPORTANT]
> 現在の stable 版は 4.x 系です。1.x からの更新時は「1.x からの移行」を確認してください。

## 特徴

- NAudio 3 の分割 package、cross-platform core、Span ベース API
- 特定プロセス（ツリー）だけを録音する Process Loopback Capture
- source-generated COM による WASAPI / Media Foundation / DirectSound の Native AOT 対応
- macOS Core Audio の再生・録音と Audio Toolbox の file I/O（preview）、Linux ALSA

## 動作要件

| 用途 | 要件 |
| --- | --- |
| 共通 API / file・DSP・MIDI | .NET 11 以降 |
| WASAPI / Media Foundation | Windows |
| Process Loopback Capture | Windows 10 version 2004（build 19041）以降 |
| Core Audio playback / recording | macOS |

## インストール

Windows アプリでは meta-package が簡単です。TFM は `net11.0-windows` 以上にしてください
（`net11.0` では Core と MIDI だけが選ばれます）。

```xml
<PackageReference Include="1llum1n4t1s.NAudio" Version="4.0.11" />
```

Native AOT では必要な package だけを参照します（`.Wasapi` は `NAudio.Core` を推移参照）。

```xml
<PackageReference Include="1llum1n4t1s.NAudio.Wasapi" Version="4.0.11" />
```

## Process Loopback Capture

新規コードでは `WasapiRecorderBuilder` を使い、`IncludeTargetProcessTree` または
`ExcludeTargetProcessTree` を指定します。

```csharp
using NAudio.CoreAudioApi;
using NAudio.Wave;

await using var recorder = await new WasapiRecorderBuilder()
    .WithProcessLoopback(
        (uint)targetProcessId,
        ProcessLoopbackMode.IncludeTargetProcessTree)
    .BuildAsync(cancellationToken);

recorder.DataAvailable += (buffer, flags, devicePosition, qpcPosition) =>
{
    ProcessAudio(buffer); // callback 中だけ有効な ReadOnlySpan<byte>
};

recorder.StartRecording();
await Task.Delay(TimeSpan.FromSeconds(10), cancellationToken);
recorder.StopRecording();
```

format を省略すると 44.1 kHz stereo IEEE float を使います（`WithFormat(...)` で変更可）。
対象が音声を render していない間は `DataAvailable` が発生しません。

### 1.x 互換 API

旧 fork の呼び出し元は次の API を継続利用できます。

```csharp
using var capture = await WasapiCapture.CreateForProcessCaptureAsync(
    targetProcessId,
    includeProcessTree: true,
    cancellationToken);
```

互換 API は従来どおり 48 kHz / 16-bit / stereo で、STA thread や `SynchronizationContext` は不要です。
診断 API `CapturePacketReceived`、`TotalPacketCount`、`SilentPacketCount` も維持しています。

## Native AOT

Windows version を含む TFM と RID を指定します（smoke test と同じ最小構成）。

```xml
<PropertyGroup>
  <TargetFramework>net11.0-windows10.0.19041.0</TargetFramework>
  <PublishAot>true</PublishAot>
  <RuntimeIdentifier>win-x64</RuntimeIdentifier>
  <BuiltInComInteropSupport>false</BuiltInComInteropSupport>
</PropertyGroup>
```

`BuiltInComInteropSupport=false` は任意ですが、source-generated COM だけで動くことを確認できます。
`MediaFoundationReader` も Native AOT のメインプロセス内で利用できます。

## Package 構成

`1llum1n4t1s.NAudio` meta-package のほか、`.Core`、`.Midi`、`.Wasapi`、`.WinMM`、`.Asio`、`.Dmo`、
`.WinForms`、`.Vst3`（Windows）、`.Sampler`、`.Nam`、`.SoundFile`、`.Extras`、`.Alsa`（Linux）、
`.MacOS`（macOS、preview）があります。Native AOT では使う backend package だけを参照すると、
trim/AOT warning と配布サイズを抑えられます。

## 1.x からの移行

4.x は NAudio 3 を基点に再構築しており、1.x の drop-in replacement ではありません。

- 単一 assembly から複数 package へ分割、最小 TFM は .NET 11
- `IWaveProvider` / `ISampleProvider` など一部 API は Span ベース
- Process Loopback は `WasapiRecorderBuilder.BuildAsync` が推奨経路

移行前に [NAudio 2 → 3 migration guide](Docs/MigratingFromNAudio2.md) と [CHANGELOG.md](CHANGELOG.md) を確認してください。

## トラブルシュート

- Process Loopback で `Build()` を呼ぶと失敗します。非同期 activation のため `BuildAsync()` を使います
- `DataAvailable` が来ない場合は PID・mode・対象が render 中かを確認します
- system 全体を録音したい場合は Process Loopback ではなく `WithLoopbackCapture()` を使います

## ドキュメント

- [Process Loopback / WasapiRecorder](Docs/WasapiRecorder.md)
- [macOS での再生](Docs/PlayAudioFileMacOS.md) / [録音](Docs/RecordAudioFileMacOS.md)
- [VB.NET からの利用](Docs/UsingNAudioFromVB.md)
- [fork の変更履歴](CHANGELOG.md)
- [fork のドキュメントサイト（API リファレンスとチュートリアル）](https://1llum1n4t1s.github.io/1llum1n4t1s.NAudio/)
- [upstream NAudio documentation](https://naudio.github.io/NAudio/)

## Upstream とライセンス

本プロジェクトは Mark Heath 氏と contributors による [NAudio](https://github.com/naudio/NAudio) を基にしています。
fork 固有の問題は [Issues](https://github.com/1llum1n4t1s/1llum1n4t1s.NAudio/issues) へ報告してください。

ライセンスは [MIT License](LICENSE) です。
