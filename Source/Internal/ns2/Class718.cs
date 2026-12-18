using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Direct2D1;
using Vortice.Mathematics;
using ns0;
using ns1;

namespace ns2;

internal static class Class718
{
	public enum Enum33
	{
		enum33,
		enum33_0,
		enum33_1,
		enum33_2,
		enum33_3,
		enum33_4,
		enum33_5,
		enum33_6
	}

	internal struct Struct326
	{
		public (float X1, float Y1, float X2, float Y2)[] array;

		public Enum33 enum33;

		public Vector3[]? array_0;

		public RectangleF? nullable_1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct327
	{
		public IReadOnlyCollection<string> iReadOnlyCollection_1;
	}

	internal static bool @bool;

	internal static bool[] array = new bool[8] { true, true, true, true, true, false, false, false };

	internal static bool bool_0;

	internal static readonly HashSet<string> hashSet_1 = new HashSet<string>(StringComparer.Ordinal)
	{
		StringDecryptor.Decode_1766(),
		StringDecryptor.Decode_1767(),
		StringDecryptor.Decode_1768(),
		StringDecryptor.Decode_1769(),
		StringDecryptor.Decode_1770(),
		StringDecryptor.Decode_1771(),
		StringDecryptor.Decode_1772(),
		StringDecryptor.Decode_1773(),
		StringDecryptor.Decode_1774(),
		StringDecryptor.Decode_1775(),
		StringDecryptor.Decode_1776(),
		StringDecryptor.Decode_1777(),
		StringDecryptor.Decode_1778(),
		StringDecryptor.Decode_1526(),
		StringDecryptor.Decode_1779(),
		StringDecryptor.Decode_1780(),
		StringDecryptor.Decode_1781(),
		StringDecryptor.Decode_1782(),
		StringDecryptor.Decode_1783(),
		StringDecryptor.Decode_1784(),
		StringDecryptor.Decode_1785(),
		StringDecryptor.Decode_1786(),
		StringDecryptor.Decode_1787(),
		StringDecryptor.Decode_1788(),
		StringDecryptor.Decode_1789(),
		StringDecryptor.Decode_151(),
		StringDecryptor.Decode_1790(),
		StringDecryptor.Decode_1791(),
		StringDecryptor.Decode_1792(),
		StringDecryptor.Decode_1793(),
		StringDecryptor.Decode_1794(),
		StringDecryptor.Decode_1795(),
		StringDecryptor.Decode_1796(),
		StringDecryptor.Decode_1797(),
		StringDecryptor.Decode_1798(),
		StringDecryptor.Decode_1799(),
		StringDecryptor.Decode_1800(),
		StringDecryptor.Decode_1801(),
		StringDecryptor.Decode_1802()
	};

	internal static readonly HashSet<string> hashSet_1_0 = new HashSet<string>(StringComparer.Ordinal)
	{
		StringDecryptor.Decode_729(),
		StringDecryptor.Decode_730(),
		StringDecryptor.Decode_1803(),
		StringDecryptor.Decode_731(),
		StringDecryptor.Decode_732(),
		StringDecryptor.Decode_922(),
		StringDecryptor.Decode_1804(),
		StringDecryptor.Decode_1805(),
		StringDecryptor.Decode_1806(),
		StringDecryptor.Decode_1807(),
		StringDecryptor.Decode_1808(),
		StringDecryptor.Decode_1809(),
		StringDecryptor.Decode_1810(),
		StringDecryptor.Decode_1811(),
		StringDecryptor.Decode_1812(),
		StringDecryptor.Decode_1813(),
		StringDecryptor.Decode_1814(),
		StringDecryptor.Decode_1815()
	};

	internal static readonly HashSet<string> hashSet_1_1 = new HashSet<string>(StringComparer.Ordinal)
	{
		StringDecryptor.Decode_1816(),
		StringDecryptor.Decode_1817(),
		StringDecryptor.Decode_1818(),
		StringDecryptor.Decode_1819(),
		StringDecryptor.Decode_1820(),
		StringDecryptor.Decode_1821()
	};

