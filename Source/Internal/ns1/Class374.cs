using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;
using ns4;
using ns8;

namespace ns1;

internal static class Class374
{
	[CompilerGenerated]
	internal static class Class375
	{
		public static ThreadStart threadStart;

		public static Class868.Delegate2 delegate2;
	}

	internal static volatile bool @bool;

	internal const double @double = 0.25;

	internal const double double_0 = 2.5;

	internal static Dictionary<uint, int> dictionary_2 = new Dictionary<uint, int>();

	internal static uint[] array = Array.Empty<uint>();

	internal static HashSet<uint> hashSet_1 = new HashSet<uint>();

	internal static short @short = 16;

	internal static readonly bool[] array_0 = new bool[256];

	internal static readonly bool[] array_1 = new bool[256];

	internal static readonly bool[] array_2 = new bool[256];

	internal static bool bool_0;

	internal static readonly object @object = new object();

	internal static Thread? thread;

	internal static IDisposable? iDisposable;

	internal const int @int = 1;

	internal const int int_0 = 24;

	[SpecialName]
	public static bool smethod_1832()
	{
		return @bool;
	}

	internal static void smethod_1833()
	{
		Class887.Class888 @class = Class887.smethod_4182();
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		uint[] array = @class.method_2166();
		foreach (uint num in array)
		{
			dictionary[num & 0xFF] = 0;
		}
		array = @class.method_2168();
		foreach (uint num2 in array)
		{
			dictionary[num2 & 0xFF] = 1;
		}
		array = @class.method_2170();
		foreach (uint num3 in array)
		{
			dictionary[num3 & 0xFF] = 2;
		}
		array = @class.method_2172();
		foreach (uint num4 in array)
		{
			dictionary[num4 & 0xFF] = 3;
		}
		dictionary_2 = dictionary;
		Class374.array = new List<uint>(dictionary.Keys).ToArray();
		hashSet_1 = new HashSet<uint>(@class.method_2176());
		@short = Class845.smethod_3960(StringDecryptor.Decode_1142(), 16);
	}

