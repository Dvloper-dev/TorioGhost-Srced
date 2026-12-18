using System;
using System.Collections.Generic;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns1;
using ns2;
using ns3;

namespace TorioClient.GUI.Hud;

internal static class HudLayout
{
	internal const string Section = "hud";

	public const double EdgeMargin = 8.0;

	internal static readonly List<HudElement> _elements = new List<HudElement>();

	internal static readonly Dictionary<string, (HudAnchor Anchor, double X, double Y)> _preview = new Dictionary<string, (HudAnchor, double, double)>();

	internal static readonly Dictionary<string, double> _previewScale = new Dictionary<string, double>();

	public const double MinScale = 0.5;

	public const double MaxScale = 3.0;

	internal static readonly object _lock = new object();

	internal static volatile bool _registered;

	internal static readonly object _registerLock = new object();

	internal static bool _registering;

	public const double RefHeight = 1080.0;

	public static IReadOnlyList<HudElement> Elements
	{
		get
		{
			EnsureRegistered();
			lock (_lock)
			{
				return _elements.ToArray();
			}
		}
	}

	public static event Action<string>? Changed;

	public static void Register(HudElement element)
	{
		lock (_lock)
		{
			_elements.RemoveAll((HudElement e) => e.Id == element.Id);
			_elements.Add(element);
		}
	}

	public static void EnsureRegistered()
	{
		if (_registered)
		{
			return;
		}
		lock (_registerLock)
		{
			if (_registered || _registering)
			{
				return;
			}
			_registering = true;
			try
			{
				Class777.smethod_3686();
				Class549.smethod_2446();
				Class694.smethod_3334();
				Class294.smethod_1556();
				NotificationManager.RegisterHud();
				Class820.smethod_3852();
				Class805.smethod_3796();
				Class546.smethod_2434();
				Class813.smethod_3828();
				Class768.smethod_3640();
				Class763.smethod_3630();
				_registered = true;
			}
			finally
			{
				_registering = false;
			}
		}
	}

	internal static HudElement? Find(string id)
	{
		EnsureRegistered();
		lock (_lock)
		{
			return _elements.Find((HudElement e) => e.Id == id);
		}
	}

	public static (HudAnchor Anchor, double X, double Y) Get(string id)
	{
		lock (_lock)
		{
			if (_preview.TryGetValue(id, out (HudAnchor, double, double) value))
			{
				return value;
			}
		}
		Class7 @class = Class7.smethod_1();
		int num = @class.method_42(StringDecryptor.Decode_325(), id + StringDecryptor.Decode_2566(), -1);
		if (num >= 0 && num <= 8)
		{
			return (Anchor: (HudAnchor)num, X: @class.method_42(StringDecryptor.Decode_325(), id + StringDecryptor.Decode_2567(), 8.0), Y: @class.method_42(StringDecryptor.Decode_325(), id + StringDecryptor.Decode_2568(), 8.0));
		}
		return Find(id)?.GetDefault() ?? (HudAnchor.TopLeft, 8.0, 8.0);
	}

	public static double ResScale(double screenH)
	{
		return Math.Max(0.5, screenH / 1080.0);
	}

	public static Point TopLeft(string id, double screenW, double screenH, Size size)
	{
		(HudAnchor Anchor, double X, double Y) tuple = Get(id);
		HudAnchor item = tuple.Anchor;
		double item2 = tuple.X;
		double item3 = tuple.Y;
		double num = ResScale(screenH);
		item2 *= num;;
		item3 *= num;;
		int num2 = (int)item % 3;
		int num3 = (int)item / 3;
		double value = num2 switch
		{
			2 => screenW - size.Width - item2, 
			0 => item2, 
			_ => (screenW - size.Width) / 2.0 + item2, 
		};
		double value2 = num3 switch
		{
			2 => screenH - size.Height - item3, 
			0 => item3, 
			_ => (screenH - size.Height) / 2.0 + item3, 
		};
		if (num3 == 1 && IsEdgeRowsOnly(id))
		{
			value2 = screenH / 2.0 + item3;
		}
		return new Point(Math.Clamp(value, 0.0, Math.Max(0.0, screenW - size.Width)), Math.Clamp(value2, 0.0, Math.Max(0.0, screenH - size.Height)));
	}

