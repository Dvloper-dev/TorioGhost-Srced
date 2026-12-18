using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace ns2;

internal sealed class Class668
{
	internal sealed class Class669
	{
		public nint nint;

		public long @long;

		public int @int;

		public long long_0;

		public string? @string;

		public Dictionary<string, nint>? dictionary_2;

		public long long_1;

		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector3 vector3_1;

		public double @double = -1.0;

		public double double_0 = -1.0;

		public Vector3 vector3_2;

		public float @float;

		public float float_0 = float.NaN;

		public double double_1 = -1.0;

		public bool @bool;
	}

	public const float @float = 0.05859375f;

	public const float float_0 = 1.62f;

	internal const double @double = 0.05;

	internal const long @long = 400L;

	internal static readonly string[] array = new string[9]
	{
		StringDecryptor.Decode_1390(),
		StringDecryptor.Decode_1391(),
		StringDecryptor.Decode_1392(),
		StringDecryptor.Decode_1454(),
		StringDecryptor.Decode_1542(),
		StringDecryptor.Decode_1393(),
		StringDecryptor.Decode_1403(),
		StringDecryptor.Decode_1394(),
		StringDecryptor.Decode_1404()
	};

	internal Dictionary<nint, Class669> dictionary_2 = new Dictionary<nint, Class669>();

	[CompilerGenerated]
	internal static bool @bool = false;

	internal long long_0;

	internal static readonly string[] array_0 = new string[6]
	{
		StringDecryptor.Decode_1390(),
		StringDecryptor.Decode_1391(),
		StringDecryptor.Decode_1393(),
		StringDecryptor.Decode_1403(),
		StringDecryptor.Decode_1394(),
		StringDecryptor.Decode_1404()
	};

	internal static readonly ConcurrentDictionary<nint, (float[] M, long Ms)> concurrentDictionary_2 = new ConcurrentDictionary<nint, (float[], long)>();

	internal static readonly ConcurrentDictionary<nint, long> concurrentDictionary_2_0 = new ConcurrentDictionary<nint, long>();

	public static readonly Dictionary<string, nint> dictionary_2_0 = new Dictionary<string, nint>();

	internal const int @int = 4;

	internal static readonly long long_1 = Stopwatch.Frequency * 4 / 1000;

	internal static readonly object @object = new object();

	internal static readonly Dictionary<nint, (Dictionary<string, nint> Bones, long Ms)> dictionary_2_1 = new Dictionary<nint, (Dictionary<string, nint>, long)>();

	internal static long long_2;

	internal static int int_0;

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_3186()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3187(bool P_0)
	{
		@bool = P_0;
	}

