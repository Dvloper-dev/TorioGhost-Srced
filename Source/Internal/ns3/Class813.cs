using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Direct2D1;
using Vortice.DirectWrite;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns4;

namespace ns3;

internal static class Class813
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class814
	{
		public static readonly Class814 class814 = new Class814();

		public static Func<bool> func_1;

		public static Func<System.Windows.Size> func_1_0;

		public static Func<(HudAnchor Anchor, double X, double Y)> func_1_1;

		internal bool method_2034()
		{
			return @bool;
		}

		internal System.Windows.Size method_2035()
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
			double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_2012());
			return new System.Windows.Size((double)(25f + float_2) * num, 22.0 * num);
		}

		internal (HudAnchor Anchor, double X, double Y) method_2036()
		{
			return (Anchor: HudAnchor.Left, X: 8.0, Y: 230.0);
		}
	}

	internal static volatile bool @bool;

	internal static int @int = 0;

	internal static int int_0 = 5;

	internal static bool bool_0;

	internal const string @string = "potcounter";

	internal const long @long = 100L;

	internal static long long_0;

	internal static volatile int int_1 = -1;

	internal const float @float = 22f;

	internal const float float_0 = 3f;

	internal const float float_1 = 13f;

	internal static volatile float float_2 = 16f;

	[SpecialName]
	public static bool smethod_3827()
	{
		return @bool;
	}

	public static void smethod_3828()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_2012(),
			Name = StringDecryptor.Decode_2013(),
			IsEnabled = () => @bool,
			GetSize = delegate
			{
				(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
				(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
				double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_2012());
				return new System.Windows.Size((double)(25f + float_2) * num, 22.0 * num);
			},
			GetDefault = () => (Anchor: HudAnchor.Left, X: 8.0, Y: 230.0),
			DefaultScale = 2.0,
			DrawsInEditor = true
		});
	}

	public static bool smethod_3829(bool P_0)
	{
		if (P_0 != @bool)
		{
			int_1 = -1;
			long_0 = 0L;
			@bool = P_0;
			HashHelper.smethod_2389(StringDecryptor.Decode_1310(), P_0);
			HashHelper.smethod_2391();
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1310(), P_0);
		return true;
	}

	internal static void smethod_3830()
	{
		if (!@bool)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		if (tickCount - long_0 < 100)
		{
			return;
		}
		long_0 = tickCount;
		Struct77[] array = Class881.smethod_4121();
		if (array == null)
		{
			smethod_3831(-1);
			return;
		}
		int num = 0;
		Struct77[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			Struct77 @struct = array2[i];
			if (Class491.smethod_2274(@struct, @int))
			{
				num += @struct.method_803();
			}
		}
		Struct77? struct2 = ClientCore.smethod_607();
		if (struct2.HasValue)
		{
			Struct77 valueOrDefault = struct2.GetValueOrDefault();
			if (Class491.smethod_2274(valueOrDefault, @int))
			{
				num += valueOrDefault.method_803();
			}
		}
		smethod_3831(num);
	}

	internal static void smethod_3831(int P_0)
	{
		if (P_0 != int_1)
		{
			if (P_0 >= 0)
			{
				_ = int_1;
				_ = 0;
			}
			int_1 = P_0;
		}
	}

	public static void smethod_3832(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		int num = int_1;
		if (HudEditor.IsOpen)
		{
			if (num <= 0)
			{
				num = 28;
			}
		}
		else if (num <= 0 && bool_0)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue)
		{
			return;
		}
		(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
		float num2 = (float)((double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0));
		float num3 = (float)((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0));
		float num4 = (float)(HudLayout.ResScale(num3) * HudLayout.GetScale(StringDecryptor.Decode_2012()));
		string text = ((num < 0) ? StringDecryptor.Decode_0() : num.ToString());
		float fontSize = 13f * num4;
		float num5 = 22f * num4;
		string fontFamily = P_0.FontFamily;
		Vortice.DirectWrite.FontWeight fontWeight = P_0.FontWeight;
		P_0.SetFont(StringDecryptor.Decode_1322(), fontSize, Vortice.DirectWrite.FontWeight.Normal);
		try
		{
			var (num6, num7) = P_0.MeasureText(text, fontSize);
			if (num >= 0)
			{
				float_2 = num6 / num4;
			}
			else
			{
				num6 = float_2 * num4;
			}
			System.Windows.Point point = HudLayout.TopLeft(StringDecryptor.Decode_2012(), num2, num3, new System.Windows.Size(num5 + 3f * num4 + num6, num5));
			float num8 = (float)point.X;
			float num9 = (float)point.Y;
			ID2D1Bitmap iD2D1Bitmap = Class529.smethod_2372(P_0.DeviceContext);
			bool flag = @int == 1;
			string text2 = (flag ? StringDecryptor.Decode_1252() : StringDecryptor.Decode_922());
			if (iD2D1Bitmap != null && ClientCore.smethod_248() && ClientCore.smethod_665(StringDecryptor.Decode_1319() + text2, text2, (!flag) ? 22 : 0, out var int32Rect))
			{
				P_0.DrawBitmap(iD2D1Bitmap, new RectangleF(num8, num9, num5, num5), new RectangleF(int32Rect.X, int32Rect.Y, int32Rect.Width, int32Rect.Height), (num < 0) ? 0.4f : 1f);
			}
			Color4 color = ((int_0 > 0 && num <= int_0) ? new Color4(1f, 0.3f, 0.3f) : new Color4(1f, 1f, 1f));
			P_0.DrawTextWithOutline(text, num8 + num5 + 3f * num4, num9 + (num5 - num7) / 2f, color, fontSize);
		}
		finally
		{
			P_0.SetFont(fontFamily, fontSize, fontWeight);
		}
	}

	internal static void smethod_3833()
	{
		Class815 @class = Class815.smethod_3834();
		@int = ((@class.property_401 == 1) ? 1 : 0);
		int_0 = (int)Math.Round(@class.property_402);
		bool_0 = @class.property_403;
		long_0 = 0L;
		smethod_3829(NotificationState.smethod_4609(StringDecryptor.Decode_2012()));
	}
}
