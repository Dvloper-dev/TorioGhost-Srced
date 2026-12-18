using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.DirectWrite;
using Vortice.Mathematics;
using ns0;
using ns3;

namespace TorioClient.GUI;

public static class NotificationManager
{
	internal sealed class Toast
	{
		public string Key = StringDecryptor.Decode_0();

		public string Tag = StringDecryptor.Decode_0();

		public string Body = StringDecryptor.Decode_0();

		public Color4 Accent;

		public bool IsError;

		public double Start;

		public double Duration;

		public float Y = float.NaN;

		public string FittedBody = StringDecryptor.Decode_0();

		public float FitScale = -1f;
	}

	public const string HudId = "notifications";

	internal const double AreaWidth = 450.0;

	internal const double AreaHeight = 120.0;

	internal const float CardHeight = 42f;

	internal const float CardMinWidth = 200f;

	internal const float CardMaxWidth = 440f;

	internal const float CardGap = 6f;

	internal const float Radius = 8f;

	internal const float PadX = 16f;

	internal const float FontSize = 14f;

	internal const string Font = "Segoe UI";

	internal const double InSeconds = 0.32;

	internal const double OutSeconds = 0.24;

	internal static readonly List<Toast> _toasts = new List<Toast>();

	internal static readonly object _lock = new object();

	internal static readonly Stopwatch _clock = Stopwatch.StartNew();

	internal static bool _hostWired;

	internal static readonly Color4 ErrorColor = new Color4(1f, 0.32f, 0.36f);

	public static bool NotificationsEnabled { get; set; } = true;

	public static bool RainbowMode => NotificationSettings.Instance.Rainbow;

	internal static double Now => _clock.Elapsed.TotalSeconds;

