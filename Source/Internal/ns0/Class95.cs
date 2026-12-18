using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

internal static class Class95
{
	internal struct Struct25
	{
		public Vector3 vector3;

		public byte @byte;

		public byte byte_0;

		public byte byte_1;

		public long @long;
	}

	[CompilerGenerated]
	internal static class Class96
	{
		public static ThreadStart threadStart;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class97
	{
		public static readonly Class97 class97 = new Class97();

		public static Comparison<(int Id, int N)> comparison_1;

		internal int method_314((int Id, int N) x, (int Id, int N) y)
		{
			return y.N.CompareTo(x.N);
		}
	}

	internal const float @float = 1f;

	internal const long @long = 5000L;

	internal const long long_0 = 5000L;

	internal static readonly object @object = new object();

	internal static readonly Dictionary<long, Struct25> dictionary_2 = new Dictionary<long, Struct25>();

	internal static readonly Dictionary<nint, long> dictionary_2_0 = new Dictionary<nint, long>();

	internal static readonly Dictionary<long, nint> dictionary_2_1 = new Dictionary<long, nint>();

	internal static readonly Stopwatch stopwatch = Stopwatch.StartNew();

	internal static Thread? thread;

	internal static int @int;

	internal static nint nint;

	internal static long long_1;

	internal static long long_2;

	internal static int int_0;

	internal static int int_1;

	internal static int int_2;

	internal static int int_3;

	internal static float float_0 = float.MaxValue;

	internal static int[]? array;

	[SpecialName]
	public static bool smethod_122()
	{
		return ClientCore.smethod_716();
	}

	public static void smethod_123()
	{
		if (!ClientCore.smethod_716())
		{
			return;
		}
		lock (@object)
		{
			if (thread == null)
			{
				thread = new Thread(smethod_124)
				{
					IsBackground = true,
					Name = StringDecryptor.Decode_502()
				};
				thread.Start();
			}
		}
	}

	internal static void smethod_124()
	{
		try
		{
			while (ClientCore.smethod_716())
			{
				try
				{
					smethod_125();
				}
				catch
				{
				}
				try
				{
					Class83.smethod_72();
				}
				catch
				{
				}
				try
				{
					Class94.smethod_116();
				}
				catch
				{
				}
				Thread.Sleep(1);
			}
		}
		finally
		{
			lock (@object)
			{
				thread = null;
				dictionary_2.Clear();
				dictionary_2_0.Clear();
				dictionary_2_1.Clear();
				nint = IntPtr.Zero;
			}
		}
	}

	internal static void smethod_125()
	{
		nint num = ClientCore.smethod_718();
		if (num == IntPtr.Zero)
		{
			return;
		}
		if (num != nint)
		{
			nint = default!;
			@int = 0;
		}
		long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
		for (int i = 0; i < 1024; i++)
		{
			nint num2 = num + (@int & 0x3FF) * 32;
			byte[] array = ClientCore.smethod_160(num2, 32);
			if (array == null || BitConverter.ToInt32(array, 0) != 1)
			{
				break;
			}
			ClientCore.smethod_164(num2, new byte[4]);
			@int++;
			Vector3 vector = new Vector3(BitConverter.ToSingle(array, 16), BitConverter.ToSingle(array, 20), BitConverter.ToSingle(array, 24));
			if (!float.IsFinite(vector.X) || !float.IsFinite(vector.Y) || !float.IsFinite(vector.Z))
			{
				continue;
			}
			int num3 = BitConverter.ToInt32(array, 4);
			long key = BitConverter.ToInt64(array, 8);
			switch (num3)
			{
			case 19:
				int_2++;
				break;
			case 111:
				int_1++;
				break;
			default:
				int_0++;
				break;
			}
			lock (@object)
			{
				if (num3 == 111)
				{
					int num4 = array[28] | (array[29] << 8);
					if ((num4 & 7) == 7)
					{
						goto IL_01ae;
					}
					if (dictionary_2.TryGetValue(key, out var value))
					{
						if ((num4 & 1) == 0)
						{
							vector.X = value.vector3.X;
						}
						if ((num4 & 2) == 0)
						{
							vector.Y = value.vector3.Y;
						}
						if ((num4 & 4) == 0)
						{
							vector.Z = value.vector3.Z;
						}
						goto IL_01ae;
					}
				}
				else
				{
					dictionary_2[key] = new Struct25
					{
						vector3 = vector,
						@byte = array[28],
						byte_0 = array[29],
						byte_1 = array[30],
						@long = elapsedMilliseconds
					};
				}
				goto end_IL_0126;
				IL_01ae:
				dictionary_2[key] = new Struct25
				{
					vector3 = vector,
					@long = elapsedMilliseconds
				};
				end_IL_0126:;
			}
		}
		if (elapsedMilliseconds - long_1 < 1000)
		{
			return;
		}
		long_1 = elapsedMilliseconds;
		if (elapsedMilliseconds - long_2 >= 10000)
		{
			long_2 = elapsedMilliseconds;
			ClientCore.smethod_739();
			smethod_126();
			lock (@object)
			{
				if (dictionary_2.Count > 0)
				{
					ClientCore.smethod_736();
					ClientCore.smethod_729();
					int_0 = (int_1 = (int_2 = (int_3 = 0)));
					float_0 = float.MaxValue;
				}
			}
		}
		lock (@object)
		{
			List<long> list = new List<long>();
			foreach (KeyValuePair<long, Struct25> item in dictionary_2)
			{
				if (elapsedMilliseconds - item.Value.@long > 5000)
				{
					list.Add(item.Key);
				}
			}
			foreach (long item2 in list)
			{
				dictionary_2.Remove(item2);
				if (dictionary_2_1.Remove(item2, out var value2))
				{
					dictionary_2_0.Remove(value2);
				}
			}
		}
	}

