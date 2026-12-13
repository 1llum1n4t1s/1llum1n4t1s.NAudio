# CHANGELOG・ドキュメント・PR ラベル

## CHANGELOG

利用者に見える fork の変更（公開 API の追加、挙動変更、不具合修正、非推奨化、パッケージ構成の変更）は、[CHANGELOG.md](../../CHANGELOG.md) の `## [Unreleased]` の該当カテゴリへ日本語の箇条書きを 1 行で追加します。

- 利用者から見た具体的な結果を書く
- 分かれば PR / issue 番号を付ける: `(#1234)`
- upstream の履歴である `RELEASE_NOTES.md` は変更しない
- 内部リファクタ、テストだけの変更、挙動に影響しない依存更新、ドキュメント修正は省略してよい。影響が不明なら追加する

## ドキュメントサイト

チュートリアルは `Docs/` 直下の Markdown で、[.github/workflows/docs.yml](../../.github/workflows/docs.yml) が DocFX で GitHub Pages に公開します（API リファレンスは XML doc comment から生成）。DocFX の設定は `docfx/` にあります。

- 新しいチュートリアルは `Docs/toc.yml` にも追加する。未掲載の `Docs/*.md` があると CI が失敗する
- ローカル確認: `dotnet run --project .github/scripts/CheckDocsToc.csproj`
- `Docs/Architecture/`・`Docs/agents/`・`Docs/design/` は `docfx/docfx.json` の `exclude` で公開対象外にしている。これらは `Docs/` の外へリンクするため、対象に含めると `--warningsAsErrors` の InvalidFileLink で CI が失敗する。`Docs/` 配下に作業者向け文書のフォルダーを足すときは `exclude` にも追加する

## PR ラベル

権限があれば `breaking` / `enhancement` / `bug` / `documentation` のいずれかを付けます。GitHub の Releases 画面で自動生成するノート（[.github/release.yml](../../.github/release.yml)）から外す PR には `release-notes-skip` を付けます。release ワークフローは CHANGELOG.md から作ったノートを使い、自動生成ノートは使いません。正式な利用者向け履歴は CHANGELOG.md です。
