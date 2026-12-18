using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;

namespace ns4;

internal static class Class1022
{
	[CompilerGenerated]
	internal static class Class1023
	{
		public static Class868.Delegate2 delegate2;
	}

	internal static readonly object @object = new object();

	internal static readonly short[] array = new short[4];

	internal static readonly bool[] array_0 = new bool[4];

	internal static readonly bool[] array_1 = new bool[4];

	internal const int @int = 0;

	internal const int int_0 = 1;

	internal const int int_1 = 2;

	internal const int int_2 = 3;

	internal const double @double = 0.38;

	internal static volatile bool @bool;

	internal static IDisposable? iDisposable;

	internal static bool bool_0;

	internal static float @float;

	internal static float float_0;

	internal static volatile bool bool_1;

	internal static float? nullable_1;

	internal static float float_1;

	[SpecialName]
	public static bool smethod_4740()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_4741()
	{
		lock (@object)
		{
			if (array_0[0] || array_0[1] || array_0[2] || array_0[3])
			{
				return true;
			}
		}
		return Class879.smethod_4120();
	}

	public static void smethod_4742(bool P_0)
	{
		bool_1 = P_0;
		if (@bool)
		{
			smethod_4744(@float, float_0, nullable_1, float_1);
		}
	}

	public static void smethod_4743(float P_0, float P_1)
	{
		smethod_4744(P_0, P_1, null, 0f);
	}

	public static void smethod_4744(float P_0, float P_1, float? P_2, float P_3)
	{
		if (!@bool)
		{
			smethod_4748();
		}
		@float = P_0;
		float_0 = P_1;
		nullable_1 = P_2;
		float_1 = P_3;
		if (!WindowManager.sproperty_12.method_2244())
		{
			return;
		}
		double num;
		double num2;
		lock (@object)
		{
			num = (array_0[0] ? 1 : 0) - (array_0[1] ? 1 : 0);
			num2 = (array_0[3] ? 1 : 0) - (array_0[2] ? 1 : 0);
		}
		if (num == 0.0 && num2 == 0.0 && Class866.smethod_4061() && Class879.smethod_4101())
		{
			for (int i = 0; i < 4; i++)
			{
				smethod_4747(i, false);
			}
			(float LX, float LY, float RX, float RY) tuple = Class846.smethod_3970();
			float item = tuple.LX;
			float item2 = tuple.LY;
			double num3 = Math.Min(1.0, Math.Sqrt(item * item + item2 * item2));
			if (bool_1 || num3 < 0.05)
			{
				Class879.smethod_4108((0f, 0f));
				bool_0 = true;
				return;
			}
			(double F, double S) tuple2 = smethod_4745((double)item2 / num3, (double)item / num3, P_0, P_1, P_2, P_3);
			var (num4, _) = tuple2;
			Class879.smethod_4108(((float)(tuple2.S * num3), (float)(num4 * num3)));
			bool_0 = true;
			return;
		}
		if (bool_0)
		{
			Class879.smethod_4108(null);
			bool_0 = false;
		}
		bool[] array = new bool[4];
		if (!bool_1 && (num != 0.0 || num2 != 0.0))
		{
			var (num5, num6) = smethod_4745(num, num2, P_0, P_1, P_2, P_3);
			array[0] = num5 > 0.38;
			array[1] = num5 < -0.38;
			array[3] = num6 > 0.38;
			array[2] = num6 < -0.38;
		}
		for (int j = 0; j < 4; j++)
		{
			smethod_4747(j, array[j]);
		}
	}

	internal static (double F, double S) smethod_4745(double P_0, double P_1, float P_2, float P_3, float? P_4, float P_5)
	{
		double num = (double)P_2 * (Math.PI / 180.0);
		double num2 = (double)P_3 * (Math.PI / 180.0);
		double num3 = P_0 * (0.0 - Math.Sin(num)) + P_1 * (0.0 - Math.Cos(num));
		double num4 = P_0 * Math.Cos(num) + P_1 * (0.0 - Math.Sin(num));
		double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
		if (num5 < 1E-09)
		{
			return (F: 0.0, S: 0.0);
		}
		num3 /= num5;
		num4 /= num5;
		if (P_4.HasValue)
		{
			float valueOrDefault = P_4.GetValueOrDefault();
			if (Math.Abs(AimCalculator.smethod_4269((float)(Math.Atan2(0.0 - num3, num4) * (180.0 / Math.PI) - (double)valueOrDefault))) <= P_5)
			{
				double num6 = (double)valueOrDefault * (Math.PI / 180.0);
				num3 = 0.0 - Math.Sin(num6);
				num4 = Math.Cos(num6);
			}
		}
		return (F: num3 * (0.0 - Math.Sin(num2)) + num4 * Math.Cos(num2), S: num3 * (0.0 - Math.Cos(num2)) + num4 * (0.0 - Math.Sin(num2)));
	}

	public static void smethod_4746()
	{
		if (bool_0)
		{
			Class879.smethod_4108(null);
			bool_0 = false;
		}
		if (@bool)
		{
			@bool = false;
			bool_1 = false;
			smethod_4752();
			bool[] array;
			lock (@object)
			{
				array = (bool[])array_0.Clone();
			}
			for (int i = 0; i < 4; i++)
			{
				smethod_4747(i, array[i]);
			}
			Array.Clear(array_1);
		}
	}

	internal static void smethod_4747(int P_0, bool P_1)
	{
		if (array_1[P_0] != P_1 && array[P_0] != 0)
		{
			array_1[P_0] = P_1;
			MemoryPool.smethod_4017(array[P_0], P_1);
		}
	}

	internal static void smethod_4748()
	{
		array[0] = Class845.smethod_3960(StringDecryptor.Decode_1107(), 87);
		array[1] = Class845.smethod_3960(StringDecryptor.Decode_1108(), 83);
		array[2] = Class845.smethod_3960(StringDecryptor.Decode_259(), 65);
		array[3] = Class845.smethod_3960(StringDecryptor.Decode_260(), 68);
		lock (@object)
		{
			for (int i = 0; i < 4; i++)
			{
				array_0[i] = (ProcessManager.smethod_4325(array[i]) & 0x8000) != 0;
				array_1[i] = array_0[i];
			}
		}
		@bool = true;
		smethod_4751();
	}

	internal static int smethod_4749(uint P_0)
	{
		for (int i = 0; i < 4; i++)
		{
			if (array[i] == P_0)
			{
				return i;
			}
		}
		return -1;
	}

	internal static bool smethod_4750(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0 && @bool)
		{
			uint num = (uint)P_1;
			bool flag = num == 256 || num == 260;
			bool flag2 = num == 257 || num == 261;
			if (flag || flag2)
			{
				ProcessManager.Struct394 @struct = Marshal.PtrToStructure<ProcessManager.Struct394>(P_2);
				int num2 = smethod_4749(@struct.@uint);
				if (num2 >= 0 && @struct.nint != 2882343476u)
				{
					lock (@object)
					{
						array_0[num2] = default!;
					}
					if (flag && WindowManager.sproperty_12.method_2244())
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	internal static void smethod_4751()
	{
		if (iDisposable == null)
		{
			iDisposable = Class868.smethod_4066(StringDecryptor.Decode_3313(), 300, smethod_4750);
		}
	}

	internal static void smethod_4752()
	{
		iDisposable?.Dispose();
		iDisposable = null;
	}
}