	internal static readonly HashSet<string> hashSet_1_2 = new HashSet<string>(StringComparer.Ordinal)
	{
		StringDecryptor.Decode_237(),
		StringDecryptor.Decode_1822(),
		StringDecryptor.Decode_1823(),
		StringDecryptor.Decode_1602(),
		StringDecryptor.Decode_1824(),
		StringDecryptor.Decode_1825(),
		StringDecryptor.Decode_1826(),
		StringDecryptor.Decode_1827(),
		StringDecryptor.Decode_1828(),
		StringDecryptor.Decode_1829(),
		StringDecryptor.Decode_1830(),
		StringDecryptor.Decode_1831(),
		StringDecryptor.Decode_1832(),
		StringDecryptor.Decode_1833(),
		StringDecryptor.Decode_1834(),
		StringDecryptor.Decode_1835(),
		StringDecryptor.Decode_1836(),
		StringDecryptor.Decode_1837(),
		StringDecryptor.Decode_719(),
		StringDecryptor.Decode_1838(),
		StringDecryptor.Decode_1839()
	};

	internal const string @string = "AABBShapeComponent";

	internal const int @int = 32;

	internal const long @long = 1000L;

	internal static readonly Dictionary<nint, (double W, double H, long Ms)> dictionary_2 = new Dictionary<nint, (double, double, long)>();

	internal static readonly Dictionary<string, (double W, double H)> dictionary_2_0 = new Dictionary<string, (double, double)>(StringComparer.Ordinal)
	{
		[StringDecryptor.Decode_523()] = (0.4, 0.7),
		[StringDecryptor.Decode_525()] = (0.4, 0.5),
		[StringDecryptor.Decode_1774()] = (0.6, 1.7),
		[StringDecryptor.Decode_1775()] = (1.4, 0.9),
		[StringDecryptor.Decode_1776()] = (0.7, 0.5),
		[StringDecryptor.Decode_1777()] = (0.6, 2.9),
		[StringDecryptor.Decode_1526()] = (1.0, 1.0),
		[StringDecryptor.Decode_1779()] = (1.0, 1.0),
		[StringDecryptor.Decode_1781()] = (4.0, 4.0),
		[StringDecryptor.Decode_1786()] = (1.95, 2.2),
		[StringDecryptor.Decode_1797()] = (0.9, 2.9),
		[StringDecryptor.Decode_1840()] = (1.4, 2.9),
		[StringDecryptor.Decode_1841()] = (0.9, 1.4),
		[StringDecryptor.Decode_1842()] = (0.9, 1.4),
		[StringDecryptor.Decode_1843()] = (0.9, 0.9),
		[StringDecryptor.Decode_1844()] = (0.9, 1.3),
		[StringDecryptor.Decode_1845()] = (1.4, 1.6),
		[StringDecryptor.Decode_1846()] = (1.4, 1.6),
		[StringDecryptor.Decode_1847()] = (1.4, 1.6),
		[StringDecryptor.Decode_1848()] = (0.6, 0.85),
		[StringDecryptor.Decode_1432()] = (0.6, 0.7),
		[StringDecryptor.Decode_1849()] = (0.6, 0.7),
		[StringDecryptor.Decode_1850()] = (0.6, 0.7),
		[StringDecryptor.Decode_1851()] = (0.95, 0.95),
		[StringDecryptor.Decode_1852()] = (0.95, 0.95),
		[StringDecryptor.Decode_1853()] = (0.7, 0.6),
		[StringDecryptor.Decode_1854()] = (0.5, 0.9),
		[StringDecryptor.Decode_1790()] = (0.4, 0.3),
		[StringDecryptor.Decode_1791()] = (0.4, 0.3),
		[StringDecryptor.Decode_1782()] = (0.9, 0.5),
		[StringDecryptor.Decode_1788()] = (0.85, 0.85),
		[StringDecryptor.Decode_1789()] = (2.0, 2.0),
		[StringDecryptor.Decode_151()] = (1.0, 1.0),
		[StringDecryptor.Decode_1794()] = (1.4, 1.4),
		[StringDecryptor.Decode_1795()] = (1.4, 1.4),
		[StringDecryptor.Decode_1796()] = (0.7, 2.4),
		[StringDecryptor.Decode_1800()] = (1.0, 3.0),
		[StringDecryptor.Decode_1801()] = (13.0, 4.0),
		[StringDecryptor.Decode_1798()] = (0.6, 1.8),
		[StringDecryptor.Decode_1787()] = (0.4, 0.8),
		[StringDecryptor.Decode_1764()] = (2.0, 2.0),
		[StringDecryptor.Decode_245()] = (0.98, 0.98),
		[StringDecryptor.Decode_1765()] = (0.98, 0.7),
		[StringDecryptor.Decode_1816()] = (1.4, 0.455),
		[StringDecryptor.Decode_1817()] = (1.4, 0.455),
		[StringDecryptor.Decode_1818()] = (0.98, 0.7),
		[StringDecryptor.Decode_1819()] = (0.98, 0.7),
		[StringDecryptor.Decode_1820()] = (0.98, 0.7),
		[StringDecryptor.Decode_1821()] = (0.98, 0.7),
		[StringDecryptor.Decode_1855()] = (0.6, 1.9),
		[StringDecryptor.Decode_403()] = (0.5, 1.975),
		[StringDecryptor.Decode_1856()] = (0.6, 1.9),
		[StringDecryptor.Decode_1857()] = (0.6, 1.9),
		[StringDecryptor.Decode_1858()] = (1.2, 0.4),
		[StringDecryptor.Decode_1859()] = (1.3, 1.4),
		[StringDecryptor.Decode_1860()] = (1.3, 1.25),
		[StringDecryptor.Decode_1861()] = (0.9, 1.87),
		[StringDecryptor.Decode_1862()] = (0.9, 1.3),
		[StringDecryptor.Decode_1863()] = (0.75, 0.42),
		[StringDecryptor.Decode_1864()] = (0.5, 0.5),
		[StringDecryptor.Decode_1865()] = (0.35, 0.6),
		[StringDecryptor.Decode_1866()] = (1.9, 1.75),
		[StringDecryptor.Decode_1867()] = (1.7, 2.375),
		[StringDecryptor.Decode_1868()] = (0.7, 0.65),
		[StringDecryptor.Decode_1869()] = (0.5, 1.0),
		[StringDecryptor.Decode_1870()] = (0.9, 0.6),
		[StringDecryptor.Decode_526()] = (0.5, 0.3),
		[StringDecryptor.Decode_527()] = (0.5, 0.5),
		[StringDecryptor.Decode_529()] = (0.8, 0.8),
		[StringDecryptor.Decode_1871()] = (0.4, 0.4),
		[StringDecryptor.Decode_1872()] = (0.9, 1.7),
		[StringDecryptor.Decode_1873()] = (0.7, 1.9),
		[StringDecryptor.Decode_1874()] = (4.0, 4.0)
	};

