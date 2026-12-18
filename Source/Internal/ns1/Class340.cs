using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns4;

namespace ns1;

internal static class Class340
{
	internal enum Enum16
	{
		enum16,
		enum16_0,
		enum16_1,
		enum16_2,
		enum16_3,
		enum16_4,
		enum16_5
	}

	internal sealed class Class341
	{
		public Enum16 enum16;

		public int @int;

		public int int_0;

		public double @double;

		public bool @bool;

		public double double_0;

		public List<Struct128> list_1 = new List<Struct128>();
	}

	internal struct Struct129
	{
		public int @int;

		public double @double;

		public double double_0;

		public double double_1;

		public double double_2;

		public bool @bool;

		public double double_3;
	}

	internal sealed class Class342
	{
		public Enum15 enum15;

		public int @int;

		public int int_0;

		public List<Struct126> list_1 = new List<Struct126>();

		public double @double;
	}

	internal struct Struct130 : IEquatable<Struct130>
	{
		[CompilerGenerated]
		internal float @float;

		[CompilerGenerated]
		internal float float_0;

		[CompilerGenerated]
		internal bool @bool;

		public Struct130(float P_0, float P_1, bool P_2)
		{
			@float = P_0;
			float_0 = P_1;
			@bool = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1130()
		{
			return @float;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1131(float P_0)
		{
			@float = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1132()
		{
			return float_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1133(float P_0)
		{
			float_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1134()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1135(bool P_0)
		{
			@bool = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3548());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1136(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1136(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3549());
			P_0.Append(method_1130().ToString());
			P_0.Append(StringDecryptor.Decode_3550());
			P_0.Append(method_1132().ToString());
			P_0.Append(StringDecryptor.Decode_3551());
			P_0.Append(method_1134().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct130 P_0, Struct130 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct130 P_0, Struct130 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<float>.Default.GetHashCode(@float) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_0)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct130)
			{
				return Equals((Struct130)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct130 P_0)
		{
			if (EqualityComparer<float>.Default.Equals(@float, P_0.@float) && EqualityComparer<float>.Default.Equals(float_0, P_0.float_0))
			{
				return EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1137(out float P_0, out float P_1, out bool P_2)
		{
			P_0 = method_1130();
			P_1 = method_1132();
			P_2 = method_1134();
		}
	}

	internal struct Struct131
	{
		public double @double;

		public double double_0;

		public double double_1;

		public double double_2;

		public int @int;

		public static Struct131 smethod_1740(Random P_0)
		{
			return new Struct131
			{
				@double = 0.25 + P_0.NextDouble() * 1.25,
				double_0 = 0.25 + P_0.NextDouble() * 0.5,
				double_1 = -0.2 + P_0.NextDouble() * 0.4,
				double_2 = -0.2 + P_0.NextDouble() * 0.4,
				@int = 120 + P_0.Next(101)
			};
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class343
	{
		public static readonly Class343 class343 = new Class343();

		public static Comparison<(int X, int Z, double Share)> comparison_1;

		internal int method_1138((int X, int Z, double Share) a, (int X, int Z, double Share) b)
		{
			return b.Share.CompareTo(a.Share);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct132
	{
		public bool @bool;

		public Struct127 struct127;

		public double @double;

		public double double_0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct133
	{
		public Class339 class339;

		public Class338 class338;

		public Class341 class341;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct134
	{
		public Class342 class342;
	}

	[CompilerGenerated]
	internal sealed class Class344
	{
		public List<Struct128> list_1;

		public double @double;

		public Struct125 struct125;

		public (double X, double Y, double Z) valueTuple_3;

		public (double X, double Y, double Z) valueTuple_3_0;

		public (double X, double Y, double Z) valueTuple_3_1;

		internal (double X, double Y, double Z) method_1139(int P_0)
		{
			Struct128 @struct = smethod_1714(list_1, P_0);
			return (X: @struct.@double, Y: @struct.double_0 + @double, Z: @struct.double_1);
		}

		internal bool method_1140((double X, double Y, double Z) e, float P_1, float P_2, double P_3)
		{
			return smethod_1728(e.X, e.Y, e.Z, P_1, P_2, struct125, P_3, 6.5);
		}
	}

	[CompilerGenerated]
	internal sealed class Class345
	{
		public float @float;

		public Class344 class344;

		internal bool method_1141(float P_0)
		{
			if (class344.method_1140(class344.valueTuple_3, P_0, @float, 0.1))
			{
				return class344.method_1140(class344.valueTuple_3_0, P_0, @float, 0.1);
			}
			return false;
		}
	}

	[CompilerGenerated]
	internal sealed class Class346
	{
		public float @float;

		public Class344 class344;

		internal bool method_1142(float P_0)
		{
			if (class344.method_1140(class344.valueTuple_3, P_0, @float, 0.1))
			{
				return class344.method_1140(class344.valueTuple_3_1, P_0, @float, 0.1);
			}
			return false;
		}

		internal bool method_1143(float P_0)
		{
			return class344.method_1140(class344.valueTuple_3, P_0, @float, 0.1);
		}
	}

	public const double @double = 0.08;

	public const double double_0 = 0.98;

	public const double double_1 = 0.91;

	public const double double_2 = 0.546;

	public const int @int = 3;

	public const int int_0 = 60;

	public const int int_1 = 120;

	public const double double_3 = 5.0;

	public const double double_4 = 0.1;

	public const double double_5 = 12.0;

	public const double double_6 = 4.5;

	public const double double_7 = 0.05;

	public const int int_2 = 8;

	public const int int_3 = 7;

	public const int int_4 = 3;

	internal static readonly (int Dx, int Dy, int Dz)[] array = new(int, int, int)[6]
	{
		(0, -1, 0),
		(0, 1, 0),
		(0, 0, -1),
		(0, 0, 1),
		(-1, 0, 0),
		(1, 0, 0)
	};

	internal const int int_5 = 3;

	public const int int_6 = 2;

	internal const int int_7 = 40;

	public const double double_8 = 0.15;

	internal static readonly (int Dx, int Dz)[] array_0 = new(int, int)[4]
	{
		(1, 0),
		(-1, 0),
		(0, 1),
		(0, -1)
	};

	public static int smethod_1698(Struct125 P_0, Struct125 P_1)
	{
		(int, int, int) tuple = (P_1.method_1097() - P_0.method_1097(), P_1.method_1099() - P_0.method_1099(), P_1.method_1101() - P_0.method_1101());
		for (int i = 0; i < array.Length; i++)
		{
			(int, int, int) tuple2 = array[i];
			(int, int, int) tuple3 = tuple;
			if (tuple2.Item1 == tuple3.Item1 && tuple2.Item2 == tuple3.Item2 && tuple2.Item3 == tuple3.Item3)
			{
				return i;
			}
		}
		return -1;
	}

	public static (int Dx, int Dy, int Dz) smethod_1699(int P_0)
	{
		return array[P_0];
	}

	internal static IEnumerable<(int X, int Z, double Share)> smethod_1700(double P_0, double P_1, double P_2)
	{
		int num = (int)Math.Floor(P_0 - P_2);
		int num2 = (int)Math.Floor(P_0 + P_2 - 1E-09);
		int num3 = (int)Math.Floor(P_1 - P_2);
		int num4 = (int)Math.Floor(P_1 + P_2 - 1E-09);
		double num5 = 4.0 * P_2 * P_2;
		for (int i = default!; i <= num2; i++)
		{
			for (int j = num3; j <= num4; j++)
			{
				double num6 = Math.Min(i + 1, P_0 + P_2) - Math.Max(i, P_0 - P_2);
				double num7 = Math.Min(j + 1, P_1 + P_2) - Math.Max(j, P_1 - P_2);
				if (num6 > 0.0 && num7 > 0.0)
				{
					yield return (X: i, Z: j, Share: num6 * num7 / num5);
				}
			}
		}
	}

	internal static bool smethod_1701(Class338 P_0, double P_1, double P_2, double P_3, double P_4, double P_5)
	{
		int num = (int)Math.Floor(P_2 + 1E-06);
		int num2 = (int)Math.Floor(P_2 + P_5 - 1E-06);
		foreach (var item3 in smethod_1700(P_1, P_3, P_4))
		{
			int item = item3.X;
			int item2 = item3.Z;
			for (int i = default!; i <= num2; i++)
			{
				if ((P_0.method_1125(item, i, item2) & Enum48.enum48_3) != Enum48.enum48)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static Class341 smethod_1702(Class338 P_0, Struct128 P_1, Struct129 P_2, Struct127 P_3, int P_4)
	{
		Class341 @class = new Class341
		{
			@double = P_1.double_0
		};
		Struct128 @struct = P_1;
		double num = P_3.double_5;
		double num2 = P_3.double_6;
		@class.list_1.Add(@struct);
		bool flag = P_2.@double != 0.0 || P_2.double_0 != 0.0;
		double num3 = ((P_3.@int > 0) ? (Math.Max(P_1.double_0, P_3.double_8) - (double)P_3.@int - 1.0) : (P_1.double_0 - 64.0));
		for (int i = 1; i <= Math.Min(P_4, 120); i++)
		{
			if (P_2.@bool && i == 1 && @struct.@bool)
			{
				@struct.double_3 = 0.42;
				double num4 = Math.Sqrt(@struct.double_2 * @struct.double_2 + @struct.double_4 * @struct.double_4);
				if (num4 > 0.25)
				{
					@struct.double_2 += @struct.double_2 / num4 * 0.2;
					@struct.double_4 += @struct.double_4 / num4 * 0.2;
				}
				@struct.@bool = false;
			}
			if (flag)
			{
				double num5 = (@struct.@bool ? P_2.double_2 : P_2.double_1);
				@struct.double_2 += P_2.@double * num5;
				@struct.double_4 += P_2.double_0 * num5;
			}
			double num6 = @struct.@double + @struct.double_2;
			if (smethod_1701(P_0, num6, @struct.double_0, @struct.double_1, num, num2))
			{
				@struct.double_2 = 0.0;
			}
			else
			{
				@struct.@double = num6;
			}
			double num7 = @struct.double_1 + @struct.double_4;
			if (smethod_1701(P_0, @struct.@double, @struct.double_0, num7, num, num2))
			{
				@struct.double_4 = 0.0;
			}
			else
			{
				@struct.double_1 = num7;
			}
			if (@struct.@bool)
			{
				int num8 = smethod_1703(@struct.double_0);
				bool flag2 = false;
				bool flag3 = false;
				foreach (var item5 in smethod_1700(@struct.@double, @struct.double_1, num))
				{
					int item = item5.X;
					int item2 = item5.Z;
					Enum48 @enum = P_0.method_1125(item, num8, item2);
					if ((@enum & Enum48.enum48_0) == 0)
					{
						flag3 = true;
					}
					else if ((@enum & Enum48.enum48_3) != Enum48.enum48)
					{
						flag2 = true;
					}
				}
				if (!flag2 && flag3)
				{
					@class.enum16 = Enum16.enum16_4;
					@class.int_0 = i;
					@class.list_1.Add(@struct);
					return @class;
				}
				if (!flag2)
				{
					@struct.@bool = false;
					@struct.double_3 = 0.0;
				}
			}
			if (!@struct.@bool)
			{
				double num9 = @struct.double_0 + @struct.double_3;
				if (@struct.double_3 > 0.0)
				{
					if (smethod_1701(P_0, @struct.@double, num9, @struct.double_1, num, num2))
					{
						@struct.double_3 = 0.0;
					}
					else
					{
						@struct.double_0 = num9;
					}
				}
				else
				{
					int num10 = (int)Math.Floor(@struct.double_0 + 1E-09) - 1;
					int num11 = (int)Math.Ceiling(num9);
					bool flag4 = false;
					int num12 = num10;
					while (num12 + 1 >= num11 && !flag4)
					{
						if (!((double)(num12 + 1) > @struct.double_0 + 1E-09))
						{
							bool flag5 = false;
							bool flag6 = false;
							bool flag7 = false;
							foreach (var item6 in smethod_1700(@struct.@double, @struct.double_1, num))
							{
								int item3 = item6.X;
								int item4 = item6.Z;
								Enum48 num13 = P_0.method_1125(item3, num12, item4);
								if ((num13 & Enum48.enum48_0) == 0)
								{
									flag7 = true;
								}
								if ((num13 & Enum48.enum48_3) != Enum48.enum48)
								{
									flag5 = true;
								}
								if ((num13 & Enum48.enum48_4) != Enum48.enum48)
								{
									flag6 = true;
								}
							}
							if (flag7 && !flag5)
							{
								if ((double)(num12 + 1) < num3)
								{
									@struct.double_0 = num12 + 1;
									@class.enum16 = Enum16.enum16_2;
									@class.int_0 = i;
									@class.list_1.Add(@struct);
									return @class;
								}
								@class.enum16 = Enum16.enum16_4;
								@class.int_0 = i;
								@class.list_1.Add(@struct);
								return @class;
							}
							if (flag5 || flag6)
							{
								@struct.double_0 = num12 + 1;
								@struct.double_3 = 0.0;
								@struct.@bool = true;
								flag4 = true;
								@class.@int = num12 + 1;
								@class.int_0 = i;
								@class.@bool = (P_0.method_1125((int)Math.Floor(@struct.@double), num12, (int)Math.Floor(@struct.double_1)) & (Enum48.enum48_3 | Enum48.enum48_4)) != 0;
								@class.enum16 = ((!flag6) ? Enum16.enum16_0 : Enum16.enum16_1);
								@class.list_1.Add(@struct);
								return @class;
							}
						}
						num12--;
					}
					@struct.double_0 = num9;
				}
				if ((P_0.method_1125((int)Math.Floor(@struct.@double), (int)Math.Floor(@struct.double_0), (int)Math.Floor(@struct.double_1)) & (Enum48.enum48_4 | Enum48.enum48_5)) != Enum48.enum48)
				{
					@class.enum16 = Enum16.enum16_1;
					@class.int_0 = i;
					@class.@int = (int)Math.Floor(@struct.double_0);
					@class.@bool = true;
					@class.list_1.Add(@struct);
					return @class;
				}
				@struct.double_3 = (@struct.double_3 - 0.08) * 0.98;
			}
			if (i > P_2.@int)
			{
				double num14 = (@struct.@bool ? 0.546 : 0.91);
				@struct.double_2 *= num14;
				@struct.double_4 *= num14;
			}
			if (@struct.double_0 > @class.@double)
			{
				@class.@double = @struct.double_0;
			}
			@class.list_1.Add(@struct);
			if (@struct.double_0 < -64.0 || @struct.double_0 < num3)
			{
				@class.enum16 = Enum16.enum16_2;
				@class.int_0 = i;
				return @class;
			}
			if (@struct.double_0 < P_2.double_3)
			{
				@class.enum16 = Enum16.enum16_5;
				@class.int_0 = i;
				return @class;
			}
			if (@struct.@bool && !flag && i > P_2.@int && @struct.double_2 * @struct.double_2 + @struct.double_4 * @struct.double_4 < 1E-06)
			{
				@class.enum16 = Enum16.enum16;
				@class.int_0 = i;
				@class.double_0 = smethod_1704(P_0, @struct, num);
				return @class;
			}
		}
		if (@struct.@bool)
		{
			@class.enum16 = Enum16.enum16;
			@class.double_0 = smethod_1704(P_0, @struct, num);
		}
		else
		{
			@class.enum16 = Enum16.enum16_3;
		}
		@class.int_0 = @class.list_1.Count - 1;
		return @class;
	}

	public static int smethod_1703(double P_0)
	{
		return Class978.smethod_4616(P_0);
	}

	internal static double smethod_1704(Class338 P_0, Struct128 P_1, double P_2)
	{
		int num = smethod_1703(P_1.double_0);
		double num2 = 0.0;
		foreach (var (num3, num4, num5) in smethod_1700(P_1.@double, P_1.double_1, P_2))
		{
			if ((P_0.method_1125(num3, num, num4) & Enum48.enum48_3) != Enum48.enum48)
			{
				num2 += num5;
			}
		}
		return num2;
	}

	internal static Struct128 smethod_1705(Struct127 P_0)
	{
		return new Struct128
		{
			@double = P_0.@double,
			double_0 = P_0.double_0,
			double_1 = P_0.double_1,
			double_2 = P_0.double_2,
			double_3 = (P_0.@bool ? 0.0 : P_0.double_3),
			double_4 = P_0.double_4,
			@bool = P_0.@bool
		};
	}

	internal static bool smethod_1706(Class341 P_0, Struct127 P_1, double P_2)
	{
		if (P_0.enum16 == Enum16.enum16_0 && P_1.@int > 0)
		{
			return P_2 - (double)P_0.@int >= (double)P_1.@int;
		}
		return false;
	}

	internal static bool smethod_1707(Class338 P_0, Struct127 P_1, bool P_2, double P_3)
	{
		Struct132 @struct = default(Struct132);
		@struct.@bool = P_2;
		@struct.struct127 = P_1;
		@struct.@double = P_3;
		Struct128 struct2 = smethod_1705(@struct.struct127);
		@struct.double_0 = Math.Sqrt(@struct.struct127.double_2 * @struct.struct127.double_2 + @struct.struct127.double_4 * @struct.struct127.double_4);
		double num = Math.Min(@struct.struct127.double_0, @struct.struct127.nullable_1.HasValue ? ((double)(@struct.struct127.nullable_1.Value + 1)) : @struct.struct127.double_0) - 12.0;
		bool flag = @struct.struct127.@bool && @struct.double_0 * @struct.double_0 < 1E-06;
		Struct129 struct3 = new Struct129
		{
			@int = 0,
			double_3 = num
		};
		if (smethod_1736(smethod_1702(P_0, struct2, struct3, @struct.struct127, 60), false, ref @struct))
		{
			return true;
		}
		if (flag)
		{
			return false;
		}
		double num2 = ((@struct.double_0 > 0.001) ? Math.Atan2(@struct.struct127.double_4, @struct.struct127.double_2) : Math.Atan2(Math.Cos((double)@struct.struct127.@float * Math.PI / 180.0), 0.0 - Math.Sin((double)@struct.struct127.@float * Math.PI / 180.0)));
		for (int i = 0; i < ((!@struct.struct127.@bool) ? 1 : 2); i++)
		{
			bool flag2 = i == 1;
			if (flag2 && smethod_1736(smethod_1702(P_0, struct2, new Struct129
			{
				@bool = true,
				double_3 = num
			}, @struct.struct127, 60), true, ref @struct))
			{
				return true;
			}
			for (int j = 0; j < 8; j++)
			{
				double num3 = num2 + (double)j * Math.PI / 4.0;
				bool flag3 = j == 0 || j == 1 || j == 7;
				Struct129 struct4 = new Struct129
				{
					@double = Math.Cos(num3),
					double_0 = Math.Sin(num3),
					double_1 = (flag3 ? 0.026 : 0.02),
					double_2 = 0.0,
					@bool = flag2,
					double_3 = num
				};
				if (smethod_1736(smethod_1702(P_0, struct2, struct4, @struct.struct127, 60), flag2, ref @struct))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static Class339 smethod_1708(Class338 P_0, Struct127 P_1)
	{
		Struct133 @struct = default(Struct133);
		@struct.class338 = P_0;
		@struct.class339 = new Class339
		{
			bool_1 = P_1.bool_5
		};
		if (!double.IsFinite(P_1.@double) || !double.IsFinite(P_1.double_0) || !double.IsFinite(P_1.double_1) || !double.IsFinite(P_1.double_2) || !double.IsFinite(P_1.double_3) || !double.IsFinite(P_1.double_4))
		{
			@struct.class339.enum13 = Enum13.enum13_4;
			return @struct.class339;
		}
		double num = P_1.double_2 * P_1.double_2 + P_1.double_4 * P_1.double_4;
		if (P_1.@bool && num < 1E-06 && !P_1.bool_0)
		{
			@struct.class339.enum13 = Enum13.enum13;
			return @struct.class339;
		}
		int num2 = (int)Math.Floor(P_1.@double);
		int num3 = (int)Math.Floor(P_1.double_0);
		int num4 = (int)Math.Floor(P_1.double_1);
		@struct.class338.method_1127(num2 - 2, num3 - 3, num4 - 2, num2 + 2, num3 + 2, num4 + 2);
		Stopwatch stopwatch = Stopwatch.StartNew();
		@struct.class341 = smethod_1702(@struct.class338, smethod_1705(P_1), new Struct129
		{
			@int = (P_1.bool_0 ? 3 : 0),
			double_3 = double.NegativeInfinity
		}, P_1, 60);
		@struct.class339.double_0 = stopwatch.Elapsed.TotalMilliseconds;
		@struct.class339.list_1_0 = @struct.class341.list_1;
		if (@struct.class341.enum16 == Enum16.enum16_4)
		{
			@struct.class339.enum13 = Enum13.enum13_3;
			return @struct.class339;
		}
		double num5 = Math.Max(@struct.class341.@double, P_1.double_8);
		bool flag = smethod_1706(@struct.class341, P_1, num5);
		bool flag2 = @struct.class341.enum16 == Enum16.enum16_0 && !@struct.class341.@bool;
		if (@struct.class341.enum16 == Enum16.enum16_2 || @struct.class341.enum16 == Enum16.enum16_3 || flag || flag2)
		{
			bool num6 = !P_1.bool_4 && smethod_1707(@struct.class338, P_1, true, num5);
			@struct.class339.double_1 = stopwatch.Elapsed.TotalMilliseconds - @struct.class339.double_0;
			if (num6)
			{
				return smethod_1710(@struct.class338, P_1, @struct.class341) ?? smethod_1709(@struct.class339);
			}
			@struct.class339.enum14 = Enum14.enum14_0;
			@struct.class339.@bool = default!;
		}
		else
		{
			if (@struct.class341.enum16 != Enum16.enum16_0)
			{
				@struct.class339.enum13 = Enum13.enum13_0;
				return @struct.class339;
			}
			bool flag3 = num5 - (double)@struct.class341.@int >= 5.0;
			if (!(P_1.bool_3 && flag3))
			{
				return smethod_1709(@struct.class339);
			}
			if (!P_1.bool_4 && smethod_1707(@struct.class338, P_1, false, num5))
			{
				return smethod_1710(@struct.class338, P_1, @struct.class341) ?? smethod_1709(@struct.class339);
			}
			@struct.class339.enum14 = Enum14.enum14_1;
		}
		Struct127 struct2 = P_1;
		struct2.bool_5 = true;
		double totalMilliseconds = stopwatch.Elapsed.TotalMilliseconds;
		bool bool_;
		Class342 @class = smethod_1738(P_1, out bool_, ref @struct);
		if (@class == null && !P_1.bool_5)
		{
			@class = smethod_1738(struct2, out bool_, ref @struct);
			@struct.class339.bool_1 = @class != null;
		}
		else if (@class != null && !P_1.bool_5 && @class.enum15 == Enum15.enum15 && @class.list_1[0].method_1112() > 0)
		{
			int num7 = @class.int_0;
			List<Struct126> list_ = @class.list_1;
			if (num7 - list_[list_.Count - 1].method_1112() <= 1)
			{
				bool flag4;
				Class342 class2 = smethod_1738(struct2, out flag4, ref @struct);
				if (class2 != null && class2.list_1[0].method_1112() == 0)
				{
					@class = class2;
					bool_ = flag4;
					@struct.class339.bool_1 = true;
				}
			}
		}
		@struct.class339.bool_0 = bool_;
		@struct.class339.double_2 = stopwatch.Elapsed.TotalMilliseconds - totalMilliseconds;
		if (@class == null)
		{
			@struct.class339.enum13 = Enum13.enum13_2;
			return @struct.class339;
		}
		@struct.class339.enum13 = Enum13.enum13_1;
		@struct.class339.enum15 = @class.enum15;
		@struct.class339.@int = @class.@int;
		@struct.class339.int_0 = @class.int_0;
		@struct.class339.list_1 = @class.list_1;
		@struct.class339.@double = @class.@double;
		return @struct.class339;
	}

	internal static Class339 smethod_1709(Class339 P_0)
	{
		P_0.enum13 = Enum13.enum13_0;
		return P_0;
	}

	internal static Class339? smethod_1710(Class338 P_0, Struct127 P_1, Class341 P_2)
	{
		if (P_1.@bool || P_1.double_3 >= 0.0 || !P_1.nullable_1.HasValue || P_1.double_0 >= (double)(P_1.nullable_1.Value + 1) - 0.001)
		{
			return null;
		}
		if (P_2.list_1.Count <= 4)
		{
			return null;
		}
		Struct127 @struct = P_1;
		Struct128 struct2 = P_2.list_1[3];
		ref double reference = ref @struct.@double;
		ref double reference2 = ref @struct.double_0;
		ref double reference3 = ref @struct.double_1;
		ref double reference4 = ref @struct.double_2;
		ref double reference5 = ref @struct.double_3;
		ref double reference6 = ref @struct.double_4;
		double num = struct2.@double;
		double num2 = struct2.double_0;
		double num3 = struct2.double_1;
		double num4 = struct2.double_2;
		double num5 = struct2.double_3;
		double num6 = struct2.double_4;
		reference = default!;
		reference2 = num2;
		reference3 = num3;
		reference4 = num4;
		reference5 = num5;
		reference6 = num6;
		@struct.bool_4 = true;
		@struct.nullable_1_0 = null;
		if (smethod_1708(P_0, @struct).enum13 != Enum13.enum13_2)
		{
			return null;
		}
		Struct127 struct3 = P_1;
		struct3.bool_4 = true;
		Class339 @class = smethod_1708(P_0, struct3);
		if (@class.enum13 != Enum13.enum13_1)
		{
			return null;
		}
		return @class;
	}

	public static bool smethod_1711(Class338 P_0, Struct127 P_1)
	{
		if (!P_1.@bool || !P_1.bool_0)
		{
			return false;
		}
		Class341 @class = smethod_1702(P_0, smethod_1705(P_1), new Struct129
		{
			@int = 3,
			double_3 = double.NegativeInfinity
		}, P_1, 30);
		if (@class.enum16 == Enum16.enum16_4)
		{
			return false;
		}
		int num = -1;
		for (int i = 1; i < @class.list_1.Count && i <= 2; i++)
		{
			if (!@class.list_1[i].@bool)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			return false;
		}
		switch (@class.enum16)
		{
		case Enum16.enum16_0:
			return P_1.double_0 - (double)@class.@int >= 2.0;
		case Enum16.enum16:
		case Enum16.enum16_1:
			return false;
		default:
			return true;
		}
	}

	public static Class339 smethod_1712(Class338 P_0, Struct127 P_1, int P_2)
	{
		Class339 @class = new Class339
		{
			enum13 = Enum13.enum13_0
		};
		if (P_1.@bool || (!P_1.bool_0 && !P_1.bool_7) || !P_1.nullable_1.HasValue)
		{
			return @class;
		}
		int value = P_1.nullable_1.Value;
		if (P_1.double_0 < (double)(value + 1) - 0.001)
		{
			return @class;
		}
		P_2 = ((!(P_1.double_0 <= (double)(value + 1) + 0.02) || !(P_1.double_3 > -0.1)) ? Math.Clamp(P_2, 1, 8) : 0);
		int num = (int)Math.Floor(P_1.@double);
		int num2 = (int)Math.Floor(P_1.double_1);
		P_0.method_1127(num - 3, value - 1, num2 - 3, num + 3, value + 1, num2 + 3);
		Class341 class2 = smethod_1702(P_0, smethod_1705(P_1), new Struct129
		{
			@int = (P_1.bool_0 ? 40 : 0),
			double_3 = double.NegativeInfinity
		}, P_1, P_2 + 2);
		if (class2.enum16 == Enum16.enum16_4)
		{
			@class.enum13 = Enum13.enum13_3;
			return @class;
		}
		List<Struct128> list_ = class2.list_1;
		Struct128 @struct;
		int num3 = smethod_1721(list_, value + 1, out @struct);
		@class.bool_1 = num3 >= 1 && num3 <= 2;
		HashSet<Struct125> hashSet = new HashSet<Struct125>();
		List<Struct126> list = new List<Struct126>();
		for (int i = 0; i <= P_2 && i < list_.Count; i++)
		{
			if (list.Count >= 2)
			{
				break;
			}
			Struct128 struct2 = list_[i];
			if (struct2.double_0 < (double)(value + 1) - 0.001)
			{
				break;
			}
			foreach (var (num4, num5, _) in smethod_1722(struct2.@double, struct2.double_1, P_1.double_5, false))
			{
				if (list.Count >= 2)
				{
					break;
				}
				Struct125 struct3 = new Struct125(num4, value, num5);
				if ((P_0.method_1124(struct3) & Enum48.enum48_1) == 0 || hashSet.Contains(struct3))
				{
					continue;
				}
				List<Struct125> list2 = new List<Struct125>(smethod_1724(P_0, struct3));
				foreach (Struct125 item2 in hashSet)
				{
					if (smethod_1698(item2, struct3) >= 0)
					{
						list2.Add(item2);
					}
				}
				foreach (Struct125 item3 in list2)
				{
					if (smethod_1715(P_0, P_1, list_, struct3, item3, 0, true, hashSet, out var item, true))
					{
						list.Add(item);
						hashSet.Add(struct3);
						if (list.Count == 1)
						{
							@class.int_0 = i;
						}
						break;
					}
				}
			}
		}
		if (list.Count == 0)
		{
			return @class;
		}
		@class.enum13 = Enum13.enum13_1;
		@class.enum15 = Enum15.enum15;
		@class.@int = value;
		@class.list_1 = list;
		@class.list_1_0 = list_;
		return @class;
	}

	public static bool smethod_1713(Class338 P_0, Struct127 P_1)
	{
		if (P_1.@bool || !P_1.nullable_1.HasValue || P_1.double_3 > 0.0)
		{
			return false;
		}
		int value = P_1.nullable_1.Value;
		Class341 @class = smethod_1702(P_0, smethod_1705(P_1), new Struct129
		{
			@int = (P_1.bool_0 ? 40 : 0),
			double_3 = (double)(value + 1) - 0.5
		}, P_1, 20);
		if (@class.enum16 == Enum16.enum16_4)
		{
			return false;
		}
		if (@class.enum16 != Enum16.enum16_0 || @class.@int != value + 1 || !@class.@bool)
		{
			return false;
		}
		List<Struct128> list_ = @class.list_1;
		Struct128 @struct = list_[list_.Count - 1];
		for (int i = 1; i <= 2; i++)
		{
			if (!P_1.bool_0)
			{
				break;
			}
			double d = @struct.@double + P_1.double_2 * (double)i;
			double d2 = @struct.double_1 + P_1.double_4 * (double)i;
			if ((P_0.method_1125((int)Math.Floor(d), value, (int)Math.Floor(d2)) & Enum48.enum48_3) == 0)
			{
				return false;
			}
		}
		return true;
	}

	internal static Struct128 smethod_1714(List<Struct128> P_0, int P_1)
	{
		return P_0[Math.Clamp(P_1, 0, P_0.Count - 1)];
	}

	internal static bool smethod_1715(Class338 P_0, Struct127 P_1, List<Struct128> P_2, Struct125 P_3, Struct125 P_4, int P_5, bool P_6, HashSet<Struct125> P_7, out Struct126 P_8, bool P_9 = false)
	{
		P_8 = default(Struct126);
		int num = smethod_1698(P_4, P_3);
		if (num < 0)
		{
			return false;
		}
		if (((P_7.Contains(P_4) ? (Enum48.enum48_0 | Enum48.enum48_2 | Enum48.enum48_3) : P_0.method_1124(P_4)) & Enum48.enum48_2) == 0)
		{
			return false;
		}
		if ((P_0.method_1124(P_3) & Enum48.enum48_1) == 0 || P_7.Contains(P_3))
		{
			return false;
		}
		Struct128 @struct = smethod_1714(P_2, P_5);
		if ((!P_9 || !(@struct.double_0 >= (double)(P_3.method_1099() + 1) - 0.001)) && smethod_1716(P_3, @struct, P_1.double_5, P_1.double_6))
		{
			return false;
		}
		double num2 = @struct.@double;
		double num3 = @struct.double_0 + P_1.double_7;
		double num4 = @struct.double_1;
		(int Dx, int Dy, int Dz) tuple = array[num];
		int item = tuple.Dx;
		int item2 = tuple.Dy;
		int item3 = tuple.Dz;
		double num5 = ((item != 0) ? ((double)(P_4.method_1097() + ((item > 0) ? 1 : 0))) : Math.Clamp(num2, P_4.method_1097(), (double)P_4.method_1097() + 1.0));
		double num6 = ((item2 != 0) ? ((double)(P_4.method_1099() + ((item2 > 0) ? 1 : 0))) : Math.Clamp(num3, P_4.method_1099(), (double)P_4.method_1099() + 1.0));
		double num7 = ((item3 != 0) ? ((double)(P_4.method_1101() + ((item3 > 0) ? 1 : 0))) : Math.Clamp(num4, P_4.method_1101(), (double)P_4.method_1101() + 1.0));
		double num8 = Math.Sqrt((num5 - num2) * (num5 - num2) + (num6 - num3) * (num6 - num3) + (num7 - num4) * (num7 - num4));
		if (num8 > 4.5)
		{
			return false;
		}
		double num9 = ((item != 0) ? (num5 - (double)item * 0.01) : Math.Clamp(num2, (double)P_4.method_1097() + 0.2, (double)P_4.method_1097() + 0.8));
		double num10 = ((item2 != 0) ? (num6 - (double)item2 * 0.01) : Math.Clamp(num3, (double)P_4.method_1099() + 0.2, (double)P_4.method_1099() + 0.8));
		double num11 = ((item3 != 0) ? (num7 - (double)item3 * 0.01) : Math.Clamp(num4, (double)P_4.method_1101() + 0.2, (double)P_4.method_1101() + 0.8));
		if (P_6)
		{
			if ((num2 - num5) * (double)item + (num3 - num6) * (double)item2 + (num4 - num7) * (double)item3 <= 0.01)
			{
				return false;
			}
			if (!smethod_1717(P_0, num2, num3, num4, num9, num10, num11, P_4, P_3))
			{
				return false;
			}
		}
		P_8 = new Struct126(P_3, P_4, num, P_5, num9, num10, num11, num8);
		return true;
	}

	internal static bool smethod_1716(Struct125 P_0, Struct128 P_1, double P_2, double P_3)
	{
		double num = 0.05;
		bool flag = !P_1.@bool && P_1.double_3 < 0.0;
		double num2 = P_1.double_0 - (flag ? num : 0.0);
		if (P_1.double_0 >= (double)(P_0.method_1099() + 1) - 1E-06 && !flag)
		{
			return false;
		}
		if (!(num2 < (double)(P_0.method_1099() + 1) - 1E-06) || !(P_1.double_0 + P_3 > (double)P_0.method_1099()))
		{
			return false;
		}
		if (P_1.@double - P_2 - num < (double)(P_0.method_1097() + 1) && P_1.@double + P_2 + num > (double)P_0.method_1097() && P_1.double_1 - P_2 - num < (double)(P_0.method_1101() + 1))
		{
			return P_1.double_1 + P_2 + num > (double)P_0.method_1101();
		}
		return false;
	}

	internal static bool smethod_1717(Class338 P_0, double P_1, double P_2, double P_3, double P_4, double P_5, double P_6, Struct125 P_7, Struct125 P_8)
	{
		double num = P_4 - P_1;
		double num2 = P_5 - P_2;
		double num3 = P_6 - P_3;
		double num4 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		int num5 = (int)(num4 / 0.1);
		for (int i = 1; i < num5; i++)
		{
			double num6 = (double)i * 0.1 / num4;
			Struct125 @struct = new Struct125((int)Math.Floor(P_1 + num * num6), (int)Math.Floor(P_2 + num2 * num6), (int)Math.Floor(P_3 + num3 * num6));
			if (@struct == P_7)
			{
				return true;
			}
			if (!(@struct == P_8))
			{
				Enum48 @enum = P_0.method_1124(@struct);
				if ((@enum & Enum48.enum48_0) != Enum48.enum48 && (@enum & Enum48.enum48_3) != Enum48.enum48)
				{
					return false;
				}
			}
		}
		return true;
	}

	internal static List<Struct126>? smethod_1718(Class338 P_0, Struct127 P_1, List<Struct128> P_2, List<(Struct125 Target, Struct125 Support)> chain, int P_4, bool P_5)
	{
		int num = ((!P_1.bool_5) ? 1 : 2);
		List<Struct126> list = new List<Struct126>();
		HashSet<Struct125> hashSet = new HashSet<Struct125>();
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < chain.Count; i++)
		{
			int num4 = P_4 - (chain.Count - 1 - i) / num;
			bool flag = false;
			for (int j = num2; j <= num4; j++)
			{
				if ((i != 0 || j != 0 || smethod_1719(P_1, chain[0].Support)) && smethod_1715(P_0, P_1, P_2, chain[i].Target, chain[i].Support, j, P_5, hashSet, out var item, j == 0))
				{
					list.Add(item);
					hashSet.Add(chain[i].Target);
					num3 = ((j != num2) ? 1 : (num3 + 1));
					num2 = j;
					if (num3 >= num)
					{
						num2 = j + 1;
						num3 = 0;
					}
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return null;
			}
		}
		return list;
	}

	internal static bool smethod_1719(Struct127 P_0, Struct125 P_1)
	{
		if (!P_0.bool_5)
		{
			(float, float)? nullable_1_ = P_0.nullable_1_0;
			if (nullable_1_.HasValue)
			{
				(float, float) valueOrDefault = nullable_1_.GetValueOrDefault();
				return smethod_1728(P_0.@double, P_0.double_0 + P_0.double_7, P_0.double_1, valueOrDefault.Item1, valueOrDefault.Item2, P_1, 0.15, 6.5);
			}
			return false;
		}
		return true;
	}

	internal static double smethod_1720(double P_0, List<Struct126> P_1)
	{
		double num = 0.0;
		foreach (Struct126 item in P_1)
		{
			num += item.method_1120();
		}
		return P_0 + 1.5 * (double)(P_1.Count - 1) + 0.01 * num + 0.02 * (double)P_1[0].method_1112();
	}

	internal static int smethod_1721(List<Struct128> P_0, double P_1, out Struct128 P_2)
	{
		P_2 = default(Struct128);
		for (int i = 1; i < P_0.Count; i++)
		{
			if (P_0[i - 1].double_0 >= P_1 - 0.001 && P_0[i].double_0 < P_1 - 0.001)
			{
				Struct128 @struct = P_0[i - 1];
				Struct128 struct2 = P_0[i];
				double num = ((Math.Abs(@struct.double_0 - struct2.double_0) < 1E-09) ? 0.0 : Math.Clamp((@struct.double_0 - P_1) / (@struct.double_0 - struct2.double_0), 0.0, 1.0));
				P_2 = default!;
				P_2.@double = @struct.@double + (struct2.@double - @struct.@double) * num;
				P_2.double_1 = @struct.double_1 + (struct2.double_1 - @struct.double_1) * num;
				return i;
			}
		}
		return -1;
	}

	internal static List<(int X, int Z, double Share)> smethod_1722(double P_0, double P_1, double P_2, bool P_3)
	{
		List<(int, int, double)> list = new List<(int, int, double)>(smethod_1700(P_0, P_1, P_2));
		list.Sort(((int X, int Z, double Share) a, (int X, int Z, double Share) b) => b.Share.CompareTo(a.Share));
		if (P_3)
		{
			return list;
		}
		List<(int, int, double)> list2 = new List<(int, int, double)>();
		for (int num = 0; num < list.Count; num++)
		{
			if (num == 0 || list[num].Item3 >= 0.25)
			{
				list2.Add(list[num]);
			}
		}
		return list2;
	}

	internal static Class342? smethod_1723(Class338 P_0, Struct127 P_1, Class341 P_2, bool P_3, bool P_4)
	{
		if (!P_1.nullable_1.HasValue)
		{
			return null;
		}
		int value = P_1.nullable_1.Value;
		Struct128 @struct;
		int num = smethod_1721(P_2.list_1, value + 1, out @struct);
		if (num < 1)
		{
			return null;
		}
		int num2 = num - 1;
		P_0.method_1127((int)Math.Floor(@struct.@double) - 3, value - 1, (int)Math.Floor(@struct.double_1) - 3, (int)Math.Floor(@struct.@double) + 3, value, (int)Math.Floor(@struct.double_1) + 3);
		Class342 @class = null;
		foreach (var item7 in smethod_1722(@struct.@double, @struct.double_1, P_1.double_5, P_4))
		{
			int item = item7.X;
			int item2 = item7.Z;
			double item3 = item7.Share;
			Struct125 struct2 = new Struct125(item, value, item2);
			if ((P_0.method_1124(struct2) & Enum48.enum48_1) == 0)
			{
				continue;
			}
			Dictionary<Struct125, Struct125> dictionary = new Dictionary<Struct125, Struct125> { [struct2] = struct2 };
			Dictionary<Struct125, int> dictionary2 = new Dictionary<Struct125, int> { [struct2] = 1 };
			Queue<Struct125> queue = new Queue<Struct125>();
			queue.Enqueue(struct2);
			int num3 = 0;
			while (queue.Count > 0 && num3 < 12)
			{
				Struct125 struct3 = queue.Dequeue();
				foreach (Struct125 item8 in smethod_1724(P_0, struct3))
				{
					List<(Struct125, Struct125)> list = new List<(Struct125, Struct125)>();
					Struct125 item4 = item8;
					Struct125 struct4 = struct3;
					while (true)
					{
						list.Add((struct4, item4));
						if (struct4 == struct2)
						{
							break;
						}
						item4 = struct4;
						struct4 = dictionary[struct4];
					}
					num3++;
					List<Struct126> list2 = smethod_1718(P_0, P_1, P_2.list_1, list, num2, P_3);
					if (list2 != null)
					{
						double num4 = smethod_1720(-0.75 * item3, list2);
						if (@class == null || num4 < @class.@double)
						{
							@class = new Class342
							{
								enum15 = Enum15.enum15,
								@int = value,
								int_0 = num2,
								list_1 = list2,
								@double = num4
							};
						}
					}
				}
				if (dictionary2[struct3] >= 8)
				{
					continue;
				}
				(int, int)[] array = array_0;
				for (int i = 0; i < array.Length; i++)
				{
					(int, int) tuple = array[i];
					int item5 = tuple.Item1;
					int item6 = tuple.Item2;
					Struct125 struct5 = struct3.method_1103(item5, 0, item6);
					if (!dictionary.ContainsKey(struct5) && Math.Abs(struct5.method_1097() - item) <= 7 && Math.Abs(struct5.method_1101() - item2) <= 7 && (P_0.method_1124(struct5) & Enum48.enum48_1) != Enum48.enum48)
					{
						dictionary[struct5] = struct3;
						dictionary2[struct5] = dictionary2[struct3] + 1;
						queue.Enqueue(struct5);
					}
				}
			}
		}
		return @class;
	}

	internal static IEnumerable<Struct125> smethod_1724(Class338 P_0, Struct125 P_1)
	{
		(int Dx, int Dy, int Dz)[] array = Class340.array;
		for (int i = 0; i < array.Length; i++)
		{
			(int Dx, int Dy, int Dz) tuple = array[i];
			int item = tuple.Dx;
			int item2 = tuple.Dy;
			int item3 = tuple.Dz;
			Struct125 @struct = P_1.method_1103(item, item2, item3);
			if ((P_0.method_1124(@struct) & Enum48.enum48_2) != Enum48.enum48)
			{
				yield return @struct;
			}
		}
	}

	internal static Class342? smethod_1725(Class338 P_0, Struct127 P_1, Class341 P_2, bool P_3)
	{
		double num = double.NegativeInfinity;
		double num2 = double.PositiveInfinity;
		foreach (Struct128 item in P_2.list_1)
		{
			num = Math.Max(num, item.double_0);
			num2 = Math.Min(num2, item.double_0);
		}
		int num3 = (int)Math.Floor(num - 1E-09) - 1;
		if ((P_2.enum16 == Enum16.enum16_2 || P_2.enum16 == Enum16.enum16_3 || smethod_1706(P_2, P_1, Math.Max(P_2.@double, P_1.double_8))) && P_1.nullable_1.HasValue)
		{
			num3 = Math.Min(num3, P_1.nullable_1.Value);
		}
		int val = ((P_2.enum16 == Enum16.enum16_0) ? P_2.@int : ((int)Math.Floor(num2)));
		val = Math.Max(val, num3 - 24);
		Class342 @class = null;
		int num4 = num3;
		while (num4 >= val && (@class == null || !((double)(num3 - num4) - 0.75 >= @class.@double)))
		{
			Struct128 @struct;
			int num5 = smethod_1721(P_2.list_1, num4 + 1, out @struct);
			if (num5 >= 1)
			{
				int num6 = num5 - 1;
				int num7 = (int)Math.Floor(@struct.@double);
				int num8 = (int)Math.Floor(@struct.double_1);
				P_0.method_1127(num7 - 2, num4 - 1, num8 - 2, num7 + 2, num4 + 1, num8 + 2);
				foreach (var (num9, num10, num11) in smethod_1700(@struct.@double, @struct.double_1, P_1.double_5))
				{
					if (num11 < 0.25)
					{
						continue;
					}
					Struct125 struct2 = new Struct125(num9, num4, num10);
					if ((P_0.method_1124(struct2) & Enum48.enum48_1) == 0)
					{
						continue;
					}
					double num12 = (double)(num3 - num4) - 0.75 * num11;
					if (@class != null && num12 >= @class.@double)
					{
						continue;
					}
					int num13 = int.MaxValue;
					foreach (List<(Struct125, Struct125)> item2 in smethod_1726(P_0, struct2))
					{
						if (item2.Count > num13)
						{
							break;
						}
						List<Struct126> list = smethod_1718(P_0, P_1, P_2.list_1, item2, num6, P_3);
						if (list != null)
						{
							num13 = item2.Count;
							double num14 = smethod_1720(num12, list);
							if (@class == null || num14 < @class.@double)
							{
								@class = new Class342
								{
									enum15 = Enum15.enum15_0,
									@int = num4,
									int_0 = num6,
									list_1 = list,
									@double = num14
								};
							}
						}
					}
				}
			}
			num4--;
		}
		return @class;
	}

	internal static IEnumerable<List<(Struct125 Target, Struct125 Support)>> smethod_1726(Class338 P_0, Struct125 P_1)
	{
		foreach (Struct125 item10 in smethod_1724(P_0, P_1))
		{
			yield return new List<(Struct125, Struct125)> { (P_1, item10) };
		}
		(int Dx, int Dy, int Dz)[] array = Class340.array;
		for (int i = 0; i < array.Length; i++)
		{
			(int Dx, int Dy, int Dz) tuple = array[i];
			int item = tuple.Dx;
			int item2 = tuple.Dy;
			int item3 = tuple.Dz;
			Struct125 @struct = P_1.method_1103(item, item2, item3);
			if ((P_0.method_1124(@struct) & Enum48.enum48_1) == 0)
			{
				continue;
			}
			foreach (Struct125 item11 in smethod_1724(P_0, @struct))
			{
				yield return new List<(Struct125, Struct125)>
				{
					(@struct, item11),
					(P_1, @struct)
				};
			}
		}
		array = Class340.array;
		for (int i = 0; i < array.Length; i++)
		{
			(int Dx, int Dy, int Dz) tuple2 = array[i];
			int item4 = tuple2.Dx;
			int item5 = tuple2.Dy;
			int item6 = tuple2.Dz;
			Struct125 @struct = P_1.method_1103(item4, item5, item6);
			if ((P_0.method_1124(@struct) & Enum48.enum48_1) == 0)
			{
				continue;
			}
			(int Dx, int Dy, int Dz)[] array2 = Class340.array;
			for (int j = 0; j < array2.Length; j++)
			{
				(int Dx, int Dy, int Dz) tuple3 = array2[j];
				int item7 = tuple3.Dx;
				int item8 = tuple3.Dy;
				int item9 = tuple3.Dz;
				Struct125 struct2 = @struct.method_1103(item7, item8, item9);
				if (struct2 == P_1 || (P_0.method_1124(struct2) & Enum48.enum48_1) == 0)
				{
					continue;
				}
				foreach (Struct125 item12 in smethod_1724(P_0, struct2))
				{
					yield return new List<(Struct125, Struct125)>
					{
						(struct2, item12),
						(@struct, struct2),
						(P_1, @struct)
					};
				}
			}
		}
	}

	public static (double X, double Y, double Z) smethod_1727(float P_0, float P_1)
	{
		double num = (double)P_0 * (Math.PI / 180.0);
		double num2 = (double)P_1 * (Math.PI / 180.0);
		return (X: (0.0 - Math.Sin(num2)) * Math.Cos(num), Y: 0.0 - Math.Sin(num), Z: Math.Cos(num2) * Math.Cos(num));
	}

	public static bool smethod_1728(double P_0, double P_1, double P_2, float P_3, float P_4, Struct125 P_5, double P_6, double P_7)
	{
		(double X, double Y, double Z) tuple = smethod_1727(P_3, P_4);
		double item = tuple.X;
		double item2 = tuple.Y;
		double item3 = tuple.Z;
		double num = 0.0;
		double num2 = P_7;
		if (!smethod_1729(P_0, item, (double)P_5.method_1097() - P_6, (double)(P_5.method_1097() + 1) + P_6, ref num, ref num2))
		{
			return false;
		}
		if (!smethod_1729(P_1, item2, (double)P_5.method_1099() - P_6, (double)(P_5.method_1099() + 1) + P_6, ref num, ref num2))
		{
			return false;
		}
		if (!smethod_1729(P_2, item3, (double)P_5.method_1101() - P_6, (double)(P_5.method_1101() + 1) + P_6, ref num, ref num2))
		{
			return false;
		}
		return true;
	}

	internal static bool smethod_1729(double P_0, double P_1, double P_2, double P_3, ref double P_4, ref double P_5)
	{
		if (Math.Abs(P_1) < 1E-12)
		{
			if (P_0 >= P_2)
			{
				return P_0 <= P_3;
			}
			return false;
		}
		double num = (P_2 - P_0) / P_1;
		double num2 = (P_3 - P_0) / P_1;
		if (num > num2)
		{
			double num3 = num2;
			num2 = default!;
			num = num3;
		}
		P_4 = Math.Max(P_4, num);
		P_5 = Math.Min(P_5, num2);
		return P_4 <= P_5;
	}

	public static (float Pitch, float Yaw) smethod_1730(double P_0, double P_1, double P_2, double P_3, double P_4, double P_5)
	{
		double num = P_3 - P_0;
		double y = P_4 - P_1;
		double num2 = P_5 - P_2;
		return new ValueTuple<float, float>(item2: (float)(Math.Atan2(0.0 - num, num2) * (180.0 / Math.PI)), item1: Math.Clamp((float)((0.0 - Math.Atan2(y, Math.Sqrt(num * num + num2 * num2))) * (180.0 / Math.PI)), -89.9f, 89.9f));
	}

	internal static float smethod_1731(double P_0)
	{
		P_0 %= 360.0;
		if (P_0 >= 180.0)
		{
			P_0 -= 360.0;
		}
		if (P_0 < -180.0)
		{
			P_0 += 360.0;
		}
		return (float)P_0;
	}

	internal static (float Lo, float Hi)? smethod_1732(Func<float, bool> meets)
	{
		float? num = null;
		for (float num2 = -30f; num2 <= 89.9f; num2 += 0.5f)
		{
			bool flag = meets(num2);
			if (flag && !num.HasValue)
			{
				num = num2;
			}
			else if (!flag && num.HasValue)
			{
				return (num.Value, num2 - 0.5f);
			}
		}
		if (num.HasValue)
		{
			return (num.Value, 89.5f);
		}
		return null;
	}

	internal static float smethod_1733((float Lo, float Hi) run, double P_1)
	{
		if (run.Hi - run.Lo <= 4f)
		{
			return (run.Lo + run.Hi) / 2f;
		}
		return Math.Clamp((float)((double)run.Lo + (double)(run.Hi - run.Lo) * P_1), run.Lo + 2f, run.Hi - 2f);
	}

	public static Struct130 smethod_1734(Struct130? P_0, float P_1, List<Struct128> P_2, double P_3, Struct126 P_4, Struct131 P_5)
	{
		Class344 @class = new Class344();
		@class.list_1 = P_2;
		@class.@double = P_3;
		(double, double, double) tuple = @class.method_1139(0);
		@class.valueTuple_3 = @class.method_1139(1);
		@class.valueTuple_3_0 = @class.method_1139(2);
		@class.valueTuple_3_1 = @class.method_1139(4);
		@class.struct125 = P_4.method_1108();
		if (P_0.HasValue)
		{
			Struct130 valueOrDefault = P_0.GetValueOrDefault();
			if (!valueOrDefault.method_1134())
			{
				Class344 class344 = default!;
				float @float = smethod_1731(P_1 + valueOrDefault.method_1130());
				if (class344.method_1140(class344.valueTuple_3, valueOrDefault.method_1132(), @float, 0.1) && class344.method_1140(class344.valueTuple_3_0, valueOrDefault.method_1132(), @float, 0.1))
				{
					return valueOrDefault;
				}
				(float, float)? tuple2 = smethod_1732((float num15) => class344.method_1140(class344.valueTuple_3, num15, @float, 0.1) && class344.method_1140(class344.valueTuple_3_0, num15, @float, 0.1));
				if (tuple2.HasValue)
				{
					(float, float) valueOrDefault2 = tuple2.GetValueOrDefault();
					float num = Math.Clamp(valueOrDefault.method_1132(), Math.Min(valueOrDefault2.Item1 + 2f, (valueOrDefault2.Item1 + valueOrDefault2.Item2) / 2f), Math.Max(valueOrDefault2.Item2 - 2f, (valueOrDefault2.Item1 + valueOrDefault2.Item2) / 2f));
					Struct130 result = valueOrDefault;
					result.method_1133(num);
					return result;
				}
			}
		}
		double num2 = P_4.method_1114() - tuple.Item1;
		double num3 = P_4.method_1118() - tuple.Item3;
		Struct128 @struct = smethod_1714(@class.list_1, 0);
		double num4 = Math.Sqrt(@struct.double_2 * @struct.double_2 + @struct.double_4 * @struct.double_4);
		double num5 = ((!(num2 * num2 + num3 * num3 < 0.36)) ? ((double)smethod_1731(smethod_1730(tuple.Item1, tuple.Item2, tuple.Item3, P_4.method_1114(), P_4.method_1116(), P_4.method_1118()).Yaw - P_1)) : ((double)((num4 > 0.01) ? smethod_1731(Math.Atan2(@struct.double_2, 0.0 - @struct.double_4) * 180.0 / Math.PI - (double)P_1) : 0f)));
		int num6 = (int)Math.Round(num5 / 45.0);
		double num7 = num5 - (double)num6 * 45.0;
		double num8 = ((num7 >= 0.0) ? 1 : (-1));
		double num9 = Math.Clamp(Math.Abs(num7), 0.05, 2.0) + P_5.@double;
		int[] array = new int[8] { 0, 1, -1, 2, -2, 3, -3, 4 };
		for (int num10 = 0; num10 < 2; num10++)
		{
			int[] array2 = array;
			foreach (int num12 in array2)
			{
				Class344 class345 = default!;
				float num13 = smethod_1731((double)(num6 + num12) * 45.0 + num8 * num9);
				float float2 = smethod_1731(P_1 + num13);
				(float, float)? tuple3 = ((num10 == 0) ? smethod_1732((float num15) => class345.method_1140(class345.valueTuple_3, num15, float2, 0.1) && class345.method_1140(class345.valueTuple_3_1, num15, float2, 0.1)) : smethod_1732((float num15) => class345.method_1140(class345.valueTuple_3, num15, float2, 0.1)));
				if (tuple3.HasValue)
				{
					(float, float) valueOrDefault3 = tuple3.GetValueOrDefault();
					return new Struct130(num13, smethod_1733(valueOrDefault3, P_5.double_0), false);
				}
			}
		}
		if (P_0.HasValue)
		{
			Struct130 valueOrDefault4 = P_0.GetValueOrDefault();
			if (valueOrDefault4.method_1134() && @class.method_1140(@class.valueTuple_3, valueOrDefault4.method_1132(), smethod_1731(P_1 + valueOrDefault4.method_1130()), 0.1))
			{
				return valueOrDefault4;
			}
		}
		(float Pitch, float Yaw) tuple4 = smethod_1730(@class.valueTuple_3.X, @class.valueTuple_3.Y, @class.valueTuple_3.Z, P_4.method_1114(), P_4.method_1116(), P_4.method_1118());
		var (num14, _) = tuple4;
		return new Struct130(smethod_1731(tuple4.Yaw - P_1), num14, true);
	}

	public static (double X, double Y, double Z) smethod_1735(Struct126 P_0, double P_1, double P_2, double P_3, float P_4, float P_5, Struct131 P_6)
	{
		(int Dx, int Dy, int Dz) tuple = array[P_0.method_1110()];
		int item = tuple.Dx;
		int item2 = tuple.Dy;
		int item3 = tuple.Dz;
		Struct125 @struct = P_0.method_1108();
		double num = @struct.method_1097() + ((item > 0) ? 1 : 0);
		double num2 = @struct.method_1099() + ((item2 > 0) ? 1 : 0);
		double num3 = @struct.method_1101() + ((item3 > 0) ? 1 : 0);
		var (num4, num5, num6) = smethod_1727(P_4, P_5);
		if (Math.Abs(num4 * (double)item + num5 * (double)item2 + num6 * (double)item3) > 1E-06)
		{
			double num7 = ((item != 0) ? ((num - P_1) / num4) : ((item2 != 0) ? ((num2 - P_2) / num5) : ((num3 - P_3) / num6)));
			if (num7 > 0.0 && num7 < 6.5)
			{
				double num8 = P_1 + num4 * num7;
				double num9 = P_2 + num5 * num7;
				double num10 = P_3 + num6 * num7;
				if ((item != 0 || (num8 >= (double)@struct.method_1097() && num8 <= (double)(@struct.method_1097() + 1))) && (item2 != 0 || (num9 >= (double)@struct.method_1099() && num9 <= (double)(@struct.method_1099() + 1))) && (item3 != 0 || (num10 >= (double)@struct.method_1101() && num10 <= (double)(@struct.method_1101() + 1))))
				{
					return (X: (item != 0) ? (num - (double)item * 0.01) : Math.Clamp(num8, (double)@struct.method_1097() + 0.04, (double)@struct.method_1097() + 0.96), Y: (item2 != 0) ? (num2 - (double)item2 * 0.01) : Math.Clamp(num9, (double)@struct.method_1099() + 0.04, (double)@struct.method_1099() + 0.96), Z: (item3 != 0) ? (num3 - (double)item3 * 0.01) : Math.Clamp(num10, (double)@struct.method_1101() + 0.04, (double)@struct.method_1101() + 0.96));
				}
			}
		}
		double num11 = P_6.double_1;
		double num12 = P_6.double_2;
		double item4 = ((item != 0) ? P_0.method_1114() : Math.Clamp(P_0.method_1114() + num11, (double)@struct.method_1097() + 0.15, (double)@struct.method_1097() + 0.85));
		double item5 = ((item2 != 0) ? P_0.method_1116() : Math.Clamp(P_0.method_1116() + ((item != 0) ? num11 : num12), (double)@struct.method_1099() + 0.15, (double)@struct.method_1099() + 0.85));
		double item6 = ((item3 != 0) ? P_0.method_1118() : Math.Clamp(P_0.method_1118() + num12, (double)@struct.method_1101() + 0.15, (double)@struct.method_1101() + 0.85));
		return (X: item4, Y: item5, Z: item6);
	}

	[CompilerGenerated]
	internal static bool smethod_1736(Class341 P_0, bool P_1, ref Struct132 P_2)
	{
		switch (P_0.enum16)
		{
		case Enum16.enum16_4:
			return true;
		case Enum16.enum16_1:
			if (P_1)
			{
				return smethod_1737(P_0, ref P_2);
			}
			return true;
		case Enum16.enum16:
			if (P_2.@bool)
			{
				return P_0.double_0 >= 0.1;
			}
			return true;
		case Enum16.enum16_0:
			if (smethod_1706(P_0, P_2.struct127, Math.Max(P_2.@double, P_0.@double)) || !P_0.@bool)
			{
				return false;
			}
			if (!P_2.@bool && Math.Max(P_2.@double, P_0.@double) - (double)P_0.@int >= 5.0)
			{
				return false;
			}
			if (P_1)
			{
				return smethod_1737(P_0, ref P_2);
			}
			return true;
		default:
			return false;
		}
	}

	[CompilerGenerated]
	internal static bool smethod_1737(Class341 P_0, ref Struct132 P_1)
	{
		if (P_1.@bool && !P_1.struct127.bool_1)
		{
			return false;
		}
		if (P_1.double_0 < 0.001)
		{
			return true;
		}
		List<Struct128> list_ = P_0.list_1;
		Struct128 @struct = list_[list_.Count - 1];
		return ((@struct.@double - P_1.struct127.@double) * P_1.struct127.double_2 + (@struct.double_1 - P_1.struct127.double_1) * P_1.struct127.double_4) / P_1.double_0 >= 1.0;
	}

	[CompilerGenerated]
	internal static Class342? smethod_1738(Struct127 P_0, out bool P_1, ref Struct133 P_2)
	{
		P_1 = false;
		Struct134 @struct = default(Struct134);
		@struct.class342 = null;
		if (P_2.class339.enum14 == Enum14.enum14_0)
		{
			smethod_1739(smethod_1723(P_2.class338, P_0, P_2.class341, true, false), ref @struct);
			if (@struct.class342 == null)
			{
				smethod_1739(smethod_1725(P_2.class338, P_0, P_2.class341, true), ref @struct);
			}
			if (@struct.class342 == null)
			{
				smethod_1739(smethod_1723(P_2.class338, P_0, P_2.class341, true, true), ref @struct);
			}
			if (@struct.class342 == null && P_0.bool_5)
			{
				smethod_1739(smethod_1723(P_2.class338, P_0, P_2.class341, false, true), ref @struct);
				if (@struct.class342 == null && P_0.bool_6)
				{
					smethod_1739(smethod_1725(P_2.class338, P_0, P_2.class341, false), ref @struct);
				}
				P_1 = @struct.class342 != null;
			}
		}
		else
		{
			smethod_1739(smethod_1725(P_2.class338, P_0, P_2.class341, true), ref @struct);
		}
		return @struct.class342;
	}

	[CompilerGenerated]
	internal static void smethod_1739(Class342? P_0, ref Struct134 P_1)
	{
		if (P_0 != null && (P_1.class342 == null || P_0.@double < P_1.class342.@double))
		{
			P_1.class342 = P_0;
		}
	}
}