	public List<(nint Actor, Class669 Track)> method_1741(List<(float X, float Y, float Z, nint Ptr, string Name)> entities, double P_1)
	{
		List<(nint, Class669)> list = new List<(nint, Class669)>();
		long tickCount = Environment.TickCount64;
		List<(nint, nint)> list2 = ClientCore.smethod_385();
		HashSet<nint> hashSet = new HashSet<nint>();
		foreach (var entity in entities)
		{
			hashSet.Add(entity.Ptr);
		}
		foreach (var entity2 in entities)
		{
			if (dictionary_2.TryGetValue(entity2.Ptr, out Class669 value))
			{
				value.long_0 = tickCount;
				value.@string = entity2.Name;
			}
		}
		List<(float, float, float, nint, string)> list3 = null;
		foreach (KeyValuePair<nint, Class669> item2 in dictionary_2)
		{
			if (!hashSet.Contains(item2.Key) && item2.Value.@string != null && tickCount - item2.Value.long_0 <= 400)
			{
				Vector3 vector = item2.Value.vector3;
				(list3 ?? (list3 = new List<(float, float, float, nint, string)>(entities))).Add((vector.X, vector.Y + 1.62f, vector.Z, item2.Key, item2.Value.@string));
				hashSet.Add(item2.Key);
			}
		}
		if (list3 != null)
		{
			entities = list3;
		}
		foreach (var (num, num2) in list2)
		{
			if (num2 == IntPtr.Zero || !hashSet.Contains(num2))
			{
				continue;
			}
			if (!dictionary_2.TryGetValue(num2, out Class669 value2))
			{
				value2 = (dictionary_2[num2] = new Class669());
			}
			if (num == value2.nint)
			{
				value2.@long = tickCount;
				continue;
			}
			Dictionary<string, nint> dictionary = method_1742(num, tickCount);
			int num3 = smethod_3190(dictionary);
			if (num3 != 0 && (value2.nint == IntPtr.Zero || num3 > value2.@int || tickCount - value2.@long > 1000))
			{
				value2.nint = default!;
				value2.@int = num3;
				value2.dictionary_2 = dictionary;
				value2.long_1 = tickCount;
				value2.@long = tickCount;
			}
		}
		if (smethod_3186() && tickCount - long_0 > 2000)
		{
			long_0 = tickCount;
			HashSet<nint> hashSet2 = new HashSet<nint>();
			foreach (var item3 in list2)
			{
				nint item = item3.Item2;
				if (item != IntPtr.Zero)
				{
					hashSet2.Add(item);
				}
			}
			foreach (var entity3 in entities)
			{
				dictionary_2.TryGetValue(entity3.Ptr, out Class669 _);
			}
			foreach (nint item4 in hashSet2)
			{
				hashSet.Contains(item4);
			}
		}
		foreach (var entity4 in entities)
		{
			if (!dictionary_2.TryGetValue(entity4.Ptr, out Class669 value4) || value4.nint == IntPtr.Zero || tickCount - value4.@long > 3000)
			{
				continue;
			}
			smethod_3188(value4, new Vector3(entity4.X, entity4.Y - 1.62f, entity4.Z), P_1, ClientCore.smethod_208(entity4.Ptr, entity4.X, entity4.Y, entity4.Z));
			if (value4.dictionary_2 == null || tickCount - value4.long_1 > 3000)
			{
				Dictionary<string, nint> dictionary2 = method_1742(value4.nint, tickCount);
				if (dictionary2 != dictionary_2_0)
				{
					if (value4.dictionary_2 == null || smethod_3190(dictionary2) >= value4.@int)
					{
						value4.dictionary_2 = dictionary2;
					}
					else
					{
						smethod_3195(value4.nint);
					}
					value4.long_1 = tickCount;
				}
			}
			if (value4.dictionary_2 != null && value4.dictionary_2.Count != 0)
			{
				smethod_3189(value4, entity4.Ptr, P_1);
				list.Add((entity4.Ptr, value4));
			}
		}
		if (dictionary_2.Count > 0)
		{
			List<nint> list4 = new List<nint>();
			foreach (KeyValuePair<nint, Class669> item5 in dictionary_2)
			{
				if (!hashSet.Contains(item5.Key) && tickCount - item5.Value.@long > 10000)
				{
					list4.Add(item5.Key);
				}
			}
			foreach (nint item6 in list4)
			{
				dictionary_2.Remove(item6);
			}
		}
		return list;
	}

	internal static void smethod_3188(Class669 P_0, Vector3 P_1, double P_2, Vector3 P_3)
	{
		if (!P_0.@bool || Vector3.DistanceSquared(P_1, P_0.vector3) > 64f)
		{
			P_0.vector3 = (P_0.vector3_1 = P_1);
			P_0.vector3_0 = P_1 + P_3;
			P_0.@double = (P_0.double_0 = P_2);
			P_0.vector3_2 = Vector3.Zero;
			P_0.@bool = true;
			return;
		}
		if (P_1 != P_0.vector3)
		{
			double num = P_2 - P_0.@double;
			if (num > 0.02 && num < 0.5)
			{
				Vector3 vector = (P_1 - P_0.vector3) / (float)num;
				P_0.vector3_2 += (vector - P_0.vector3_2) * 0.5f;
			}
			P_0.vector3_1 = P_0.vector3_0;
			P_0.vector3 = P_1;
			P_0.@double = P_2;
		}
		else if (P_2 - P_0.@double > 0.25)
		{
			P_0.vector3_2 *= 0.5f;
		}
		double num2 = Math.Clamp(P_2 - P_0.double_0, 0.0, 0.1);
		P_0.double_0 = P_2;
		P_0.vector3_0 = P_1 + P_3;
		if (MathF.Sqrt(P_0.vector3_2.X * P_0.vector3_2.X + P_0.vector3_2.Z * P_0.vector3_2.Z) > 0.6f)
		{
			float num3 = (float)(Math.Atan2(0f - P_0.vector3_2.X, P_0.vector3_2.Z) * (180.0 / Math.PI));
			P_0.@float = AimCalculator.smethod_4269(P_0.@float + AimCalculator.smethod_4269(num3 - P_0.@float) * (float)(1.0 - Math.Exp((0.0 - num2) * 8.0)));
		}
	}