	internal static readonly Color4[] array_0 = new Color4[8]
	{
		new Color4(1f, 0.3f, 0.3f),
		new Color4(0.4f, 0.9f, 0.4f),
		new Color4(1f, 0.85f, 0.3f),
		new Color4(0.85f, 0.4f, 1f),
		new Color4(1f, 0.5f, 0.15f),
		new Color4(0.4f, 0.75f, 1f),
		new Color4(0.85f, 0.8f, 0.65f),
		new Color4(1f, 1f, 1f)
	};

	internal static OverlayGpu.Camera camera;

	internal static readonly OverlayGpu.Batch batch = new OverlayGpu.Batch();

	internal static readonly List<Struct326> list_1 = new List<Struct326>();

	internal static readonly List<Vector2> list_1_0 = new List<Vector2>(24);

	internal static readonly Dictionary<nint, (double X, double Y, double Z, long Ms)> dictionary_2_1 = new Dictionary<nint, (double, double, double, long)>();

	internal const double @double = 0.35;

	internal const double double_0 = 4.0;

	internal static readonly (int A, int B)[] array_1 = new(int, int)[12]
	{
		(0, 1),
		(2, 3),
		(4, 5),
		(6, 7),
		(0, 2),
		(1, 3),
		(4, 6),
		(5, 7),
		(0, 4),
		(1, 5),
		(2, 6),
		(3, 7)
	};

	internal static readonly Dictionary<nint, (double X, double Y, double Z, long Ms)> dictionary_2_2 = new Dictionary<nint, (double, double, double, long)>();