	internal static void smethod_126()
	{
		int[] array = ClientCore.smethod_727();
		if (array == null)
		{
			return;
		}
		List<(int, int)> list = new List<(int, int)>();
		for (int i = 0; i < 256; i++)
		{
			int num = array[i];
			int[]? obj = Class95.array;
			int num2 = num - ((obj != null) ? obj[i] : 0);
			if (num2 > 0)
			{
				list.Add((i, num2));
			}
		}
		Class95.array = array;
		list.Sort(((int Id, int N) x, (int Id, int N) y) => y.N.CompareTo(x.N));
		_ = list.Count;
		_ = 0;
	}

	public static bool smethod_127(nint P_0, Vector3 P_1, out Vector3 P_2, out long P_3)
	{
		P_2 = default(Vector3);
		P_3 = 0L;
		if (P_0 == IntPtr.Zero || !smethod_122())
		{
			return false;
		}
		smethod_123();
		long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
		lock (@object)
		{
			if (dictionary_2_0.TryGetValue(P_0, out var value) && dictionary_2.TryGetValue(value, out var value2))
			{
				if (elapsedMilliseconds - value2.@long > 5000)
				{
					return false;
				}
				P_2 = value2.vector3;
				P_3 = elapsedMilliseconds - value2.@long;
				return true;
			}
			long num = 0L;
			float num2 = 1f;
			float num3 = float.MaxValue;
			foreach (KeyValuePair<long, Struct25> item in dictionary_2)
			{
				if (elapsedMilliseconds - item.Value.@long <= 5000 && !dictionary_2_1.ContainsKey(item.Key))
				{
					float num4 = Vector3.DistanceSquared(item.Value.vector3, P_1);
					num3 = Math.Min(num3, num4);
					if (num4 < num2)
					{
						num2 = num4;
						num = item.Key;
					}
				}
			}
			if (num == 0L)
			{
				int_3++;
				if (num3 != float.MaxValue)
				{
					float_0 = Math.Min(float_0, MathF.Sqrt(num3));
				}
				return false;
			}
			if (dictionary_2_0.Remove(P_0, out var value3))
			{
				dictionary_2_1.Remove(value3);
			}
			dictionary_2_0[P_0] = value;
			dictionary_2_1[num] = P_0;
			Struct25 @struct = dictionary_2[num];
			P_2 = @struct.vector3;
			P_3 = elapsedMilliseconds - @struct.@long;
			return true;
		}
	}

	public static bool smethod_128(nint P_0, Vector3 P_1, out long P_2)
	{
		smethod_127(P_0, P_1, out var _, out var _);
		lock (@object)
		{
			return dictionary_2_0.TryGetValue(P_0, out P_2);
		}
	}

	public static void smethod_129(ICollection<nint> P_0)
	{
		lock (@object)
		{
			List<nint> list = new List<nint>();
			foreach (nint key in dictionary_2_0.Keys)
			{
				if (!P_0.Contains(key))
				{
					list.Add(key);
				}
			}
			foreach (nint item in list)
			{
				if (dictionary_2_0.Remove(item, out var value))
				{
					dictionary_2_1.Remove(value);
				}
			}
		}
	}
}
