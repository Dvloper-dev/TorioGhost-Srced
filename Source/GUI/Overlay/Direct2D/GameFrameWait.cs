using System;
using System.Diagnostics;
using ns0;
using ns3;

namespace TorioClient.GUI.Overlay.Direct2D;

internal sealed class GameFrameWait
{
	private const double MinMs = 4.0;

	private const double MaxMs = 25.0;

	private const double StillMs = 6.944444444444445;

	private const double MovingMs = 100.0;

	private const int ViewMatrix = 416;

	private const int ViewMatrixSize = 64;

	private byte[]? _view;

	private long _movedAt;

	public void Wait(long lastTick)
	{
		double num = 4.0 - Since(lastTick);
		if (num > 0.1)
		{
			Class941.smethod_4504(num);
		}
		nint num2 = Class103.smethod_502();
		while (true)
		{
			byte[] array = ((num2 == IntPtr.Zero) ? null : Class103.smethod_160(num2 + 416, 64));
			if (array != null && (_view == null || !MemoryExtensions.SequenceEqual<byte>(array, _view)))
			{
				_view = array;
				_movedAt = Stopwatch.GetTimestamp();
				break;
			}
			double num3 = ((array != null && Since(_movedAt) < 100.0) ? 25.0 : 6.944444444444445);
			if (Since(lastTick) >= num3)
			{
				break;
			}
			Class941.smethod_4504(0.3);
		}
		static double Since(long from)
		{
			return (double)(Stopwatch.GetTimestamp() - from) * 1000.0 / (double)Stopwatch.Frequency;
		}
	}
}