	public static void RegisterHud()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_158(),
			Name = StringDecryptor.Decode_2244(),
			IsEnabled = () => NotificationsEnabled,
			GetSize = delegate
			{
				double num = AreaScale();
				return new System.Windows.Size(450.0 * num, 120.0 * num);
			},
			GetDefault = () => (Anchor: HudAnchor.BottomRight, X: 20.0, Y: 20.0)
		});
	}

	internal static double AreaScale()
	{
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
		double screenH = ((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0)));
		return Math.Max(0.2, HudLayout.ResScale(screenH) * HudLayout.GetScale(StringDecryptor.Decode_158()));
	}

	public static void ShowNotification(string message, double durationSeconds = 3.0, bool bypassChecks = false, bool force = false)
	{
		if ((NotificationsEnabled || force) && !string.IsNullOrWhiteSpace(message) && (bypassChecks || (DisposableResource.sproperty_14.method_2281() == 1 && !ThreadWorker.sproperty_11.method_2210() && WindowManager.sproperty_12.method_2244())))
		{
			(Application.Current?.Dispatcher)?.BeginInvoke((Action)delegate
			{
				Enqueue(message, durationSeconds);
			});
		}
	}

	public static void Preload()
	{
		RegisterHud();
		WireHost();
	}

	public static void SyncStreamProtect()
	{
		DirectOverlayEngine.Notifications.SetStreamProtect(Class283.smethod_1536());
	}

	internal static bool ShouldRender()
	{
		if (!WindowManager.sproperty_12.method_2244())
		{
			return false;
		}
		lock (_lock)
		{
			return _toasts.Count > 0;
		}
	}

	internal static bool HasToasts()
	{
		lock (_lock)
		{
			return _toasts.Count > 0;
		}
	}

	internal static void WireHost()
	{
		if (!_hostWired)
		{
			_hostWired = true;
			DirectOverlayEngine.Notifications.RenderFrame = Render;
			SyncStreamProtect();
		}
	}

	internal static void Enqueue(string message, double durationSeconds)
	{
		RegisterHud();
		WireHost();
		(string Tag, string Body) tuple = Split(message);
		string item = tuple.Tag;
		string item2 = tuple.Body;
		bool flag = message.Contains(StringDecryptor.Decode_390(), StringComparison.OrdinalIgnoreCase) || message.Contains(StringDecryptor.Decode_405(), StringComparison.OrdinalIgnoreCase);
		string key = message.Split(' ')[0];
		lock (_lock)
		{
			Toast toast = _toasts.Find((Toast t) => t.Key == key);
			if (toast != null)
			{
				toast.Tag = item;
				toast.Body = item2;
				toast.IsError = default!;
				toast.Accent = (flag ? ErrorColor : ReadAccent());
				toast.FitScale = -1f;
				double now = Now;
				if (now - toast.Start > 0.32)
				{
					toast.Start = now - 0.32;
				}
				toast.Duration = now - toast.Start + durationSeconds;
			}
			else
			{
				_toasts.Add(new Toast
				{
					Key = key,
					Tag = item,
					Body = item2,
					IsError = flag,
					Accent = (flag ? ErrorColor : ReadAccent()),
					Start = Now,
					Duration = Math.Max(0.5, durationSeconds)
				});
			}
		}
		DirectOverlayEngine.Notifications.Start();
	}

	internal static (string Tag, string Body) Split(string message)
	{
		message = message.Trim();
		if (message.StartsWith('['))
		{
			int num = message.IndexOf(']');
			if (num > 1)
			{
				string item = message.Substring(1, num - 1);
				string text = message;
				int num2 = num + 1;
				return (Tag: item, Body: text.Substring(num2, text.Length - num2).Trim());
			}
		}
		int num3 = message.IndexOf(StringDecryptor.Decode_1054(), StringComparison.Ordinal);
		if (num3 > 0 && num3 <= 24 && !message.Substring(0, num3).Contains(' '))
		{
			string item2 = message.Substring(0, num3);
			string text = message;
			int num2 = num3 + 2;
			return (Tag: item2, Body: text.Substring(num2, text.Length - num2).Trim());
		}
		return (Tag: StringDecryptor.Decode_0(), Body: message);
	}

	internal static Color4 ReadAccent()
	{
		Window window = Application.Current?.MainWindow;
		if (window != null && window.TryFindResource(StringDecryptor.Decode_856()) is SolidColorBrush { Color: var color } solidColorBrush)
		{
			return new Color4((float)(int)color.R / 255f, (float)(int)solidColorBrush.Color.G / 255f, (float)(int)solidColorBrush.Color.B / 255f);
		}
		return new Color4(1f, 0.25f, 0.5f);
	}

	internal static Color4 Rainbow(double offset)
	{
		System.Windows.Media.Color color = Class914.smethod_4221(offset);
		return new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f);
	}

	internal static float EaseOutCubic(double t)
	{
		t = Math.Clamp(t, 0.0, 1.0);
		return (float)(1.0 - Math.Pow(1.0 - t, 3.0));
	}

	internal static float EaseInCubic(double t)
	{
		t = Math.Clamp(t, 0.0, 1.0);
		return (float)(t * t * t);
	}

	internal static Color4 WithAlpha(Color4 c, float a)
	{
		return new Color4(c.R, c.G, c.B, c.A * a);
	}

	internal static void Render(DirectRenderContext ctx)
	{
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 < 200 || tuple.Value.Item4 < 200)
		{
			return;
		}
		(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
		float num = (float)((double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0));
		float num2 = (float)((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0));
		double num3 = Math.Max(0.2, HudLayout.ResScale(num2) * HudLayout.GetScale(StringDecryptor.Decode_158()));
		float num4 = (float)num3;
		HudAnchor item = HudLayout.Get(StringDecryptor.Decode_158()).Anchor;
		int column = (int)item % 3;
		bool flag = (int)item / 3 == 2;
		Point point = HudLayout.TopLeft(StringDecryptor.Decode_158(), num, num2, new System.Windows.Size(450.0 * num3, 120.0 * num3));
		float areaX = (float)point.X;
		float num5 = (float)point.Y;
		float areaW = (float)(450.0 * num3);
		float num6 = (float)(120.0 * num3);
		double now = Now;
		List<Toast> list;
		lock (_lock)
		{
			_toasts.RemoveAll((Toast t) => now - t.Start > t.Duration + 0.24);
			list = new List<Toast>(_toasts);
		}
		if (list.Count == 0)
		{
			return;
		}
		float num7 = 42f * num4;
		float num8 = 6f * num4;
		float num9 = 0f;
		for (int num10 = list.Count - 1; num10 >= 0; num10--)
		{
			Toast toast = list[num10];
			double num11 = now - toast.Start;
			double num12 = (num11 - toast.Duration) / 0.24;
			float num13 = EaseOutCubic(num11 / 0.32);
			float num14 = ((num12 > 0.0) ? EaseInCubic(num12) : 0f);
			float num15 = num13 * (1f - num14);
			float num16 = (flag ? (num5 + num6 - num7 - num9) : (num5 + num9));
			if (float.IsNaN(toast.Y))
			{
				toast.Y = num16;
			}
			toast.Y += (num16 - toast.Y) * 0.22f;
			num9 += (num7 + num8) * num15;
			DrawToast(ctx, toast, num4, areaX, areaW, column, num15, num11, num10);
		}
	}

	internal static void DrawToast(DirectRenderContext ctx, Toast t, float s, float areaX, float areaW, int column, float visible, double age, int index)
	{
		if (visible <= 0.001f)
		{
			return;
		}
		float fontSize = 14f * s;
		ctx.SetFont(StringDecryptor.Decode_1369(), fontSize, Vortice.DirectWrite.FontWeight.Bold);
		float num = ((t.Tag.Length > 0) ? ctx.MeasureText(t.Tag, fontSize).Width : 0f);
		ctx.SetFont(StringDecryptor.Decode_1369(), fontSize, Vortice.DirectWrite.FontWeight.DemiBold);
		float num2 = ((t.Tag.Length > 0 && t.Body.Length > 0) ? (8f * s) : 0f);
		if (t.FitScale != s)
		{
			float num3 = 440f * s - 32f * s - num - num2;
			string text = t.Body;
			if (ctx.MeasureText(text, fontSize).Width > num3)
			{
				while (text.Length > 1 && ctx.MeasureText(text + StringDecryptor.Decode_2438(), fontSize).Width > num3)
				{
					string text2 = default!;
					text = text2.Substring(0, text2.Length - 1);
				}
				text = text.TrimEnd() + StringDecryptor.Decode_2438();
			}
			t.FittedBody = default!;
			t.FitScale = s;
		}
		float item = ctx.MeasureText(t.FittedBody, fontSize).Width;
		float num4 = Math.Clamp(32f * s + num + num2 + item, 200f * s, 440f * s);
		float num5 = 42f * s;
		float num6 = (1f - visible) * 40f * s;
		float num7 = column switch
		{
			0 => areaX - num6, 
			1 => areaX + (areaW - num4) / 2f, 
			_ => areaX + areaW - num4 + num6, 
		};
		float num8 = t.Y + ((column == 1) ? ((1f - visible) * 12f * s) : 0f);
		float num9 = 8f * s;
		Color4 c = ((RainbowMode && !t.IsError) ? Rainbow((double)index * 0.08) : t.Accent);
		ctx.FillRoundedRectangle(num7, num8, num4, num5, num9, num9, new Color4(0.055f, 0.055f, 0.078f, 0.9f * visible));
		ctx.DrawRoundedRectangle(num7 + 0.5f, num8 + 0.5f, num4 - 1f, num5 - 1f, num9, num9, new Color4(1f, 1f, 1f, 0.07f * visible));
		double num10 = Math.Clamp(age / Math.Max(0.01, t.Duration), 0.0, 1.0);
		float num11 = (num4 - 2f * num9) * (float)(1.0 - num10);
		if (num11 > 0.5f)
		{
			ctx.FillRoundedRectangle(num7 + num9, num8 + num5 - 3f * s, num11, 2f * s, 1f * s, 1f * s, WithAlpha(c, 0.55f * visible));
		}
		float num12 = num7 + 16f * s;
		float item2 = ctx.MeasureText(StringDecryptor.Decode_2439(), fontSize).Height;
		float y = num8 + (num5 - item2) / 2f - 1f * s;
		if (t.Tag.Length > 0)
		{
			ctx.SetFont(StringDecryptor.Decode_1369(), fontSize, Vortice.DirectWrite.FontWeight.Bold);
			ctx.DrawText(t.Tag, num12, y, WithAlpha(c, visible), fontSize);
			num12 += num + num2;
		}
		ctx.SetFont(StringDecryptor.Decode_1369(), fontSize, Vortice.DirectWrite.FontWeight.DemiBold);
		ctx.DrawText(t.FittedBody, num12, y, new Color4(0.94f, 0.94f, 0.97f, visible), fontSize);
	}
}
