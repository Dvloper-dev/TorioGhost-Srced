using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Hud;
using ns0;
using ns3;

namespace TorioClient.GUI.Overlay.Direct2D;

internal static class InGameOverlay
{
	public const int MainLayer = 0;

	public const int WindowsLayer = 1;

	public const int NotificationLayer = 2;

	public const int Backdrop = 3;

	internal const long RetryMs = 3000L;

	internal static int _installing;

	internal static long _nextTry;

	internal static string _logged = StringDecryptor.Decode_0();

	internal static string _loggedExport = StringDecryptor.Decode_0();

	internal static volatile bool _broken;

	internal static long _exportAsked = -2000L;

	internal const int ExportKeepMs = 2000;

	public static bool Chosen => ClientSettings.Instance.OverlayInGame;

	internal static bool Allowed
	{
		get
		{
			if (Chosen)
			{
				return !Class283.smethod_1536();
			}
			return false;
		}
	}

	internal static bool HookAllowed
	{
		get
		{
			if (!Allowed)
			{
				return Environment.TickCount64 - Interlocked.Read(in _exportAsked) < 2000;
			}
			return true;
		}
	}

	public static bool Use(int layer)
	{
		if (!Allowed || _broken)
		{
			return false;
		}
		InGameWindows.Start();
		if (layer == 2 && (!WindowManager.sproperty_12.method_2244() || (!InGameWindows.Drawing && (GuiOverlayManager.Instance.OverlayShown || HudEditor.IsOpen))))
		{
			return false;
		}
		return Ready(StringDecryptor.Decode_2525(), export: false);
	}

	public static bool UseExport()
	{
		Interlocked.Exchange(ref _exportAsked, Environment.TickCount64);
		return Ready(StringDecryptor.Decode_2526(), export: true);
	}

	internal static bool Ready(string what, bool export)
	{
		if (!ClientCore.smethod_860())
		{
			Install();
			return false;
		}
		ClientCore.Struct41? @struct = ClientCore.smethod_864();
		if (@struct.HasValue)
		{
			ClientCore.Struct41 valueOrDefault = @struct.GetValueOrDefault();
			if (valueOrDefault.method_590() > 1)
			{
				Log(StringDecryptor.Decode_2527() + Reason(valueOrDefault));
				return false;
			}
			if (valueOrDefault.method_590() == 1 && valueOrDefault.method_596() > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 4);
				defaultInterpolatedStringHandler.AppendFormatted(what);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_248());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.method_596());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_503());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.method_598());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2528());
				defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.method_602());
				Log(defaultInterpolatedStringHandler.ToStringAndClear(), export);
			}
			if (valueOrDefault.method_590() == 1)
			{
				return valueOrDefault.method_608() < 500;
			}
			return false;
		}
		return false;
	}

	internal static string Reason(ClientCore.Struct41 s)
	{
		switch (s.method_590())
		{
		case 2:
			return StringDecryptor.Decode_2529();
		case 3:
			return StringDecryptor.Decode_2530();
		case 4:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(19, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2531());
			defaultInterpolatedStringHandler.AppendFormatted(s.method_594());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		default:
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2532());
			defaultInterpolatedStringHandler.AppendFormatted(s.method_592(), StringDecryptor.Decode_2533());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		}
	}

	public static void Sync()
	{
		InGameWindows.Wake();
		_broken = false;
		if (Allowed)
		{
			InGameWindows.Start();
			return;
		}
		Task.Run(delegate
		{
			if (!Allowed)
			{
				ClientCore.smethod_875();
			}
			Interlocked.Exchange(ref _nextTry, 0L);
			_logged = (_loggedExport = StringDecryptor.Decode_0());
			_broken = false;
		});
	}

	public static void GiveUp(string why)
	{
		_broken = true;
		Log(StringDecryptor.Decode_2534() + why);
	}

	internal static void Install()
	{
		if (Environment.TickCount64 < Interlocked.Read(in _nextTry) || Interlocked.Exchange(ref _installing, 1) != 0)
		{
			return;
		}
		Task.Run(delegate
		{
			try
			{
				if (HookAllowed)
				{
					if (!ClientCore.smethod_862())
					{
						Log(StringDecryptor.Decode_3789() + ClientCore.smethod_858());
					}
					else if (!HookAllowed)
					{
						ClientCore.smethod_875();
					}
				}
			}
			catch (Exception ex)
			{
				Log(StringDecryptor.Decode_3789() + ex.Message);
			}
			finally
			{
				Interlocked.Exchange(ref _nextTry, Environment.TickCount64 + 3000);
				Interlocked.Exchange(ref _installing, 0);
			}
		});
	}

	internal static void Log(string text, bool export = false)
	{
		ref string reference = ref export ? ref _loggedExport : ref _logged;
		if (!(text == reference))
		{
			reference = default!;
		}
	}
}
