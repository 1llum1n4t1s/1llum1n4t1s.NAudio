# 1llum1n4t1s.NAudio での作業

1llum1n4t1s.NAudio フォークで作業するエージェント向けの規約です。利用方法は [README.md](README.md)、現在の設計は [DESIGN.md](DESIGN.md)、判断の経緯は [Docs/Architecture/](Docs/Architecture/) を参照します。

## 構成

- `src/`: 出荷ライブラリ（NuGet package）。`tests/`: テスト・ベンチマーク・診断（`NAudioAotSmokeTest`、`NAudioAsioFakeDriverTest` など）。`samples/`: デモ・ツールと `SampleData/`。
- DocFX の設定は `docfx/`、チュートリアルの Markdown は `Docs/` に置きます。

## ブランチと upstream

- 4.x フォークの開発は `main` で行います（基点は upstream NAudio 3）。
- upstream の取り込みは `codex/upstream-sync` のような説明的な一時ブランチで行い、フォーク固有の互換性テストと Native AOT テストを確認してから `main` へ統合します。`upstream/main` を merge parent として残します。
- push は `main` からの通常の fast-forward。force push はメンテナーが具体的な履歴書き換えを承認した場合だけです。
- `release/x.y.z` は明示的にリリースを頼まれたときだけ使います。

## バージョン

- package の版は [Directory.Build.props](Directory.Build.props) の `<VersionPrefix>` で一元管理し、NAudio package の csproj に `<Version>` を足しません。
- 例外は独自の `<Version>` を持つツール・サンプル（MixDiff、AudioFileInspector、MidiFileConverter）と、`NAudio.MacOS.csproj` の pre-release 用 `<VersionSuffix>` です。

## 言語

コードコメントとコミットメッセージは日本語で書きます（upstream のファイルが英語の慣習を持つ場合はそれに従う）。公開 API の XML doc は周囲のスタイルに合わせます。

## 詳細な手順

- ビルド・テスト・pack・Native AOT 検証と CI の前に [docs/agents/build-verification.md](Docs/agents/build-verification.md) を読みます。
- Linux / macOS でビルド・テストする前に [docs/agents/linux-build.md](Docs/agents/linux-build.md) を読みます。
- CHANGELOG・チュートリアル・PR ラベルを扱う前に [docs/agents/docs-and-changelog.md](Docs/agents/docs-and-changelog.md) を読みます。
