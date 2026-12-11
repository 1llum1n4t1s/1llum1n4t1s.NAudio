# パッケージ構成と依存境界

| Package | 責務と境界 |
| --- | --- |
| `NAudio.Core` | provider interfaceと配列互換base class、wave format、managed file reader/writer、DSP、effects、SF2/SFZ parser |
| `NAudio.Midi` | MIDI file/event model。Windows legだけWinRT MIDI I/Oを追加 |
| `NAudio.Wasapi` | WASAPI、Core Audio、Media Foundation、Process Loopback。compile時は`net11.0`、実行時はWindows限定 |
| `NAudio.WinMM` | WaveOut/WaveIn、ACM、mixer、legacy MIDI |
| `NAudio.Dmo` | DMO、DirectSound、Windows codec/resampler |
| `NAudio.Asio` | ASIO playback/capture |
| `NAudio.WinForms` | WinForms controlとwindow callback。`NAudio.WinMM`に依存 |
| `NAudio.Vst3` | VST 3 host。CoreとMIDIに依存 |
| `NAudio.Alsa` | Linux ALSA playback/capture |
| `NAudio.SoundFile` | system libsndfileを使うcross-platform file I/O |
| `NAudio.MacOS` | Core Audio playback/captureとAudio Toolbox file I/O。API安定化まではpreviewのみ |
| `NAudio.Sampler` | SF2/SFZ/single-sampleのsoftware sampler。Core、MIDI、SoundFileに依存 |
| `NAudio.Nam` | Neural Amp Modeler（`.nam`）のギター・アンプ／ペダルのキャプチャをリアルタイムeffectとして実行。Coreに依存 |
| `NAudio` | CoreとMIDIを常に集約し、Windows TFMではWindows backendも集約するmeta-package |
| `NAudio.Extras` | playback engineなどの補助API。Windows legだけWASAPI機能を含む |

依存関係の基点は `NAudio.Core` です。platform package同士を横断する共通assemblyは増やさず、
OS固有interopを各backendへ閉じ込めています。meta-packageは利便性のための集約であり、Native AOTや
配布sizeを重視するconsumerは必要なbackend packageだけを直接参照します。
