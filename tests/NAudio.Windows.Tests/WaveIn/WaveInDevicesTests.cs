using System;
using NUnit.Framework;
using NAudio.Wave;

namespace NAudio.Windows.Tests;

[TestFixture]
[Category("IntegrationTest")]
public class WaveInDevicesTests
{
    [Test]
    public void CanRequestNumberOfWaveInDevices()
    {
        int deviceCount = WaveIn.DeviceCount;
        Assert.That(deviceCount, Is.GreaterThan(0), "Expected at least one WaveIn device");
    }

    [Test]
    public void CanGetWaveInDeviceCapabilities()
    {
        for (int n = 0; n < WaveIn.DeviceCount; n++)
        {
            WaveInCapabilities capabilities = WaveIn.GetCapabilities(n);
            Assert.That(capabilities, Is.Not.Null, "Null capabilities");
            Assert.That(String.IsNullOrEmpty(capabilities.ProductName), Is.False, "Needs a name");
        }
    }
}