	[SpecialName]
	public static bool smethod_3448()
	{
		return @bool;
	}

	internal static (double W, double H)? smethod_3449(nint P_0, double P_1, double P_2, double P_3)
	{
		lock (dictionary_2)
		{
			return smethod_3450(P_0, P_1, P_2, P_3);
		}
	}

	internal static (double W, double H)? smethod_3450(nint P_0, double P_1, double P_2, double P_3)
	{
		long tickCount = Environment.TickCount64;
		if (dictionary_2.TryGetValue(P_0, out (double, double, long) value) && tickCount - value.Item3 < 1000)
		{
			return (value.Item1, value.Item2);
		}
		(double, double)? result = null;
		nint num = Class99.smethod_133(P_0, StringDecryptor.Decode_1763(), 32, false);
		if (num != IntPtr.Zero)
		{
			byte[] array = ClientCore.smethod_160(num, 32);
			if (array != null)
			{
				float num2 = BitConverter.ToSingle(array, 0);
				float num3 = BitConverter.ToSingle(array, 4);
				float num4 = BitConverter.ToSingle(array, 8);
				float num5 = BitConverter.ToSingle(array, 24);
				float num6 = BitConverter.ToSingle(array, 28);
				if (num5 > 0.05f && num5 < 20f && num6 > 0.05f && num6 < 20f && Math.Abs((double)num2 + (double)num5 * 0.5 - P_1) < 1.0 && Math.Abs((double)num4 + (double)num5 * 0.5 - P_3) < 1.0 && Math.Abs((double)num3 - P_2) < 2.5)
				{
					result = (num5, num6);
				}
			}
		}
		if (result.HasValue)
		{
			dictionary_2[P_0] = (result.Value.Item1, result.Value.Item2, tickCount);
		}
		if (dictionary_2.Count > 1024)
		{
			dictionary_2.Clear();
		}
		return result;
	}

	public static Enum33 smethod_3451(string P_0)
	{
		if (hashSet_1_2.Contains(P_0))
		{
			return Enum33.enum33_6;
		}
		if (P_0 == StringDecryptor.Decode_1764())
		{
			return Enum33.enum33_2;
		}
		if ((P_0 == StringDecryptor.Decode_245() || P_0 == StringDecryptor.Decode_1765()) ? true : false)
		{
			return Enum33.enum33_3;
		}
		if (P_0 == StringDecryptor.Decode_403())
		{
			return Enum33.enum33_5;
		}
		if (hashSet_1_0.Contains(P_0))
		{
			return Enum33.enum33_1;
		}
		if (hashSet_1_1.Contains(P_0))
		{
			return Enum33.enum33_4;
		}
		if (hashSet_1.Contains(P_0))
		{
			return Enum33.enum33;
		}
		return Enum33.enum33_0;
	}

	public static bool smethod_3452(bool P_0)
	{
		if (P_0 && !@bool)
		{
			@bool = true;
			HashHelper.smethod_2389(StringDecryptor.Decode_1292(), true);
			HashHelper.smethod_2391();
		}
		else if (!P_0 && @bool)
		{
			@bool = false;
			lock (list_1)
			{
				list_1.Clear();
			}
			HashHelper.smethod_2389(StringDecryptor.Decode_1292(), false);
			HashHelper.smethod_2391();
		}
		return true;
	}

	public static bool smethod_3453(bool P_0, bool[] P_1, int P_2 = 1)
	{
		bool_0 = P_2 == 0;
		array = (bool[])P_1.Clone();
		return smethod_3452(P_0);
	}