	internal static void smethod_3189(Class669 P_0, nint P_1, double P_2)
	{
		(float, float)? tuple = ClientCore.smethod_845(P_1);
		if (!tuple.HasValue || P_0.dictionary_2 == null || !P_0.dictionary_2.TryGetValue(StringDecryptor.Decode_1390(), out var value))
		{
			return;
		}
		float[] array = smethod_3191(value);
		if (array == null || (array[0] == -1f && array[10] == -1f))
		{
			return;
		}
		if (tuple.Value.Item1 != P_0.float_0)
		{
			P_0.float_0 = tuple.Value.Item1;
			P_0.double_1 = P_2;
		}
		float num = (float)ClientCore.Class104.smethod_1159();
		float num2 = AimCalculator.smethod_4269(tuple.Value.Item2);
		float num3 = AimCalculator.smethod_4269(tuple.Value.Item1);
		float num4 = AimCalculator.smethod_4269(num2 + AimCalculator.smethod_4269(num3 - num2) * num);
		double num5 = 0.0;
		if (P_0.dictionary_2.TryGetValue(StringDecryptor.Decode_1391(), out var value2))
		{
			float[] array2 = smethod_3191(value2);
			if (array2 != null)
			{
				num5 = Math.Atan2(array2[6], array2[5]);
			}
		}
		float num6 = (float)(Math.Atan2((double)array[1] * Math.Sin(num5) - (double)array[2] * Math.Cos(num5), array[0]) * (180.0 / Math.PI));
		P_0.@float = AimCalculator.smethod_4269(num4 - num6);
	}

	internal static int smethod_3190(Dictionary<string, nint> P_0)
	{
		int num = 0;
		string[] array = array_0;
		foreach (string key in array)
		{
			if (P_0.ContainsKey(key))
			{
				num++;
			}
		}
		if (num != 0)
		{
			return num + (P_0.ContainsKey(StringDecryptor.Decode_1542()) ? 10 : 0);
		}
		return 0;
	}

