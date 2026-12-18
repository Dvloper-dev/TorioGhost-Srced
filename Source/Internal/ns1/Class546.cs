using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Direct2D1;
using Vortice.DirectWrite;
using Vortice.Mathematics;
using ns0;
using ns10;
using ns3;
using ns4;

namespace ns1;

internal static class Class546
{
	internal enum Enum18
	{
		enum18,
		enum18_0,
		enum18_1
	}

	internal struct Struct217 : IEquatable<Struct217>
	{
		[CompilerGenerated]
		internal Int32Rect? nullable_1;

		[CompilerGenerated]
		internal string @string;

		[CompilerGenerated]
		internal int @int;

		[CompilerGenerated]
		internal int int_0;

		[CompilerGenerated]
		internal int int_1;

		[CompilerGenerated]
		internal bool @bool;

		[CompilerGenerated]
		internal ClientCore.Class107? class107;

		public ClientCore.Class107? property_264
		{
			[CompilerGenerated]
			get
			{
				return class107;
			}
			[CompilerGenerated]
			set
			{
				class107 = value;
			}
		}

		public Struct217(Int32Rect? P_0, string P_1, int P_2, int P_3, int P_4, bool P_5, ClientCore.Class107? Block = null)
		{
			nullable_1 = P_0;
			@string = P_1;
			@int = P_2;
			int_0 = P_3;
			int_1 = P_4;
			@bool = P_5;
			class107 = Block;
		}