	internal static (double X, double Y, double Z) smethod_3454(Dictionary<nint, (double X, double Y, double Z, long Ms)> track, in ClientCore.Struct28 a, long P_2)
	{
		double num = a.method_342();
		double num2 = a.method_344();
		double num3 = a.method_346();
		if (track.TryGetValue(a.method_338(), out (double, double, double, long) value) && Math.Abs(value.Item1 - num) + Math.Abs(value.Item2 - num2) + Math.Abs(value.Item3 - num3) < 4.0)
		{
			num = value.Item1 + (num - value.Item1) * 0.35;
			num2 = value.Item2 + (num2 - value.Item2) * 0.35;
			num3 = value.Item3 + (num3 - value.Item3) * 0.35;
		}
		track[a.method_338()] = (num, num2, num3, P_2);
		if (track.Count > 512)
		{
			List<nint> list = new List<nint>();
			foreach (KeyValuePair<nint, (double, double, double, long)> item in track)
			{
				if (P_2 - item.Value.Item4 > 2000)
				{
					list.Add(item.Key);
				}
			}
			foreach (nint item2 in list)
			{
				track.Remove(item2);
			}
		}
		return (X: num, Y: num2, Z: num3);
	}

	internal static (double W, double H) smethod_3455(in ClientCore.Struct28 a, Enum33 P_1)
	{
		(double, double)? tuple = smethod_3449(a.method_338(), a.method_342(), a.method_344(), a.method_346());
		if (!tuple.HasValue)
		{
			if (!dictionary_2_0.TryGetValue(a.method_340(), out (double, double) value))
			{
				if (P_1 != Enum33.enum33_1)
				{
					return (W: 0.6, H: 1.8);
				}
				return (W: 0.25, H: 0.25);
			}
			return value;
		}
		return tuple.GetValueOrDefault();
	}

	internal static (double W, double H) smethod_3456(in ClientCore.Struct28 a, Enum33 P_1)
	{
		return smethod_3455(in a, P_1);
	}

	internal static Color4 smethod_3457(Enum33 P_0)
	{
		return array_0[(int)P_0];
	}

	internal static bool[] smethod_3458(IReadOnlyCollection<string> P_0)
	{
		Struct327 @struct = default(Struct327);
		@struct.iReadOnlyCollection_1 = P_0;
		bool[] obj = new bool[Enum.GetValues<Enum33>().Length];
		obj[0] = smethod_3462(StringDecryptor.Decode_239(), ref @struct);
		obj[1] = smethod_3462(StringDecryptor.Decode_240(), ref @struct);
		obj[2] = smethod_3462(StringDecryptor.Decode_242(), ref @struct);
		obj[3] = smethod_3462(StringDecryptor.Decode_244(), ref @struct);
		obj[4] = smethod_3462(StringDecryptor.Decode_245(), ref @struct);
		obj[5] = smethod_3462(StringDecryptor.Decode_247(), ref @struct);
		obj[6] = smethod_3462(StringDecryptor.Decode_403(), ref @struct);
		return obj;
	}

	internal static void smethod_3459(in Struct214 proj, double P_1, double P_2, bool[] P_3, List<(float X, float Y, string Name, double Dist)> tags)
	{
		long tickCount = Environment.TickCount64;
		foreach (ClientCore.Struct28 item7 in ClientCore.smethod_196())
		{
			ClientCore.Struct28 a = item7;
			Enum33 @enum = smethod_3451(a.method_340());
			if (@enum != Enum33.enum33_6 && P_3[(int)@enum])
			{
				(double X, double Y, double Z) tuple = smethod_3454(dictionary_2_2, in a, tickCount);
				double item = tuple.X;
				double item2 = tuple.Y;
				double item3 = tuple.Z;
				double item4 = smethod_3455(in a, @enum).H;
				double num = proj.method_1383(item, item2 + item4 * 0.5, item3);
				if (!(num > P_1) && proj.method_1384(item, item2 + item4 + P_2, item3, out var item5, out var item6))
				{
					tags.Add((item5, item6, Class750.smethod_3604(a.method_340()), num));
				}
			}
		}
	}