	public static float[]? smethod_3191(nint P_0)
	{
		float[] array = Class662.smethod_3144(P_0);
		long tickCount = Environment.TickCount64;
		(float[], long) value;
		bool flag = concurrentDictionary_2.TryGetValue(P_0, out value);
		int num;
		if (array != null)
		{
			object last;
			if (flag)
			{
				(last, _) = value;
			}
			else
			{
				last = null;
			}
			num = (smethod_3192(array, (float[]?)last) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)num != 0;
		if (array != null && !flag2 && smethod_3192(array, null))
		{
			if (!concurrentDictionary_2_0.TryGetValue(P_0, out var value2))
			{
				value2 = (concurrentDictionary_2_0[P_0] = tickCount);
			}
			flag2 = tickCount - value2 > 150;
		}
		else
		{
			concurrentDictionary_2_0.TryRemove(P_0, out var _);
		}
		if (flag2)
		{
			if (concurrentDictionary_2.Count > 4096)
			{
				concurrentDictionary_2.Clear();
			}
			concurrentDictionary_2[P_0] = (array, tickCount);
			return array;
		}
		if (!flag || tickCount - value.Item2 >= 300)
		{
			return null;
		}
		return value.Item1;
	}

	internal static bool smethod_3192(float[] P_0, float[]? last)
	{
		for (int i = 0; i < 3; i++)
		{
			float num = P_0[i * 4] * P_0[i * 4] + P_0[i * 4 + 1] * P_0[i * 4 + 1] + P_0[i * 4 + 2] * P_0[i * 4 + 2];
			if (!(num > 0.85f) || !(num < 1.15f))
			{
				return false;
			}
		}
		float value = P_0[0] * P_0[4] + P_0[1] * P_0[5] + P_0[2] * P_0[6];
		float value2 = P_0[4] * P_0[8] + P_0[5] * P_0[9] + P_0[6] * P_0[10];
		if (Math.Abs(value) > 0.1f || Math.Abs(value2) > 0.1f)
		{
			return false;
		}
		if (last != null && P_0[12] == 0f && P_0[13] == 0f && P_0[14] == 0f && Math.Abs(last[12]) + Math.Abs(last[13]) + Math.Abs(last[14]) > 0.5f)
		{
			return false;
		}
		return true;
	}

	public static Vector3 smethod_3193(Vector3 P_0)
	{
		Vector3 vector = new Vector3(P_0.X, 24f - P_0.Y, P_0.Z);
		return new Vector3(0f - vector.X, vector.Y, 0f - vector.Z) * 0.05859375f;
	}

	public static bool smethod_3194(Dictionary<string, nint> P_0, string P_1, out Vector3 P_2, out Matrix4x4 P_3)
	{
		P_2 = default(Vector3);
		P_3 = Matrix4x4.Identity;
		if (P_0.TryGetValue(P_1, out var value))
		{
			float[] array = smethod_3191(value);
			if (array != null)
			{
				P_3 = new Matrix4x4(array[0], array[1], array[2], 0f, array[4], array[5], array[6], 0f, array[8], array[9], array[10], 0f, 0f, 0f, 0f, 1f);
				P_2 = new Vector3(0f - array[12], 24f - array[13], 0f - array[14]) * 0.05859375f;
				return true;
			}
		}
		return false;
	}

	public Dictionary<string, nint> method_1742(nint P_0, long P_1)
	{
		lock (@object)
		{
			(Dictionary<string, nint>, long) value;
			bool flag = dictionary_2_1.TryGetValue(P_0, out value);
			long num = (long)(3000 + (ulong)P_0 % 2000uL);
			if (flag && P_1 - value.Item2 < num)
			{
				return value.Item1;
			}
			long timestamp = Stopwatch.GetTimestamp();
			if (timestamp - long_2 > long_1)
			{
				long_2 = timestamp;
				int_0 = 0;
			}
			if (int_0 >= 4)
			{
				Dictionary<string, nint> result;
				if (flag)
				{
					(result, _) = value;
				}
				else
				{
					result = dictionary_2_0;
				}
				return result;
			}
			int_0++;
			if (dictionary_2_1.Count > 256)
			{
				List<nint> list = new List<nint>();
				foreach (KeyValuePair<nint, (Dictionary<string, nint>, long)> item in dictionary_2_1)
				{
					if (P_1 - item.Value.Item2 > 10000)
					{
						list.Add(item.Key);
					}
				}
				foreach (nint item2 in list)
				{
					dictionary_2_1.Remove(item2);
				}
				if (dictionary_2_1.Count > 512)
				{
					dictionary_2_1.Clear();
				}
			}
			Dictionary<string, nint> dictionary = smethod_3196(P_0);
			dictionary_2_1[P_0] = (dictionary, P_1);
			return dictionary;
		}
	}

	internal static void smethod_3195(nint P_0)
	{
		lock (@object)
		{
			dictionary_2_1.Remove(P_0);
		}
	}

	internal static Dictionary<string, nint> smethod_3196(nint P_0)
	{
		Dictionary<string, nint> dictionary = new Dictionary<string, nint>(StringComparer.OrdinalIgnoreCase);
		foreach (var (value, text) in Class662.smethod_3140(P_0))
		{
			if (Array.IndexOf(array, text.ToLowerInvariant()) >= 0 && !dictionary.ContainsKey(text))
			{
				dictionary[text] = value;
			}
		}
		return dictionary;
	}
}
