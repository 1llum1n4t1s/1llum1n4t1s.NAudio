using System;
using System.Reflection;
using System.Threading;
using NAudio.Wave;
using NUnit.Framework;

namespace NAudio.Windows.Tests.DirectSound;

/// <summary>
/// <see cref="DirectSoundOut.Stop"/> の回帰テスト。再生スレッドが内部ロックを保持していて
/// 50 ms 以内にロックを取れなくても、停止要求が失われないことを確かめる。
/// DirectSound のデバイスは使わない。
/// </summary>
[TestFixture]
public class DirectSoundStopTests
{
    private static readonly BindingFlags NonPublicInstance = BindingFlags.Instance | BindingFlags.NonPublic;

    [Test]
    public void Play_AfterStopWasRequested_DoesNotOverwriteTheStopRequest()
    {
        // 再生スレッドの初期化がロックを保持している間に Stop が呼ばれると、Play がロックを得たときには
        // 停止要求が立っている。このとき Play が再生状態へ書き戻すと、停止要求が失われる。
        // 一時停止中の状態から Play を呼ぶ形にして、スレッドを起動せずに（デバイスなしで）確かめる。
        using var output = new DirectSoundOut();
        typeof(DirectSoundOut).GetField("playbackState", NonPublicInstance)!.SetValue(output, PlaybackState.Paused);
        typeof(DirectSoundOut).GetField("stopRequested", NonPublicInstance)!.SetValue(output, true);

        output.Play();

        Assert.That(output.PlaybackState, Is.EqualTo(PlaybackState.Paused));
    }

    [Test]
    public void Play_WithoutStopRequest_StartsPlaying()
    {
        using var output = new DirectSoundOut();
        typeof(DirectSoundOut).GetField("playbackState", NonPublicInstance)!.SetValue(output, PlaybackState.Paused);

        output.Play();

        Assert.That(output.PlaybackState, Is.EqualTo(PlaybackState.Playing));
    }

    [Test]
    public void Stop_WhenLockIsHeldByAnotherThread_StillMarksPlaybackStopped()
    {
        using var output = new DirectSoundOut();
        var lockObject = typeof(DirectSoundOut).GetField("m_LockObject", NonPublicInstance)!.GetValue(output)!;
        typeof(DirectSoundOut).GetField("playbackState", NonPublicInstance)!.SetValue(output, PlaybackState.Playing);
        Assert.That(output.PlaybackState, Is.EqualTo(PlaybackState.Playing));

        using var lockTaken = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var holder = new Thread(() =>
        {
            lock (lockObject)
            {
                lockTaken.Set();
                release.Wait();
            }
        });
        holder.Start();
        try
        {
            Assert.That(lockTaken.Wait(TimeSpan.FromSeconds(5)), Is.True);

            output.Stop();

            Assert.That(output.PlaybackState, Is.EqualTo(PlaybackState.Stopped));
        }
        finally
        {
            release.Set();
            holder.Join();
        }
    }
}
