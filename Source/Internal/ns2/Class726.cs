using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns13;
using ns3;
using ns4;

namespace ns2;

internal static class Class726
{
	private sealed class Class727(uint[], uint[], uint[], uint[], uint[], uint[], uint[], HashSet<uint>) : IEquatable<Class727>
	{
		[CompilerGenerated]
		private readonly uint[] array;

		[CompilerGenerated]
		private readonly uint[] array_0;

		[CompilerGenerated]
		private readonly uint[] array_1;

		[CompilerGenerated]
		private readonly uint[] array_2;

		[CompilerGenerated]
		private readonly uint[] array_3;

		[CompilerGenerated]
		private readonly uint[] array_4;

		[CompilerGenerated]
		private readonly uint[] array_5;

		[CompilerGenerated]
		private readonly HashSet<uint> hashSet_1;

		[CompilerGenerated]
		private Type property_328
		{
			[CompilerGenerated]
			get
			{
				return typeof(Class727);
			}
		}

		public Class727(uint[] P_0, uint[] P_1, uint[] P_2, uint[] P_3, uint[] P_4, uint[] P_5, uint[] P_6, HashSet<uint> P_7)
		{
			array = P_0;
			array_0 = P_1;
			array_1 = P_2;
			array_2 = P_3;
			array_3 = P_4;
			array_4 = P_5;
			array_5 = P_6;
			hashSet_1 = P_7;
			base._002Ector();
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1900()
		{
			return P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1901(uint[] P_0)
		{
			P_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1902()
		{
			return array_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1903(uint[] P_0)
		{
			array_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1904()
		{
			return array_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1905(uint[] P_0)
		{
			array_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1906()
		{
			return array_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1907(uint[] P_0)
		{
			array_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1908()
		{
			return array_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1909(uint[] P_0)
		{
			array_3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1910()
		{
			return array_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1911(uint[] P_0)
		{
			array_4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_1912()
		{
			return array_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1913(uint[] P_0)
		{
			array_5 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public HashSet<uint> method_1914()
		{
			return hashSet_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1915(HashSet<uint> P_0)
		{
			hashSet_1 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3726());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1916(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool method_1916(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(StringDecryptor.Decode_3727());
			P_0.Append(method_1900());
			P_0.Append(StringDecryptor.Decode_3728());
			P_0.Append(method_1902());
			P_0.Append(StringDecryptor.Decode_3659());
			P_0.Append(method_1904());
			P_0.Append(StringDecryptor.Decode_3729());
			P_0.Append(method_1906());
			P_0.Append(StringDecryptor.Decode_3730());
			P_0.Append(method_1908());
			P_0.Append(StringDecryptor.Decode_3731());
			P_0.Append(method_1910());
			P_0.Append(StringDecryptor.Decode_3732());
			P_0.Append(method_1912());
			P_0.Append(StringDecryptor.Decode_3733());
			P_0.Append(method_1914());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Class727? P_0, Class727? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Class727? P_0, Class727? P_1)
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
			return (((((((EqualityComparer<Type>.Default.GetHashCode(property_328) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_0)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_1)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_2)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_3)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_4)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_5)) * -1521134295 + EqualityComparer<HashSet<uint>>.Default.GetHashCode(hashSet_1);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Class727);
		}

		[CompilerGenerated]
		public bool Equals(Class727? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && property_328 == P_0.property_328 && EqualityComparer<uint[]>.Default.Equals(P_0, P_0.P_0) && EqualityComparer<uint[]>.Default.Equals(array_0, P_0.array_0) && EqualityComparer<uint[]>.Default.Equals(array_1, P_0.array_1) && EqualityComparer<uint[]>.Default.Equals(array_2, P_0.array_2) && EqualityComparer<uint[]>.Default.Equals(array_3, P_0.array_3) && EqualityComparer<uint[]>.Default.Equals(array_4, P_0.array_4) && EqualityComparer<uint[]>.Default.Equals(array_5, P_0.array_5))
				{
					return EqualityComparer<HashSet<uint>>.Default.Equals(hashSet_1, P_0.hashSet_1);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Class727 method_1917()
		{
			return new Class727(this);
		}

		[CompilerGenerated]
		private Class727(Class727 P_0)
		{
			array = P_0.array;
			array_0 = P_0.array_0;
			array_1 = P_0.array_1;
			array_2 = P_0.array_2;
			array_3 = P_0.array_3;
			array_4 = P_0.array_4;
			array_5 = P_0.array_5;
			hashSet_1 = P_0.hashSet_1;
		}

		[CompilerGenerated]
		public void method_1918(out uint[] P_0, out uint[] P_1, out uint[] P_2, out uint[] P_3, out uint[] P_4, out uint[] P_5, out uint[] P_6, out HashSet<uint> P_7)
		{
			P_0 = method_1900();
			P_1 = method_1902();
			P_2 = method_1904();
			P_3 = method_1906();
			P_4 = method_1908();
			P_5 = method_1910();
			P_6 = method_1912();
			P_7 = method_1914();
		}
	}

	[CompilerGenerated]
	private static class Class728
	{
		public static ThreadStart threadStart;

		public static Class868.Delegate2 delegate2;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class729
	{
		public static readonly Class729 class729 = new Class729();

		public static Action action;

		internal void method_1919()
		{
			if (@bool)
			{
				smethod_3519();
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class730
	{
		public (float Yaw, float Pitch)? nullable_1;

		internal async Task? method_1920()
		{
			try
			{
				if (nullable_1.HasValue)
				{
					(float Yaw, float Pitch) valueOrDefault = nullable_1.GetValueOrDefault();
					long num = Environment.TickCount64 + 150;
					while (Environment.TickCount64 < num && !@bool)
					{
						Class103.smethod_412(valueOrDefault.Yaw, valueOrDefault.Pitch);
						await Task.Delay(5).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (!@bool && !Class733.smethod_3538() && !Class907.smethod_4209())
				{
					Class103.smethod_919(false);
				}
			}
		}
	}

	private static volatile bool @bool;

	private static double @double = 10.0;

	private const double double_0 = 3.0;

	private static Thread? thread;

	private static IDisposable? iDisposable;

	private static volatile Class727 class727 = smethod_3518();

	private static bool bool_0;

	private static readonly bool[] array = new bool[256];

	private static volatile int @int = -1;

	private static bool bool_1;

	private static (float Yaw, float Pitch)? nullable_1;

	private static nint nint;

	private static float @float;

	[SpecialName]
	public static bool smethod_3517()
	{
		return @bool;
	}

	private static Class727 smethod_3518()
	{
		Class887.Class888 @class = Class887.smethod_4182();
		HashSet<uint> hashSet = new HashSet<uint>();
		uint[][] array = new uint[6][]
		{
			@class.method_2166(),
			@class.method_2168(),
			@class.method_2170(),
			@class.method_2172(),
			@class.method_2174(),
			@class.method_2176()
		};
		foreach (uint[] other in array)
		{
			hashSet.UnionWith(other);
		}
		HashSet<uint> hashSet2 = new HashSet<uint>(@class.method_2178());
		if (!hashSet.Contains(17u) && !hashSet.Contains(162u) && !hashSet.Contains(163u))
		{
			hashSet2.UnionWith(new uint[3] { 17u, 162u, 163u });
		}
		hashSet2.ExceptWith(hashSet);
		HashSet<uint> hashSet3 = new HashSet<uint>(hashSet);
		hashSet3.UnionWith(hashSet2);
		return new Class727(@class.method_2166(), @class.method_2168(), @class.method_2170(), @class.method_2172(), @class.method_2174(), @class.method_2176(), new List<uint>(hashSet2).ToArray(), hashSet3);
	}

	private static void smethod_3519()
	{
		try
		{
			class727 = smethod_3518();
		}
		catch (Exception ex)
		{
			Class918.smethod_4230(ex, StringDecryptor.Decode_1876(), 66, StringDecryptor.Decode_1877());
		}
	}

	private static void smethod_3520()
	{
		bool flag = smethod_3529();
		foreach (uint item in class727.method_1914())
		{
			bool flag2 = item - 16 <= 2;
			if (!flag2 && item <= 254 && (Class937.smethod_4325((short)item) & 0x8000) != 0)
			{
				array[item] = true;
				if (flag && !smethod_3530(item))
				{
					Class856.smethod_4017((short)item, false);
				}
			}
		}
	}

	public static bool smethod_3521(bool P_0, double P_1)
	{
		@double = Math.Clamp(P_1, 1.0, 100.0);
		return smethod_3522(P_0);
	}

	public static bool smethod_3522(bool P_0)
	{
		if (P_0 && !@bool)
		{
			if (!Class103.smethod_513())
			{
				Class988.smethod_4625().method_2471(StringDecryptor.Decode_1878(), false);
				return false;
			}
			@bool = true;
			Array.Clear(array);
			if (!bool_0)
			{
				bool_0 = true;
				Class887.smethod_4170(delegate
				{
					if (@bool)
					{
						smethod_3519();
					}
				});
			}
			smethod_3519();
			smethod_3531();
			smethod_3520();
			thread = new Thread(smethod_3523)
			{
				IsBackground = true,
				Name = StringDecryptor.Decode_1879(),
				Priority = ThreadPriority.AboveNormal
			};
			thread.Start();
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			thread?.Join(500);
			thread = null;
			smethod_3532();
			Class103.smethod_518(null);
			Class103.smethod_827(StringDecryptor.Decode_1880());
			if (@int >= 0 && !Class103.smethod_828())
			{
				Class103.smethod_825((byte)@int);
			}
			@int = -1;
			smethod_3526();
		}
		Class988.smethod_4625().method_2471(StringDecryptor.Decode_1878(), P_0);
		return true;
	}

	private static void smethod_3523()
	{
		(float, float, float)? tuple = null;
		for (int i = 0; i < 50; i++)
		{
			if (!@bool)
			{
				break;
			}
			if (tuple.HasValue)
			{
				break;
			}
			tuple = Class103.smethod_519();
			if (!tuple.HasValue)
			{
				Thread.Sleep(20);
			}
		}
		if (!tuple.HasValue)
		{
			return;
		}
		(float, float, float) valueOrDefault = tuple.GetValueOrDefault();
		double num = valueOrDefault.Item1;
		double num2 = valueOrDefault.Item2;
		double num3 = valueOrDefault.Item3;
		Class103.smethod_518(valueOrDefault);
		if (@bool)
		{
			int num4 = Class103.smethod_823();
			@int = ((num4 >= 0 && num4 <= 2) ? num4 : (-1));
			Class103.smethod_826(StringDecryptor.Decode_1880(), 1);
		}
		if (@bool)
		{
			smethod_3524();
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		double num5 = 0.0;
		double num6 = 0.0;
		while (@bool)
		{
			double totalSeconds = stopwatch.Elapsed.TotalSeconds;
			if (totalSeconds - num6 >= 0.002)
			{
				num6 = totalSeconds;
				smethod_3525();
			}
			double num7 = Math.Min(totalSeconds - num5, 0.1);
			num5 = totalSeconds;
			(float, float)? tuple2 = Class103.smethod_691();
			if (tuple2.HasValue)
			{
				(float, float) valueOrDefault2 = tuple2.GetValueOrDefault();
				if (smethod_3529())
				{
					double num8 = (double)valueOrDefault2.Item1 * Math.PI / 180.0;
					double num9 = (double)valueOrDefault2.Item2 * Math.PI / 180.0;
					double num10 = (0.0 - Math.Sin(num8)) * Math.Cos(num9);
					double num11 = 0.0 - Math.Sin(num9);
					double num12 = Math.Cos(num8) * Math.Cos(num9);
					double num13 = 0.0 - Math.Cos(num8);
					double num14 = 0.0 - Math.Sin(num8);
					Class727 @class = class727;
					double num15 = (smethod_3528(@class.method_1900()) ? 1 : 0) - (smethod_3528(@class.method_1902()) ? 1 : 0);
					double num16 = (smethod_3528(@class.method_1906()) ? 1 : 0) - (smethod_3528(@class.method_1904()) ? 1 : 0);
					double num17 = (smethod_3528(@class.method_1908()) ? 1 : 0) - (smethod_3527(@class.method_1910()) ? 1 : 0);
					double num18 = num10 * num15 + num13 * num16;
					double num19 = num11 * num15 + num17;
					double num20 = num12 * num15 + num14 * num16;
					double num21 = Math.Sqrt(num18 * num18 + num19 * num19 + num20 * num20);
					if (num21 > 1E-06)
					{
						double num22 = @double * (smethod_3527(@class.method_1912()) ? 3.0 : 1.0) * num7 / num21;
						num += num18 * num22;
						num2 += num19 * num22;
						num3 += num20 * num22;
					}
				}
			}
			Class103.smethod_518(((float)num, (float)num2, (float)num3));
			Thread.Sleep(2);
		}
	}

	private static void smethod_3524()
	{
		nint num = Class953.sproperty_16.method_2350();
		if (num == IntPtr.Zero)
		{
			return;
		}
		(float, float)? tuple = Class103.smethod_411();
		(float, float)? obj;
		if (tuple.HasValue)
		{
			(float, float) valueOrDefault = tuple.GetValueOrDefault();
			if (float.IsFinite(valueOrDefault.Item1) && float.IsFinite(valueOrDefault.Item2))
			{
				obj = tuple;
				goto IL_0052;
			}
		}
		obj = null;
		goto IL_0052;
		IL_0052:
		nullable_1 = obj;
		bool_1 = Class103.smethod_919(true, num);
		_ = bool_1;
		nint = Class99.smethod_133(num, StringDecryptor.Decode_1881(), 8, false);
		float? num2 = ((nint == IntPtr.Zero) ? ((float?)null) : Class103.smethod_161(nint));
		float? num3 = Class103.smethod_692()?.Yaw;
		if (num2.HasValue)
		{
			float valueOrDefault2 = num2.GetValueOrDefault();
			if (float.IsFinite(valueOrDefault2))
			{
				if (num3.HasValue)
				{
					float valueOrDefault3 = num3.GetValueOrDefault();
					if (Math.Abs(Class936.smethod_4269(valueOrDefault2 - valueOrDefault3)) > 60f)
					{
						goto IL_0110;
					}
				}
				@float = valueOrDefault2;
				return;
			}
		}
		goto IL_0110;
		IL_0110:
		nint = IntPtr.Zero;
	}

	private static void smethod_3525()
	{
		if (nint != IntPtr.Zero && !Class907.smethod_4209())
		{
			Class103.smethod_167(nint, @float);
			Class103.smethod_167(nint + 4, @float);
		}
	}

	private static void smethod_3526()
	{
		(float Yaw, float Pitch)? nullable_1 = Class726.nullable_1;
		Class726.nullable_1 = null;
		nint = IntPtr.Zero;
		if (!bool_1)
		{
			return;
		}
		bool_1 = false;
		Task.Run(async delegate
		{
			try
			{
				if (nullable_1.HasValue)
				{
					(float Yaw, float Pitch) valueOrDefault = nullable_1.GetValueOrDefault();
					long num = Environment.TickCount64 + 150;
					while (Environment.TickCount64 < num && !@bool)
					{
						Class103.smethod_412(valueOrDefault.Yaw, valueOrDefault.Pitch);
						await Task.Delay(5).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
			}
			catch (Exception)
			{
			}
			finally
			{
				if (!@bool && !Class733.smethod_3538() && !Class907.smethod_4209())
				{
					Class103.smethod_919(false);
				}
			}
		});
	}

	private static bool smethod_3527(uint[] P_0)
	{
		foreach (uint num in P_0)
		{
			if (array[num & 0xFF] && !smethod_3530(num & 0xFF))
			{
				return true;
			}
		}
		return false;
	}

	private static bool smethod_3528(params uint[] vks)
	{
		foreach (uint num in vks)
		{
			if (array[num & 0xFF])
			{
				return true;
			}
		}
		return false;
	}

	private static bool smethod_3529()
	{
		if (Class900.sproperty_12.method_2244() && !Class103.smethod_698())
		{
			if (GuiOverlayManager.Instance.OverlayModeEnabled)
			{
				return !GuiOverlayManager.Instance.OverlayShown;
			}
			return true;
		}
		return false;
	}

	private static bool smethod_3530(uint P_0)
	{
		string hotkey = GuiOverlayManager.Instance.Hotkey;
		if (string.IsNullOrWhiteSpace(hotkey) || hotkey.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		short num = Class848.smethod_4012(hotkey);
		switch (num)
		{
		case 0:
			return false;
		case 16:
			if (P_0 == 16 || P_0 - 160 <= 1)
			{
				return true;
			}
			return false;
		case 17:
			if (P_0 == 17 || P_0 - 162 <= 1)
			{
				return true;
			}
			return false;
		case 18:
			if (P_0 == 18 || P_0 - 164 <= 1)
			{
				return true;
			}
			return false;
		default:
			return P_0 == (uint)num;
		}
	}

	private static void smethod_3531()
	{
		if (iDisposable == null)
		{
			iDisposable = Class868.smethod_4066(StringDecryptor.Decode_1878(), 350, smethod_3533);
		}
	}

	private static void smethod_3532()
	{
		if (iDisposable != null)
		{
			iDisposable.Dispose();
			iDisposable = null;
			Array.Clear(array);
		}
	}

	private static bool smethod_3533(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0)
		{
			uint num = (uint)P_1;
			bool flag = num == 256 || num == 260;
			bool flag2 = num == 257 || num == 261;
			Class937.Struct394 @struct = Marshal.PtrToStructure<Class937.Struct394>(P_2);
			uint num2 = @struct.@uint & 0xFF;
			if (@struct.nint != 2882343476u)
			{
				if (flag2)
				{
					array[num2] = false;
					Class848.smethod_3987(num2);
				}
				else if (flag)
				{
					array[num2] = true;
					if (@bool && smethod_3529() && class727.method_1914().Contains(num2) && !smethod_3530(num2))
					{
						Class848.smethod_3986(num2);
						return true;
					}
				}
			}
		}
		return false;
	}

	internal static void smethod_3534()
	{
		smethod_3521(Class975.smethod_4609(StringDecryptor.Decode_1880()), Class731.smethod_3535().property_329);
	}
}
