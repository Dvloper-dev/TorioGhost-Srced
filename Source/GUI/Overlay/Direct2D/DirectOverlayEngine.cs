using System;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Hud;
using ns0;
using ns1;
using ns2;
using ns3;

namespace TorioClient.GUI.Overlay.Direct2D;

internal static class DirectOverlayEngine
{
	public static readonly DirectOverlayHost Main = new DirectOverlayHost(StringDecryptor.Decode_2510(), StringDecryptor.Decode_2511(), StringDecryptor.Decode_2512(), MainShouldRender, alwaysOnTop: false, null, 0L, 0);

	public static readonly DirectOverlayHost Cosmetics = new DirectOverlayHost(StringDecryptor.Decode_2513(), StringDecryptor.Decode_2514(), StringDecryptor.Decode_2515(), CosmeticsShouldRender, alwaysOnTop: false, null, 0L);

	public static readonly DirectOverlayHost Notifications = new DirectOverlayHost(StringDecryptor.Decode_2516(), StringDecryptor.Decode_2517(), StringDecryptor.Decode_2518(), NotificationManager.ShouldRender, alwaysOnTop: true, NotificationManager.HasToasts, 5000L, 2);

	internal static string? _hiddenWhy;

	internal static long _hiddenAt;

	internal const long TransientHideMs = 250L;

	internal static long _transientSince;

	public static nint WindowHandle => Main.WindowHandle;

	public static bool IsRunning => Main.IsRunning;

	public static Action<DirectRenderContext>? RenderFrame
	{
		get
		{
			return Main.RenderFrame;
		}
		set
		{
			Main.RenderFrame = value;
		}
	}

	public static void Start()
	{
		Main.Start();
	}

	public static void Stop()
	{
		Main.Stop();
	}

	public static void Restart()
	{
		Main.Restart();
	}

	public static void SetStreamProtect(bool enable)
	{
		Main.SetStreamProtect(enable);
	}

	internal static bool CommonShouldRender()
	{
		string text = null;
		if (GuiOverlayManager.Instance.OverlayShown)
		{
			text = StringDecryptor.Decode_2505();
		}
		else if (!WindowManager.sproperty_12.method_2244())
		{
			text = StringDecryptor.Decode_2506();
		}
		else
		{
			if (!Class703.smethod_3403() && !HudEditor.IsOpen)
			{
				ThreadWorker.Enum46 @enum = ThreadWorker.sproperty_11.method_2209();
				if (@enum != ThreadWorker.Enum46.enum46)
				{
					text = StringDecryptor.Decode_2507() + @enum;
					goto IL_0082;
				}
			}
			if (!ClientCore.smethod_690().HasValue && DisposableResource.sproperty_14.method_2281() != 1)
			{
				text = StringDecryptor.Decode_2508();
			}
		}
		goto IL_0082;
		IL_0082:
		if ((text == StringDecryptor.Decode_2508() || text == StringDecryptor.Decode_2506()) ? true : false)
		{
			long tickCount = Environment.TickCount64;
			long num = Interlocked.CompareExchange(ref _transientSince, tickCount, 0L);
			if (num == 0L)
			{
				num = tickCount;
			}
			if (tickCount - num < 250)
			{
				text = null;
			}
		}
		else
		{
			Interlocked.Exchange(ref _transientSince, 0L);
		}
		LogHidden(text);
		return text == null;
	}

	internal static void LogHidden(string? why)
	{
		if (why == _hiddenWhy || !Class17.smethod_62(StringDecryptor.Decode_2509()))
		{
			_hiddenWhy = why;
			return;
		}
		long tickCount = Environment.TickCount64;
		if (why == null)
		{
			_ = _hiddenWhy;
		}
		_hiddenWhy = why;
		_hiddenAt = tickCount;
	}

	internal static bool MainShouldRender()
	{
		if (HashHelper.smethod_2376() || Class432.smethod_2065())
		{
			return CommonShouldRender();
		}
		return false;
	}

	internal static bool CosmeticsShouldRender()
	{
		if (HashHelper.smethod_2379())
		{
			return CommonShouldRender();
		}
		return false;
	}
}
