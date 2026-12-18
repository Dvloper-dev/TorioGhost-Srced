using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns4;

namespace ns2;

internal static class Class750
{
	internal struct Struct339
	{
		public float @float;

		public float float_0;

		public string @string;

		public Int32Rect? nullable_1;
	}

	internal static bool @bool;

	internal static double @double = 32.0;

	internal static double double_0 = 12.0;

	internal static bool bool_0 = true;

	internal static bool bool_1;

	internal static bool bool_2 = true;

	internal static bool bool_3 = true;

	internal const double double_1 = 0.55;

	internal static readonly List<Struct339> list_1 = new List<Struct339>();

	internal static readonly Dictionary<string, string> dictionary_2 = new Dictionary<string, string>();

	[SpecialName]
	public static bool smethod_3599()
	{
		return @bool;
	}

	public static bool smethod_3600(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1291(), true);
			HashHelper.smethod_2391();
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			lock (list_1)
			{
				list_1.Clear();
			}
			HashHelper.smethod_2389(StringDecryptor.Decode_1291(), false);
			HashHelper.smethod_2391();
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1291(), P_0);
		return true;
	}

	public static bool smethod_3601(bool P_0, double P_1, double P_2, bool P_3, bool P_4, bool P_5, bool P_6 = true)
	{
		bool_3 = P_6;
		@double = Math.Clamp(P_1, 4.0, 128.0);
		double_0 = Math.Clamp(P_2, 8.0, 36.0);
		bool_0 = P_3;
		bool_1 = P_4;
		bool_2 = P_5;
		return smethod_3600(P_0);
	}

	internal static void smethod_3602()
	{
		if (!@bool)
		{
			return;
		}
		Struct214? @struct = Struct214.smethod_2375();
		if (@struct.HasValue)
		{
			Struct214 valueOrDefault = @struct.GetValueOrDefault();
			List<ClientCore.Struct28> list = ClientCore.smethod_196();
			bool flag = bool_2 && ClientCore.smethod_248();
			lock (list_1)
			{
				list_1.Clear();
				foreach (ClientCore.Struct28 item in list)
				{
					ClientCore.Struct27? struct2 = item.method_354();
					if (!struct2.HasValue)
					{
						continue;
					}
					ClientCore.Struct27 valueOrDefault2 = struct2.GetValueOrDefault();
					double num = (double)item.method_344() + 0.55;
					double num2 = valueOrDefault.method_1383(item.method_342(), num, item.method_346());
					if (!(num2 > @double) && valueOrDefault.method_1384(item.method_342(), num, item.method_346(), out var num3, out var float_))
					{
						string text = smethod_3604((valueOrDefault2.method_332().Length > 0) ? valueOrDefault2.method_332() : valueOrDefault2.method_330());
						if (bool_0 && valueOrDefault2.method_334() > 1)
						{
							string text2 = default!;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1388());
							defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.method_334());
							text = text2 + defaultInterpolatedStringHandler.ToStringAndClear();
						}
						if (bool_1)
						{
							string text3 = default!;
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 1);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_368());
							defaultInterpolatedStringHandler.AppendFormatted(num2, StringDecryptor.Decode_1048());
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1389());
							text = text3 + defaultInterpolatedStringHandler.ToStringAndClear();
						}
						Int32Rect? nullable_ = null;
						if (flag && ClientCore.smethod_666(valueOrDefault2.method_330(), valueOrDefault2.method_332(), out var value))
						{
							nullable_ = value;
						}
						list_1.Add(new Struct339
						{
							@float = num3,
							float_0 = float_,
							@string = text,
							nullable_1 = nullable_
						});
					}
				}
				return;
			}
		}
		smethod_3605();
	}

	public static void smethod_3603(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		Color4 color = new Color4(1f, 1f, 1f);
		Color4 color2 = new Color4(0f, 0f, 0f, 0.6f);
		Color4 color3 = new Color4(0f, 0f, 0f, 0.85f);
		float fontSize = (float)double_0;
		lock (list_1)
		{
			if (list_1.Count == 0)
			{
				return;
			}
			ID2D1Bitmap iD2D1Bitmap = Class529.smethod_2372(P_0.DeviceContext);
			foreach (Struct339 item in list_1)
			{
				var (num, num2) = P_0.MeasureText(item.@string, fontSize);
				int num3;
				float num4;
				if (iD2D1Bitmap != null)
				{
					num3 = (item.nullable_1.HasValue ? 1 : 0);
					if (num3 != 0)
					{
						num4 = (float)Math.Round(num2 + 2f);
						goto IL_00fa;
					}
				}
				else
				{
					num3 = 0;
				}
				num4 = 0f;
				goto IL_00fa;
				IL_00fa:
				float num5 = num4;
				float num6 = ((num3 != 0) ? 3f : 0f);
				float num7 = num + num5 + num6 + 8f;
				float num8 = Math.Max(num2, num5) + 4f;
				float num9 = (float)Math.Floor(item.@float - num7 * 0.5f);
				float num10 = (float)Math.Floor(item.float_0 - num8);
				if (bool_3)
				{
					P_0.FillRoundedRectangle(num9, num10, num7, num8, 3f, 3f, color2);
				}
				if (num3 != 0)
				{
					Int32Rect value = item.nullable_1.Value;
					P_0.DrawBitmap(iD2D1Bitmap, new RectangleF(num9 + 4f, num10 + (num8 - num5) * 0.5f, num5, num5), new RectangleF(value.X, value.Y, value.Width, value.Height));
				}
				float num11 = num9 + 4f + num5 + num6;
				float num12 = num10 + (num8 - num2) * 0.5f;
				if (!bool_3)
				{
					P_0.DrawText(item.@string, num11 + 1f, num12 + 1f, color3, fontSize);
				}
				P_0.DrawText(item.@string, num11, num12, color, fontSize);
			}
		}
	}

	internal static string smethod_3604(string P_0)
	{
		lock (dictionary_2)
		{
			if (dictionary_2.TryGetValue(P_0, out string value))
			{
				return value;
			}
			string text = P_0;
			int num = text.IndexOf(':');
			if (num >= 0)
			{
				string text2 = value;
				int num2 = num + 1;
				text = text2.Substring(num2, text2.Length - num2);
			}
			text = Regex.Replace(text, StringDecryptor.Decode_1891(), StringDecryptor.Decode_0());
			text = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text.Replace('_', ' '));
			if (dictionary_2.Count > 1024)
			{
				dictionary_2.Clear();
			}
			return dictionary_2[P_0] = value;
		}
	}

	internal static void smethod_3605()
	{
		lock (list_1)
		{
			list_1.Clear();
		}
	}

	internal static void smethod_3606()
	{
		Class751 @class = Class751.smethod_3607();
		smethod_3601(NotificationState.smethod_4609(StringDecryptor.Decode_1892()), @class.property_337, @class.property_338, @class.property_339, @class.property_340, @class.property_341, @class.property_342);
	}
}