	internal static void smethod_3460()
	{
		if (!@bool)
		{
			return;
		}
		Struct214? @struct = Struct214.smethod_2375();
		if (@struct.HasValue)
		{
			Struct214 valueOrDefault = @struct.GetValueOrDefault();
			List<ClientCore.Struct28> list = ClientCore.smethod_196();
			long tickCount = Environment.TickCount64;
			bool flag = bool_0 || Class720.smethod_3473();
			bool flag2 = !flag && OverlayGpu.Available;
			lock (list_1)
			{
				list_1.Clear();
				if (flag2)
				{
					camera = valueOrDefault.method_1382();
				}
				foreach (ClientCore.Struct28 item9 in list)
				{
					ClientCore.Struct28 a = item9;
					Enum33 @enum = smethod_3451(a.method_340());
					if (@enum == Enum33.enum33_6 || !Class718.array[(int)@enum])
					{
						continue;
					}
					(double X, double Y, double Z) tuple = smethod_3454(dictionary_2_1, in a, tickCount);
					double item = tuple.X;
					double item2 = tuple.Y;
					double item3 = tuple.Z;
					(double W, double H) tuple2 = smethod_3455(in a, @enum);
					double item4 = tuple2.W;
					double item5 = tuple2.H;
					double num = item4 * 0.5;
					if (flag2)
					{
						Vector3[] array = new Vector3[8];
						for (int i = 0; i < 8; i++)
						{
							array[i] = new Vector3((float)(item + (((i & 1) == 0) ? (0.0 - num) : num) - valueOrDefault.@double), (float)(item2 + (((i & 2) == 0) ? 0.0 : item5) - valueOrDefault.double_0), (float)(item3 + (((i & 4) == 0) ? (0.0 - num) : num) - valueOrDefault.double_1));
						}
						list_1.Add(new Struct326
						{
							array = Array.Empty<(float, float, float, float)>(),
							enum33 = @enum,
							array_0 = array
						});
						continue;
					}
					(float, float, bool)[] array2 = new(float, float, bool)[8];
					for (int j = 0; j < 8; j++)
					{
						float item7;
						float item8;
						bool item6 = valueOrDefault.method_1384(item + (((j & 1) == 0) ? (0.0 - num) : num), item2 + (((j & 2) == 0) ? 0.0 : item5), item3 + (((j & 4) == 0) ? (0.0 - num) : num), out item7, out item8);
						array2[j] = (item7, item8, item6);
					}
					if (flag)
					{
						float num2 = float.MaxValue;
						float num3 = float.MaxValue;
						float num4 = float.MinValue;
						float num5 = float.MinValue;
						int num6 = 0;
						(float, float, bool)[] array3 = array2;
						for (int k = 0; k < array3.Length; k++)
						{
							(float, float, bool) tuple3 = array3[k];
							if (tuple3.Item3)
							{
								num6++;
								num2 = Math.Min(num2, tuple3.Item1);
								num3 = Math.Min(num3, tuple3.Item2);
								num4 = Math.Max(num4, tuple3.Item1);
								num5 = Math.Max(num5, tuple3.Item2);
							}
						}
						if (num6 != 0)
						{
							list_1.Add(new Struct326
							{
								array = Array.Empty<(float, float, float, float)>(),
								enum33 = @enum,
								nullable_1 = new RectangleF(num2, num3, Math.Max(2f, num4 - num2), Math.Max(2f, num5 - num3))
							});
						}
						continue;
					}
					List<(float, float, float, float)> list2 = new List<(float, float, float, float)>(12);
					(int, int)[] array4 = array_1;
					for (int k = 0; k < array4.Length; k++)
					{
						var (num7, num8) = array4[k];
						if (array2[num7].Item3 && array2[num8].Item3)
						{
							list2.Add((array2[num7].Item1, array2[num7].Item2, array2[num8].Item1, array2[num8].Item2));
						}
					}
					if (list2.Count != 0)
					{
						list_1.Add(new Struct326
						{
							array = list2.ToArray(),
							enum33 = @enum
						});
					}
				}
				return;
			}
		}
		lock (list_1)
		{
			list_1.Clear();
		}
	}

