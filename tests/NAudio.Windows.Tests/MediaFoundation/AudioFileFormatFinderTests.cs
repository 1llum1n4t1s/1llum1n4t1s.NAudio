using System;
using System.IO;
using NAudio.MediaFoundation.FileFormatDiscovery;
using NUnit.Framework;

namespace NAudio.Windows.Tests.MediaFoundation;

/// <summary>
/// <see cref="AudioFileFormatFinder"/> の既定の判定順の回帰テスト。
/// MP3 の判定はストリーム内の偶然のフレームヘッダー一致で成立しうるため、
/// 先頭の magic で厳密に判定できる Ogg・MP4・FLAC を先に確かめる必要がある。
/// Media Foundation もデバイスも使わないので、ヘッドレス CI で実行できる。
/// </summary>
[TestFixture]
public class AudioFileFormatFinderTests
{
    // MPEG-1 Layer III・128 kbps・44.1 kHz のフレームヘッダー（フレーム長 417 バイト）。
    private static readonly byte[] Mp3FrameHeader = [0xFF, 0xFB, 0x90, 0x00];

    // 先頭に container の magic を置き、末尾付近に MP3 のフレームヘッダーを偶然置いたストリームを作る。
    // 次のフレーム位置がストリーム末尾を超えるため、Mp3FileFormat は有効なフレーム列と見なして true を返す。
    private static MemoryStream StreamWithChanceMp3Header(byte[] magicAtOffset4Or0, int magicOffset)
    {
        var bytes = new byte[256];
        Array.Copy(magicAtOffset4Or0, 0, bytes, magicOffset, magicAtOffset4Or0.Length);
        Array.Copy(Mp3FrameHeader, 0, bytes, 200, Mp3FrameHeader.Length);
        return new MemoryStream(bytes);
    }

    private static MemoryStream Mp4WithChanceMp3Header() =>
        StreamWithChanceMp3Header("ftyp"u8.ToArray(), magicOffset: 4);

    private static MemoryStream FlacWithChanceMp3Header() =>
        StreamWithChanceMp3Header("fLaC"u8.ToArray(), magicOffset: 0);

    [Test]
    public void ChanceMp3HeaderInMp4Stream_IsStillRecognisedByMp3Format()
    {
        // 前提の確認: この入力は MP3 判定器だけなら audio/mp3 と誤判定される。
        using var stream = Mp4WithChanceMp3Header();
        Assert.That(Mp3FileFormat.Instance.IsFormat(stream), Is.True);
    }

    [Test]
    public void DefaultFormats_Mp4WithChanceMp3Header_IsMp4()
    {
        using var stream = Mp4WithChanceMp3Header();
        var format = new AudioFileFormatFinder().AddDefaultFileFormats().FindFormat(stream);
        Assert.That(format, Is.SameAs(Mp4FileFormat.Instance));
    }

    [Test]
    public void DefaultFormats_FlacWithChanceMp3Header_IsFlac()
    {
        using var stream = FlacWithChanceMp3Header();
        var format = new AudioFileFormatFinder().AddDefaultFileFormats().FindFormat(stream);
        Assert.That(format, Is.SameAs(FlacFileFormat.Instance));
    }

    [Test]
    public void DefaultFormats_PlainMp3Frame_IsMp3AndRestoresPosition()
    {
        // MP3 はほかの判定器に当たらなかったときの最後の手段として今も判定できる。
        var bytes = new byte[256];
        Array.Copy(Mp3FrameHeader, 0, bytes, 0, Mp3FrameHeader.Length);
        using var stream = new MemoryStream(bytes) { Position = 0 };
        var format = new AudioFileFormatFinder().AddDefaultFileFormats().FindFormat(stream);
        Assert.That(format, Is.SameAs(Mp3FileFormat.Instance));
        Assert.That(stream.Position, Is.EqualTo(0));
    }
}
