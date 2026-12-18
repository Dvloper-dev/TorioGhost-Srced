using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace ns2;

internal static class Class670
{
	internal struct Struct309 : IEquatable<Struct309>
	{
		[CompilerGenerated]
		internal float @float;

		[CompilerGenerated]
		internal float float_0;

		public Struct309(float P_0, float P_1)
		{
			@float = P_0;
			float_0 = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1743()
		{
			return @float;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1744(float P_0)
		{
			@float = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public float method_1745()
		{
			return float_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1746(float P_0)
		{
			float_0 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3703());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1747(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1747(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3704());
			P_0.Append(method_1743().ToString());
			P_0.Append(StringDecryptor.Decode_3705());
			P_0.Append(method_1745().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct309 P_0, Struct309 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct309 P_0, Struct309 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<float>.Default.GetHashCode(@float) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(float_0);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct309)
			{
				return Equals((Struct309)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct309 P_0)
		{
			if (EqualityComparer<float>.Default.Equals(@float, P_0.@float))
			{
				return EqualityComparer<float>.Default.Equals(float_0, P_0.float_0);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1748(out float P_0, out float P_1)
		{
			P_0 = method_1743();
			P_1 = method_1745();
		}
	}

	internal struct Struct310
	{
		internal int @int;

		internal int int_0;

		internal int int_1;

		internal int int_2;

		internal int int_3;

		internal int int_4;

		internal int int_5;

		internal int int_6;

		internal int int_7;

		internal int int_8;

		internal float @float;

		internal float float_0;

		internal float float_1;

		internal float float_2;

		internal float float_3;

		internal float float_4;

		public Struct310(Vector3 P_0, Vector3 P_1)
		{
			Vector3 vector = P_1 - P_0;
			@int = (int)MathF.Floor(P_0.X);
			int_0 = (int)MathF.Floor(P_0.Y);
			int_1 = (int)MathF.Floor(P_0.Z);
			int_3 = (int)MathF.Floor(P_1.X);
			int_4 = (int)MathF.Floor(P_1.Y);
			int_5 = (int)MathF.Floor(P_1.Z);
			int_6 = Math.Sign(vector.X);
			int_7 = Math.Sign(vector.Y);
			int_8 = Math.Sign(vector.Z);
			@float = smethod_3222(P_0.X, @int, int_6, vector.X);
			float_0 = smethod_3222(P_0.Y, int_0, int_7, vector.Y);
			float_1 = smethod_3222(P_0.Z, int_1, int_8, vector.Z);
			float_2 = smethod_3223(vector.X);
			float_3 = smethod_3223(vector.Y);
			float_4 = smethod_3223(vector.Z);
			int_2 = Math.Max(64, (int)MathF.Min(256f, MathF.Abs(vector.X) + MathF.Abs(vector.Y) + MathF.Abs(vector.Z) + 4f));
		}

		public bool method_1749(out (int X, int Y, int Z) cell)
		{
			cell = (X: @int, Y: int_0, Z: int_1);
			if (int_2 <= 0)
			{
				return false;
			}
			int_2--;
			if (@int == int_3 && int_0 == int_4 && int_1 == int_5)
			{
				int_2 = 0;
				return true;
			}
			if (@float <= float_0 && @float <= float_1)
			{
				@int += int_6;
				@float += float_2;
			}
			else if (float_0 <= float_1)
			{
				int_0 += int_7;
				float_0 += float_3;
			}
			else
			{
				int_1 += int_8;
				float_1 += float_4;
			}
			if (@float > 1f && float_0 > 1f && float_1 > 1f)
			{
				int_2 = Math.Min(int_2, 1);
			}
			return true;
		}

		[CompilerGenerated]
		internal static float smethod_3222(float P_0, int P_1, int P_2, float P_3)
		{
			if (P_3 != 0f)
			{
				return ((float)((P_2 > 0) ? (P_1 + 1) : P_1) - P_0) / P_3;
			}
			return float.PositiveInfinity;
		}

		[CompilerGenerated]
		internal static float smethod_3223(float P_0)
		{
			if (P_0 != 0f)
			{
				return MathF.Abs(1f / P_0);
			}
			return float.PositiveInfinity;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class671
	{
		public static readonly Class671 class671 = new Class671();

		public static Func<(nint Actor, Vector3 Feet), Vector3> func_2;

		internal Vector3 method_1750((nint Actor, Vector3 Feet) t)
		{
			return t.Feet;
		}
	}

	[CompilerGenerated]
	internal sealed class Class672
	{
		public Vector3 vector3;

		public float @float;

		internal bool method_1751((float X, float Y, float Z, nint Ptr, string Name) e)
		{
			return Vector3.DistanceSquared(new Vector3(e.X, e.Y, e.Z), vector3) > @float * @float;
		}
	}

	[CompilerGenerated]
	internal sealed class Class673
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public bool @bool;

		internal void method_1752()
		{
			try
			{
				Dictionary<(int X, int Y, int Z), Struct309>? dictionary = smethod_3212(vector3, vector3_0, @bool);
				smethod_3202(dictionary);
				dictionary_2 = dictionary;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3706(), 256, StringDecryptor.Decode_3707());
			}
			finally
			{
				Interlocked.Exchange(ref int_2, 0);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class674
	{
		public Dictionary<(int X, int Y, int Z), Struct309?> dictionary_2;

		public HashSet<(int X, int Y, int Z)> hashSet_1;

		public (nint Actor, Vector3 Feet)[] array;

		public HashSet<(int X, int Y, int Z)> hashSet_1_0;

		public Dictionary<(int X, int Y, int Z), Struct309> dictionary_2_0;

		internal void method_1753(IEnumerable<(int X, int Y, int Z)> wanted)
		{
			List<(int, int, int)> list = wanted.Where(((int X, int Y, int Z) c) => !dictionary_2.ContainsKey(c)).ToList();
			if (list.Count == 0)
			{
				return;
			}
			foreach (var (tuple3, tuple4) in ClientCore.smethod_434(list))
			{
				dictionary_2[tuple3] = ((tuple4.Item1 == null) ? ((Struct309?)null) : smethod_3215(tuple4.Item1, tuple4.Item2));
				if (tuple4.Item1 == null)
				{
					hashSet_1.Add(tuple3);
				}
				else if (array.Length != 0 && tuple4.Item1.Contains(StringDecryptor.Decode_1546(), StringComparison.OrdinalIgnoreCase))
				{
					hashSet_1_0.Add(tuple3);
				}
			}
		}

		internal bool method_1754((int X, int Y, int Z) c)
		{
			return !dictionary_2.ContainsKey(c);
		}

		internal Struct309? method_1755((int X, int Y, int Z) c)
		{
			if (!dictionary_2.TryGetValue(c, out var value))
			{
				return null;
			}
			return value;
		}

		internal bool method_1756(Vector3 P_0, Vector3 P_1, HashSet<(int X, int Y, int Z)> ray)
		{
			(int, int, int) tuple = ((int)MathF.Floor(P_1.X), (int)MathF.Floor(P_1.Y), (int)MathF.Floor(P_1.Z));
			foreach (var item in ray)
			{
				if (hashSet_1.Contains(item))
				{
					return false;
				}
				(int, int, int) tuple2 = item;
				(int, int, int) tuple3 = tuple;
				if ((tuple2.Item1 != tuple3.Item1 || tuple2.Item2 != tuple3.Item2 || tuple2.Item3 != tuple3.Item3) && dictionary_2_0.TryGetValue(item, out var value))
				{
					if (hashSet_1_0.Contains(item))
					{
						value = new Struct309(0f, 1f);
					}
					if (smethod_3200(P_0, P_1, new Vector3(item.X, (float)item.Y + value.method_1743(), item.Z), new Vector3(item.X + 1, (float)item.Y + value.method_1745(), item.Z + 1)))
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	internal const int @int = 150;

	internal const int int_0 = 80;

	internal const int int_1 = 1000;

	internal const float @float = 12f;

	internal const float float_0 = 32f;

	internal const float float_1 = 0.002f;

	internal static readonly float[] array = new float[5] { 0.15f, 0.8f, 1.4f, 1.95f, 2.45f };

	internal static readonly Vector2[] array_0 = new Vector2[5]
	{
		new Vector2(0f, 0f),
		new Vector2(0.6f, 0f),
		new Vector2(-0.6f, 0f),
		new Vector2(0f, 0.6f),
		new Vector2(0f, -0.6f)
	};

	internal static volatile Dictionary<(int X, int Y, int Z), Struct309>? dictionary_2;

	internal static int int_2;

	internal static long @long = -1000L;

	internal static (int, int, int, int, int, int) valueTuple_6;

	internal static bool @bool;

	internal static readonly Stopwatch stopwatch = Stopwatch.StartNew();

	internal static List<Struct316>? list_1;

	internal static List<Struct316>? list_1_0 = new List<Struct316>(512);

	internal static readonly object @object = new object();

	internal const float float_2 = 0.1f;

	internal static readonly List<Struct294> list_1_1 = new List<Struct294>(512);

	internal static readonly (int dx, int dy, int dz)[] array_1 = new(int, int, int)[6]
	{
		(1, 0, 0),
		(-1, 0, 0),
		(0, 1, 0),
		(0, -1, 0),
		(0, 0, 1),
		(0, 0, -1)
	};

	internal static readonly Class668 class668 = new Class668();

	internal static readonly List<Struct316> list_1_2 = new List<Struct316>(256);

	internal static volatile (nint Actor, Vector3 Feet)[] array_2 = Array.Empty<(nint, Vector3)>();

	internal const long long_0 = 1000L;

	internal static volatile Dictionary<nint, long>? dictionary_2_0;

	internal static readonly float[] array_3 = new float[3] { 0.8f, 1.1f, 1.4f };

	internal static readonly Vector2[] array_4 = new Vector2[5]
	{
		new Vector2(0f, 0f),
		new Vector2(0.3f, 0f),
		new Vector2(-0.3f, 0f),
		new Vector2(0f, 0.3f),
		new Vector2(0f, -0.3f)
	};

	internal static readonly float[] array_5 = new float[3] { 0.1f, 0.4f, 0.75f };

	internal static readonly Vector2[] array_6 = new Vector2[5]
	{
		new Vector2(0f, 0f),
		new Vector2(0.3f, 0f),
		new Vector2(-0.3f, 0f),
		new Vector2(0f, 0.3f),
		new Vector2(0f, -0.3f)
	};

	internal static volatile StrongBox<Vector3>? strongBox_1;

	internal static readonly string[] array_7 = new string[72]
	{
		StringDecryptor.Decode_1557(),
		StringDecryptor.Decode_645(),
		StringDecryptor.Decode_955(),
		StringDecryptor.Decode_1558(),
		StringDecryptor.Decode_1559(),
		StringDecryptor.Decode_1560(),
		StringDecryptor.Decode_1561(),
		StringDecryptor.Decode_1562(),
		StringDecryptor.Decode_1563(),
		StringDecryptor.Decode_937(),
		StringDecryptor.Decode_938(),
		StringDecryptor.Decode_1564(),
		StringDecryptor.Decode_940(),
		StringDecryptor.Decode_1565(),
		StringDecryptor.Decode_1566(),
		StringDecryptor.Decode_1567(),
		StringDecryptor.Decode_947(),
		StringDecryptor.Decode_1568(),
		StringDecryptor.Decode_1569(),
		StringDecryptor.Decode_952(),
		StringDecryptor.Decode_950(),
		StringDecryptor.Decode_1570(),
		StringDecryptor.Decode_1571(),
		StringDecryptor.Decode_1572(),
		StringDecryptor.Decode_1573(),
		StringDecryptor.Decode_1574(),
		StringDecryptor.Decode_1575(),
		StringDecryptor.Decode_1576(),
		StringDecryptor.Decode_1577(),
		StringDecryptor.Decode_532(),
		StringDecryptor.Decode_1578(),
		StringDecryptor.Decode_1579(),
		StringDecryptor.Decode_843(),
		StringDecryptor.Decode_621(),
		StringDecryptor.Decode_1580(),
		StringDecryptor.Decode_845(),
		StringDecryptor.Decode_1179(),
		StringDecryptor.Decode_1581(),
		StringDecryptor.Decode_1582(),
		StringDecryptor.Decode_622(),
		StringDecryptor.Decode_1583(),
		StringDecryptor.Decode_1584(),
		StringDecryptor.Decode_1585(),
		StringDecryptor.Decode_1586(),
		StringDecryptor.Decode_592(),
		StringDecryptor.Decode_608(),
		StringDecryptor.Decode_1587(),
		StringDecryptor.Decode_452(),
		StringDecryptor.Decode_451(),
		StringDecryptor.Decode_623(),
		StringDecryptor.Decode_1588(),
		StringDecryptor.Decode_1589(),
		StringDecryptor.Decode_1590(),
		StringDecryptor.Decode_1591(),
		StringDecryptor.Decode_1592(),
		StringDecryptor.Decode_1593(),
		StringDecryptor.Decode_1594(),
		StringDecryptor.Decode_1595(),
		StringDecryptor.Decode_1596(),
		StringDecryptor.Decode_1597(),
		StringDecryptor.Decode_1548(),
		StringDecryptor.Decode_1598(),
		StringDecryptor.Decode_1599(),
		StringDecryptor.Decode_1600(),
		StringDecryptor.Decode_1601(),
		StringDecryptor.Decode_1602(),
		StringDecryptor.Decode_1603(),
		StringDecryptor.Decode_1604(),
		StringDecryptor.Decode_1605(),
		StringDecryptor.Decode_682(),
		StringDecryptor.Decode_1606(),
		StringDecryptor.Decode_1607()
	};

	internal static readonly HashSet<string> hashSet_1 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		StringDecryptor.Decode_700(),
		StringDecryptor.Decode_1608(),
		StringDecryptor.Decode_701(),
		StringDecryptor.Decode_1609(),
		StringDecryptor.Decode_603()
	};

	internal static readonly HashSet<string> hashSet_1_0 = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		StringDecryptor.Decode_1610(),
		StringDecryptor.Decode_1177(),
		StringDecryptor.Decode_1178(),
		StringDecryptor.Decode_1611(),
		StringDecryptor.Decode_591(),
		StringDecryptor.Decode_1574(),
		StringDecryptor.Decode_1559(),
		StringDecryptor.Decode_1612(),
		StringDecryptor.Decode_1613(),
		StringDecryptor.Decode_1614(),
		StringDecryptor.Decode_1615(),
		StringDecryptor.Decode_1180(),
		StringDecryptor.Decode_1604(),
		StringDecryptor.Decode_1616(),
		StringDecryptor.Decode_1617(),
		StringDecryptor.Decode_1618(),
		StringDecryptor.Decode_1588(),
		StringDecryptor.Decode_451(),
		StringDecryptor.Decode_1619(),
		StringDecryptor.Decode_1620(),
		StringDecryptor.Decode_1621(),
		StringDecryptor.Decode_1622(),
		StringDecryptor.Decode_621(),
		StringDecryptor.Decode_1580(),
		StringDecryptor.Decode_1578(),
		StringDecryptor.Decode_1579(),
		StringDecryptor.Decode_1623(),
		StringDecryptor.Decode_1624(),
		StringDecryptor.Decode_1625(),
		StringDecryptor.Decode_1626(),
		StringDecryptor.Decode_1627(),
		StringDecryptor.Decode_1628(),
		StringDecryptor.Decode_1629(),
		StringDecryptor.Decode_1595(),
		StringDecryptor.Decode_1630(),
		StringDecryptor.Decode_1631()
	};

	internal static readonly ConcurrentDictionary<ulong, Struct309?> concurrentDictionary_2 = new ConcurrentDictionary<ulong, Struct309?>();

	internal static int int_3;

	internal const ushort @ushort = 7;

	internal const ushort ushort_0 = 20;

	[SpecialName]
	internal static float smethod_3197()
	{
		if (!Class726.smethod_3517())
		{
			return 12f;
		}
		return 32f;
	}

	public static void smethod_3198(in Struct315 f, List<Struct294> P_1)
	{
		if (f.@int == 0 && array_2.Length == 0 && strongBox_1 == null)
		{
			return;
		}
		Vector3 vector = (f.@bool ? f.vector3_2 : new Vector3((float)f.double_0, (float)f.double_1, (float)f.double_2));
		Vector3 vector2 = new Vector3((float)f.double_3, (float)f.double_4, (float)f.double_5);
		if (Vector3.Distance(vector, vector2) > smethod_3197())
		{
			if (Class726.smethod_3517())
			{
				P_1.Clear();
			}
			return;
		}
		smethod_3211(vector, vector2);
		smethod_3204(in f, vector, P_1);
		list_1_1.Clear();
		lock (@object)
		{
			List<Struct316> list = list_1;
			if (list != null && list.Count > 0)
			{
				RenderHelper.smethod_3278(list, new RenderHelper.Struct318(Vector3.Zero, 0f, 1f), in f, list_1_1);
			}
		}
		if (list_1_1.Count > 0)
		{
			P_1.AddRange(list_1_1);
		}
	}

	public static bool smethod_3199(Vector3 P_0, in Struct315 f)
	{
		Dictionary<(int, int, int), Struct309> dictionary = dictionary_2;
		if (dictionary == null || dictionary.Count == 0 || f.@int == 0)
		{
			return false;
		}
		Vector3 vector = (f.@bool ? f.vector3_2 : new Vector3((float)f.double_0, (float)f.double_1, (float)f.double_2));
		if (!smethod_3220(P_0) || !smethod_3220(vector))
		{
			return false;
		}
		Struct310 @struct = new Struct310(vector, P_0);
		(int, int, int) cell;
		while (@struct.method_1749(out cell))
		{
			if (dictionary.TryGetValue(cell, out var value))
			{
				Vector3 vector2 = new Vector3(cell.Item1, (float)cell.Item2 + value.method_1743(), cell.Item3);
				Vector3 vector3 = new Vector3(cell.Item1 + 1, (float)cell.Item2 + value.method_1745(), cell.Item3 + 1);
				if (smethod_3200(vector, P_0, vector2, vector3))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static bool smethod_3200(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3)
	{
		float num;
		return smethod_3201(P_0, P_1, P_2, P_3, out num);
	}

	internal static bool smethod_3201(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, out float P_4)
	{
		Vector3 vector = P_1 - P_0;
		P_4 = 0f;
		float num = 0.999f;
		for (int i = 0; i < 3; i++)
		{
			float num2 = i switch
			{
				1 => P_0.Y, 
				0 => P_0.X, 
				_ => P_0.Z, 
			};
			float num3 = i switch
			{
				1 => vector.Y, 
				0 => vector.X, 
				_ => vector.Z, 
			};
			float num4 = i switch
			{
				1 => P_2.Y, 
				0 => P_2.X, 
				_ => P_2.Z, 
			};
			float num5 = i switch
			{
				1 => P_3.Y, 
				0 => P_3.X, 
				_ => P_3.Z, 
			};
			if (MathF.Abs(num3) < 1E-07f)
			{
				if (num2 < num4 || num2 > num5)
				{
					return false;
				}
				continue;
			}
			float num6 = (num4 - num2) / num3;
			float num7 = (num5 - num2) / num3;
			if (num6 > num7)
			{
				float num8 = num7;
				num7 = num6;
				num6 = num8;
			}
			P_4 = MathF.Max(P_4, num6);
			num = MathF.Min(num, num7);
			if (P_4 > num)
			{
				return false;
			}
		}
		return true;
	}

	internal static void smethod_3202(Dictionary<(int X, int Y, int Z), Struct309>? solid)
	{
		List<Struct316> list;
		lock (@object)
		{
			list = list_1_0;
			list_1_0 = null;
		}
		if (list == null)
		{
			list = new List<Struct316>(512);
		}
		list.Clear();
		if (solid != null)
		{
			foreach (KeyValuePair<(int, int, int), Struct309> item in solid)
			{
				smethod_3203(solid, item.Key.Item1, item.Key.Item2, item.Key.Item3, item.Value, list);
			}
		}
		lock (@object)
		{
			list_1_0 = list_1;
			list_1 = list;
		}
	}

	internal static void smethod_3203(Dictionary<(int X, int Y, int Z), Struct309> solid, int P_1, int P_2, int P_3, Struct309 P_4, List<Struct316> P_5)
	{
		Vector3 vector = new Vector3((float)P_1 - 0.002f, (float)P_2 + P_4.method_1743() - 0.002f, (float)P_3 - 0.002f);
		Vector3 vector2 = new Vector3((float)(P_1 + 1) + 0.002f, (float)P_2 + P_4.method_1745() + 0.002f, (float)(P_3 + 1) + 0.002f);
		Vector3 vector3 = smethod_3206((vector + vector2) * 0.5f);
		(int, int, int)[] array = array_1;
		for (int i = 0; i < array.Length; i++)
		{
			var (num, num2, num3) = array[i];
			if (!smethod_3218(solid, P_1, P_2, P_3, P_4, num, num2, num3))
			{
				smethod_3205(vector, vector2, vector3, num, num2, num3, P_5);
			}
		}
	}

	internal static void smethod_3204(in Struct315 f, Vector3 P_1, List<Struct294> P_2)
	{
		if (!ClientCore.smethod_371())
		{
			return;
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		List<(float, float, float, nint, string)> item = ClientCore.smethod_838(tuple.GetValueOrDefault().Item4).Entities;
		if (item == null || item.Count == 0)
		{
			return;
		}
		float @float = smethod_3197() + 3f;
		item.RemoveAll(((float X, float Y, float Z, nint Ptr, string Name) e) => Vector3.DistanceSquared(new Vector3(e.X, e.Y, e.Z), P_1) > @float * @float);
		if (item.Count == 0)
		{
			return;
		}
		foreach (var item3 in class668.method_1741(item, Class608.smethod_2826()))
		{
			Class668.Class669 item2 = item3.Track;
			if (!(Vector3.Distance(item2.vector3_0, P_1) > smethod_3197()))
			{
				Dictionary<string, nint> dictionary = item2.dictionary_2;
				if (!Class668.smethod_3194(dictionary, StringDecryptor.Decode_1391(), out var vector, out var identity))
				{
					vector = new Vector3(0f, 1.40625f, 0f);
					identity = Matrix4x4.Identity;
				}
				list_1_2.Clear();
				Class616.smethod_2880(list_1_2, dictionary, vector, identity);
				RenderHelper.smethod_3278(list_1_2, new RenderHelper.Struct318(item2.vector3_0, item2.@float, 1f), in f, P_2);
			}
		}
	}

	internal static void smethod_3205(Vector3 P_0, Vector3 P_1, Vector3 P_2, int P_3, int P_4, int P_5, List<Struct316> P_6)
	{
		Vector3 vector;
		Vector3 vector2;
		Vector3 vector3;
		Vector3 vector4;
		if (P_3 != 0)
		{
			float x = ((P_3 > 0) ? P_1.X : P_0.X);
			vector = new Vector3(x, P_0.Y, P_0.Z);
			vector2 = new Vector3(x, P_1.Y, P_0.Z);
			vector3 = new Vector3(x, P_1.Y, P_1.Z);
			vector4 = new Vector3(x, P_0.Y, P_1.Z);
		}
		else if (P_4 != 0)
		{
			float y = ((P_4 > 0) ? P_1.Y : P_0.Y);
			vector = new Vector3(P_0.X, y, P_0.Z);
			vector2 = new Vector3(P_1.X, y, P_0.Z);
			vector3 = new Vector3(P_1.X, y, P_1.Z);
			vector4 = new Vector3(P_0.X, y, P_1.Z);
		}
		else
		{
			float z = ((P_5 > 0) ? P_1.Z : P_0.Z);
			vector = new Vector3(P_0.X, P_0.Y, z);
			vector2 = new Vector3(P_1.X, P_0.Y, z);
			vector3 = new Vector3(P_1.X, P_1.Y, z);
			vector4 = new Vector3(P_0.X, P_1.Y, z);
		}
		P_6.Add(new Struct316
		{
			vector3 = smethod_3206(vector),
			vector3_0 = smethod_3206(vector2),
			vector3_1 = smethod_3206(vector3),
			vector3_2 = P_2,
			bool_0 = true,
			@bool = true
		});
		P_6.Add(new Struct316
		{
			vector3 = smethod_3206(vector),
			vector3_0 = smethod_3206(vector3),
			vector3_1 = smethod_3206(vector4),
			vector3_2 = P_2,
			bool_0 = true,
			@bool = true
		});
	}

	internal static Vector3 smethod_3206(Vector3 P_0)
	{
		return new Vector3(0f - P_0.X, P_0.Y, P_0.Z);
	}

	public static void smethod_3207(in Struct315 f, (nint Actor, Vector3 Feet)[] targets)
	{
		array_2 = targets;
		if (targets.Length == 0)
		{
			dictionary_2_0 = null;
		}
		else
		{
			smethod_3211(f.@bool ? f.vector3_2 : new Vector3((float)f.double_0, (float)f.double_1, (float)f.double_2), new Vector3((float)f.double_3, (float)f.double_4, (float)f.double_5));
		}
	}

	public static bool smethod_3208(nint P_0)
	{
		Dictionary<nint, long> dictionary = dictionary_2_0;
		if (dictionary != null && dictionary.TryGetValue(P_0, out var value))
		{
			return stopwatch.ElapsedMilliseconds - value < 1000;
		}
		return false;
	}

	internal static IEnumerable<Vector3> smethod_3209(Vector3 P_0)
	{
		float[] array = array_3;
		foreach (float y in array)
		{
			Vector2[] array2 = array_4;
			for (int j = 0; j < array2.Length; j++)
			{
				Vector2 vector = array2[j];
				yield return P_0 + new Vector3(vector.X, y, vector.Y);
			}
		}
	}

	public static void smethod_3210(Vector3? P_0)
	{
		object obj;
		if (P_0.HasValue)
		{
			Vector3 valueOrDefault = P_0.GetValueOrDefault();
			obj = new StrongBox<Vector3>(valueOrDefault);
		}
		else
		{
			obj = null;
		}
		strongBox_1 = (StrongBox<Vector3>?)obj;
	}

	internal static void smethod_3211(Vector3 P_0, Vector3 P_1)
	{
		long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
		if (elapsedMilliseconds - @long < ((array_2.Length != 0) ? 80 : 150))
		{
			return;
		}
		(int, int, int, int, int, int) tuple = ((int)MathF.Floor(P_0.X), (int)MathF.Floor(P_0.Y), (int)MathF.Floor(P_0.Z), (int)MathF.Floor(P_1.X), (int)MathF.Floor(P_1.Y), (int)MathF.Floor(P_1.Z));
		(int, int, int, int, int, int) tuple2 = tuple;
		(int, int, int, int, int, int) tuple3 = valueTuple_6;
		if ((tuple2.Item1 == tuple3.Item1 && tuple2.Item2 == tuple3.Item2 && tuple2.Item3 == tuple3.Item3 && tuple2.Item4 == tuple3.Item4 && tuple2.Item5 == tuple3.Item5 && tuple2.Item6 == tuple3.Item6 && dictionary_2 != null && array_2.Length == 0 && strongBox_1 == null && elapsedMilliseconds - @long < 1000) || Interlocked.Exchange(ref int_2, 1) == 1)
		{
			return;
		}
		@long = elapsedMilliseconds;
		valueTuple_6 = tuple;
		bool @bool = Class726.smethod_3517();
		Task.Run(delegate
		{
			try
			{
				Dictionary<(int X, int Y, int Z), Struct309>? solid = smethod_3212(P_0, P_1, @bool);
				smethod_3202(solid);
				dictionary_2 = solid;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3706(), 256, StringDecryptor.Decode_3707());
			}
			finally
			{
				Interlocked.Exchange(ref int_2, 0);
			}
		});
	}

	internal static Dictionary<(int X, int Y, int Z), Struct309>? smethod_3212(Vector3 P_0, Vector3 P_1, bool P_2)
	{
		Class674 @class = new Class674();
		if (!@bool)
		{
			ClientCore.smethod_453();
			@bool = true;
		}
		@class.array = array_2;
		@class.dictionary_2 = new Dictionary<(int, int, int), Struct309?>();
		@class.hashSet_1 = new HashSet<(int, int, int)>();
		@class.hashSet_1_0 = new HashSet<(int, int, int)>();
		HashSet<(int, int, int)> hashSet = new HashSet<(int, int, int)>();
		if (!P_2)
		{
			Vector3 vector = P_1 + new Vector3(0f, 1.62f, 0f);
			smethod_3221(vector, P_0, hashSet);
			@class.method_1753(hashSet);
			float num = 1f;
			foreach (var item in hashSet)
			{
				Struct309? @struct = @class.method_1755(item);
				if (@struct.HasValue)
				{
					Struct309 valueOrDefault = @struct.GetValueOrDefault();
					if (smethod_3201(vector, P_0, new Vector3(item.Item1, (float)item.Item2 + valueOrDefault.method_1743(), item.Item3), new Vector3(item.Item1 + 1, (float)item.Item2 + valueOrDefault.method_1745(), item.Item3 + 1), out var num2) && num2 < num)
					{
						num = num2;
					}
				}
			}
			float num3 = Vector3.Distance(vector, P_0);
			if (num < 1f && num3 > 0.001f)
			{
				float num4 = MathF.Max(0f, num - 0.1f / num3);
				P_0 = vector + (P_0 - vector) * num4;
			}
			hashSet.Clear();
		}
		foreach (Vector3 item2 in @class.array.Select(((nint Actor, Vector3 Feet) t) => t.Feet).Append(P_1))
		{
			float[] array = Class670.array;
			foreach (float y in array)
			{
				Vector2[] array2 = array_0;
				for (int num6 = 0; num6 < array2.Length; num6++)
				{
					Vector2 vector2 = array2[num6];
					smethod_3221(P_0, item2 + new Vector3(vector2.X, y, vector2.Y), hashSet);
				}
			}
		}
		(nint, Vector3)[] array3 = @class.array;
		for (int num5 = 0; num5 < array3.Length; num5++)
		{
			foreach (Vector3 item3 in smethod_3209(array3[num5].Item2))
			{
				smethod_3221(P_0, item3, hashSet);
			}
		}
		StrongBox<Vector3> strongBox = strongBox_1;
		if (strongBox != null)
		{
			float[] array = array_5;
			foreach (float y2 in array)
			{
				Vector2[] array2 = array_6;
				for (int num6 = 0; num6 < array2.Length; num6++)
				{
					Vector2 vector3 = array2[num6];
					smethod_3221(P_0, strongBox.Value + new Vector3(vector3.X, y2, vector3.Y), hashSet);
				}
			}
		}
		@class.method_1753(hashSet);
		@class.dictionary_2_0 = new Dictionary<(int, int, int), Struct309>();
		foreach (var item4 in hashSet)
		{
			Struct309? @struct = @class.method_1755(item4);
			if (@struct.HasValue)
			{
				Struct309 valueOrDefault2 = @struct.GetValueOrDefault();
				if (!(P_0.X > (float)item4.Item1) || !(P_0.X < (float)(item4.Item1 + 1)) || !(P_0.Y > (float)item4.Item2 + valueOrDefault2.method_1743()) || !(P_0.Y < (float)item4.Item2 + valueOrDefault2.method_1745()) || !(P_0.Z > (float)item4.Item3) || !(P_0.Z < (float)(item4.Item3 + 1)))
				{
					@class.dictionary_2_0[item4] = valueOrDefault2;
				}
			}
		}
		if (@class.array.Length != 0)
		{
			long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
			Dictionary<nint, long> dictionary = new Dictionary<nint, long>();
			HashSet<(int, int, int)> hashSet2 = new HashSet<(int, int, int)>();
			array3 = @class.array;
			for (int num5 = 0; num5 < array3.Length; num5++)
			{
				(nint, Vector3) tuple = array3[num5];
				foreach (Vector3 item5 in smethod_3209(tuple.Item2))
				{
					hashSet2.Clear();
					smethod_3221(P_0, item5, hashSet2);
					if (@class.method_1756(P_0, item5, hashSet2))
					{
						dictionary[tuple.Item1] = elapsedMilliseconds;
						break;
					}
				}
			}
			dictionary_2_0 = dictionary;
		}
		return @class.dictionary_2_0;
	}

	internal static float smethod_3213(string P_0)
	{
		string text = P_0;
		int num = text.LastIndexOf(':');
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		if (text.StartsWith(StringDecryptor.Decode_1543(), StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(5);
		}
		int num2 = text.IndexOf('.');
		string text2 = ((num2 >= 0) ? text.Substring(0, num2) : text);
		if (text2.Contains(StringDecryptor.Decode_1544(), StringComparison.OrdinalIgnoreCase))
		{
			if (!text2.Contains(StringDecryptor.Decode_1545(), StringComparison.OrdinalIgnoreCase))
			{
				return 0.5f;
			}
			return 1f;
		}
		if (text2.Equals(StringDecryptor.Decode_1367(), StringComparison.OrdinalIgnoreCase) || text2.EndsWith(StringDecryptor.Decode_1386(), StringComparison.OrdinalIgnoreCase))
		{
			return 0.5625f;
		}
		if (text2.Contains(StringDecryptor.Decode_1546(), StringComparison.OrdinalIgnoreCase))
		{
			return 0.5f;
		}
		if (text2.Contains(StringDecryptor.Decode_148(), StringComparison.OrdinalIgnoreCase))
		{
			return 0.875f;
		}
		if (!smethod_3219(P_0))
		{
			return 1f;
		}
		return 0f;
	}

	internal static float smethod_3214(string P_0, ulong P_1)
	{
		if (P_0.Contains(StringDecryptor.Decode_1547(), StringComparison.OrdinalIgnoreCase) && !P_0.Contains(StringDecryptor.Decode_1548(), StringComparison.OrdinalIgnoreCase))
		{
			return 1f;
		}
		return smethod_3215(P_0, P_1)?.method_1745() ?? 0f;
	}

	internal static Struct309? smethod_3215(string P_0, ulong P_1)
	{
		if (P_1 == 0L)
		{
			return smethod_3216(P_0, 0uL);
		}
		if (int_3 != ClientCore.smethod_433())
		{
			concurrentDictionary_2.Clear();
			int_3 = ClientCore.smethod_433();
		}
		if (concurrentDictionary_2.TryGetValue(P_1, out var value))
		{
			return value;
		}
		Struct309? @struct = smethod_3216(P_0, P_1);
		if (concurrentDictionary_2.Count > 4096)
		{
			concurrentDictionary_2.Clear();
		}
		concurrentDictionary_2[P_1] = value;
		return @struct;
	}

	internal static Struct309? smethod_3216(string P_0, ulong P_1)
	{
		float num = smethod_3213(P_0);
		if (num <= 0f)
		{
			return null;
		}
		if (num >= 1f)
		{
			return new Struct309(0f, 1f);
		}
		if (P_0.Contains(StringDecryptor.Decode_1544(), StringComparison.OrdinalIgnoreCase) && smethod_3217(P_1))
		{
			return new Struct309(1f - num, 1f);
		}
		return new Struct309(0f, num);
	}

	internal static bool smethod_3217(ulong P_0)
	{
		if (P_0 == 0L)
		{
			return false;
		}
		byte[] array = ClientCore.smethod_160((nint)P_0, 48);
		if (array == null)
		{
			return false;
		}
		ulong num = BitConverter.ToUInt64(array, 8);
		ulong num2 = BitConverter.ToUInt64(array, 16);
		ulong num3 = BitConverter.ToUInt64(array, 32);
		ulong num4 = BitConverter.ToUInt64(array, 40);
		if (num < 65536 || num2 <= num || num2 - num > 64 || num3 < 65536 || num4 < num3 || num4 - num3 > 256)
		{
			return false;
		}
		byte[] array2 = ClientCore.smethod_160((nint)num, (int)(num2 - num));
		byte[] array3 = ClientCore.smethod_160((nint)num3, (int)(num4 - num3));
		if (array2 == null || array3 == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i * 2 + 1 < array2.Length && i * 8 + 7 < array3.Length; i++)
		{
			ushort num5 = BitConverter.ToUInt16(array2, i * 2);
			if (num5 == 7)
			{
				result = true;
			}
			if (num5 != 20)
			{
				continue;
			}
			ulong num6 = BitConverter.ToUInt64(array3, i * 8);
			byte[] array4 = ((num6 >= 65536) ? ClientCore.smethod_160((nint)(num6 + 8), 8) : null);
			if (array4 != null)
			{
				ushort num7 = BitConverter.ToUInt16(array4, 4);
				ushort num8 = BitConverter.ToUInt16(array4, 6);
				if (num7 + num8 == 1 && num7 <= 1 && num8 <= 1)
				{
					return num8 == 1;
				}
			}
		}
		return result;
	}

	internal static bool smethod_3218(Dictionary<(int X, int Y, int Z), Struct309> solid, int P_1, int P_2, int P_3, Struct309 P_4, int P_5, int P_6, int P_7)
	{
		if (!solid.TryGetValue((P_1 + P_5, P_2 + P_6, P_3 + P_7), out var value))
		{
			return false;
		}
		if (P_6 > 0)
		{
			if (P_4.method_1745() >= 1f)
			{
				return value.method_1743() <= 0f;
			}
			return false;
		}
		if (P_6 < 0)
		{
			if (P_4.method_1743() <= 0f)
			{
				return value.method_1745() >= 1f;
			}
			return false;
		}
		if (value.method_1743() <= P_4.method_1743())
		{
			return value.method_1745() >= P_4.method_1745();
		}
		return false;
	}

	internal static bool smethod_3219(string P_0)
	{
		string text = P_0;
		int num = text.LastIndexOf(':');
		if (num >= 0)
		{
			text = text.Substring(num + 1);
		}
		if (text.StartsWith(StringDecryptor.Decode_1543(), StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(5);
		}
		else if (text.StartsWith(StringDecryptor.Decode_1549(), StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(6);
		}
		int num2 = text.IndexOf('.');
		string text2 = ((num2 >= 0) ? text.Substring(0, num2) : text);
		if (hashSet_1_0.Contains(text2))
		{
			return true;
		}
		if (text.EndsWith(StringDecryptor.Decode_1550(), StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		if (text2.Equals(StringDecryptor.Decode_645(), StringComparison.OrdinalIgnoreCase) || text2.EndsWith(StringDecryptor.Decode_679(), StringComparison.OrdinalIgnoreCase) || text2.Contains(StringDecryptor.Decode_598(), StringComparison.OrdinalIgnoreCase) || text2.Contains(StringDecryptor.Decode_1551(), StringComparison.OrdinalIgnoreCase) || text2.EndsWith(StringDecryptor.Decode_1552(), StringComparison.OrdinalIgnoreCase) || text2.EndsWith(StringDecryptor.Decode_1553(), StringComparison.OrdinalIgnoreCase) || text2.Equals(StringDecryptor.Decode_1554(), StringComparison.OrdinalIgnoreCase) || text2.Equals(StringDecryptor.Decode_1555(), StringComparison.OrdinalIgnoreCase) || text2.Equals(StringDecryptor.Decode_1556(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (text2.Contains(StringDecryptor.Decode_594(), StringComparison.OrdinalIgnoreCase) || text2.Equals(StringDecryptor.Decode_649(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (hashSet_1.Contains(text2))
		{
			return true;
		}
		if (ClientCore.smethod_447(P_0))
		{
			return true;
		}
		string[] array = array_7;
		foreach (string value in array)
		{
			if (text2.Contains(value, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool smethod_3220(Vector3 P_0)
	{
		if (float.IsFinite(P_0.X) && float.IsFinite(P_0.Y))
		{
			return float.IsFinite(P_0.Z);
		}
		return false;
	}

	internal static void smethod_3221(Vector3 P_0, Vector3 P_1, HashSet<(int X, int Y, int Z)> cells)
	{
		if (smethod_3220(P_0) && smethod_3220(P_1))
		{
			Struct310 @struct = new Struct310(P_0, P_1);
			(int, int, int) cell;
			while (@struct.method_1749(out cell))
			{
				cells.Add(cell);
			}
		}
	}
}