		[SpecialName]
		[CompilerGenerated]
		public Int32Rect? method_1436()
		{
			return nullable_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1437(Int32Rect? P_0)
		{
			nullable_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_1438()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1439(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1440()
		{
			return @int;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1441(int P_0)
		{
			@int = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1442()
		{
			return int_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1443(int P_0)
		{
			int_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int method_1444()
		{
			return int_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1445(int P_0)
		{
			int_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1446()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1447(bool P_0)
		{
			@bool = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3657());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1448(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1448(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3658());
			P_0.Append(method_1436().ToString());
			P_0.Append(StringDecryptor.Decode_1265());
			P_0.Append((object?)method_1438());
			P_0.Append(StringDecryptor.Decode_3659());
			P_0.Append(method_1440().ToString());
			P_0.Append(StringDecryptor.Decode_3323());
			P_0.Append(method_1442().ToString());
			P_0.Append(StringDecryptor.Decode_3419());
			P_0.Append(method_1444().ToString());
			P_0.Append(StringDecryptor.Decode_3422());
			P_0.Append(method_1446().ToString());
			P_0.Append(StringDecryptor.Decode_3423());
			P_0.Append(property_264);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct217 P_0, Struct217 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct217 P_0, Struct217 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((((EqualityComparer<Int32Rect?>.Default.GetHashCode(nullable_1) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(@string)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(@int)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_0)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(int_1)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool)) * -1521134295 + EqualityComparer<ClientCore.Class107>.Default.GetHashCode(class107);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct217)
			{
				return Equals((Struct217)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct217 P_0)
		{
			if (EqualityComparer<Int32Rect?>.Default.Equals(nullable_1, P_0.nullable_1) && EqualityComparer<string>.Default.Equals(@string, P_0.@string) && EqualityComparer<int>.Default.Equals(@int, P_0.@int) && EqualityComparer<int>.Default.Equals(int_0, P_0.int_0) && EqualityComparer<int>.Default.Equals(int_1, P_0.int_1) && EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool))
			{
				return EqualityComparer<ClientCore.Class107>.Default.Equals(class107, P_0.class107);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1449(out Int32Rect? P_0, out string P_1, out int P_2, out int P_3, out int P_4, out bool P_5, out ClientCore.Class107? Block)
		{
			P_0 = method_1436();
			P_1 = method_1438();
			P_2 = method_1440();
			P_3 = method_1442();
			P_4 = method_1444();
			P_5 = method_1446();
			Block = property_264;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class547
	{
		public static readonly Class547 class547 = new Class547();

		public static Func<bool> func_1;

		public static Func<System.Windows.Size> func_1_0;

		public static Func<(HudAnchor Anchor, double X, double Y)> func_1_1;

		internal bool method_1450()
		{
			return @bool;
		}

		internal System.Windows.Size method_1451()
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
			double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_1317());
			var (num2, num3) = smethod_2436((!HudEditor.IsOpen && !HudField.AnyOpen) ? @int : (bool_1 ? 6 : 4));
			return new System.Windows.Size((double)num2 * num, (double)num3 * num);
		}

		internal (HudAnchor Anchor, double X, double Y) method_1452()
		{
			return (Anchor: HudAnchor.Left, X: 8.0, Y: -40.0);
		}
	}

	internal static bool @bool;

	internal static bool bool_0;

	internal static Enum18 enum18;

	internal static bool bool_1 = true;

	internal const string @string = "armorhud";

	internal const long @long = 250L;

	internal static Struct217[] array = Array.Empty<Struct217>();

	internal static long long_0;

	internal static readonly object @object = new object();

	internal static volatile int @int = 4;

	internal const float @float = 22f;

	internal const float float_0 = 2f;

	internal static readonly string[] array_0 = new string[6]
	{
		StringDecryptor.Decode_1323(),
		StringDecryptor.Decode_1324(),
		StringDecryptor.Decode_1325(),
		StringDecryptor.Decode_1326(),
		StringDecryptor.Decode_1327(),
		StringDecryptor.Decode_762()
	};

	[SpecialName]
	public static bool smethod_2433()
	{
		return @bool;
	}

	public static void smethod_2434()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_1317(),
			Name = StringDecryptor.Decode_1318(),
			IsEnabled = () => @bool,
			GetSize = delegate
			{
				(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
				(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
				double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_1317());
				var (num2, num3) = smethod_2436((!HudEditor.IsOpen && !HudField.AnyOpen) ? @int : (bool_1 ? 6 : 4));
				return new System.Windows.Size((double)num2 * num, (double)num3 * num);
			},
			GetDefault = () => (Anchor: HudAnchor.Left, X: 8.0, Y: -40.0),
			DefaultScale = 3.0,
			DrawsInEditor = true
		});
	}

	internal static Struct217[] smethod_2435(Struct217[] P_0)
	{
		int num = (bool_1 ? 6 : 4);
		if (P_0.Length >= num)
		{
			return P_0;
		}
		Struct217[] array = new Struct217[num];
		for (int i = 0; i < num; i++)
		{
			string text = array_0[i];
			Int32Rect? int32Rect = null;
			if (ClientCore.smethod_248() && ClientCore.smethod_666(StringDecryptor.Decode_1319() + text, text, out var value))
			{
				int32Rect = value;
			}
			int num2 = ClientCore.smethod_239(text);
			array[i] = new Struct217(int32Rect, text, num2, num2, 1, false);
		}
		return array;
	}

	internal static (float W, float H) smethod_2436(int P_0)
	{
		P_0 = Math.Max(P_0, 1);
		float num = (float)P_0 * 22f + (float)(P_0 - 1) * 2f;
		if (!bool_0)
		{
			return (W: 22f, H: num);
		}
		return (W: num, H: 22f);
	}

	public static bool smethod_2437(bool P_0, bool P_1, string P_2, bool P_3)
	{
		bool_0 = P_1;
		Enum18 @enum = ((P_2 == StringDecryptor.Decode_1320()) ? Enum18.enum18_0 : ((P_2 == StringDecryptor.Decode_1321()) ? Enum18.enum18_1 : Enum18.enum18));
		enum18 = @enum;
		bool_1 = P_3;
		return smethod_2438(P_0);
	}

	public static bool smethod_2438(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1309(), true);
			HashHelper.smethod_2391();
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			lock (@object)
			{
				array = Array.Empty<Struct217>();
			}
			HashHelper.smethod_2389(StringDecryptor.Decode_1309(), false);
			HashHelper.smethod_2391();
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1309(), P_0);
		return true;
	}

	internal static void smethod_2439()
	{
		if (!@bool)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		if (tickCount - long_0 < 250)
		{
			return;
		}
		long_0 = tickCount;
		List<Struct217> list = new List<Struct217>(6);
		ClientCore.Struct29[] array = ClientCore.smethod_236();
		if (array != null)
		{
			ClientCore.Struct29[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				ClientCore.Struct29 @struct = array2[i];
				smethod_2440(list, @struct.method_362(), @struct.method_364());
			}
		}
		if (bool_1)
		{
			int num = ClientCore.smethod_969();
			if (num >= 0 && num <= 8)
			{
				Struct77[] array3 = ClientCore.smethod_602();
				if (array3 != null && num < array3.Length)
				{
					smethod_2440(list, array3[num], array3[num].method_813());
				}
			}
			Struct77? struct2 = ClientCore.smethod_607();
			if (struct2.HasValue)
			{
				Struct77 valueOrDefault = struct2.GetValueOrDefault();
				smethod_2440(list, valueOrDefault, valueOrDefault.method_813());
			}
		}
		lock (@object)
		{
			Class546.array = list.ToArray();
		}
	}

	internal static void smethod_2440(List<Struct217> P_0, Struct77 P_1, int P_2)
	{
		if (!P_1.method_817())
		{
			Int32Rect? int32Rect = null;
			if (ClientCore.smethod_248() && ClientCore.smethod_665(P_1.method_811(), P_1.method_805(), P_1.method_809(), out var value))
			{
				int32Rect = value;
			}
			ClientCore.Class107 block = ((!int32Rect.HasValue) ? (ClientCore.smethod_325(P_1.method_815()) ?? ClientCore.smethod_341((P_1.method_811().Length > 0) ? P_1.method_811() : P_1.method_805())) : null);
			int num = ClientCore.smethod_239((P_1.method_811().Length > 0) ? P_1.method_811() : P_1.method_805());
			P_0.Add(new Struct217(int32Rect, P_1.method_805(), (num > 0) ? Math.Max(0, num - P_2) : 0, num, P_1.method_803(), P_1.method_818(), block));
		}
	}

	public static void smethod_2441(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		Struct217[] array;
		lock (@object)
		{
			array = Class546.array;
		}
		if (HudEditor.IsOpen)
		{
			array = smethod_2435(array);
		}
		if (array.Length == 0)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue)
		{
			return;
		}
		(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
		float num = (float)((double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0));
		float num2 = (float)((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0));
		float num3 = (float)(HudLayout.ResScale(num2) * HudLayout.GetScale(StringDecryptor.Decode_1317()));
		@int = array.Length;
		(float W, float H) tuple3 = smethod_2436(array.Length);
		float item = tuple3.W;
		float item2 = tuple3.H;
		System.Windows.Point point = HudLayout.TopLeft(StringDecryptor.Decode_1317(), num, num2, new System.Windows.Size(item * num3, item2 * num3));
		float num4 = (float)point.X;
		float num5 = (float)point.Y;
		float num6 = 22f * num3;
		float num7 = 2f * num3;
		float fontSize = 6.5f * num3;
		bool flag = point.X + (double)(item * num3) * 0.5 > (double)num * 0.5;
		ID2D1Bitmap iD2D1Bitmap = Class529.smethod_2372(P_0.DeviceContext);
		Color4 color = new Color4(0f, 0f, 0f, 0.35f);
		Color4 color2 = new Color4(1f, 1f, 1f);
		float num8 = Math.Max(1f, 1f * num3);
		string fontFamily = P_0.FontFamily;
		Vortice.DirectWrite.FontWeight fontWeight = P_0.FontWeight;
		P_0.SetFont(StringDecryptor.Decode_1322(), fontSize, Vortice.DirectWrite.FontWeight.Normal);
		try
		{
			Struct217[] array2 = array;
			for (int num9 = 0; num9 < array2.Length; num9++)
			{
				Struct217 @struct = array2[num9];
				float num10 = num4 + 2f * num3;
				float num11 = num6 - 4f * num3;
				if (iD2D1Bitmap != null)
				{
					Int32Rect? int32Rect = @struct.method_1436();
					if (int32Rect.HasValue)
					{
						Int32Rect valueOrDefault = int32Rect.GetValueOrDefault();
						RectangleF rectangleF = new RectangleF(num4, num5, num6, num6);
						RectangleF rectangleF2 = new RectangleF(valueOrDefault.X, valueOrDefault.Y, valueOrDefault.Width, valueOrDefault.Height);
						P_0.DrawBitmap(iD2D1Bitmap, rectangleF, rectangleF2);
						if (@struct.method_1446())
						{
							P_0.DrawEnchantGlint(iD2D1Bitmap, rectangleF, rectangleF2);
						}
						goto IL_02bb;
					}
				}
				ClientCore.Class107 property_ = @struct.property_264;
				if ((object)property_ != null)
				{
					float num12 = num6 * 0.08f;
					Class526.smethod_2363(P_0, property_, num4 + num12, num5 + num12, num6 - 2f * num12);
				}
				goto IL_02bb;
				IL_02bb:
				string text = null;
				Color4 color3 = color2;
				float num13 = 1f;
				if (@struct.method_1442() > 0)
				{
					num13 = Math.Clamp((float)@struct.method_1440() / (float)@struct.method_1442(), 0f, 1f);
					color3 = new Color4(Math.Min(1f, 2f * (1f - num13)), Math.Min(1f, 2f * num13), 0.15f);
					string text2;
					switch (enum18)
					{
					case Enum18.enum18_0:
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
						defaultInterpolatedStringHandler.AppendFormatted((int)Math.Round(num13 * 100f));
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
						text2 = defaultInterpolatedStringHandler.ToStringAndClear();
						break;
					}
					case Enum18.enum18:
						text2 = @struct.method_1440().ToString();
						break;
					default:
						text2 = null;
						break;
					}
					text = text2;
					P_0.FillRectangle(num10, num5 + num6 - num8, num11, num8, color);
					P_0.FillRectangle(num10, num5 + num6 - num8, num11 * num13, num8, color3);
				}
				else if (@struct.method_1444() > 1)
				{
					text = @struct.method_1444().ToString();
				}
				if (text != null)
				{
					(float Width, float Height) tuple4 = P_0.MeasureText(text, fontSize);
					float item3 = tuple4.Width;
					float item4 = tuple4.Height;
					float x = (flag ? num10 : (num10 + num11 - item3));
					float y = num5 + num6 - item4 - ((@struct.method_1442() > 0) ? num8 : 0f);
					P_0.DrawTextWithOutline(text, x, y, color3, fontSize);
				}
				if (bool_0)
				{
					num4 += num6 + num7;
				}
				else
				{
					num5 += num6 + num7;
				}
			}
		}
		finally
		{
			P_0.SetFont(fontFamily, fontSize, fontWeight);
		}
	}

	internal static void smethod_2442()
	{
		Class548 @class = Class548.smethod_2443();
		smethod_2437(NotificationState.smethod_4609(StringDecryptor.Decode_1317()), @class.property_265, @class.property_266, @class.property_267);
	}
}
