using System;
using System.Collections.Generic;
using ns0;
using ns2;

namespace ns4;

internal static class Class978
{
	internal struct Struct424
	{
		public double @double;

		public double double_0;

		public double double_1;

		public double double_2;

		public double double_3;

		public double double_4;

		public double double_5;

		public double double_6;

		public double double_7;

		public double double_8;

		public double double_9;

		public bool @bool;

		public bool bool_0;

		public ulong? nullable_1;
	}

	internal static Struct424? smethod_4615()
	{
		nint num = ClientCore.smethod_604();
		ClientCore.Struct26? @struct = ClientCore.smethod_193(num);
		if (@struct.HasValue)
		{
			ClientCore.Struct26 valueOrDefault = @struct.GetValueOrDefault();
			float num2 = valueOrDefault.method_324();
			float num3 = valueOrDefault.method_326();
			Struct424 value = new Struct424
			{
				@double = valueOrDefault.method_316().X,
				double_1 = valueOrDefault.method_316().Z,
				double_0 = valueOrDefault.method_322().Y,
				double_5 = valueOrDefault.method_318().X,
				double_6 = valueOrDefault.method_318().Y,
				double_7 = valueOrDefault.method_318().Z,
				double_2 = valueOrDefault.method_320().X,
				double_3 = valueOrDefault.method_320().Y,
				double_4 = valueOrDefault.method_320().Z,
				double_8 = num2 / 2f,
				double_9 = num3,
				bool_0 = true,
				nullable_1 = StringHelper.smethod_3168(num)
			};
			if ((double)num2 > 0.2 && (double)num2 < 1.0 && (double)num3 > 0.2 && (double)num3 < 2.0 && double.IsFinite(value.@double) && double.IsFinite(value.double_0) && double.IsFinite(value.double_1))
			{
				return value;
			}
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return null;
		}
		return new Struct424
		{
			@double = tuple.Value.Item1,
			double_0 = (double)tuple.Value.Item2 - 1.62,
			double_1 = tuple.Value.Item3,
			double_8 = 0.3,
			double_9 = 1.8
		};
	}

	public static int smethod_4616(double P_0)
	{
		return (int)Math.Ceiling(P_0 - 0.001) - 1;
	}

	internal static bool smethod_4617(Struct424 P_0)
	{
		if (P_0.double_3 > 0.01 || P_0.double_3 < -0.1)
		{
			return false;
		}
		int num = smethod_4616(P_0.double_0);
		if (P_0.double_0 - (double)(num + 1) > 0.02 && Math.Abs(P_0.double_0 - ((double)num + 0.5)) > 0.02)
		{
			return false;
		}
		List<(int, int, int)> list = new List<(int, int, int)>();
		int num2 = (int)Math.Floor(P_0.@double - P_0.double_8);
		int num3 = (int)Math.Floor(P_0.@double + P_0.double_8 - 1E-09);
		int num4 = (int)Math.Floor(P_0.double_1 - P_0.double_8);
		int num5 = (int)Math.Floor(P_0.double_1 + P_0.double_8 - 1E-09);
		for (int i = num2; i <= num3; i++)
		{
			for (int j = num4; j <= num5; j++)
			{
				list.Add((i, num, j));
			}
		}
		foreach (KeyValuePair<(int, int, int), (string, ulong)> item in ClientCore.smethod_434(list))
		{
			item.Deconstruct(out var key, out var value);
			(int, int, int) tuple = key;
			if ((Class960.smethod_4567(value.Item1) & Enum48.enum48_3) != Enum48.enum48 || Class979.smethod_4619(tuple.Item1, tuple.Item2, tuple.Item3))
			{
				return true;
			}
		}
		return false;
	}
}