	public static bool smethod_1834(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			lock (@object)
			{
				Array.Clear(array_0);
				Array.Clear(array_1);
				Array.Clear(array_2);
				bool_0 = false;
			}
			smethod_1833();
			uint[] array = Class374.array;
			foreach (uint num in array)
			{
				array_0[num] = (ProcessManager.smethod_4325((int)num) & 0x8000) != 0;
			}
			foreach (uint item in hashSet_1)
			{
				array_0[item] = (ProcessManager.smethod_4325((int)item) & 0x8000) != 0;
			}
			smethod_1840();
			thread = new Thread(smethod_1835)
			{
				IsBackground = true,
				Name = StringDecryptor.Decode_1143(),
				Priority = ThreadPriority.AboveNormal
			};
			thread.Start();
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			thread?.Join(500);
			thread = null;
			smethod_1841();
			lock (@object)
			{
				uint[] array = Class374.array;
				foreach (uint num2 in array)
				{
					if (array_2[num2] && array_0[num2])
					{
						MemoryPool.smethod_4017((short)num2, true);
					}
					array_2[num2] = false;
					array_1[num2] = false;
				}
				foreach (uint item2 in hashSet_1)
				{
					array_0[item2] = (ProcessManager.smethod_4325((int)item2) & 0x8000) != 0;
				}
				smethod_1837();
			}
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1144(), P_0);
		return true;
	}

	internal static void smethod_1835()
	{
		while (@bool)
		{
			try
			{
				smethod_1838();
			}
			catch (Exception)
			{
				Thread.Sleep(200);
			}
			Thread.Sleep(4);
		}
	}

	internal static bool smethod_1836()
	{
		foreach (uint item in hashSet_1)
		{
			if (item < array_0.Length && array_0[item])
			{
				return true;
			}
		}
		if (Class866.smethod_4061())
		{
			return Class879.smethod_4116(@short);
		}
		return false;
	}

	internal static void smethod_1837()
	{
		if (bool_0)
		{
			if (!smethod_1836())
			{
				bool_0 = false;
				MemoryPool.smethod_4017(@short, false);
			}
			else if (!Class879.smethod_4101())
			{
				bool_0 = false;
			}
		}
	}

	internal static void smethod_1838()
	{
		Class978.Struct424? @struct = ((WindowManager.sproperty_12.method_2244() && !ClientCore.smethod_698()) ? Class978.smethod_4615() : ((Class978.Struct424?)null));
		float? num = ((!@struct.HasValue) ? ((float?)null) : ClientCore.smethod_691()?.Yaw);
		bool property_ = Class376.smethod_1844().property_110;
		int num2;
		if (!Class351.smethod_1743() && @struct.HasValue)
		{
			Class978.Struct424 valueOrDefault = @struct.GetValueOrDefault();
			if (num.HasValue)
			{
				num2 = (Class978.smethod_4617(valueOrDefault) ? 1 : 0);
				goto IL_00a5;
			}
		}
		num2 = 0;
		goto IL_00a5;
		IL_00a5:
		bool flag = (byte)num2 != 0;
		bool[] array = new bool[4];
		bool flag2 = false;
		if (flag)
		{
			Class978.Struct424 value = @struct.Value;
			double num3 = (double)num.Value * Math.PI / 180.0;
			double num4 = 0.0 - Math.Sin(num3);
			double num5 = Math.Cos(num3);
			double num6 = 0.0 - Math.Cos(num3);
			double num7 = 0.0 - Math.Sin(num3);
			double num8 = Math.Sqrt(value.double_2 * value.double_2 + value.double_4 * value.double_4);
			double num9 = 0.25 + num8 * 2.5;
			array[0] = !smethod_1839(value, num4 * num9, num5 * num9);
			array[1] = !smethod_1839(value, (0.0 - num4) * num9, (0.0 - num5) * num9);
			array[3] = !smethod_1839(value, num6 * num9, num7 * num9);
			array[2] = !smethod_1839(value, (0.0 - num6) * num9, (0.0 - num7) * num9);
			if (property_ && num8 > 0.01)
			{
				double num10 = num9 / num8;
				flag2 = !smethod_1839(value, value.double_2 * num10, value.double_4 * num10);
			}
		}
		lock (@object)
		{
			bool flag3 = false;
			uint[] array2 = Class374.array;
			foreach (uint num11 in array2)
			{
				int value2;
				bool flag4 = flag && dictionary_2.TryGetValue(num11, out value2) && array[value2];
				bool flag5 = !property_ && flag4;
				array_1[num11] = flag5;
				bool flag6 = array_0[num11] || (Class866.smethod_4061() && Class879.smethod_4116((short)num11));
				if (flag4 && flag6)
				{
					flag3 = true;
				}
				if (flag5 && flag6 && !array_2[num11])
				{
					array_2[num11] = true;
					MemoryPool.smethod_4017((short)num11, false);
				}
				else if (!flag5 && array_2[num11])
				{
					array_2[num11] = false;
					if (flag6 && !Class1022.smethod_4740())
					{
						MemoryPool.smethod_4017((short)num11, true);
					}
				}
			}
			if (property_ && flag && (flag3 || flag2))
			{
				if (!bool_0 && !smethod_1836())
				{
					bool_0 = true;
					MemoryPool.smethod_4017(@short, true);
				}
			}
			else
			{
				smethod_1837();
			}
		}
	}

	internal static bool smethod_1839(Class978.Struct424 P_0, double P_1, double P_2)
	{
		double num = P_0.@double + P_1;
		double num2 = P_0.double_1 + P_2;
		double double_ = P_0.double_8;
		int num3 = Class340.smethod_1703(P_0.double_0);
		List<(int, int)> list = new List<(int, int)>();
		int num4 = (int)Math.Floor(num - double_);
		int num5 = (int)Math.Floor(num + double_ - 1E-09);
		int num6 = (int)Math.Floor(num2 - double_);
		int num7 = (int)Math.Floor(num2 + double_ - 1E-09);
		for (int i = num4; i <= num5; i++)
		{
			for (int j = num6; j <= num7; j++)
			{
				list.Add((i, j));
			}
		}
		List<(int, int, int)> list2 = new List<(int, int, int)>();
		foreach (var item7 in list)
		{
			int item = item7.Item1;
			int item2 = item7.Item2;
			for (int num8 = num3; num8 >= num3 - 1; num8--)
			{
				list2.Add((item, num8, item2));
			}
		}
		foreach (KeyValuePair<(int, int, int), (string, ulong)> item8 in ClientCore.smethod_434(list2))
		{
			item8.Deconstruct(out var _, out var value);
			if ((Class960.smethod_4567(value.Item1) & Enum48.enum48_3) != Enum48.enum48)
			{
				return true;
			}
		}
		List<(int, int, int)> list3 = new List<(int, int, int)>();
		int num9 = num3 - 1 - 1;
		int num10 = Math.Max(-65, num3 - 24);
		foreach (var item9 in list)
		{
			int item3 = item9.Item1;
			int item4 = item9.Item2;
			for (int num11 = num9; num11 >= num10; num11--)
			{
				list3.Add((item3, num11, item4));
			}
		}
		Dictionary<(int, int, int), (string, ulong)> dictionary = ClientCore.smethod_434(list3);
		foreach (var item10 in list)
		{
			int item5 = item10.Item1;
			int item6 = item10.Item2;
			int num12 = num9;
			(string, ulong) value2;
			while (num12 >= num10 && dictionary.TryGetValue((item5, num12, item6), out value2) && value2.Item1 != null)
			{
				Enum48 @enum = Class960.smethod_4567(value2.Item1);
				if ((@enum & Enum48.enum48_4) != Enum48.enum48)
				{
					return true;
				}
				if ((@enum & Enum48.enum48_3) != Enum48.enum48)
				{
					break;
				}
				num12--;
			}
		}
		return false;
	}

	internal static void smethod_1840()
	{
		if (iDisposable == null)
		{
			iDisposable = Class868.smethod_4066(StringDecryptor.Decode_1144(), 250, smethod_1842);
		}
	}

	internal static void smethod_1841()
	{
		if (iDisposable != null)
		{
			iDisposable.Dispose();
			iDisposable = null;
		}
	}

	internal static bool smethod_1842(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0)
		{
			ProcessManager.Struct394 @struct = Marshal.PtrToStructure<ProcessManager.Struct394>(P_2);
			uint num = @struct.@uint & 0xFF;
			if (@struct.nint != 2882343476u && (dictionary_2.ContainsKey(num) || hashSet_1.Contains(num)))
			{
				uint num2 = (uint)P_1;
				bool flag = num2 == 256 || num2 == 260;
				bool flag2 = num2 == 257 || num2 == 261;
				lock (@object)
				{
					if (flag2)
					{
						array_0[num] = false;
						array_2[num] = false;
					}
					else if (flag)
					{
						array_0[num] = true;
						if (hashSet_1.Contains(num))
						{
							bool_0 = false;
						}
						if (@bool && array_1[num])
						{
							array_2[num] = true;
							UtilityHelper.smethod_3986(num);
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	internal static void smethod_1843()
	{
		smethod_1834(NotificationState.smethod_4609(StringDecryptor.Decode_1145()));
	}
}
