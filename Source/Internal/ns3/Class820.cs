using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.DirectWrite;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns4;

namespace ns3;

internal static class Class820
{
	internal sealed class Class821
	{
		public nint nint;

		public string @string = StringDecryptor.Decode_0();

		public double @double;

		public ClientCore.Struct43? nullable_1;

		public long @long;
	}

	internal enum Enum39
	{
		enum39,
		enum39_0,
		enum39_1
	}

	[CompilerGenerated]
	internal static class Class822
	{
		public static Action<nint> action_1;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class823
	{
		public static readonly Class823 class823 = new Class823();

		public static Func<bool> func_1;

		public static Func<System.Windows.Size> func_1_0;

		public static Func<(HudAnchor Anchor, double X, double Y)> func_1_1;

		internal bool method_2037()
		{
			return @bool;
		}

		internal System.Windows.Size method_2038()
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
			double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_179());
			System.Windows.Size size = ((Class820.size.Width > 0.0) ? Class820.size : new System.Windows.Size(150.0, 56.0));
			return new System.Windows.Size(size.Width * num, size.Height * num);
		}

		internal (HudAnchor Anchor, double X, double Y) method_2039()
		{
			return (Anchor: HudAnchor.Center, X: 0.0, Y: 130.0);
		}
	}

	internal static bool @bool;

	internal const long @long = 250L;

	internal const string @string = "targethud";

	internal static System.Windows.Size size;

	internal static Class821? class821;

	internal static nint nint;

	internal static bool bool_0;

	internal const long long_0 = 350L;

	internal const long long_1 = 3000L;

	internal static readonly ConcurrentDictionary<nint, long> concurrentDictionary_2 = new ConcurrentDictionary<nint, long>();

	internal static bool bool_1;

	internal static nint nint_0;

	internal static int @int;

	internal static long long_2;

	internal static int int_0;

	internal static long long_3;

	internal static readonly object @object = new object();

	internal static bool bool_2 = true;

	internal static bool bool_3 = true;

	internal static bool bool_4 = true;

	internal static bool bool_5 = true;

	internal static Class259.Enum11 enum11;

	internal static bool bool_6 = true;

	internal static float @float = 0.86f;

	internal static float float_0 = 7f;

	internal static Enum39 enum39 = Enum39.enum39;

	internal const long long_4 = 350L;

	internal const float float_1 = 0.15f;

	internal const float float_2 = 8f;

	internal static readonly Dictionary<nint, ID2D1Bitmap> dictionary_2 = new Dictionary<nint, ID2D1Bitmap>();

	internal static ID2D1DeviceContext? iD2D1DeviceContext;

	internal static float float_3;

	internal static long long_5;

	internal const float float_4 = 9f;

	internal const float float_5 = 6f;

	internal const double @double = 3.5;

	internal const double double_0 = 6.0;

	[SpecialName]
	public static bool smethod_3851()
	{
		return @bool;
	}

	public static void smethod_3852()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_179(),
			Name = StringDecryptor.Decode_2016(),
			IsEnabled = () => @bool,
			GetSize = delegate
			{
				(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
				(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
				double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_179());
				System.Windows.Size size = ((Class820.size.Width > 0.0) ? Class820.size : new System.Windows.Size(150.0, 56.0));
				return new System.Windows.Size(size.Width * num, size.Height * num);
			},
			GetDefault = () => (Anchor: HudAnchor.Center, X: 0.0, Y: 130.0)
		});
	}

	internal static void smethod_3853(nint P_0)
	{
		long tickCount = Environment.TickCount64;
		concurrentDictionary_2[P_0] = tickCount;
		nint num;
		lock (@object)
		{
			num = class821?.nint ?? IntPtr.Zero;
		}
		if (int_0 < 6 && num != IntPtr.Zero)
		{
			int_0++;
		}
		if (concurrentDictionary_2.Count > 256)
		{
			concurrentDictionary_2.Clear();
		}
		if (P_0 == nint_0)
		{
			@int = ((tickCount - long_2 > 3000) ? 1 : (@int + 1));
			long_2 = tickCount;
		}
	}

	internal static void smethod_3854()
	{
		if (bool_1)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		if (tickCount - long_3 >= 2000)
		{
			long_3 = tickCount;
			if (Class902.sproperty_13.method_2266())
			{
				Class902.sproperty_13.method_2262(smethod_3853);
				bool_1 = true;
			}
		}
	}

	internal static void smethod_3855()
	{
		if (bool_1)
		{
			Class902.sproperty_13.method_2263(smethod_3853);
			Class902.sproperty_13.method_2267();
			bool_1 = false;
		}
	}

	public static bool smethod_3856(bool P_0, Class824 P_1)
	{
		bool_2 = P_1.property_409;
		bool_3 = P_1.property_410 != StringDecryptor.Decode_275();
		bool_4 = P_1.property_410 == StringDecryptor.Decode_305();
		bool_5 = P_1.property_411;
		enum11 = Class259.smethod_1405(P_1.property_413);
		bool_6 = P_1.property_415;
		@float = Math.Clamp((float)P_1.property_417, 0f, 1f);
		string property_ = P_1.property_412;
		Enum39 @enum = ((property_ == StringDecryptor.Decode_2017()) ? Enum39.enum39_0 : ((property_ == StringDecryptor.Decode_55()) ? Enum39.enum39_1 : Enum39.enum39));
		enum39 = @enum;
		float_0 = Math.Clamp((float)P_1.property_418, 0f, 28f);
		return smethod_3859(P_0);
	}

	internal static Color4 smethod_3857(float P_0)
	{
		System.Windows.Media.Color color = Class259.smethod_1406(enum11, 0.0, 0.0, Class824.smethod_3865().property_414);
		return new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, P_0);
	}

	internal static Color4 smethod_3858(float P_0)
	{
		int property_ = Class824.smethod_3865().property_416;
		if (property_ < 0)
		{
			return smethod_3862(0.07f, 0.07f, 0.09f, P_0);
		}
		System.Windows.Media.Color color = Class914.smethod_4222((double)property_ / 360.0, 0.7, 0.22);
		return new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, P_0);
	}

	public static bool smethod_3859(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1307(), true);
			HashHelper.smethod_2391();
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			smethod_3855();
			lock (@object)
			{
				class821 = null;
			}
			HashHelper.smethod_2389(StringDecryptor.Decode_1307(), false);
			HashHelper.smethod_2391();
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1307(), P_0);
		return true;
	}

	internal static void smethod_3860()
	{
		if (!@bool)
		{
			return;
		}
		smethod_3854();
		Class963.smethod_4578(ref bool_0);
		nint num = Class963.smethod_4581();
		long tickCount = Environment.TickCount64;
		if (num != IntPtr.Zero && num != nint_0)
		{
			nint_0 = default!;
			@int = 0;
		}
		if (num == IntPtr.Zero)
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		ClientCore.Struct28? @struct = null;
		foreach (ClientCore.Struct28 item in ClientCore.smethod_196())
		{
			if (item.method_338() == num)
			{
				@struct = item;
				break;
			}
		}
		if (!tuple.HasValue || !@struct.HasValue)
		{
			return;
		}
		ClientCore.Struct28 valueOrDefault = @struct.GetValueOrDefault();
		string text = null;
		foreach (var item2 in ClientCore.smethod_838(tuple.Value.Item4).Entities)
		{
			if (item2.Ptr == num)
			{
				text = item2.Name;
				break;
			}
		}
		if (text == null)
		{
			return;
		}
		double num2 = valueOrDefault.method_342() - tuple.Value.Item1;
		double num3 = valueOrDefault.method_344() - tuple.Value.Item2;
		double num4 = valueOrDefault.method_346() - tuple.Value.Item3;
		Class821 @class = new Class821
		{
			nint = num,
			@string = Class793.smethod_3748(text),
			@double = Math.Sqrt(num2 * num2 + num3 * num3 + num4 * num4),
			nullable_1 = ClientCore.smethod_950(num),
			@long = tickCount
		};
		if (num != nint)
		{
			nint = default!;
			_ = @class.nullable_1.HasValue;
		}
		lock (@object)
		{
			class821 = default!;
		}
	}

	internal static ID2D1Bitmap? smethod_3861(ID2D1DeviceContext P_0, nint P_1, ClientCore.Struct43 P_2)
	{
		if ((object)P_0 != iD2D1DeviceContext)
		{
			foreach (ID2D1Bitmap value2 in dictionary_2.Values)
			{
				value2.Dispose();
			}
			dictionary_2.Clear();
			iD2D1DeviceContext = P_0;
		}
		if (dictionary_2.TryGetValue(P_1, out ID2D1Bitmap value))
		{
			return value;
		}
		if (dictionary_2.Count > 32)
		{
			foreach (ID2D1Bitmap value3 in dictionary_2.Values)
			{
				value3.Dispose();
			}
			dictionary_2.Clear();
		}
		GCHandle gCHandle = GCHandle.Alloc(P_2.method_641(), GCHandleType.Pinned);
		ID2D1Bitmap iD2D1Bitmap2;
		try
		{
			ID2D1Bitmap1 iD2D1Bitmap = P_0.CreateBitmap(bitmapProperties: new BitmapProperties1(new Vortice.DCommon.PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied)), size: new SizeI(P_2.method_639(), P_2.method_639()), sourceData: gCHandle.AddrOfPinnedObject(), pitch: (uint)(P_2.method_639() * 4));
			iD2D1Bitmap2 = (dictionary_2[P_1] = iD2D1Bitmap);
			iD2D1Bitmap2 = iD2D1Bitmap2;
		}
		catch
		{
			iD2D1Bitmap2 = null;
		}
		finally
		{
			gCHandle.Free();
		}
		return iD2D1Bitmap2;
	}

	internal static Color4 smethod_3862(float P_0, float P_1, float P_2, float P_3)
	{
		return new Color4(P_0, P_1, P_2, P_3);
	}

	public static void smethod_3863(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		Class821 @class;
		lock (@object)
		{
			@class = class821;
		}
		long timestamp = Stopwatch.GetTimestamp();
		float num = ((long_5 == 0L) ? 0f : ((float)Math.Min(0.1, (double)(timestamp - long_5) / (double)Stopwatch.Frequency)));
		long_5 = timestamp;
		bool flag = @class != null && Environment.TickCount64 - @class.@long <= 250;
		float_3 = Math.Clamp(float_3 + (float)(flag ? 1 : (-1)) * 9f * num, 0f, 1f);
		if (@class == null || float_3 <= 0.01f)
		{
			return;
		}
		float num2 = float_3 * float_3 * (3f - 2f * float_3);
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue)
		{
			return;
		}
		(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
		float num3 = (float)((double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0));
		float num4 = (float)((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0));
		float num5 = (float)(HudLayout.ResScale(num4) * HudLayout.GetScale(StringDecryptor.Decode_179()));
		float num6 = 8f * num5;
		float num7 = 40f * num5;
		float num8 = float_0 * num5;
		float fontSize = 14f * num5;
		float fontSize2 = 11f * num5;
		string fontFamily = P_0.FontFamily;
		P_0.SetFont(fontFamily, fontSize, Vortice.DirectWrite.FontWeight.DemiBold);
		var (val, num9) = P_0.MeasureText(@class.@string, fontSize);
		P_0.SetFont(fontFamily, fontSize2);
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted(@class.@double, StringDecryptor.Decode_1048());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1202());
		string text = defaultInterpolatedStringHandler.ToStringAndClear();
		(float Width, float Height) tuple4 = P_0.MeasureText(text, fontSize2);
		float num10 = tuple4.Width;
		float num11 = tuple4.Height;
		float num12 = 0f;
		long value;
		long num13 = (concurrentDictionary_2.TryGetValue(@class.nint, out value) ? (Environment.TickCount64 - value) : long.MaxValue);
		if (num13 < 350)
		{
			num12 = 1f - (float)num13 / 350f;
		}
		bool flag2 = bool_5 && @class.nint == nint_0 && @int >= 2 && Environment.TickCount64 - long_2 <= 3000;
		string text2;
		if (!flag2)
		{
			text2 = StringDecryptor.Decode_0();
		}
		else
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2018());
			defaultInterpolatedStringHandler.AppendFormatted(@int);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2019());
			text2 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		string text3 = text2;
		float num14 = (flag2 ? P_0.MeasureText(text3, fontSize2).Width : 0f);
		if (!bool_3)
		{
			num10 = 0f;
			text3 = text3.TrimStart();
			num14 = (flag2 ? P_0.MeasureText(text3, fontSize2).Width : 0f);
		}
		if (!(bool_3 || flag2))
		{
			num11 = 0f;
		}
		float num15 = Math.Max(val, num10 + num14);
		float num16 = (bool_2 ? num7 : (num9 + num11));
		float num17 = (bool_2 ? (num7 + num6) : 0f);
		float num18 = num6 + num17 + num15 + num6;
		float num19 = num6 + num16 + num6;
		size = new System.Windows.Size(num18 / num5, num19 / num5);
		System.Windows.Point point = HudLayout.TopLeft(StringDecryptor.Decode_179(), num3, num4, new System.Windows.Size(num18, num19));
		float num20 = ((num12 > 0f && enum39 == Enum39.enum39) ? (MathF.Sin((float)num13 * 0.09f) * 3f * num5 * num12) : 0f);
		float num21 = (float)Math.Floor(point.X);
		float num22 = (float)Math.Floor(point.Y + (double)((1f - num2) * 6f * num5));
		Color4 color = smethod_3858(@float * num2);
		P_0.FillRoundedRectangle(num21, num22, num18, num19, num8, num8, color);
		if (bool_6)
		{
			P_0.DrawRoundedRectangle(num21 + 0.5f, num22 + 0.5f, num18 - 1f, num19 - 1f, num8, num8, smethod_3857(0.75f * num2), 1.5f * num5);
		}
		float num23 = num21 + num6 + num20;
		float num24 = num22 + num6;
		if (bool_2)
		{
			float num25 = ((enum39 == Enum39.enum39_0 && num13 < 350) ? ((float)num13 / 350f) : (-1f));
			ID2D1DeviceContext deviceContext = P_0.DeviceContext;
			Matrix3x2 transform = deviceContext.Transform;
			if (num25 >= 0f)
			{
				float scale = 1f + 0.15f * MathF.Sin(MathF.PI * Math.Min(1f, num25 * 2f));
				float radians = MathF.PI * 2f / 45f * MathF.Sin(MathF.PI * num25) * (1f - num25 * 0.5f);
				Vector2 centerPoint = new Vector2(num23 + num7 / 2f, num24 + num7 / 2f);
				deviceContext.Transform = Matrix3x2.CreateScale(scale, centerPoint) * Matrix3x2.CreateRotation(radians, centerPoint) * transform;
			}
			try
			{
				ClientCore.Struct43? nullable_ = @class.nullable_1;
				object obj;
				if (nullable_.HasValue)
				{
					ClientCore.Struct43 valueOrDefault = nullable_.GetValueOrDefault();
					obj = smethod_3861(deviceContext, @class.nint, valueOrDefault);
				}
				else
				{
					obj = null;
				}
				ID2D1Bitmap iD2D1Bitmap = (ID2D1Bitmap)obj;
				if (iD2D1Bitmap != null)
				{
					P_0.DrawBitmap(iD2D1Bitmap, new RectangleF(num23, num24, num7, num7), new RectangleF(0f, 0f, @class.nullable_1.Value.method_639(), @class.nullable_1.Value.method_639()), num2);
				}
				else
				{
					P_0.FillRoundedRectangle(num23, num24, num7, num7, 2f * num5, 2f * num5, smethod_3862(0.22f, 0.22f, 0.26f, num2));
				}
				if (enum39 == Enum39.enum39 && num12 > 0f)
				{
					P_0.FillRectangle(num23, num24, num7, num7, smethod_3862(1f, 0.15f, 0.15f, 0.55f * num12 * num2));
				}
				else if (num25 >= 0f)
				{
					P_0.FillRectangle(num23, num24, num7, num7, smethod_3862(1f, 1f, 1f, 0.5f * (1f - num25) * (1f - num25) * num2));
				}
			}
			finally
			{
				deviceContext.Transform = transform;
			}
		}
		float num26 = num21 + num6 + num17;
		float num27 = num24 + (num16 - num9 - num11) / 2f;
		P_0.SetFont(fontFamily, fontSize, Vortice.DirectWrite.FontWeight.DemiBold);
		P_0.DrawText(@class.@string, num26, num27, smethod_3857(num2), fontSize);
		P_0.SetFont(fontFamily, fontSize2);
		Color4 color2 = ((!bool_4) ? smethod_3862(0.75f, 0.75f, 0.8f, num2) : ((@class.@double <= 3.5) ? smethod_3862(0.45f, 0.95f, 0.55f, num2) : ((@class.@double <= 6.0) ? smethod_3862(1f, 0.82f, 0.35f, num2) : smethod_3862(1f, 0.45f, 0.42f, num2))));
		if (bool_3)
		{
			P_0.DrawText(text, num26, num27 + num9, color2, fontSize2);
		}
		if (flag2)
		{
			P_0.DrawText(text3, num26 + num10, num27 + num9, smethod_3862(1f, 0.55f + 0.45f * (1f - num12), 0.35f + 0.65f * (1f - num12), num2), fontSize2);
		}
		P_0.SetFont(fontFamily, fontSize2);
	}

	internal static void smethod_3864()
	{
		smethod_3856(NotificationState.smethod_4609(StringDecryptor.Decode_179()), Class824.smethod_3865());
	}
}
