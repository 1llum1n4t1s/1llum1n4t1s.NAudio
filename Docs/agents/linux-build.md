# Linux / macOS でのビルドとテスト

まず `dotnet` が PATH にあるか確認し、無い場合だけ .NET 11 SDK を入れます。Debian/Ubuntu の例:

```
wget -q https://packages.microsoft.com/config/ubuntu/24.04/packages-microsoft-prod.deb -O /tmp/ms.deb && sudo dpkg -i /tmp/ms.deb && sudo apt-get update
sudo apt-get install -y dotnet-sdk-11.0
```

`NAudio.Core.Tests` は `NAudio.Core`、`NAudio.Midi`、`NAudio` meta-package の `net11.0` asset を参照するため、追加フラグなしで動きます。

```
dotnet build tests/NAudio.Core.Tests/NAudio.Core.Tests.csproj
dotnet test --project tests/NAudio.Core.Tests/NAudio.Core.Tests.csproj --filter "TestCategory!=IntegrationTest"
```

- `NAudio.Windows.Tests` は Windows TFM のため、実行は Windows だけです（Linux でのビルドに必要な `EnableWindowsTargeting` は、ルートの `Directory.Build.props` で設定済みです）。meta-package の `AudioFileReader` を使う test はここに置きます。
- .NET 10 SDK 以降の `dotnet test` は位置引数ではなく `--project` を使います。
