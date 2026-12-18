using System;
using System.Windows;
using System.Windows.Interop;
using ns0;
using ns3;

namespace TorioClient.GUI;

internal static class OverlayHelper
{
	public static void ConfigureClickThroughOverlay(Window window)
	{
		if (window == null)
		{
			return;
		}
		if (new WindowInteropHelper(window).Handle != IntPtr.Zero)
		{
			ApplyStyles();
			return;
		}
		window.SourceInitialized += delegate
		{
			ApplyStyles();
		};
		void ApplyStyles()
		{
			nint handle = new WindowInteropHelper(window).Handle;
			if (handle != IntPtr.Zero)
			{
				uint num = (uint)((int)((IntPtr)ProcessManager.smethod_4286(handle, -20)).ToInt64() | 0x20 | 0x80000 | 0x80 | 0x8000000);
				ProcessManager.smethod_4287(handle, -20, new IntPtr(num));
				ProcessManager.smethod_4289(handle, IntPtr.Zero, 0, 0, 0, 0, 55u);
				ApplyStreamProtection(handle, Class283.smethod_1536());
			}
		}
	}

	public static void ApplyStreamProtection(nint hwnd, bool enableProtection)
	{
		if (hwnd != IntPtr.Zero)
		{
			uint num = (enableProtection ? 17u : 0u);
			ProcessManager.smethod_4288(hwnd, num);
		}
	}
}
