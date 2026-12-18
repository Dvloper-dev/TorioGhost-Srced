using System;
using System.Collections.Concurrent;
using System.Windows;
using System.Windows.Interop;
using ns3;

namespace TorioClient.GUI.Overlay;

public static class OverlayZOrder
{
	internal const uint GW_HWNDFIRST = 0u;

	internal const uint GW_HWNDNEXT = 2u;

	internal static readonly ConcurrentDictionary<nint, byte> _hudWindows = new ConcurrentDictionary<nint, byte>();

	public static void Register(Window window)
	{
		nint hwnd = new WindowInteropHelper(window).Handle;
		if (hwnd != IntPtr.Zero)
		{
			_hudWindows[hwnd] = 0;
			window.Closed += delegate
			{
				_hudWindows.TryRemove(hwnd, out var _);
			};
		}
	}

	public static nint FindLowestVisibleHud(nint exclude)
	{
		int num = 0;
		foreach (nint key in _hudWindows.Keys)
		{
			if (key != exclude && ProcessManager.smethod_4304(key))
			{
				num++;
			}
		}
		if (num == 0)
		{
			return IntPtr.Zero;
		}
		nint result = IntPtr.Zero;
		nint num2 = ProcessManager.smethod_4294(exclude, 0u);
		int num3 = 0;
		while (num2 != IntPtr.Zero && num > 0 && num3 < 4096)
		{
			if (num2 != exclude && _hudWindows.ContainsKey(num2) && ProcessManager.smethod_4304(num2))
			{
				result = num2;
				num--;
			}
			num2 = ProcessManager.smethod_4294(num2, 2u);
			num3++;
		}
		return result;
	}
}
