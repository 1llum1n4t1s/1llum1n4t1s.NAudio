# データフロー

1. **Playback**: file/stream readerが`IWaveProvider`または`ISampleProvider`を生成し、converter、effect、
   resampler、`MixingSampleProvider`を必要に応じて接続して、`IWavePlayer`実装へ渡します。
2. **Capture**: device backendがnative bufferを取得し、callbackまたはasync APIでmanaged側へ渡します。
   consumerはcallback中にbufferを消費するか、writer/encoderへ転送します。
3. **Process Loopback**: `WasapiRecorderBuilder.WithProcessLoopback`または互換factoryがPIDとmodeを
   activation parametersへ格納し、`ActivateAudioInterfaceAsync`でvirtual endpointの`AudioClient`を
   作成します。成功後は通常のWASAPI capture loopへ合流します。
4. **Sampler**: SF2/SFZ parserがinstrument/regionを構築し、MIDI eventとsample dataをsampler engineへ
   入力します。出力は`ISampleProvider`として通常のmix/playback chainへ接続されます。
5. **macOS file I/O**: `ExtendedAudioFileServicesReader`はAudio ToolboxでfileをPCM/IEEE floatへdecodeし、
   client formatを`WaveFormat`として公開します。`Position`はclient側のbyte数、native seekと
   `CurrentTime` / `TotalTime`はsource側のframe数とsample rateを基準にします。resampling時の
   `Length`は推定値のため、終端は`Read`の戻り値で判断します。writerは`ProvidingFormat`の音声を
   native encoderへ渡します。具体的な設定は[reader](../../Docs/ExtendedAudioFileServicesReader.md)と
   [writer](../../Docs/ExtendedAudioFileServicesWriter.md)の利用ガイドを参照してください。
6. **Release**: root `VersionPrefix`とCHANGELOGを同期し、`v*` tagでGitHub Actionsを起動します。
   workflowは15 packageをbuild/test/packし、nuspecのid・version、lib/のtarget framework、symbol packageを
   検証してから、NuGetへpushした後にGitHub Releaseを作成します。
