using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns4;

internal static class Class966
{
	internal sealed class Class967
	{
		public double @double;

		public double double_0;

		public double double_1;

		public double double_2;

		public long @long;

		public long long_0;

		public double double_3;

		public double double_4;

		public long long_1 = -1L;
	}

	internal const double @double = 6.0;

	internal const double double_0 = 0.5;

	internal const double double_1 = 2.0;

	internal const long @long = 700L;

	internal const long long_0 = 3000L;

	internal const double double_2 = 1.2;

	internal const long long_1 = 1000L;

	internal const double double_3 = 24.0;

	internal static readonly object @object = new object();

	internal static readonly Dictionary<nint, Class967> dictionary_2 = new Dictionary<nint, Class967>();

	internal static readonly HashSet<nint> hashSet_1 = new HashSet<nint>();

	internal static string @string = StringDecryptor.Decode_0();

	internal static (float X, float Y, float Z)? nullable_1;

	[SpecialName]
	public static bool smethod_4593()
	{
		return Class1007.smethod_4672().Contains(StringDecryptor.Decode_828(), StringComparison.OrdinalIgnoreCase);
	}

	[SpecialName]
	public static int smethod_4594()
	{
		lock (@object)
		{
			return hashSet_1.Count;
		}
	}

	public static bool smethod_4595(nint P_0)
	{
		lock (@object)
		{
			return hashSet_1.Contains(P_0);
		}
	}

	public static List<(float X, float Y, float Z, nint Ptr, string Name)> smethod_4596(List<(float X, float Y, float Z, nint Ptr, string Name)> entities, (float X, float Y, float Z)? self, float P_2)
	{
		if (!smethod_4593())
		{
			lock (@object)
			{
				if (hashSet_1.Count > 0 || dictionary_2.Count > 0)
				{
					smethod_4598();
				}
			}
			return entities;
		}
		long tickCount = Environment.TickCount64;
		lock (@object)
		{
			if (@string != Class1007.smethod_4672())
			{
				smethod_4598();
				@string = Class1007.smethod_4672();
			}
			if (self.HasValue)
			{
				(float, float, float) valueOrDefault = self.GetValueOrDefault();
				(float, float, float)? tuple = nullable_1;
				if (tuple.HasValue)
				{
					(float, float, float) valueOrDefault2 = tuple.GetValueOrDefault();
					double num = valueOrDefault.Item1 - valueOrDefault2.Item1;
					double num2 = valueOrDefault.Item2 - valueOrDefault2.Item2;
					double num3 = valueOrDefault.Item3 - valueOrDefault2.Item3;
					if (num * num + num2 * num2 + num3 * num3 > 576.0)
					{
						_ = hashSet_1.Count;
						_ = 0;
						dictionary_2.Clear();
						hashSet_1.Clear();
					}
				}
				nullable_1 = valueOrDefault;
				if (entities.Count > 0)
				{
					smethod_4597(entities, valueOrDefault, tickCount);
				}
			}
			if (entities.Count == 0)
			{
				return entities;
			}
			List<nint> list = null;
			foreach (KeyValuePair<nint, Class967> item in dictionary_2)
			{
				if (tickCount - item.Value.long_0 > 3000)
				{
					(list ?? (list = new List<nint>())).Add(item.Key);
				}
			}
			if (list != null)
			{
				foreach (nint item2 in list)
				{
					dictionary_2.Remove(item2);
					hashSet_1.Remove(item2);
				}
			}
			if (hashSet_1.Count == 0)
			{
				return entities;
			}
			List<(float, float, float, nint, string)> list2 = new List<(float, float, float, nint, string)>(entities.Count);
			foreach (var entity in entities)
			{
				if (!hashSet_1.Contains(entity.Ptr))
				{
					list2.Add(entity);
				}
			}
			return list2;
		}
	}

	internal static void smethod_4597(List<(float X, float Y, float Z, nint Ptr, string Name)> entities, (float X, float Y, float Z) s, long P_2)
	{
		foreach (var entity in entities)
		{
			double num = entity.X - s.X;
			double num2 = entity.Y - s.Y;
			double num3 = entity.Z - s.Z;
			double num4 = Math.Sqrt(num * num + num3 * num3);
			double num5 = Math.Sqrt(num4 * num4 + num2 * num2);
			if (!dictionary_2.TryGetValue(entity.Ptr, out Class967 value))
			{
				value = new Class967
				{
					@double = num4,
					double_0 = num2,
					double_1 = s.X,
					double_2 = s.Z,
					@long = P_2,
					long_0 = P_2
				};
				dictionary_2[entity.Ptr] = value;
			}
			value.long_0 = P_2;
			if (hashSet_1.Contains(entity.Ptr))
			{
				if (!(num5 > 7.0) && !(Math.Abs(num4 - value.double_3) > 1.2) && !(Math.Abs(num2 - value.double_4) > 1.2))
				{
					value.long_1 = -1L;
					continue;
				}
				if (value.long_1 < 0)
				{
					value.long_1 = P_2;
				}
				if (P_2 - value.long_1 >= 1000)
				{
					hashSet_1.Remove(entity.Ptr);
					value.long_1 = -1L;
					value.@double = num4;
					value.double_0 = num2;
					value.double_1 = s.X;
					value.double_2 = s.Z;
					value.@long = P_2;
				}
				continue;
			}
			bool flag = Math.Abs(num4 - value.@double) <= 0.5 && Math.Abs(num2 - value.double_0) <= 0.5;
			if (num5 > 6.0 || !flag)
			{
				value.@double = num4;
				value.double_0 = num2;
				value.double_1 = s.X;
				value.double_2 = s.Z;
				value.@long = P_2;
				continue;
			}
			double num6 = Math.Sqrt(Math.Pow((double)s.X - value.double_1, 2.0) + Math.Pow((double)s.Z - value.double_2, 2.0));
			if (P_2 - value.@long >= 700 && num6 >= 2.0)
			{
				hashSet_1.Add(entity.Ptr);
				value.double_3 = num4;
				value.double_4 = num2;
				value.long_1 = -1L;
			}
		}
	}

	public static void smethod_4598()
	{
		lock (@object)
		{
			dictionary_2.Clear();
			hashSet_1.Clear();
			nullable_1 = null;
		}
	}
}
