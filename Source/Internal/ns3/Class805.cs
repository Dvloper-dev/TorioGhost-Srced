using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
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

internal static class Class805
{
	internal sealed class Class806
	{
		public nint nint;

		public string @string = StringDecryptor.Decode_0();

		public bool @bool;

		public bool bool_0;

		public ClientCore.Struct43? nullable_1;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class807
	{
		public static readonly Class807 class807 = new Class807();

		public static Func<bool> func_1;

		public static Func<System.Windows.Size> func_1_0;

		public static Func<(HudAnchor Anchor, double X, double Y)> func_1_1;

		public static Comparison<Class806> comparison_1;

		internal bool method_2030()
		{
			return @bool;
		}

		internal System.Windows.Size method_2031()
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
			double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_2007());
			System.Windows.Size size = ((Class805.size.Width > 0.0) ? Class805.size : new System.Windows.Size(170.0, 120.0));
			return new System.Windows.Size(size.Width * num, size.Height * num);
		}

		internal (HudAnchor Anchor, double X, double Y) method_2032()
		{
			return (Anchor: HudAnchor.Top, X: 0.0, Y: 40.0);
		}

		internal int method_2033(Class806 P_0, Class806 P_1)
		{
			if (P_0.bool_0 == P_1.bool_0)
			{
				return string.Compare(Class841.smethod_3929(P_0.@string), Class841.smethod_3929(P_1.@string), StringComparison.OrdinalIgnoreCase);
			}
			if (!P_0.bool_0)
			{
				return 1;
			}
			return -1;
		}
	}

	internal static bool @bool;

	public const string @string = "playerlist_hold";

	public const string CardId = "tab";

	internal static string string_1 = StringDecryptor.Decode_2009();

	internal static int @int = 12;

	internal static volatile bool bool_0;

	internal const string string_2 = "playerlist";

	internal static System.Windows.Size size;

	internal static readonly object @object = new object();

	internal static List<Class806> list_1 = new List<Class806>();

	internal static readonly Dictionary<nint, (ID2D1Bitmap Bmp, byte[] Src)> dictionary_2 = new Dictionary<nint, (ID2D1Bitmap, byte[])>();

	internal static ID2D1DeviceContext? iD2D1DeviceContext;

	[SpecialName]
	public static bool smethod_3795()
	{
		return @bool;
	}

	public static void smethod_3796()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_2007(),
			Name = StringDecryptor.Decode_2008(),
			IsEnabled = () => @bool,
			GetSize = delegate
			{
				(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
				(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
				double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_2007());
				System.Windows.Size size = ((Class805.size.Width > 0.0) ? Class805.size : new System.Windows.Size(170.0, 120.0));
				return new System.Windows.Size(size.Width * num, size.Height * num);
			},
			GetDefault = () => (Anchor: HudAnchor.Top, X: 0.0, Y: 40.0)
		});
	}

	public static bool smethod_3797(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1308(), true);
			HashHelper.smethod_2391();
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			bool_0 = false;
			lock (@object)
			{
				list_1 = new List<Class806>();
			}
			HashHelper.smethod_2389(StringDecryptor.Decode_1308(), false);
			HashHelper.smethod_2391();
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1308(), P_0);
		return true;
	}

	public static bool smethod_3798(bool P_0, string? P_1, int P_2)
	{
		string_1 = (string.IsNullOrWhiteSpace(P_1) ? StringDecryptor.Decode_2009() : P_1);
		@int = Math.Clamp(P_2, 4, 40);
		return smethod_3797(P_0);
	}

	internal static bool smethod_3799()
	{
		if (string_1.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (UtilityHelper.smethod_4000(string_1))
		{
			return WindowManager.sproperty_12.method_2244();
		}
		return false;
	}

	internal static void smethod_3800()
	{
		if (!@bool)
		{
			return;
		}
		bool_0 = smethod_3799() || HudEditor.IsOpen;
		if (!bool_0)
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			lock (@object)
			{
				list_1 = new List<Class806>();
				return;
			}
		}
		List<Class806> list = new List<Class806>();
		foreach (var item in ClientCore.smethod_838(tuple.Value.Item4).Entities)
		{
			if (item.Ptr != IntPtr.Zero && !string.IsNullOrWhiteSpace(item.Name))
			{
				list.Add(new Class806
				{
					nint = item.Ptr,
					@string = Class793.smethod_3748(item.Name.Trim()),
					@bool = Class841.smethod_3928().method_2069(item.Name),
					bool_0 = Class906.smethod_4198(item.Name)
				});
			}
		}
		list.Sort(delegate(Class806 P_0, Class806 P_1)
		{
			if (P_0.bool_0 == P_1.bool_0)
			{
				return string.Compare(Class841.smethod_3929(P_0.@string), Class841.smethod_3929(P_1.@string), StringComparison.OrdinalIgnoreCase);
			}
			return (!P_0.bool_0) ? 1 : (-1);
		});
		foreach (Class806 item2 in list)
		{
			item2.nullable_1 = ClientCore.smethod_950(item2.nint);
		}
		lock (@object)
		{
			list_1 = list;
		}
	}

	internal static ID2D1Bitmap? smethod_3801(ID2D1DeviceContext P_0, nint P_1, ClientCore.Struct43 P_2)
	{
		if ((object)P_0 != iD2D1DeviceContext)
		{
			foreach (var value2 in dictionary_2.Values)
			{
				value2.Bmp.Dispose();
			}
			dictionary_2.Clear();
			iD2D1DeviceContext = P_0;
		}
		if (dictionary_2.TryGetValue(P_1, out (ID2D1Bitmap, byte[]) value))
		{
			if (value.Item2 == P_2.method_641())
			{
				return value.Item1;
			}
			value.Item1.Dispose();
			dictionary_2.Remove(P_1);
		}
		if (dictionary_2.Count > 64)
		{
			foreach (var value3 in dictionary_2.Values)
			{
				value3.Bmp.Dispose();
			}
			dictionary_2.Clear();
		}
		GCHandle gCHandle = GCHandle.Alloc(P_2.method_641(), GCHandleType.Pinned);
		try
		{
			ID2D1Bitmap1 iD2D1Bitmap = P_0.CreateBitmap(bitmapProperties: new BitmapProperties1(new PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied)), size: new SizeI(P_2.method_639(), P_2.method_639()), sourceData: gCHandle.AddrOfPinnedObject(), pitch: (uint)(P_2.method_639() * 4));
			dictionary_2[P_1] = (iD2D1Bitmap, P_2.method_641());
			return iD2D1Bitmap;
		}
		catch
		{
			return null;
		}
		finally
		{
			gCHandle.Free();
		}
	}

	internal static Color4 smethod_3802(float P_0, float P_1, float P_2, float P_3)
	{
		return new Color4(P_0, P_1, P_2, P_3);
	}

	public static void smethod_3803(DirectRenderContext P_0)
	{
		if (!@bool || !bool_0 || (ThreadWorker.sproperty_11.method_2210() && !HudEditor.IsOpen))
		{
			return;
		}
		List<Class806> list;
		lock (@object)
		{
			list = list_1;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue)
		{
			return;
		}
		(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
		float num = (float)((double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0));
		float num2 = (float)((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0));
		float num3 = (float)(HudLayout.ResScale(num2) * HudLayout.GetScale(StringDecryptor.Decode_2007()));
		float num4 = 7f * num3;
		float num5 = 6f * num3;
		float num6 = 16f * num3;
		float num7 = 20f * num3;
		float num8 = 6f * num3;
		float num9 = 14f * num3;
		float fontSize = 12f * num3;
		string fontFamily = P_0.FontFamily;
		int count = list.Count;
		if (count == 0 && !HudEditor.IsOpen)
		{
			return;
		}
		float num10 = ((count == 0) ? (100f * num3) : 0f);
		for (int i = 0; i < count; i++)
		{
			P_0.SetFont(fontFamily, fontSize, list[i].bool_0 ? Vortice.DirectWrite.FontWeight.Bold : Vortice.DirectWrite.FontWeight.Normal);
			num10 = Math.Max(num10, P_0.MeasureText(list[i].@string, fontSize).Width);
		}
		P_0.SetFont(fontFamily, fontSize, Vortice.DirectWrite.FontWeight.Normal);
		int num11 = Math.Max(1, @int);
		int num12 = Math.Max(1, (count + num11 - 1) / num11);
		int num13 = Math.Max(1, Math.Min(count, num11));
		float num14 = num6 + num8 + num10;
		float num15 = num4 * 2f + (float)num12 * num14 + (float)(num12 - 1) * num9;
		float num16 = num4 * 2f + (float)num13 * num7;
		size = new System.Windows.Size(num15 / num3, num16 / num3);
		System.Windows.Point point = HudLayout.TopLeft(StringDecryptor.Decode_2007(), num, num2, new System.Windows.Size(num15, num16));
		float num17 = (float)Math.Floor(point.X);
		float num18 = (float)Math.Floor(point.Y);
		P_0.FillRoundedRectangle(num17, num18, num15, num16, num5, num5, smethod_3802(0.07f, 0.07f, 0.09f, 0.82f));
		P_0.DrawRoundedRectangle(num17 + 0.5f, num18 + 0.5f, num15 - 1f, num16 - 1f, num5, num5, smethod_3802(1f, 1f, 1f, 0.08f));
		float num19 = num18 + num4;
		for (int j = 0; j < count; j++)
		{
			Class806 @class = list[j];
			int num20 = j / num11;
			int num21 = j % num11;
			float num22 = num17 + num4 + (float)num20 * (num14 + num9);
			float num23 = num19 + (float)num21 * num7;
			float y = num23 + (num7 - num6) / 2f;
			ClientCore.Struct43? nullable_ = @class.nullable_1;
			object obj;
			if (nullable_.HasValue)
			{
				ClientCore.Struct43 valueOrDefault = nullable_.GetValueOrDefault();
				obj = smethod_3801(P_0.DeviceContext, @class.nint, valueOrDefault);
			}
			else
			{
				obj = null;
			}
			ID2D1Bitmap iD2D1Bitmap = (ID2D1Bitmap)obj;
			if (iD2D1Bitmap != null)
			{
				P_0.DrawBitmap(iD2D1Bitmap, new RectangleF(num22, y, num6, num6), new RectangleF(0f, 0f, @class.nullable_1.Value.method_639(), @class.nullable_1.Value.method_639()));
			}
			else
			{
				P_0.FillRoundedRectangle(num22, y, num6, num6, 2f * num3, 2f * num3, smethod_3802(0.22f, 0.22f, 0.26f, 1f));
			}
			P_0.SetFont(fontFamily, fontSize, @class.bool_0 ? Vortice.DirectWrite.FontWeight.Bold : Vortice.DirectWrite.FontWeight.Normal);
			Color4 color = (@class.bool_0 ? smethod_3802(1f, 0.82f, 0.3f, 1f) : (@class.@bool ? smethod_3802(0.45f, 0.95f, 0.55f, 1f) : smethod_3802(1f, 1f, 1f, 1f)));
			float item = P_0.MeasureText(@class.@string, fontSize).Height;
			float x = num22 + num6 + num8;
			float y2 = num23 + (num7 - item) / 2f;
			if (@class.bool_0 && P_0.BeginGlow())
			{
				P_0.DrawText(@class.@string, x, y2, smethod_3802(1f, 0.72f, 0.12f, 0.9f), fontSize);
				P_0.EndGlow(3.5f * num3);
			}
			P_0.DrawText(@class.@string, x, y2, color, fontSize);
			P_0.SetFont(fontFamily, fontSize, Vortice.DirectWrite.FontWeight.Normal);
		}
	}

	internal static void smethod_3804()
	{
		smethod_3798(NotificationState.smethod_4609(StringDecryptor.Decode_2007()), NotificationState.smethod_4610(StringDecryptor.Decode_2010()), Class808.smethod_3805().property_394);
	}
}
