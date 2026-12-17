using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.ClickGui;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.DirectWrite;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns4;

namespace ns3;

internal static class Class763
{
	private sealed class Class764(string, string, bool, bool) : IEquatable<Class764>
	{
		[CompilerGenerated]
		private readonly string @string;

		[CompilerGenerated]
		private readonly string string_0;

		[CompilerGenerated]
		private readonly bool @bool;

		[CompilerGenerated]
		private readonly bool bool_0;

		[CompilerGenerated]
		private Type property_348
		{
			[CompilerGenerated]
			get
			{
				return typeof(Class764);
			}
		}

		public Class764(string P_0, string P_1, bool P_2, bool P_3)
		{
			@string = P_0;
			string_0 = P_1;
			@bool = P_2;
			bool_0 = P_3;
			base._002Ector();
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_1962()
		{
			return P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1963(string P_0)
		{
			P_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_1964()
		{
			return string_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1965(string P_0)
		{
			string_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1966()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1967(bool P_0)
		{
			@bool = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1968()
		{
			return bool_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1969(bool P_0)
		{
			bool_0 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3738());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1970(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool method_1970(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(StringDecryptor.Decode_1721());
			P_0.Append((object?)method_1962());
			P_0.Append(StringDecryptor.Decode_2149());
			P_0.Append((object?)method_1964());
			P_0.Append(StringDecryptor.Decode_3739());
			P_0.Append(method_1966().ToString());
			P_0.Append(StringDecryptor.Decode_3740());
			P_0.Append(method_1968().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Class764? P_0, Class764? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Class764? P_0, Class764? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(property_348) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(string_0)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bool_0);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Class764);
		}

		[CompilerGenerated]
		public bool Equals(Class764? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && property_348 == P_0.property_348 && EqualityComparer<string>.Default.Equals(P_0, P_0.P_0) && EqualityComparer<string>.Default.Equals(string_0, P_0.string_0) && EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool))
				{
					return EqualityComparer<bool>.Default.Equals(bool_0, P_0.bool_0);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Class764 method_1971()
		{
			return new Class764(this);
		}

		[CompilerGenerated]
		private Class764(Class764 P_0)
		{
			@string = P_0.@string;
			string_0 = P_0.string_0;
			@bool = P_0.@bool;
			bool_0 = P_0.bool_0;
		}

		[CompilerGenerated]
		public void method_1972(out string P_0, out string P_1, out bool P_2, out bool P_3)
		{
			P_0 = method_1962();
			P_1 = method_1964();
			P_2 = method_1966();
			P_3 = method_1968();
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class765
	{
		public static readonly Class765 class765 = new Class765();

		public static Func<bool> func_1;

		public static Func<System.Windows.Size> func_1_0;

		public static Func<(HudAnchor Anchor, double X, double Y)> func_1_1;

		public static Comparison<Class764> comparison_1;

		internal bool method_1973()
		{
			return @bool;
		}

		internal System.Windows.Size method_1974()
		{
			(int, int, int, int)? tuple = Class900.sproperty_12.method_2245();
			(uint, uint) tuple2 = Class900.sproperty_12.method_2252();
			double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_1898());
			return new System.Windows.Size(Math.Max(size.Width, 120.0) * num, Math.Max(size.Height, 40.0) * num);
		}

		internal (HudAnchor Anchor, double X, double Y) method_1975()
		{
			return (Anchor: HudAnchor.Left, X: 10.0, Y: 220.0);
		}

		internal int method_1976(Class764 P_0, Class764 P_1)
		{
			if (P_0.method_1966() == P_1.method_1966())
			{
				return string.Compare(P_0.method_1962(), P_1.method_1962(), StringComparison.OrdinalIgnoreCase);
			}
			if (!P_0.method_1966())
			{
				return 1;
			}
			return -1;
		}
	}

	private static volatile bool @bool;

	private static bool bool_0;

	private const string @string = "keybindlist";

	private const long @long = 250L;

	private static List<Class764> list_1 = new List<Class764>();

	private static long long_0;

	private static System.Windows.Size size = new System.Windows.Size(120.0, 40.0);

	[SpecialName]
	public static bool smethod_3629()
	{
		return @bool;
	}

	public static void smethod_3630()
	{
		HudLayout.Register(new HudElement
		{
			Id = StringDecryptor.Decode_1898(),
			Name = StringDecryptor.Decode_1899(),
			IsEnabled = () => @bool,
			GetSize = delegate
			{
				(int, int, int, int)? tuple = Class900.sproperty_12.method_2245();
				(uint, uint) tuple2 = Class900.sproperty_12.method_2252();
				double num = HudLayout.ResScale((!tuple.HasValue) ? 1080.0 : ((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0))) * HudLayout.GetScale(StringDecryptor.Decode_1898());
				return new System.Windows.Size(Math.Max(size.Width, 120.0) * num, Math.Max(size.Height, 40.0) * num);
			},
			GetDefault = () => (Anchor: HudAnchor.Left, X: 10.0, Y: 220.0)
		});
	}

	public static bool smethod_3631(bool P_0, bool P_1)
	{
		bool_0 = P_1;
		long_0 = 0L;
		return smethod_3632(P_0);
	}

	public static bool smethod_3632(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			long_0 = 0L;
			Class532.smethod_2389(StringDecryptor.Decode_1312(), true);
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			Class532.smethod_2389(StringDecryptor.Decode_1312(), false);
		}
		Class988.smethod_4625().method_2471(StringDecryptor.Decode_1312(), P_0);
		return true;
	}

	internal static void smethod_3633()
	{
		smethod_3630();
		smethod_3631(Class975.smethod_4609(StringDecryptor.Decode_1898()), Class766.smethod_3637().property_349);
	}

	private static List<Class764> smethod_3634()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - long_0 < 250)
		{
			return list_1;
		}
		long_0 = tickCount;
		List<Class764> list = new List<Class764>();
		ModuleInfo[] all = ModuleCatalog.All;
		foreach (ModuleInfo moduleInfo in all)
		{
			if (moduleInfo.Key == ModuleKey.None || moduleInfo.Id == StringDecryptor.Decode_1898())
			{
				continue;
			}
			string key;
			try
			{
				key = moduleInfo.ShownKey?.Invoke() ?? Class975.smethod_4610(moduleInfo.KeyName);
			}
			catch
			{
				continue;
			}
			key = Class864.smethod_4059(key);
			if (key.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			bool flag = Class975.smethod_4609(moduleInfo.StateKey);
			if (!bool_0 || flag)
			{
				bool flag2;
				try
				{
					flag2 = moduleInfo.HoldKey?.Invoke() ?? false;
				}
				catch
				{
					flag2 = false;
				}
				list.Add(new Class764(moduleInfo.Header ?? moduleInfo.Name, CategoryPanelControl.FormatKeybind(key), flag, flag2));
			}
		}
		list.Sort(delegate(Class764 P_0, Class764 P_1)
		{
			if (P_0.method_1966() == P_1.method_1966())
			{
				return string.Compare(P_0.method_1962(), P_1.method_1962(), StringComparison.OrdinalIgnoreCase);
			}
			return (!P_0.method_1966()) ? 1 : (-1);
		});
		list_1 = list;
		return list;
	}

	private static Color4 smethod_3635(System.Windows.Media.Color P_0, float P_1)
	{
		return new Color4((float)(int)P_0.R / 255f, (float)(int)P_0.G / 255f, (float)(int)P_0.B / 255f, P_1);
	}

	public static void smethod_3636(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		(int, int, int, int)? tuple = Class900.sproperty_12.method_2245();
		if (!tuple.HasValue)
		{
			return;
		}
		(uint, uint) tuple2 = Class900.sproperty_12.method_2252();
		float num = (float)((double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0));
		float num2 = (float)((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0));
		float num3 = (float)(HudLayout.ResScale(num2) * HudLayout.GetScale(StringDecryptor.Decode_1898()));
		List<Class764> list = smethod_3634();
		System.Windows.Media.Color color = Class259.smethod_1407(Class766.smethod_3637().property_350);
		float num4 = 7f * num3;
		float num5 = 17f * num3;
		float num6 = 12f * num3;
		float num7 = 6f * num3;
		float fontSize = 12.5f * num3;
		float fontSize2 = 11.5f * num3;
		float fontSize3 = 10.5f * num3;
		string fontFamily = P_0.FontFamily;
		P_0.SetFont(fontFamily, fontSize, Vortice.DirectWrite.FontWeight.DemiBold);
		(float Width, float Height) tuple3 = P_0.MeasureText(StringDecryptor.Decode_1900(), fontSize);
		float item = tuple3.Width;
		float item2 = tuple3.Height;
		string[] array = new string[list.Count];
		float num8 = 0f;
		float num9 = 0f;
		P_0.SetFont(fontFamily, fontSize2, Vortice.DirectWrite.FontWeight.Normal);
		foreach (Class764 item6 in list)
		{
			num8 = Math.Max(num8, P_0.MeasureText(item6.method_1962(), fontSize2).Width);
		}
		P_0.SetFont(fontFamily, fontSize3, Vortice.DirectWrite.FontWeight.DemiBold);
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = (list[i].method_1968() ? (list[i].method_1964() + StringDecryptor.Decode_1901()) : list[i].method_1964());
			num9 = Math.Max(num9, P_0.MeasureText(array[i], fontSize3).Width);
		}
		float num10 = 5f * num3;
		float num11 = num4 * 2f + Math.Max(item, num8 + num6 + num9 + num10 * 2f);
		float num12 = num4 + item2 + ((list.Count > 0) ? (4f * num3 + (float)list.Count * num5) : 0f) + num4;
		size = new System.Windows.Size(num11 / num3, num12 / num3);
		Point point = HudLayout.TopLeft(StringDecryptor.Decode_1898(), num, num2, new System.Windows.Size(num11, num12));
		float num13 = (float)point.X;
		float num14 = (float)point.Y;
		P_0.FillRoundedRectangle(num13, num14, num11, num12, num7, num7, new Color4(0.05f, 0.05f, 0.07f, 0.62f));
		P_0.SetFont(fontFamily, fontSize, Vortice.DirectWrite.FontWeight.DemiBold);
		P_0.DrawText(StringDecryptor.Decode_1900(), num13 + num4, num14 + num4, new Color4(1f, 1f, 1f), fontSize);
		float num15 = num14 + num4 + item2 + 4f * num3;
		for (int j = 0; j < list.Count; j++)
		{
			Class764 @class = list[j];
			float alpha = (@class.method_1966() ? 1f : 0.45f);
			P_0.SetFont(fontFamily, fontSize2, Vortice.DirectWrite.FontWeight.Normal);
			float item3 = P_0.MeasureText(@class.method_1962(), fontSize2).Height;
			P_0.DrawText(@class.method_1962(), num13 + num4, num15 + (num5 - item3) / 2f, @class.method_1966() ? new Color4(1f, 1f, 1f) : new Color4(0.8f, 0.8f, 0.82f, alpha), fontSize2);
			P_0.SetFont(fontFamily, fontSize3, Vortice.DirectWrite.FontWeight.DemiBold);
			(float Width, float Height) tuple4 = P_0.MeasureText(array[j], fontSize3);
			float item4 = tuple4.Width;
			float item5 = tuple4.Height;
			float num16 = item4 + num10 * 2f;
			float num17 = num5 - 4f * num3;
			float num18 = num13 + num11 - num4 - num16;
			float num19 = num15 + 2f * num3;
			P_0.FillRoundedRectangle(num18, num19, num16, num17, 3f * num3, 3f * num3, @class.method_1966() ? smethod_3635(color, 0.85f) : new Color4(1f, 1f, 1f, 0.1f));
			P_0.DrawText(array[j], num18 + num10, num19 + (num17 - item5) / 2f, new Color4(1f, 1f, 1f, alpha), fontSize3);
			num15 += num5;
		}
		P_0.SetFont(fontFamily, fontSize2, Vortice.DirectWrite.FontWeight.Normal);
	}
}
