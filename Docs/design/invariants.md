# 重要な不変条件

- 15個のshipping packageはroot [Directory.Build.props](../../Directory.Build.props) の`VersionPrefix`を共有します。
  `NAudio.MacOS`だけはAPI安定化まで常にpreview suffixを付け、sample/tool appは独立versionを持ちます。
- `NAudio.Core`は`net11.0`のcross-platform基盤です。OS固有device APIをCoreへ持ち込みません。
- `NAudio`と`NAudio.Extras`の`net11.0` / `net11.0-windows` /
  `net11.0-windows10.0.19041.0`の3 legを維持します。plain Windows TFM consumerをportable assetへ
  誤fallbackさせず、versioned legではWinRT MIDIを提供するためです。
- `NAudio.Wasapi`はsource-generated COMとP/Invokeでcompileできるため`net11.0`を使用し、
  `[SupportedOSPlatform("windows")]`でruntime境界を表します。
- `WaveFormat`のmanaged object layoutはnativeの`WAVEFORMATEX`ではありません。DirectSoundを含む
  native境界では`ToWaveFormatExBytes` / `MarshalToPtr` / `MarshalFromPtr`で明示的にserializeし、
  `MarshalToPtr`のallocationは`Marshal.FreeHGlobal`で解放します。継承classの直接marshalやpinは
  Native AOTでbase fieldが欠落したりAuto layoutが並べ替わったりするため、使用しません。
- `NAudio.MacOS`は`net11.0`でcompileし、`[SupportedOSPlatform("macos")]`でruntime境界を表します。
  stable meta-packageには含めず、preview packageを明示参照します。
- Process LoopbackはWindows 10 build 19041以降がruntime要件です。include/exclude modeのnative値、
  cancellation、HRESULT変換とCOM ownershipをmanaged/native境界で変えません。
- `WasapiRecorder`は初期化済みの`AudioClient`を再利用し、録音再開時に二重初期化しません。
  停止時はnative streamをStop/Resetし、開始時の初期化失敗でもmanaged stateを`Stopped`へ戻します。
  停止要求だけで完了とはせず、停止完了後に再開することでcapture処理の重複を防ぎます。
- providerの`Read`はcaller supplied bufferへ書き込み、返したcountだけを有効とします。
  `WaveProviderBase` / `SampleProviderBase`は`Span<T>`をsource上で表現できない言語向けの配列bridgeであり、
  direct interface実装より1回多いcopyを許容します。
  mixerは外部providerの`Read`やevent callback中にsource list lockを保持しません。
- caller supplied streamのownershipはconstructorの`leaveOpen`契約に従います。COM/native resourceは
  明示的な`Dispose` / `IAsyncDisposable`経路で解放します。
- hardwareやnative libraryが必要なtestは`IntegrationTest`または環境依存skipとして通常CIから分離し、
  非Integration testがheadless CIの合否を決めます。
