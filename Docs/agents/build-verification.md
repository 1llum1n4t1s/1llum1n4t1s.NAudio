# ビルドと検証

Windows では CI（[.github/workflows/build.yml](../../.github/workflows/build.yml)）と同じ順で実行します。

```powershell
dotnet restore NAudio.slnx
dotnet build NAudio.slnx --configuration Release --no-restore
dotnet test --solution NAudio.slnx --configuration Release --no-build --filter "TestCategory!=IntegrationTest"
dotnet publish tests/NAudioAotSmokeTest/NAudioAotSmokeTest.csproj --configuration Release
dotnet publish tests/NAudioAsioFakeDriverTest/NAudioAsioFakeDriverTest.csproj --configuration Release --runtime win-x64 --output <absolute-output-directory>
& <absolute-output-directory>\NAudioAsioFakeDriverTest.exe
```

Release ビルド後、15 個の shipping package すべての pack を確認します。`$packageOutputDirectory` はチェックアウト外の絶対パスにします。

```powershell
foreach ($proj in Get-ChildItem src -Filter *.csproj -Recurse) {
    dotnet pack $proj.FullName --configuration Release --no-build --output $packageOutputDirectory
    if ($LASTEXITCODE -ne 0) { throw "Pack failed: $($proj.FullName)" }
}
```

- smoke test の publish は CI の `aot-publish` job と同じで、Native AOT の compile と link だけを行い実行しません。
- ASIO fake-driver test は audio hardware 不要のため、CI は Native AOT で publish して実行し、失敗時は非 0 で終了します。
- 正式リリースでは実機での Native AOT smoke 実行が追加で必要です（[ReleaseInstructions.md](../../ReleaseInstructions.md)、[tests/NAudioAotSmokeTest/README.md](../../tests/NAudioAotSmokeTest/README.md)）。
- 実 audio hardware が必要な test には `TestCategory=IntegrationTest` を付け、headless CI から除外します。
- workflow は `actions/setup-dotnet` で `dotnet-version: '11.0.x'` を明示インストールします。SDK のメジャーを上げるときは target framework と一緒に更新します。
- pack は公開済みの版（`src/Directory.Build.props` の `PackageValidationBaselineVersion`。`NAudio.MacOS` は同 csproj で pre-release の基準版）との API 互換性を検証します（`EnablePackageValidation`）。基準版は restore 時に nuget.org から取得するため、オフラインでは restore が失敗します。版番号は見ないため、意図した破壊的変更は `CompatibilitySuppressions.xml` に理由付きで記録します。基準版は release のたびに進めます（[ReleaseInstructions.md](../../ReleaseInstructions.md)）。
