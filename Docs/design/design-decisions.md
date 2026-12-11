# 採用済みの設計判断

- **package分割**: cross-platform consumerがWindows依存を引かないことを優先しました。代わりに、
  旧単一packageからの移行では参照packageを選び直す必要があります。
- **namespace/assembly名維持とNuGet ID分離**: source互換性を保ちつつ、upstream公式packageへの誤公開と
  dependency混同を防ぎます。
- **source-generated COM**: trimmingとNative AOTでreflection-based COM metadataが失われる問題を避けます。
  代わりにpointer ownership、CCW/RCWの向き、release回数を各interop境界で明示します。
- **Span APIと配列互換base classの併存**: C#の通常経路はbridge copyのない`Span<T>` interfaceを維持し、
  VB.NETやNAudio 2由来のproviderにはpooled arrayを使うbridgeを提供します。言語互換性と移行容易性の代わりに、
  bridge経路ではreadごとのcopyを受け入れます。
- **tag駆動のfinal release**: versionとsource SHAを一意にし、同じCHANGELOG本文をNuGetとGitHub Releaseで
  共有します。previewだけは`workflow_dispatch`でsuffixを付与します。NuGetのversionは不変で公開後に
  差し替えられないため、packしたbyteを公開前に検証します。
  push順は、nuget.orgに未登録の新規package IDを先にします。Trusted Publishingのpolicyが既存packageの
  新versionだけを許可し新規IDを拒否した場合でも、既存packageのpush前に停止して半端な公開を避けるためです。
  再実行は`--skip-duplicate`で安全です。
- **実device smokeをCIから分離**: headless runnerではaudio endpointとcallbackを保証できないため、CIは
  build/analyzer、非Integration test、15 packageのpackとNative AOT smoke projectのpublishを行います。publishはILCompilerの
  whole-program解析とnative linkまで検証し、analyzerだけでは検出できない問題を補います。
  smoke executableのend-to-end実行は実機で行います。
- **ASIOはin-process fake driverでAOT実行まで検証**: `tests/NAudioAsioFakeDriverTest`が`NAudio.Asio`の
  vtable binding・構造体layout・callbackをprocess内のfake driverに対して動かします。hardwareが不要なため、
  CIはNative AOTでpublishしたexecutableを実行し、compileは通るがAOTで誤動作するinteropを検出します。