	public static bool IsEdgeRowsOnly(string? id)
	{
		if (id != null)
		{
			return Find(id)?.EdgeRowsOnly ?? false;
		}
		return false;
	}

	public static (HudAnchor Anchor, double X, double Y) FromTopLeft(double left, double top, Size size, double screenW, double screenH, string? id = null)
	{
		double num = left + size.Width / 2.0;
		double num2 = top + size.Height / 2.0;
		int num3 = ((!(num < screenW / 3.0)) ? ((!(num > screenW * 2.0 / 3.0)) ? 1 : 2) : 0);
		int num4 = ((!IsEdgeRowsOnly(id)) ? ((!(num2 < screenH / 3.0)) ? ((!(num2 > screenH * 2.0 / 3.0)) ? 1 : 2) : 0) : ((!(num2 < screenH / 2.0)) ? 2 : 0));
		double num5 = num3 switch
		{
			2 => screenW - size.Width - left, 
			0 => left, 
			_ => left - (screenW - size.Width) / 2.0, 
		};
		double num6 = num4 switch
		{
			2 => screenH - size.Height - top, 
			0 => top, 
			_ => top - (screenH - size.Height) / 2.0, 
		};
		double num7 = ResScale(screenH);
		return (Anchor: (HudAnchor)(num4 * 3 + num3), X: Math.Round(num5 / num7, 1), Y: Math.Round(num6 / num7, 1));
	}

	public static double GetScale(string id)
	{
		lock (_lock)
		{
			if (_previewScale.TryGetValue(id, out var value))
			{
				return value;
			}
		}
		double num = Find(id)?.DefaultScale ?? 1.0;
		return Math.Clamp(Class7.smethod_1().method_42(StringDecryptor.Decode_325(), id + StringDecryptor.Decode_326(), num), 0.5, 3.0);
	}

	public static Size Rescaled(string id, Size measured, double measuredAt)
	{
		double num = ((measuredAt > 0.0) ? (GetScale(id) / measuredAt) : 1.0);
		return new Size(measured.Width * num, measured.Height * num);
	}

	public static void Preview(string id, (HudAnchor Anchor, double X, double Y) place, double? scale = null)
	{
		lock (_lock)
		{
			_preview[id] = place;
			if (scale.HasValue)
			{
				double valueOrDefault = scale.GetValueOrDefault();
				_previewScale[id] = Math.Clamp(valueOrDefault, 0.5, 3.0);
			}
		}
		HudLayout.Changed?.Invoke(id);
	}

	public static void Commit(string id)
	{
		double? num = null;
		(HudAnchor, double, double) value;
		lock (_lock)
		{
			if (!_preview.Remove(id, out value))
			{
				return;
			}
			if (_previewScale.Remove(id, out var value2))
			{
				num = value2;
			}
		}
		Class7 @class = Class7.smethod_1();
		@class.method_46(StringDecryptor.Decode_325(), id + StringDecryptor.Decode_2566(), (int)value.Item1);
		@class.method_46(StringDecryptor.Decode_325(), id + StringDecryptor.Decode_2567(), value.Item2);
		@class.method_46(StringDecryptor.Decode_325(), id + StringDecryptor.Decode_2568(), value.Item3);
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			@class.method_46(StringDecryptor.Decode_325(), id + StringDecryptor.Decode_326(), Math.Round(valueOrDefault, 2));
		}
		HudLayout.Changed?.Invoke(id);
	}

	public static void Reset(string id)
	{
		lock (_lock)
		{
			_preview.Remove(id);
			_previewScale.Remove(id);
		}
		Class7.smethod_1().method_46(StringDecryptor.Decode_325(), id + StringDecryptor.Decode_2566(), -1);
		Class7.smethod_1().method_46(StringDecryptor.Decode_325(), id + StringDecryptor.Decode_326(), Find(id)?.DefaultScale ?? 1.0);
		HudLayout.Changed?.Invoke(id);
	}
}
