# 1llum1n4t1s.NAudio design

この文書は、4.x 系の現在の実装から確認できる構造と設計上の不変条件をまとめた正本です。
利用方法は [README.md](README.md)、エージェント向け作業規約は [AGENTS.md](AGENTS.md)、
設計判断の詳細な経緯は [Docs/Architecture/](Docs/Architecture/) を参照してください。

## 目的と境界

1llum1n4t1s.NAudio は upstream NAudio 3 を基点とし、既存の `NAudio.*` namespace と assembly 名を
保ちながら、NuGet IDを `1llum1n4t1s.NAudio.*` に分離したaudio libraryです。managed audio処理、
file I/O、MIDI、samplerと、Windows・Linux・macOSのdevice backendを提供します。fork固有の中心機能は、
Process Loopback Captureと、WASAPI / Media Foundation / DirectSoundを含むNative AOT対応です。

UI applicationやaudio serviceそのものは提供範囲外です。`samples/` は利用例、`tests/` は単体・統合・
Native AOT検証、`docfx/` と `Docs/` は公開documentationを担います。

## 主要コンポーネント

15個のshipping packageは `NAudio.Core` を依存の基点とし、OS固有interopを各backend
（`NAudio.Wasapi`、`NAudio.WinMM`、`NAudio.Dmo`、`NAudio.Asio`、`NAudio.Alsa`、`NAudio.MacOS` など）へ
閉じ込めます。`NAudio` meta-packageは利便性のための集約で、Native AOTや配布sizeを重視するconsumerは
必要なbackendだけを直接参照します。各packageの責務は [docs/design/package-layout.md](Docs/design/package-layout.md) にあります。

## データフロー

readerが `IWaveProvider` / `ISampleProvider` を生成し、converter・effect・mixerを経て `IWavePlayer` へ
渡すのが再生の基本経路です。capture、Process Loopback のactivation、sampler、macOS file I/O、
tag駆動のreleaseの流れは [docs/design/data-flow.md](Docs/design/data-flow.md) にあります。

## 重要な不変条件

全packageの`VersionPrefix`共有（`NAudio.MacOS`はpreview）、Coreへ OS固有APIを持ち込まないこと、
`NAudio` / `NAudio.Extras` の3 TFM leg、`WaveFormat`の明示的なnative serialize、`WasapiRecorder`の
状態遷移、providerの`Read`契約とstream ownershipなどを守ります。一覧は
[docs/design/invariants.md](Docs/design/invariants.md) にあります。

## 採用済み設計判断

package分割、namespace/assembly名維持とNuGet ID分離、source-generated COM、Span APIと配列互換
base classの併存、tag駆動のfinal release、実device smokeのCI分離、ASIO fake driverによるAOT実行検証を
採用しています。理由とtrade-offは [docs/design/design-decisions.md](Docs/design/design-decisions.md) にあります。
