using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns2;

internal static class Class712
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class713
	{
		public static readonly Class713 class713 = new Class713();

		public static Func<Struct325, (Enum29 Bone, bool IsPos)> func_2;

		public static Func<Struct325[], IEnumerable<(Enum29 Bone, bool IsPos)>> func_2_0;

		public static Func<float, Struct325[]> func_2_1;

		public static Func<float, Struct325[]> func_2_2;

		public static Func<float, Struct325[]> func_2_3;

		public static Func<float, Struct325[]> func_2_4;

		public static Func<float, Struct325[]> func_2_5;

		public static Func<float, Struct325[]> func_2_6;

		public static Func<float, Struct325[]> func_2_7;

		public static Func<float, Struct325[]> func_2_8;

		public static Func<float, Struct325[]> func_2_9;

		public static Func<float, Struct325[]> func_2_10;

		public static Func<float, Struct325[]> func_2_11;

		public static Func<float, Struct325[]> func_2_12;

		public static Func<float, Struct325[]> func_2_13;

		public static Func<float, Struct325[]> func_2_14;

		public static Func<float, Struct325[]> func_2_15;

		public static Func<float, Struct325[]> func_2_16;

		public static Func<float, Struct325[]> func_2_17;

		public static Func<float, Struct325[]> func_2_18;

		internal (Enum30 Page, string Name) method_1848(Class710 P_0)
		{
			return (Page: P_0.method_1841(), Name: P_0.method_1831());
		}

		internal bool method_1849(IGrouping<(Enum30 Page, string Name), Class710> g)
		{
			return g.Count() > 1;
		}

		internal (MethodInfo Method, Class711 Attr) method_1850(MethodInfo P_0)
		{
			return (Method: P_0, Attr: P_0.GetCustomAttribute<Class711>());
		}

		internal bool method_1851((MethodInfo Method, Class711 Attr) x)
		{
			return x.Attr != null;
		}

		internal Enum30 method_1852((MethodInfo Method, Class711 Attr) x)
		{
			return x.Attr.method_1846();
		}

		internal int method_1853((MethodInfo Method, Class711 Attr) x)
		{
			return x.Attr.method_1847();
		}

		internal Class710 method_1854((MethodInfo Method, Class711 Attr) x)
		{
			Class710 @class = ((Class710)x.Method.Invoke(null, null)).method_1844();
			@class.method_1842(x.Attr.method_1846());
			return @class;
		}

		internal Class710[] method_1855(Enum30 P_0)
		{
			Class717 @class = new Class717
			{
				enum30 = P_0
			};
			return array.Where(@class.method_1880).ToArray();
		}

		internal IEnumerable<(Enum29 Bone, bool IsPos)> method_1856(Struct325[] P_0)
		{
			return P_0.Select((Struct325 @struct) => (Bone: @struct.method_1823(), IsPos: @struct.method_1825()));
		}

		internal (Enum29 Bone, bool IsPos) method_1857(Struct325 P_0)
		{
			return (Bone: P_0.method_1823(), IsPos: P_0.method_1825());
		}

		internal Struct325[] method_1858(float P_0)
		{
			float num = MathF.Sin(P_0 * (MathF.PI * 2f) * 2f);
			float num2 = MathF.Sin(P_0 * (MathF.PI * 2f));
			return new Struct325[6]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-90f - 70f * num, 0f, 25f + 10f * num)),
				smethod_3412(Enum29.enum29_2, new Vector3(-90f + 70f * num, 0f, -25f + 10f * num)),
				smethod_3412(Enum29.enum29_0, new Vector3(0f, 12f * num2, 6f * num2)),
				smethod_3412(Enum29.enum29, new Vector3(10f * MathF.Abs(num), -10f * num2, 0f)),
				smethod_3412(Enum29.enum29_3, new Vector3(-25f * MathF.Max(0f, num), 0f, 0f)),
				smethod_3412(Enum29.enum29_4, new Vector3(-25f * MathF.Max(0f, 0f - num), 0f, 0f))
			};
		}

		internal Struct325[] method_1859(float P_0)
		{
			return new Struct325[2]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-140f, 0f, -35f)),
				smethod_3412(Enum29.enum29, new Vector3(25f, 0f, 0f))
			};
		}

		internal Struct325[] method_1860(float P_0)
		{
			float num = MathF.Sin(P_0 * (MathF.PI * 2f) * 2f);
			return new Struct325[3]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-10f, 0f, 35f * num)),
				smethod_3412(Enum29.enum29_2, new Vector3(-10f, 0f, 35f * num)),
				smethod_3412(Enum29.enum29_0, new Vector3(0f, -15f * num, 0f))
			};
		}

		internal Struct325[] method_1861(float P_0)
		{
			return new Struct325[3]
			{
				smethod_3412(Enum29.enum29, new Vector3(-5f + 40f * MathF.Abs(MathF.Sin(P_0 * 8f)), 0f, 0f)),
				smethod_3412(Enum29.enum29_1, new Vector3(-20f, 0f, 15f)),
				smethod_3412(Enum29.enum29_2, new Vector3(-20f, 0f, -15f))
			};
		}

		internal Struct325[] method_1862(float P_0)
		{
			return new Struct325[3]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-10f, 0f, 35f)),
				smethod_3412(Enum29.enum29_2, new Vector3(-10f, 0f, -35f)),
				smethod_3412(Enum29.enum29, new Vector3(0f, 0f, 12f))
			};
		}

		internal Struct325[] method_1863(float P_0)
		{
			return new Struct325[2]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-90f, 0f, 2f * MathF.Sin(P_0 * 3f))),
				smethod_3412(Enum29.enum29_2, new Vector3(-90f, 0f, -2f * MathF.Sin(P_0 * 3f)))
			};
		}

		internal Struct325[] method_1864(float P_0)
		{
			float num = MathF.Sin(MathF.Min(P_0 / 1.6f, 1f) * MathF.PI);
			float x = 20f * num * MathF.PI / 180f;
			Vector3 vector = new Vector3(0f, -12f * (1f - MathF.Cos(x)), -12f * MathF.Sin(x));
			return new Struct325[5]
			{
				smethod_3412(Enum29.enum29_0, new Vector3(20f * num, 0f, 0f)),
				smethod_3413(Enum29.enum29_0, vector),
				smethod_3412(Enum29.enum29, new Vector3(40f * num, 0f, 0f)),
				smethod_3412(Enum29.enum29_1, new Vector3(-15f * num, 0f, 0f)),
				smethod_3412(Enum29.enum29_2, new Vector3(-15f * num, 0f, 0f))
			};
		}

		internal Struct325[] method_1865(float P_0)
		{
			float num = 10f * MathF.Sin(P_0 * 10f);
			return new Struct325[3]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-170f + num, 0f, 15f)),
				smethod_3412(Enum29.enum29_2, new Vector3(-170f - num, 0f, -15f)),
				smethod_3412(Enum29.enum29, new Vector3(-15f, 0f, 0f))
			};
		}

		internal Struct325[] method_1866(float P_0)
		{
			float num = 0.5f + 0.5f * MathF.Sin(P_0 * (MathF.PI * 2f) * 4f);
			return new Struct325[2]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-70f, 0f, -58f + 38f * num)),
				smethod_3412(Enum29.enum29_2, new Vector3(-70f, 0f, 58f - 38f * num))
			};
		}

		internal Struct325[] method_1867(float P_0)
		{
			return new Struct325[1] { smethod_3412(Enum29.enum29_1, new Vector3(-90f, 0f, 0f)) };
		}

		internal Struct325[] method_1868(float P_0)
		{
			return new Struct325[1] { smethod_3412(Enum29.enum29_1, new Vector3(-130f, 0f, -40f)) };
		}

		internal Struct325[] method_1869(float P_0)
		{
			return new Struct325[1] { smethod_3412(Enum29.enum29_1, new Vector3(-160f, 0f, 20f + 20f * MathF.Sin(P_0 * 9f))) };
		}

		internal Struct325[] method_1870(float P_0)
		{
			return new Struct325[2]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-60f, 0f, -40f)),
				smethod_3412(Enum29.enum29_2, new Vector3(-60f, 0f, 40f))
			};
		}

		internal Struct325[] method_1871(float P_0)
		{
			return new Struct325[3]
			{
				smethod_3412(Enum29.enum29, new Vector3(35f, 30f, 0f)),
				smethod_3412(Enum29.enum29_1, new Vector3(-130f, 0f, 60f)),
				smethod_3412(Enum29.enum29_2, new Vector3(-95f, -50f, 0f))
			};
		}

		internal Struct325[] method_1872(float P_0)
		{
			float num = 6f * MathF.Sin(P_0 * 6f);
			return new Struct325[3]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 135f + num)),
				smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -135f - num)),
				smethod_3412(Enum29.enum29, new Vector3(-10f, 0f, 0f))
			};
		}

		internal Struct325[] method_1873(float P_0)
		{
			return new Struct325[7]
			{
				smethod_3412(Enum29.enum29_3, new Vector3(-90f, 10f, 0f)),
				smethod_3412(Enum29.enum29_4, new Vector3(-90f, -10f, 0f)),
				smethod_3412(Enum29.enum29_1, new Vector3(-30f, 0f, 5f)),
				smethod_3412(Enum29.enum29_2, new Vector3(-30f, 0f, -5f)),
				smethod_3413(Enum29.enum29_0, new Vector3(0f, -11f, 0f)),
				smethod_3413(Enum29.enum29_3, new Vector3(0f, -11f, 0f)),
				smethod_3413(Enum29.enum29_4, new Vector3(0f, -11f, 0f))
			};
		}

		internal Struct325[] method_1874(float P_0)
		{
			return new Struct325[3]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-120f, 0f, -45f)),
				smethod_3412(Enum29.enum29_2, new Vector3(-35f, 0f, 25f)),
				smethod_3412(Enum29.enum29, new Vector3(15f, 0f, 8f))
			};
		}

		internal Struct325[] method_1875(float P_0)
		{
			return new Struct325[2]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 90f)),
				smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -90f))
			};
		}
	}

	[CompilerGenerated]
	internal sealed class Class714
	{
		public (Enum29 Bone, bool IsPos)[] array;

		public float @float;

		public Vector3[][] array_0;

		public bool @bool;

		public bool bool_0;

		internal Vector3[] method_1876(Struct325[] P_0)
		{
			Class715 @class = new Class715
			{
				array = P_0
			};
			return array.Select(@class.method_1878).ToArray();
		}

		internal Struct325[] method_1877(float P_0)
		{
			float num = MathF.Max(0f, P_0) * @float / 60f;
			int num2 = (int)num % array_0.Length;
			int num3 = (num2 + 1) % array_0.Length;
			if (!@bool)
			{
				num2 = Math.Min((int)num, array_0.Length - 1);
				num3 = Math.Min(num2 + 1, array_0.Length - 1);
			}
			float num4 = num - MathF.Floor(num);
			if (bool_0)
			{
				num4 = MathF.Min(num4 / 0.2f, 1f);
			}
			num4 = num4 * num4 * (3f - 2f * num4);
			Struct325[] array = new Struct325[this.array.Length];
			for (int i = 0; i < this.array.Length; i++)
			{
				array[i] = new Struct325(this.array[i].Bone, this.array[i].IsPos, Vector3.Lerp(array_0[num2][i], array_0[num3][i], num4));
			}
			return array;
		}
	}

	[CompilerGenerated]
	internal sealed class Class715
	{
		public Struct325[] array;

		internal Vector3 method_1878((Enum29 Bone, bool IsPos) k)
		{
			Class716 @class = new Class716
			{
				valueTuple_2 = k
			};
			return array.FirstOrDefault(@class.method_1879).method_1827();
		}
	}

	[CompilerGenerated]
	internal sealed class Class716
	{
		public (Enum29 Bone, bool IsPos) valueTuple_2;

		internal bool method_1879(Struct325 P_0)
		{
			if (P_0.method_1823() == valueTuple_2.Bone)
			{
				return P_0.method_1825() == valueTuple_2.IsPos;
			}
			return false;
		}
	}

	[CompilerGenerated]
	internal sealed class Class717
	{
		public Enum30 enum30;

		internal bool method_1880(Class710 P_0)
		{
			return P_0.method_1841() == enum30;
		}
	}

	public const int @int = 6;

	public static readonly Class710[] array;

	public static readonly Enum30[] array_0;

	public static readonly Class710[][] array_1;

	internal const float @float = -1f;

	internal const float float_0 = 11f;

	public static string smethod_3409(this Enum29 P_0)
	{
		return P_0 switch
		{
			Enum29.enum29 => StringDecryptor.Decode_1390(), 
			Enum29.enum29_0 => StringDecryptor.Decode_1391(), 
			Enum29.enum29_1 => StringDecryptor.Decode_1727(), 
			Enum29.enum29_2 => StringDecryptor.Decode_1728(), 
			Enum29.enum29_3 => StringDecryptor.Decode_1729(), 
			Enum29.enum29_4 => StringDecryptor.Decode_1730(), 
			_ => throw new ArgumentOutOfRangeException(StringDecryptor.Decode_509()), 
		};
	}

	public static string smethod_3410(Enum30 P_0)
	{
		return P_0 switch
		{
			Enum30.enum30 => StringDecryptor.Decode_1731(), 
			Enum30.enum30_0 => StringDecryptor.Decode_1732(), 
			Enum30.enum30_1 => StringDecryptor.Decode_1733(), 
			Enum30.enum30_2 => StringDecryptor.Decode_1734(), 
			Enum30.enum30_3 => StringDecryptor.Decode_1735(), 
			_ => StringDecryptor.Decode_0(), 
		};
	}

	static Class712()
	{
		Class712.array = (from P_0 in typeof(Class712).GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			select (Method: P_0, Attr: P_0.GetCustomAttribute<Class711>()) into x
			where x.Attr != null
			orderby x.Attr.method_1846(), x.Attr.method_1847()
			select x).Select<(MethodInfo, Class711), Class710>(delegate((MethodInfo Method, Class711 Attr) x)
		{
			Class710 @class = ((Class710)x.Method.Invoke(null, null)).method_1844();
			@class.method_1842(x.Attr.method_1846());
			return @class;
		}).ToArray();
		array_0 = (Enum30[])Enum.GetValues(typeof(Enum30));
		array_1 = array_0.Select(delegate(Enum30 P_0)
		{
			Class717 @class = new Class717();
			@class.enum30 = P_0;
			return Class712.array.Where(@class.method_1880).ToArray();
		}).ToArray();
		Enum30[] array = array_0;
		foreach (Enum30 @enum in array)
		{
			_ = array_1[(int)@enum].Length;
			_ = 6;
		}
		foreach (IGrouping<(Enum30, string), Class710> item in from P_0 in Class712.array
			group P_0 by (Page: P_0.method_1841(), Name: P_0.method_1831()) into g
			where g.Count() > 1
			select g)
		{
			_ = item;
		}
	}

	internal static Class710 smethod_3411(string P_0, float P_1, Func<float, Struct325[]> P_2, Enum31 P_3 = Enum31.enum31, Enum32 P_4 = Enum32.enum32)
	{
		return new Class710(P_0, P_1, P_2, P_3, P_4);
	}

	internal static Struct325 smethod_3412(Enum29 P_0, Vector3 P_1)
	{
		return new Struct325(P_0, false, P_1);
	}

	internal static Struct325 smethod_3413(Enum29 P_0, Vector3 P_1)
	{
		return new Struct325(P_0, true, P_1);
	}

	internal static Struct325[] smethod_3414(params Struct325[] bones)
	{
		return bones;
	}

	internal static float smethod_3415(float P_0, int P_1)
	{
		return (float)P_1 * 60f / P_0;
	}

	internal static Func<float, Struct325[]> smethod_3416(float P_0, bool P_1, params Struct325[][] frames)
	{
		return smethod_3417(P_0, P_1, true, frames);
	}

	internal static Func<float, Struct325[]> smethod_3417(float P_0, bool P_1, bool P_2, params Struct325[][] frames)
	{
		(Enum29 Bone, bool IsPos)[] array = frames.SelectMany((Struct325[] source) => source.Select((Struct325 @struct) => (Bone: @struct.method_1823(), IsPos: @struct.method_1825()))).Distinct().ToArray();
		Vector3[][] array_0 = frames.Select(delegate(Struct325[] array2)
		{
			Class715 @class = new Class715();
			@class.array = array2;
			return array.Select(@class.method_1878).ToArray();
		}).ToArray();
		return delegate(float y)
		{
			float num = MathF.Max(0f, y) * P_0 / 60f;
			int num2 = (int)num % array_0.Length;
			int num3 = (num2 + 1) % array_0.Length;
			if (!P_2)
			{
				num2 = Math.Min((int)num, array_0.Length - 1);
				num3 = Math.Min(num2 + 1, array_0.Length - 1);
			}
			float num4 = num - MathF.Floor(num);
			if (P_1)
			{
				num4 = MathF.Min(num4 / 0.2f, 1f);
			}
			num4 = num4 * num4 * (3f - 2f * num4);
			Struct325[] array2 = new Struct325[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = new Struct325(array[i].Bone, array[i].IsPos, Vector3.Lerp(array_0[num2][i], array_0[num3][i], num4));
			}
			return array2;
		};
	}

	[Class711(Enum30.enum30_2, 2)]
	internal static Class710 smethod_3418()
	{
		return smethod_3411(StringDecryptor.Decode_1736(), 0f, smethod_3416(110f, false, smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-160f, 0f, 35f)), smethod_3412(Enum29.enum29_2, new Vector3(-10f, 0f, -10f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, 0f, 8f)), smethod_3412(Enum29.enum29, new Vector3(-10f, 15f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-20f, 0f, -25f)), smethod_3412(Enum29.enum29_2, new Vector3(-10f, 0f, -10f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, 0f, -8f)), smethod_3412(Enum29.enum29, new Vector3(15f, -10f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_2, new Vector3(-160f, 0f, -35f)), smethod_3412(Enum29.enum29_1, new Vector3(-10f, 0f, 10f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, 0f, -8f)), smethod_3412(Enum29.enum29, new Vector3(-10f, -15f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_2, new Vector3(-20f, 0f, 25f)), smethod_3412(Enum29.enum29_1, new Vector3(-10f, 0f, 10f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, 0f, 8f)), smethod_3412(Enum29.enum29, new Vector3(15f, 10f, 0f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_2, 4)]
	internal static Class710 smethod_3419()
	{
		return smethod_3411(StringDecryptor.Decode_1737(), 0f, smethod_3416(150f, false, smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-170f, 0f, 20f)), smethod_3412(Enum29.enum29_2, new Vector3(-170f, 0f, -20f)), smethod_3412(Enum29.enum29, new Vector3(-20f, 0f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-140f, 0f, 35f)), smethod_3412(Enum29.enum29_2, new Vector3(-140f, 0f, -35f)), smethod_3412(Enum29.enum29, new Vector3(10f, 0f, 0f)), smethod_3413(Enum29.enum29_0, new Vector3(0f, -1.5f, 0f)), smethod_3413(Enum29.enum29_3, new Vector3(0f, -1.5f, 0f)), smethod_3413(Enum29.enum29_4, new Vector3(0f, -1.5f, 0f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_2, 0)]
	internal static Class710 smethod_3420()
	{
		return smethod_3411(StringDecryptor.Decode_1738(), 0f, smethod_3416(120f, true, smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-90f, 0f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-90f, 0f, 0f)), smethod_3412(Enum29.enum29_2, new Vector3(-90f, 0f, 0f)), smethod_3412(Enum29.enum29, new Vector3(0f, -30f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 90f)), smethod_3412(Enum29.enum29_2, new Vector3(-90f, 0f, 0f)), smethod_3412(Enum29.enum29, new Vector3(0f, 30f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 90f)), smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -90f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, 20f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-180f, 0f, 0f)), smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -90f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, -20f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_2, new Vector3(-180f, 0f, 0f)), smethod_3412(Enum29.enum29, new Vector3(10f, 0f, 0f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_2, 1)]
	internal static Class710 smethod_3421()
	{
		return smethod_3411(StringDecryptor.Decode_1739(), 0f, smethod_3416(140f, false, smethod_3414(smethod_3412(Enum29.enum29_3, new Vector3(-45f, 0f, 0f)), smethod_3412(Enum29.enum29_4, new Vector3(20f, 0f, 0f)), smethod_3412(Enum29.enum29_1, new Vector3(35f, 0f, 0f)), smethod_3412(Enum29.enum29_2, new Vector3(-35f, 0f, 0f)), smethod_3412(Enum29.enum29, new Vector3(8f, 0f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_3, new Vector3(20f, 0f, 0f)), smethod_3412(Enum29.enum29_4, new Vector3(-45f, 0f, 0f)), smethod_3412(Enum29.enum29_1, new Vector3(-35f, 0f, 0f)), smethod_3412(Enum29.enum29_2, new Vector3(35f, 0f, 0f)), smethod_3412(Enum29.enum29, new Vector3(8f, 0f, 0f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_2, 5)]
	internal static Class710 smethod_3422()
	{
		return smethod_3411(StringDecryptor.Decode_463(), smethod_3415(100f, 4), smethod_3417(100f, false, false, smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-170f, 0f, 10f)), smethod_3412(Enum29.enum29, new Vector3(-15f, 0f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-170f, 0f, 10f)), smethod_3412(Enum29.enum29_2, new Vector3(-30f, 0f, -30f)), smethod_3412(Enum29.enum29_0, new Vector3(-10f, 0f, 0f)), smethod_3412(Enum29.enum29, new Vector3(-20f, 0f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-90f, 0f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-90f, 0f, 0f)))), Enum31.enum31_4);
	}

	[Class711(Enum30.enum30_2, 3)]
	internal static Class710 smethod_3423()
	{
		return smethod_3411(StringDecryptor.Decode_1740(), 0f, smethod_3416(160f, false, smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 110f)), smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -70f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 90f)), smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -90f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, 0f, 5f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 70f)), smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -110f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 90f)), smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -90f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, 0f, -5f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_1, 0)]
	internal static Class710 smethod_3424()
	{
		return smethod_3411(StringDecryptor.Decode_1734(), 0f, delegate(float P_0)
		{
			float num = MathF.Sin(P_0 * (MathF.PI * 2f) * 2f);
			float num2 = MathF.Sin(P_0 * (MathF.PI * 2f));
			return new Struct325[6]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-90f - 70f * num, 0f, 25f + 10f * num)),
				smethod_3412(Enum29.enum29_2, new Vector3(-90f + 70f * num, 0f, -25f + 10f * num)),
				smethod_3412(Enum29.enum29_0, new Vector3(0f, 12f * num2, 6f * num2)),
				smethod_3412(Enum29.enum29, new Vector3(10f * MathF.Abs(num), -10f * num2, 0f)),
				smethod_3412(Enum29.enum29_3, new Vector3(-25f * MathF.Max(0f, num), 0f, 0f)),
				smethod_3412(Enum29.enum29_4, new Vector3(-25f * MathF.Max(0f, 0f - num), 0f, 0f))
			};
		}, Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_1, 5)]
	internal static Class710 smethod_3425()
	{
		return smethod_3411(StringDecryptor.Decode_1741(), 0f, (float P_0) => new Struct325[2]
		{
			smethod_3412(Enum29.enum29_1, new Vector3(-140f, 0f, -35f)),
			smethod_3412(Enum29.enum29, new Vector3(25f, 0f, 0f))
		}, Enum31.enum31_2);
	}

	[Class711(Enum30.enum30_1, 1)]
	internal static Class710 smethod_3426()
	{
		return smethod_3411(StringDecryptor.Decode_1742(), 0f, delegate(float P_0)
		{
			float num = MathF.Sin(P_0 * (MathF.PI * 2f) * 2f);
			return new Struct325[3]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-10f, 0f, 35f * num)),
				smethod_3412(Enum29.enum29_2, new Vector3(-10f, 0f, 35f * num)),
				smethod_3412(Enum29.enum29_0, new Vector3(0f, -15f * num, 0f))
			};
		}, Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_1, 3)]
	internal static Class710 smethod_3427()
	{
		return smethod_3411(StringDecryptor.Decode_1743(), 0f, (float P_0) => new Struct325[3]
		{
			smethod_3412(Enum29.enum29, new Vector3(-5f + 40f * MathF.Abs(MathF.Sin(P_0 * 8f)), 0f, 0f)),
			smethod_3412(Enum29.enum29_1, new Vector3(-20f, 0f, 15f)),
			smethod_3412(Enum29.enum29_2, new Vector3(-20f, 0f, -15f))
		});
	}

	[Class711(Enum30.enum30_1, 4)]
	internal static Class710 smethod_3428()
	{
		return smethod_3411(StringDecryptor.Decode_1744(), 0f, (float P_0) => new Struct325[3]
		{
			smethod_3412(Enum29.enum29_1, new Vector3(-10f, 0f, 35f)),
			smethod_3412(Enum29.enum29_2, new Vector3(-10f, 0f, -35f)),
			smethod_3412(Enum29.enum29, new Vector3(0f, 0f, 12f))
		});
	}

	[Class711(Enum30.enum30_1, 2)]
	internal static Class710 smethod_3429()
	{
		return smethod_3411(StringDecryptor.Decode_1745(), 0f, (float P_0) => new Struct325[2]
		{
			smethod_3412(Enum29.enum29_1, new Vector3(-90f, 0f, 2f * MathF.Sin(P_0 * 3f))),
			smethod_3412(Enum29.enum29_2, new Vector3(-90f, 0f, -2f * MathF.Sin(P_0 * 3f)))
		});
	}

	[Class711(Enum30.enum30, 2)]
	internal static Class710 smethod_3430()
	{
		return smethod_3411(StringDecryptor.Decode_904(), 1.6f, delegate(float P_0)
		{
			float num = MathF.Sin(MathF.Min(P_0 / 1.6f, 1f) * MathF.PI);
			float x = 20f * num * MathF.PI / 180f;
			Vector3 vector = new Vector3(0f, -12f * (1f - MathF.Cos(x)), -12f * MathF.Sin(x));
			return new Struct325[5]
			{
				smethod_3412(Enum29.enum29_0, new Vector3(20f * num, 0f, 0f)),
				smethod_3413(Enum29.enum29_0, vector),
				smethod_3412(Enum29.enum29, new Vector3(40f * num, 0f, 0f)),
				smethod_3412(Enum29.enum29_1, new Vector3(-15f * num, 0f, 0f)),
				smethod_3412(Enum29.enum29_2, new Vector3(-15f * num, 0f, 0f))
			};
		}, Enum31.enum31, Enum32.enum32_0);
	}

	[Class711(Enum30.enum30, 3)]
	internal static Class710 smethod_3431()
	{
		return smethod_3411(StringDecryptor.Decode_1746(), 0f, delegate(float P_0)
		{
			float num = 10f * MathF.Sin(P_0 * 10f);
			return new Struct325[3]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-170f + num, 0f, 15f)),
				smethod_3412(Enum29.enum29_2, new Vector3(-170f - num, 0f, -15f)),
				smethod_3412(Enum29.enum29, new Vector3(-15f, 0f, 0f))
			};
		});
	}

	[Class711(Enum30.enum30, 4)]
	internal static Class710 smethod_3432()
	{
		return smethod_3411(StringDecryptor.Decode_1747(), 0f, delegate(float P_0)
		{
			float num = 0.5f + 0.5f * MathF.Sin(P_0 * (MathF.PI * 2f) * 4f);
			return new Struct325[2]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(-70f, 0f, -58f + 38f * num)),
				smethod_3412(Enum29.enum29_2, new Vector3(-70f, 0f, 58f - 38f * num))
			};
		});
	}

	[Class711(Enum30.enum30, 5)]
	internal static Class710 smethod_3433()
	{
		return smethod_3411(StringDecryptor.Decode_1748(), 0f, (float P_0) => new Struct325[1] { smethod_3412(Enum29.enum29_1, new Vector3(-90f, 0f, 0f)) });
	}

	[Class711(Enum30.enum30, 1)]
	internal static Class710 smethod_3434()
	{
		return smethod_3411(StringDecryptor.Decode_1749(), 0f, (float P_0) => new Struct325[1] { smethod_3412(Enum29.enum29_1, new Vector3(-130f, 0f, -40f)) });
	}

	[Class711(Enum30.enum30, 0)]
	internal static Class710 smethod_3435()
	{
		return smethod_3411(StringDecryptor.Decode_1750(), 0f, (float P_0) => new Struct325[1] { smethod_3412(Enum29.enum29_1, new Vector3(-160f, 0f, 20f + 20f * MathF.Sin(P_0 * 9f))) }, Enum31.enum31_0);
	}

	[Class711(Enum30.enum30_3, 4)]
	internal static Class710 smethod_3436()
	{
		return smethod_3411(StringDecryptor.Decode_1751(), 0f, smethod_3416(120f, false, smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(15f, 0f, 10f)), smethod_3412(Enum29.enum29_2, new Vector3(-15f, 0f, -10f)), smethod_3412(Enum29.enum29, new Vector3(-5f, 0f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-15f, 0f, 10f)), smethod_3412(Enum29.enum29_2, new Vector3(15f, 0f, -10f)), smethod_3412(Enum29.enum29, new Vector3(12f, 0f, 0f)), smethod_3413(Enum29.enum29_0, new Vector3(0f, -1.5f, 0f)), smethod_3413(Enum29.enum29_3, new Vector3(0f, -1.5f, 0f)), smethod_3413(Enum29.enum29_4, new Vector3(0f, -1.5f, 0f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_3, 5)]
	internal static Class710 smethod_3437()
	{
		return smethod_3411(StringDecryptor.Decode_1752(), smethod_3415(90f, 6), smethod_3417(90f, false, false, smethod_3414(), smethod_3414(smethod_3412(Enum29.enum29_0, new Vector3(10f, 0f, 0f)), smethod_3412(Enum29.enum29_3, new Vector3(-50f, 0f, 0f)), smethod_3412(Enum29.enum29_4, new Vector3(-20f, 0f, 0f)), smethod_3413(Enum29.enum29_0, new Vector3(0f, -4f, 0f)), smethod_3413(Enum29.enum29_3, new Vector3(0f, -4f, 0f)), smethod_3413(Enum29.enum29_4, new Vector3(0f, -4f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_0, new Vector3(10f, 0f, 0f)), smethod_3412(Enum29.enum29_3, new Vector3(-50f, 0f, 0f)), smethod_3412(Enum29.enum29_4, new Vector3(-20f, 0f, 0f)), smethod_3412(Enum29.enum29_1, new Vector3(-30f, 0f, 10f)), smethod_3412(Enum29.enum29, new Vector3(30f, 0f, 0f)), smethod_3413(Enum29.enum29_0, new Vector3(0f, -4f, 0f)), smethod_3413(Enum29.enum29_3, new Vector3(0f, -4f, 0f)), smethod_3413(Enum29.enum29_4, new Vector3(0f, -4f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-170f, 0f, 30f)), smethod_3412(Enum29.enum29_2, new Vector3(-170f, 0f, -30f)), smethod_3412(Enum29.enum29, new Vector3(-15f, 0f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-60f, 0f, -40f)), smethod_3412(Enum29.enum29_2, new Vector3(-60f, 0f, 40f)), smethod_3412(Enum29.enum29, new Vector3(-10f, 0f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-60f, 0f, -40f)), smethod_3412(Enum29.enum29_2, new Vector3(-60f, 0f, 40f)), smethod_3412(Enum29.enum29, new Vector3(-10f, 0f, 0f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_3, 3)]
	internal static Class710 smethod_3438()
	{
		return smethod_3411(StringDecryptor.Decode_1753(), 0f, smethod_3416(160f, false, smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(20f, 0f, 45f)), smethod_3412(Enum29.enum29_2, new Vector3(20f, 0f, -45f)), smethod_3412(Enum29.enum29, new Vector3(-10f, 0f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(20f, 0f, 10f)), smethod_3412(Enum29.enum29_2, new Vector3(20f, 0f, -10f)), smethod_3412(Enum29.enum29, new Vector3(15f, 0f, 0f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_3, 1)]
	internal static Class710 smethod_3439()
	{
		return smethod_3411(StringDecryptor.Decode_1754(), 0f, smethod_3416(150f, false, smethod_3414(smethod_3412(Enum29.enum29_3, new Vector3(-30f, 0f, 0f)), smethod_3412(Enum29.enum29_1, new Vector3(20f, 0f, 10f)), smethod_3412(Enum29.enum29_2, new Vector3(-20f, 0f, -10f))), smethod_3414(smethod_3412(Enum29.enum29_3, new Vector3(0f, 0f, 15f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, 10f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_4, new Vector3(-30f, 0f, 0f)), smethod_3412(Enum29.enum29_1, new Vector3(-20f, 0f, 10f)), smethod_3412(Enum29.enum29_2, new Vector3(20f, 0f, -10f))), smethod_3414(smethod_3412(Enum29.enum29_4, new Vector3(0f, 0f, -15f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, -10f, 0f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_3, 0)]
	internal static Class710 smethod_3440()
	{
		return smethod_3411(StringDecryptor.Decode_1755(), 0f, smethod_3416(120f, false, smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-70f, 0f, -25f)), smethod_3412(Enum29.enum29_2, new Vector3(-70f, 0f, 25f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-180f, 0f, 40f)), smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -20f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 90f)), smethod_3412(Enum29.enum29_2, new Vector3(-150f, 0f, -30f)), smethod_3412(Enum29.enum29, new Vector3(0f, 20f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_1, new Vector3(-20f, 0f, 15f)), smethod_3412(Enum29.enum29_2, new Vector3(-20f, 0f, -15f)), smethod_3412(Enum29.enum29_0, new Vector3(0f, 25f, 0f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_3, 2)]
	internal static Class710 smethod_3441()
	{
		return smethod_3411(StringDecryptor.Decode_1756(), 0f, smethod_3416(130f, false, smethod_3414(smethod_3412(Enum29.enum29_0, new Vector3(0f, 30f, 0f)), smethod_3412(Enum29.enum29_1, new Vector3(-40f, 0f, 25f)), smethod_3412(Enum29.enum29_2, new Vector3(-40f, 0f, -25f)), smethod_3412(Enum29.enum29_3, new Vector3(0f, 20f, 0f)), smethod_3412(Enum29.enum29_4, new Vector3(0f, 20f, 0f)), smethod_3412(Enum29.enum29, new Vector3(0f, -20f, 0f))), smethod_3414(smethod_3412(Enum29.enum29_0, new Vector3(0f, -30f, 0f)), smethod_3412(Enum29.enum29_1, new Vector3(-40f, 0f, 25f)), smethod_3412(Enum29.enum29_2, new Vector3(-40f, 0f, -25f)), smethod_3412(Enum29.enum29_3, new Vector3(0f, -20f, 0f)), smethod_3412(Enum29.enum29_4, new Vector3(0f, -20f, 0f)), smethod_3412(Enum29.enum29, new Vector3(0f, 20f, 0f)))), Enum31.enum31_3);
	}

	[Class711(Enum30.enum30_0, 3)]
	internal static Class710 smethod_3442()
	{
		return smethod_3411(StringDecryptor.Decode_1757(), 0f, (float P_0) => new Struct325[2]
		{
			smethod_3412(Enum29.enum29_1, new Vector3(-60f, 0f, -40f)),
			smethod_3412(Enum29.enum29_2, new Vector3(-60f, 0f, 40f))
		});
	}

	[Class711(Enum30.enum30_0, 1)]
	internal static Class710 smethod_3443()
	{
		return smethod_3411(StringDecryptor.Decode_1758(), 0f, (float P_0) => new Struct325[3]
		{
			smethod_3412(Enum29.enum29, new Vector3(35f, 30f, 0f)),
			smethod_3412(Enum29.enum29_1, new Vector3(-130f, 0f, 60f)),
			smethod_3412(Enum29.enum29_2, new Vector3(-95f, -50f, 0f))
		});
	}

	[Class711(Enum30.enum30_0, 2)]
	internal static Class710 smethod_3444()
	{
		return smethod_3411(StringDecryptor.Decode_1759(), 0f, delegate(float P_0)
		{
			float num = 6f * MathF.Sin(P_0 * 6f);
			return new Struct325[3]
			{
				smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 135f + num)),
				smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -135f - num)),
				smethod_3412(Enum29.enum29, new Vector3(-10f, 0f, 0f))
			};
		});
	}

	[Class711(Enum30.enum30_0, 5)]
	internal static Class710 smethod_3445()
	{
		return smethod_3411(StringDecryptor.Decode_1760(), 0f, (float P_0) => new Struct325[7]
		{
			smethod_3412(Enum29.enum29_3, new Vector3(-90f, 10f, 0f)),
			smethod_3412(Enum29.enum29_4, new Vector3(-90f, -10f, 0f)),
			smethod_3412(Enum29.enum29_1, new Vector3(-30f, 0f, 5f)),
			smethod_3412(Enum29.enum29_2, new Vector3(-30f, 0f, -5f)),
			smethod_3413(Enum29.enum29_0, new Vector3(0f, -11f, 0f)),
			smethod_3413(Enum29.enum29_3, new Vector3(0f, -11f, 0f)),
			smethod_3413(Enum29.enum29_4, new Vector3(0f, -11f, 0f))
		});
	}

	[Class711(Enum30.enum30_0, 4)]
	internal static Class710 smethod_3446()
	{
		return smethod_3411(StringDecryptor.Decode_1761(), 0f, (float P_0) => new Struct325[3]
		{
			smethod_3412(Enum29.enum29_1, new Vector3(-120f, 0f, -45f)),
			smethod_3412(Enum29.enum29_2, new Vector3(-35f, 0f, 25f)),
			smethod_3412(Enum29.enum29, new Vector3(15f, 0f, 8f))
		}, Enum31.enum31_1);
	}

	[Class711(Enum30.enum30_0, 0)]
	internal static Class710 smethod_3447()
	{
		return smethod_3411(StringDecryptor.Decode_1762(), 0f, (float P_0) => new Struct325[2]
		{
			smethod_3412(Enum29.enum29_1, new Vector3(0f, 0f, 90f)),
			smethod_3412(Enum29.enum29_2, new Vector3(0f, 0f, -90f))
		});
	}
}