	public static void smethod_3461(DirectRenderContext P_0)
	{
		if (!@bool)
		{
			return;
		}
		Class720.Struct328 @struct = Class720.smethod_3472();
		ID2D1Bitmap iD2D1Bitmap = Class720.smethod_3474(P_0);
		lock (list_1)
		{
			if (iD2D1Bitmap != null)
			{
				foreach (Struct326 item in list_1)
				{
					RectangleF? nullable_ = item.nullable_1;
					if (nullable_.HasValue)
					{
						RectangleF valueOrDefault = nullable_.GetValueOrDefault();
						P_0.DrawBitmap(iD2D1Bitmap, new RectangleF(valueOrDefault.X, valueOrDefault.Y, Math.Max(10f, valueOrDefault.Width), Math.Max(10f, valueOrDefault.Height)));
					}
				}
				return;
			}
			batch.Clear();
			batch.Cam = camera;
			batch.GlowGain = @struct.method_1893();
			foreach (Struct326 item2 in list_1)
			{
				Vector3[] array = item2.array_0;
				if (array == null)
				{
					continue;
				}
				Color4 color = array_0[(int)item2.enum33];
				if (@struct.method_1885())
				{
					Vector4 color2 = new Vector4(color.R, color.G, color.B, @struct.method_1887());
					(int, int, int, int)[] boxFaces = OverlayGpu.BoxFaces;
					for (int i = 0; i < boxFaces.Length; i++)
					{
						var (num, num2, num3, num4) = boxFaces[i];
						batch.AddQuad(array[num], array[num2], array[num3], array[num4], color2);
					}
				}
				if (@struct.method_1883())
				{
					Vector4 color3 = new Vector4(color.R, color.G, color.B, 1f);
					(int, int, int, int)[] boxEdges = OverlayGpu.BoxEdges;
					for (int i = 0; i < boxEdges.Length; i++)
					{
						var (num5, num6, _, _) = boxEdges[i];
						batch.Lines.Add(new OverlayGpu.Line(array[num5], array[num6], color3, @struct.method_1881(), @struct.method_1889() ? @struct.method_1891() : 0f));
					}
				}
			}
			if (!batch.IsEmpty)
			{
				OverlayGpu.TryDraw(P_0, batch);
			}
			if (@struct.method_1889() && @struct.method_1883() && P_0.BeginGlow())
			{
				foreach (Struct326 item3 in list_1)
				{
					if (item3.array_0 != null)
					{
						continue;
					}
					Color4 color4 = array_0[(int)item3.enum33];
					Color4 color5 = new Color4(color4.R, color4.G, color4.B);
					RectangleF? nullable_ = item3.nullable_1;
					if (nullable_.HasValue)
					{
						RectangleF valueOrDefault2 = nullable_.GetValueOrDefault();
						P_0.DrawRectangle(valueOrDefault2, color5, @struct.method_1881() + 2f);
						continue;
					}
					list_1_0.Clear();
					(float, float, float, float)[] array2 = item3.array;
					for (int i = 0; i < array2.Length; i++)
					{
						(float, float, float, float) tuple3 = array2[i];
						list_1_0.Add(new Vector2(tuple3.Item1, tuple3.Item2));
						list_1_0.Add(new Vector2(tuple3.Item3, tuple3.Item4));
					}
					P_0.DrawSegments(list_1_0, color5, @struct.method_1881() + 2f);
				}
				P_0.EndGlowScaled(@struct.method_1893());
			}
			foreach (Struct326 item4 in list_1)
			{
				if (item4.array_0 != null)
				{
					continue;
				}
				Color4 color6 = array_0[(int)item4.enum33];
				Color4 color7 = new Color4(color6.R, color6.G, color6.B);
				RectangleF? nullable_ = item4.nullable_1;
				if (nullable_.HasValue)
				{
					RectangleF valueOrDefault3 = nullable_.GetValueOrDefault();
					if (@struct.method_1885())
					{
						P_0.FillRectangle(valueOrDefault3, new Color4(color6.R, color6.G, color6.B, @struct.method_1887()));
					}
					if (@struct.method_1883())
					{
						P_0.DrawRectangle(valueOrDefault3, color7, @struct.method_1881());
					}
				}
				else if (@struct.method_1883())
				{
					(float, float, float, float)[] array2 = item4.array;
					for (int i = 0; i < array2.Length; i++)
					{
						(float, float, float, float) tuple4 = array2[i];
						P_0.DrawLine(tuple4.Item1, tuple4.Item2, tuple4.Item3, tuple4.Item4, color7, @struct.method_1881());
					}
				}
			}
		}
	}

	[CompilerGenerated]
	internal static bool smethod_3462(string P_0, ref Struct327 P_1)
	{
		foreach (string item in P_1.iReadOnlyCollection_1)
		{
			if (string.Equals(item, P_0, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
