using System;
using System.Numerics.Tensors;
using System.Runtime.InteropServices;

namespace NAudio.Wave.SampleProviders;

/// <summary>
/// Converts an IWaveProvider containing 32 bit PCM to an
/// ISampleProvider
/// </summary>
public class Pcm32BitToSampleProvider : SampleProviderConverterBase
{
    /// <summary>
    /// Initialises a new instance of Pcm32BitToSampleProvider
    /// </summary>
    /// <param name="source">Source Wave Provider</param>
    public Pcm32BitToSampleProvider(IWaveProvider source)
        : base(source)
    {

    }

    /// <summary>
    /// Reads floating point samples from this sample provider
    /// </summary>
    /// <param name="buffer">sample buffer</param>
    /// <returns>number of samples provided</returns>
    public override int Read(Span<float> buffer)
    {
        int sourceBytesRequired = buffer.Length * 4;
        EnsureSourceBuffer(sourceBytesRequired);
        int bytesRead = source.Read(sourceBuffer.AsSpan(0, sourceBytesRequired));
        if (BitConverter.IsLittleEndian)
        {
            // 完全な 32bit サンプルだけを、ベクトル化された int→float 変換と 2^-31 の乗算で変換する
            // （2 のべき乗の乗算は除算と同じ結果になる）
            int sampleCount = bytesRead / 4;
            var destination = buffer.Slice(0, sampleCount);
            TensorPrimitives.ConvertTruncating(
                MemoryMarshal.Cast<byte, int>(sourceBuffer.AsSpan(0, sampleCount * 4)), destination);
            TensorPrimitives.Multiply(destination, 1f / 2147483648f, destination);
            return sampleCount;
        }

        int outIndex = 0;
        for (int n = 0; n < bytesRead; n += 4)
        {
            buffer[outIndex++] = (((sbyte)sourceBuffer[n + 3] << 24 |
                                   sourceBuffer[n + 2] << 16) |
                                  (sourceBuffer[n + 1] << 8) |
                                  sourceBuffer[n]) / 2147483648f;
        }
        return bytesRead / 4;
    }
}
