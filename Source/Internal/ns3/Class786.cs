using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns14;
using ns2;
using ns4;

namespace ns3;

internal static class Class786
{
	public enum Enum37
	{
		enum37,
		enum37_0,
		enum37_1
	}

	private sealed class Class787(float, float, float, float, Enum37, bool, bool) : IEquatable<Class787>
	{
		[CompilerGenerated]
		private readonly float @float;

		[CompilerGenerated]
		private readonly float float_0;

		[CompilerGenerated]
		private readonly float float_1;

		[CompilerGenerated]
		private readonly float float_2;

		[CompilerGenerated]
		private readonly Enum37 enum37;

		[CompilerGenerated]
		private readonly bool @bool;

		[CompilerGenerated]
		private readonly bool bool_0;

		[CompilerGenerated]
		private Type property_382
		{
			[CompilerGenerated]
			get
			{
				return typeof(Class787);
			}
		}

		public Class787(float P_0, float P_1, float P_2, float P_3, Enum37 P_4, bool P_5, bool P_6)
		{
			@float = P_0;
			float_0 = P_1;
			float_1 = P_2;
			float_2 = P_3;
			enum37 = P_4;
			@bool = P_5;
			bool_0 = P_6;
			base._002Ector();
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2004()
		{
			return P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2005(float P_0)
		{
			P_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2006()
		{
			return float_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2007(float P_0)
		{
			float_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2008()
		{
			return float_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2009(float P_0)
		{
			float_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_2010()
		{
			return float_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2011(float P_0)
		{
			float_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Enum37 method_2012()
		{
			return enum37;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2013(Enum37 P_0)
		{
			enum37 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_2014()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2015(bool P_0)
		{
			@bool = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_2016()
		{
			return bool_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2017(bool P_0)
		{
			bool_0 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3745());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_2018(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool method_2018(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(StringDecryptor.Decode_3746());
			P_0.Append(method_2004().ToString());
			P_0.Append(StringDecryptor.Decode_3747());
			P_0.Append(method_2006().ToString());
			P_0.Append(StringDecryptor.Decode_3729());
			P_0.Append(method_2008().ToString());
			P_0.Append(StringDecryptor.Decode_3748());
			P_0.Append(method_2010().ToString());
			P_0.Append(StringDecryptor.Decode_3749());
			P_0.Append(method_2012().ToString());
			P_0.Append(StringDecryptor.Decode_3720());
			P_0.Append(method_2014().ToString());
			P_0.Append(StringDecryptor.Decode_3750());
			P_0.Append(method_2016().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Class787? P_0, Class787? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Class787? P_0, Class787? P_1)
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
			return ((((((EqualityComparer<Type>.Default.GetHashCode(property_382) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_0)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_1)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_2)) * -1521134295 + EqualityComparer<Enum37>.Default.GetHashCode(enum37)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bool_0);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Class787);
		}

		[CompilerGenerated]
		public bool Equals(Class787? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && property_382 == P_0.property_382 && EqualityComparer<float>.Default.Equals(P_0, P_0.P_0) && EqualityComparer<float>.Default.Equals(float_0, P_0.float_0) && EqualityComparer<float>.Default.Equals(float_1, P_0.float_1) && EqualityComparer<float>.Default.Equals(float_2, P_0.float_2) && EqualityComparer<Enum37>.Default.Equals(enum37, P_0.enum37) && EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool))
				{
					return EqualityComparer<bool>.Default.Equals(bool_0, P_0.bool_0);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Class787 method_2019()
		{
			return new Class787(this);
		}

		[CompilerGenerated]
		private Class787(Class787 P_0)
		{
			@float = P_0.@float;
			float_0 = P_0.float_0;
			float_1 = P_0.float_1;
			float_2 = P_0.float_2;
			enum37 = P_0.enum37;
			@bool = P_0.@bool;
			bool_0 = P_0.bool_0;
		}

		[CompilerGenerated]
		public void method_2020(out float P_0, out float P_1, out float P_2, out float P_3, out Enum37 P_4, out bool P_5, out bool P_6)
		{
			P_0 = method_2004();
			P_1 = method_2006();
			P_2 = method_2008();
			P_3 = method_2010();
			P_4 = method_2012();
			P_5 = method_2014();
			P_6 = method_2016();
		}
	}

	[CompilerGenerated]
	private static class Class788
	{
		public static Action<Class85.Enum2> action_1;

		public static Action action;

		public static Action action_0;

		public static Action action_2;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class789
	{
		public static readonly Class789 class789 = new Class789();

		public static Action<Class85.Enum2> action_1;

		internal void method_2021(Class85.Enum2 P_0)
		{
			if (bool_0 && P_0 == Class85.Enum2.enum2_1)
			{
				smethod_3725(false);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class790
	{
		public CancellationTokenSource cancellationTokenSource;

		internal void method_2022()
		{
			smethod_3738(cancellationTokenSource.Token);
		}
	}

	private const string @string = "murder_weapon";

	private static readonly HashSet<(long Rid, string Hand, bool Playing)> hashSet_1 = new HashSet<(long, string, bool)>();

	private const long @long = 500L;

	private static long long_0;

	private static readonly HashSet<string> hashSet_1_0 = new HashSet<string>();

	private const string string_0 = "bow";

	private const int @int = 100;

	private const long long_1 = 1000L;

	private const long long_2 = 3000L;

	private static readonly Color4 color4 = new Color4(1f, 0.2f, 0.2f);

	private static readonly Color4 color4_0 = new Color4(0.3f, 0.6f, 1f);

	private static readonly object @object = new object();

	private static readonly Dictionary<nint, Enum37> dictionary_2 = new Dictionary<nint, Enum37>();

	private static readonly Dictionary<long, Enum37> dictionary_2_0 = new Dictionary<long, Enum37>();

	private const long long_3 = 1000L;

	private static long long_4;

	private static volatile bool @bool;

	private static volatile bool bool_0;

	private static bool bool_1;

	private static bool bool_2 = true;

	private static bool bool_3 = true;

	private static CancellationTokenSource? cancellationTokenSource;

	private static bool bool_4;

	private static long long_5;

	private static long long_6;

	private static readonly List<Class787> list_1 = new List<Class787>();

	private const float @float = 2f;

	private const float float_0 = 13f;

	private static readonly Dictionary<nint, (Vector3 At, bool Moved)> dictionary_2_1 = new Dictionary<nint, (Vector3, bool)>();

	private const int int_0 = 3;

	private const float float_1 = 1.5f;

	private const int int_1 = 3;

	private const long long_7 = 4000L;

	private static long long_8;

	private static bool smethod_3720(string? P_0)
	{
		if (P_0 != null)
		{
			if (!P_0.EndsWith(StringDecryptor.Decode_584(), StringComparison.Ordinal))
			{
				return P_0.StartsWith(StringDecryptor.Decode_1966(), StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	[SpecialName]
	public static bool smethod_3721()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_3722()
	{
		if (@bool)
		{
			return bool_0;
		}
		return false;
	}

	public static bool smethod_3723(bool P_0)
	{
		Class791 @class = Class791.smethod_3743();
		lock (@object)
		{
			bool_2 = @class.property_383;
			bool_3 = @class.property_384;
			if (!bool_2)
			{
				foreach (nint item in new List<nint>(dictionary_2.Keys))
				{
					if (dictionary_2[item] == Enum37.enum37_1)
					{
						dictionary_2.Remove(item);
					}
				}
			}
			if (!bool_2)
			{
				foreach (long item2 in new List<long>(dictionary_2_0.Keys))
				{
					if (dictionary_2_0[item2] == Enum37.enum37_1)
					{
						dictionary_2_0.Remove(item2);
					}
				}
			}
		}
		if (P_0 == @bool)
		{
			return true;
		}
		@bool = P_0;
		if (!bool_1)
		{
			bool_1 = true;
			Class85.smethod_84(smethod_3728);
			Class85.smethod_86(delegate(Class85.Enum2 @enum)
			{
				if (bool_0 && @enum == Class85.Enum2.enum2_1)
				{
					smethod_3725(false);
				}
			});
		}
		if (P_0)
		{
			Class905.sproperty_14.method_2283(smethod_3734);
			Class905.sproperty_14.method_2285(smethod_3734);
			Class85.smethod_82(smethod_3735);
			Class85.smethod_88(smethod_3736);
			smethod_3737(StringDecryptor.Decode_1967());
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			Class786.cancellationTokenSource = cancellationTokenSource;
			Thread thread = new Thread((ThreadStart)delegate
			{
				smethod_3738(cancellationTokenSource.Token);
			});
			thread.IsBackground = true;
			thread.Name = StringDecryptor.Decode_1304();
			thread.Start();
			Class988.smethod_4625().method_2471(StringDecryptor.Decode_1304(), true);
			if (Class85.smethod_91() == Class85.Enum2.enum2_1)
			{
				smethod_3725(true);
			}
			return true;
		}
		Class905.sproperty_14.method_2284(smethod_3734);
		Class905.sproperty_14.method_2286(smethod_3734);
		Class85.smethod_83(smethod_3735);
		Class85.smethod_89(smethod_3736);
		Class786.cancellationTokenSource?.Cancel();
		Class786.cancellationTokenSource = null;
		smethod_3725(false);
		Class988.smethod_4625().method_2471(StringDecryptor.Decode_1304(), P_0);
		return true;
	}

	internal static void smethod_3724()
	{
		smethod_3723(Class975.smethod_4609(StringDecryptor.Decode_1968()));
	}

	private static void smethod_3725(bool P_0)
	{
		if (bool_0 == P_0 && (P_0 || !smethod_3727()))
		{
			smethod_3726();
			return;
		}
		bool_0 = P_0;
		Class532.smethod_2389(StringDecryptor.Decode_1304(), P_0);
		if (!P_0)
		{
			lock (list_1)
			{
				list_1.Clear();
			}
		}
		smethod_3737(P_0 ? StringDecryptor.Decode_1970() : StringDecryptor.Decode_1969());
		smethod_3726();
	}

	private static void smethod_3726()
	{
		Class988.smethod_4625().method_2473(StringDecryptor.Decode_1304(), (@bool && bool_0) ? StringDecryptor.Decode_1886() : StringDecryptor.Decode_0());
	}

	private static bool smethod_3727()
	{
		lock (@object)
		{
			return dictionary_2.Count > 0;
		}
	}

	private static void smethod_3728(Class85.Enum2 P_0)
	{
		if (@bool && !bool_0 && P_0 == Class85.Enum2.enum2_1)
		{
			smethod_3725(true);
			NotificationManager.ShowNotification(StringDecryptor.Decode_1971(), 2.0);
		}
	}

	public static Enum37 smethod_3729(nint P_0)
	{
		if (!@bool || !bool_0 || P_0 == IntPtr.Zero)
		{
			return Enum37.enum37;
		}
		lock (@object)
		{
			Enum37 value;
			return dictionary_2.TryGetValue(P_0, out value) ? value : Enum37.enum37;
		}
	}

	public static Color4? smethod_3730(nint P_0)
	{
		return smethod_3729(P_0) switch
		{
			Enum37.enum37_0 => color4, 
			Enum37.enum37_1 => color4_0, 
			_ => null, 
		};
	}

	public static string smethod_3731(Enum37 P_0)
	{
		return P_0 switch
		{
			Enum37.enum37_0 => StringDecryptor.Decode_1972(), 
			Enum37.enum37_1 => StringDecryptor.Decode_1973(), 
			_ => StringDecryptor.Decode_0(), 
		};
	}

	public static void smethod_3732()
	{
		List<Class787> list = new List<Class787>();
		bool flag = !Class720.smethod_3465();
		bool flag2 = !Class799.smethod_3771();
		if (smethod_3722() && (flag || flag2) && smethod_3727() && !Class896.sproperty_11.method_2210())
		{
			Struct214? @struct = Struct214.smethod_2375();
			if (@struct.HasValue)
			{
				Struct214 valueOrDefault = @struct.GetValueOrDefault();
				(float, float, float, nint)? tuple = Class103.smethod_690();
				if (tuple.HasValue)
				{
					(float, float, float, nint) valueOrDefault2 = tuple.GetValueOrDefault();
					double num = 1.62;
					foreach (var item in Class103.smethod_838(valueOrDefault2.Item4, true).Entities)
					{
						Enum37 @enum = smethod_3729(item.Ptr);
						if (@enum != Enum37.enum37)
						{
							Vector3 vector = Class103.smethod_208(item.Ptr, item.X, item.Y, item.Z);
							double num2 = item.X + vector.X;
							double num3 = (double)(item.Y + vector.Y) - num;
							double num4 = item.Z + vector.Z;
							if (valueOrDefault.method_1387(num2, num3, num4, 0.7, 1.8, out var num5, out var num6, out var num7, out var num8))
							{
								list.Add(new Class787(num5, num6, num7, num8, @enum, flag, flag2));
							}
						}
					}
				}
			}
		}
		lock (list_1)
		{
			list_1.Clear();
			list_1.AddRange(list);
		}
	}

	public static void smethod_3733(DirectRenderContext P_0)
	{
		Color4 color = new Color4(0f, 0f, 0f, 0.75f);
		Color4 color2 = new Color4(0.08f, 0.08f, 0.1f, 0.75f);
		lock (list_1)
		{
			foreach (Class787 item3 in list_1)
			{
				Color4 color3 = ((item3.method_2012() == Enum37.enum37_0) ? color4 : color4_0);
				float w = item3.method_2008() - item3.method_2004();
				float h = item3.method_2010() - item3.method_2006();
				if (item3.method_2014())
				{
					P_0.DrawRectangle(item3.method_2004(), item3.method_2006(), w, h, color, 4f);
					P_0.DrawRectangle(item3.method_2004(), item3.method_2006(), w, h, color3, 2f);
				}
				if (item3.method_2016())
				{
					string text = smethod_3731(item3.method_2012());
					(float Width, float Height) tuple = P_0.MeasureText(text);
					float item = tuple.Width;
					float item2 = tuple.Height;
					float num = (item3.method_2004() + item3.method_2008()) * 0.5f;
					float num2 = item3.method_2006() - item2 - 6f;
					P_0.FillRoundedRectangle(num - item * 0.5f - 5f, num2 - 1f, item + 10f, item2 + 2f, 4f, 4f, color2);
					P_0.DrawText(text, num, num2, color3, 13f, centered: true);
				}
			}
		}
	}

	private static void smethod_3734()
	{
		smethod_3737(StringDecryptor.Decode_1974());
	}

	private static void smethod_3735()
	{
		smethod_3737(StringDecryptor.Decode_1975());
	}

	private static void smethod_3736()
	{
		if (bool_0)
		{
			smethod_3725(false);
		}
		else
		{
			smethod_3737(StringDecryptor.Decode_1976());
		}
	}

	private static void smethod_3737(string P_0)
	{
		lock (@object)
		{
			_ = dictionary_2.Count > 0;
			dictionary_2.Clear();
			dictionary_2_0.Clear();
			hashSet_1_0.Clear();
			hashSet_1.Clear();
			bool_4 = false;
			long_5 = 0L;
			long_8 = 0L;
			long_6 = Environment.TickCount64 + 3000;
		}
	}

	private static void smethod_3738(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested)
		{
			try
			{
				smethod_3742();
			}
			catch (Exception ex)
			{
				Class918.smethod_4230(ex, StringDecryptor.Decode_1977(), 278, StringDecryptor.Decode_1277());
			}
			Thread.Sleep(100);
		}
	}

	private static bool smethod_3739(List<(float X, float Y, float Z, nint Ptr, string Name)> players, long P_1)
	{
		int num = 0;
		foreach (var player in players)
		{
			if (!string.IsNullOrWhiteSpace(player.Name) && !smethod_3741(player.Name))
			{
				num++;
			}
		}
		if (num < 3 || num * 2 <= players.Count)
		{
			long_8 = 0L;
			return false;
		}
		if (long_8 == 0L)
		{
			long_8 = P_1;
		}
		if (P_1 - long_8 < 4000)
		{
			return false;
		}
		long_8 = 0L;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(23, 2);
		defaultInterpolatedStringHandler.AppendFormatted(num);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1978());
		defaultInterpolatedStringHandler.AppendFormatted(players.Count);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1979());
		Class85.smethod_94(Class85.Enum2.enum2_1, defaultInterpolatedStringHandler.ToStringAndClear());
		return true;
	}

	private static void smethod_3740()
	{
		if (Class85.smethod_90() != Class85.Enum3.enum3_1 || Class85.smethod_91() != Class85.Enum2.enum2)
		{
			dictionary_2_1.Clear();
			return;
		}
		long tickCount = Environment.TickCount64;
		if (tickCount < long_0)
		{
			return;
		}
		long_0 = tickCount + 500;
		Struct77[] array = Class103.smethod_602();
		if (array != null)
		{
			Struct77[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				Struct77 @struct = array2[i];
				string text = Class1001.smethod_4654((@struct.method_811().Length > 0) ? @struct.method_811() : @struct.method_805());
				if (text.StartsWith(StringDecryptor.Decode_1966(), StringComparison.Ordinal))
				{
					Class85.smethod_93(Class85.Enum2.enum2_1, StringDecryptor.Decode_1980() + text);
					return;
				}
			}
		}
		(float, float, float, nint)? tuple = Class103.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		List<(float, float, float, nint, string)> item = Class103.smethod_838(tuple.Value.Item4, true).Entities;
		if (item == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		string text2 = null;
		HashSet<nint> hashSet = new HashSet<nint>();
		foreach (var item2 in item)
		{
			if (item2.Item4 == IntPtr.Zero)
			{
				continue;
			}
			bool flag = false;
			if (smethod_3741(item2.Item5))
			{
				hashSet.Add(item2.Item4);
				Vector3 vector = new Vector3(item2.Item1, item2.Item2, item2.Item3);
				if (!dictionary_2_1.TryGetValue(item2.Item4, out (Vector3, bool) value))
				{
					value = (vector, false);
				}
				flag = value.Item2 || Vector3.Distance(vector, value.Item1) > 1.5f;
				dictionary_2_1[item2.Item4] = (value.Item1, flag);
				if (flag)
				{
					num++;
				}
			}
			else if (!string.IsNullOrWhiteSpace(item2.Item5))
			{
				num2++;
			}
			string text3 = Class83.smethod_78(item2.Item4, new Vector3(item2.Item1, item2.Item2, item2.Item3))?.nullable_1?.method_212();
			if (text3 != null)
			{
				if (text3.StartsWith(StringDecryptor.Decode_1966(), StringComparison.Ordinal))
				{
					Class85.smethod_93(Class85.Enum2.enum2_1, StringDecryptor.Decode_1981() + text3);
					return;
				}
				if (flag && (smethod_3720(text3) || text3 == StringDecryptor.Decode_723()))
				{
					text2 = text3;
				}
			}
		}
		foreach (nint item3 in new List<nint>(dictionary_2_1.Keys))
		{
			if (!hashSet.Contains(item3))
			{
				dictionary_2_1.Remove(item3);
			}
		}
		if (text2 != null && num2 == 0 && num >= 3)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
			defaultInterpolatedStringHandler.AppendFormatted(num);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1982());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			Class85.smethod_93(Class85.Enum2.enum2_1, defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	private static bool smethod_3741(string? P_0)
	{
		return P_0?.Trim().Equals(StringDecryptor.Decode_1887(), StringComparison.OrdinalIgnoreCase) ?? false;
	}

	private static void smethod_3742()
	{
		if (Class905.sproperty_14.method_2281() != 1)
		{
			return;
		}
		if (!bool_0)
		{
			smethod_3740();
			return;
		}
		Class85.Enum2 @enum = Class85.smethod_91();
		if (@enum != Class85.Enum2.enum2 && @enum != Class85.Enum2.enum2_1)
		{
			return;
		}
		bool flag = Class85.smethod_90() == Class85.Enum3.enum3_0;
		(float, float, float, nint)? tuple = Class103.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		List<(float, float, float, nint, string)> item = Class103.smethod_838(tuple.Value.Item4, true).Entities;
		if (item == null || item.Count == 0)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		if (smethod_3739(item, tickCount))
		{
			return;
		}
		if (tickCount >= long_4)
		{
			long_4 = tickCount + 1000;
			HashSet<nint> hashSet = new HashSet<nint>();
			foreach (var item7 in item)
			{
				if (item7.Item4 != IntPtr.Zero)
				{
					hashSet.Add(item7.Item4);
				}
			}
			Class95.smethod_129(hashSet);
			lock (@object)
			{
				foreach (nint item8 in new List<nint>(dictionary_2.Keys))
				{
					if (!hashSet.Contains(item8))
					{
						dictionary_2.Remove(item8);
					}
				}
			}
		}
		List<(nint, long, string, string)> list = new List<(nint, long, string, string)>(item.Count);
		int num = 0;
		int num2 = 0;
		foreach (var item9 in item)
		{
			if (item9.Item4 == IntPtr.Zero)
			{
				continue;
			}
			Vector3 vector = new Vector3(item9.Item1, item9.Item2, item9.Item3);
			Class83.Class84 @class = Class83.smethod_78(item9.Item4, vector);
			long num4;
			long num3 = (Class95.smethod_128(item9.Item4, vector, out num4) ? num4 : 0);
			if (@class == null)
			{
				if (num3 != 0L)
				{
					list.Add((item9.Item4, num3, item9.Item5 ?? StringDecryptor.Decode_0(), null));
				}
				continue;
			}
			num++;
			string text = @class.nullable_1?.method_212();
			if (smethod_3720(text))
			{
				num2++;
			}
			list.Add((item9.Item4, num3, item9.Item5 ?? StringDecryptor.Decode_0(), text));
			bool flag2 = false;
			if (!string.IsNullOrEmpty(text))
			{
				lock (@object)
				{
					flag2 = hashSet_1_0.Add(text);
				}
			}
		}
		bool flag3 = false;
		List<(string, Enum37)> list2 = new List<(string, Enum37)>();
		lock (@object)
		{
			if (num2 >= 2 && num2 * 2 >= num)
			{
				if (!bool_4)
				{
					bool_4 = true;
					dictionary_2.Clear();
					dictionary_2_0.Clear();
					flag3 = true;
				}
				long_5 = 0L;
			}
			else if (bool_4)
			{
				if (long_5 == 0L)
				{
					long_5 = tickCount;
				}
				if (tickCount - long_5 >= 1000)
				{
					bool_4 = false;
				}
			}
			bool flag4 = !bool_4 && !flag && tickCount >= long_6;
			foreach (var item10 in list)
			{
				long item2 = item10.Item2;
				string item3 = item10.Item4;
				if (smethod_3720(item3))
				{
					hashSet_1.Add((item2, item3, flag4));
				}
			}
			if (flag4)
			{
				foreach (var (key, num5, item4, text2) in list)
				{
					if (!dictionary_2.TryGetValue(key, out var value) && num5 != 0L && dictionary_2_0.TryGetValue(num5, out value))
					{
						dictionary_2[key] = value;
					}
					else if (num5 != 0L && value != Enum37.enum37)
					{
						dictionary_2_0[num5] = value;
					}
					Enum37 enum2 = value;
					if (smethod_3720(text2))
					{
						enum2 = Enum37.enum37_0;
					}
					else if (text2 == StringDecryptor.Decode_723() && bool_2 && value == Enum37.enum37)
					{
						enum2 = Enum37.enum37_1;
					}
					if (enum2 != value)
					{
						dictionary_2[key] = enum2;
						if (num5 != 0L)
						{
							dictionary_2_0[num5] = enum2;
						}
						list2.Add((item4, enum2));
					}
				}
			}
		}
		if (flag3)
		{
			Class85.smethod_93(Class85.Enum2.enum2_1, StringDecryptor.Decode_1983());
		}
		foreach (var item11 in list2)
		{
			string item5 = item11.Item1;
			Enum37 item6 = item11.Item2;
			string text3 = ((string.IsNullOrWhiteSpace(item5) || smethod_3741(item5)) ? StringDecryptor.Decode_0() : Class793.smethod_3748(item5));
			if (bool_3)
			{
				string message;
				if (text3.Length <= 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 1);
					defaultInterpolatedStringHandler.AppendFormatted(item6);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1984());
					message = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 2);
					defaultInterpolatedStringHandler.AppendFormatted(text3);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1985());
					defaultInterpolatedStringHandler.AppendFormatted(item6);
					message = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				NotificationManager.ShowNotification(message);
			}
		}
	}
}
