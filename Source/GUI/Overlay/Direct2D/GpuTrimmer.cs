using System;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Vortice.DXGI;
using Vortice.Direct3D11;
using ns3;

namespace TorioClient.GUI.Overlay.Direct2D;

internal sealed class GpuTrimmer
{
	internal const long AfterReleaseMs = 1000L;

	internal const long MinIntervalMs = 5000L;

	internal const long IdleIntervalMs = 30000L;

	internal static int _releases;

	internal int _seen;

	internal long _seenAt;

	internal long _last = Environment.TickCount64;

	internal bool _pending;

	public static void Released()
	{
		Interlocked.Increment(ref _releases);
	}

	public void Tick(ID3D11Device? device)
	{
		if (device == null)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		int num = Volatile.Read(in _releases);
		if (num != _seen)
		{
			_seen = default!;
			if (!_pending)
			{
				_pending = true;
				_seenAt = tickCount;
			}
		}
		if (tickCount - _last < 5000 || ((!_pending || tickCount - _seenAt < 1000) && tickCount - _last < 30000))
		{
			return;
		}
		_last = tickCount;
		_pending = false;
		try
		{
			using IDXGIDevice3 iDXGIDevice = device.QueryInterface<IDXGIDevice3>();
			iDXGIDevice.Trim();
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2523(), 55, StringDecryptor.Decode_2524());
		}
	}
}
