using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace ns4;

internal static class Class1002
{
	internal sealed class Class1003
	{
		public long @long;

		public string @string = StringDecryptor.Decode_0();

		public Vector3 vector3;

		public Vector3 vector3_0;

		public bool @bool;
	}

	[CompilerGenerated]
	internal static class Class1004
	{
		public static Action<bool> action_1;
	}

	[CompilerGenerated]
	internal sealed class Class1005
	{
		public long @long;

		internal bool method_2519(Class1003 P_0)
		{
			return @long - P_0.@long > 800;
		}
	}

	[CompilerGenerated]
	internal sealed class Class1006
	{
		public long @long;

		internal bool method_2520(Class1003 P_0)
		{
			return @long - P_0.@long > 800;
		}
	}

	internal const long @long = 800L;

	internal const int @int = 6;

	internal const float @float = 1.5f;

	internal const float float_0 = 35f;

	internal static readonly object @object = new object();

	internal static readonly List<Class1003> list_1 = new List<Class1003>();

	internal static readonly HashSet<nint> hashSet_1 = new HashSet<nint>();

	internal static readonly Dictionary<nint, (string Type, long Ms)> dictionary_2 = new Dictionary<nint, (string, long)>();

	internal static string @string = StringDecryptor.Decode_0();

	internal static long long_0;

	internal static Vector3 vector3;

	internal static float float_1;

	internal static float float_2;

	internal static bool @bool;

	internal static bool bool_0;

	internal static bool bool_1 = true;

	internal static bool bool_2;

	internal static string CardId = StringDecryptor.Decode_966();

	internal static long long_1;

	public static void smethod_4661()
	{
		long tickCount = Environment.TickCount64;
		lock (@object)
		{
			if (!bool_0)
			{
				bool_0 = true;
				Class874.smethod_4086();
				Class874.smethod_4082(smethod_4662);
			}
		}
		if (tickCount - long_1 > 1000)
		{
			long_1 = tickCount;
			string text = Struct359.smethod_3927(StringDecryptor.Decode_85());
			CardId = (string.IsNullOrWhiteSpace(text) ? StringDecryptor.Decode_966() : text);
			bool_1 = CardId.Equals(StringDecryptor.Decode_966(), StringComparison.OrdinalIgnoreCase);
		}
		string text2 = null;
		if (tickCount - long_0 > 100)
		{
			long_0 = tickCount;
			text2 = Class1001.smethod_4655();
		}
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		(float, float)? tuple2 = ClientCore.smethod_691();
		lock (@object)
		{
			if (text2 != null)
			{
				@string = text2;
			}
			if (tuple.HasValue)
			{
				(float, float, float, nint) valueOrDefault = tuple.GetValueOrDefault();
				if (tuple2.HasValue)
				{
					(float, float) valueOrDefault2 = tuple2.GetValueOrDefault();
					vector3 = new Vector3(valueOrDefault.Item1, (float)((double)valueOrDefault.Item2 - 1.62 + 1.62), valueOrDefault.Item3);
					float item = valueOrDefault2.Item1;
					float item2 = valueOrDefault2.Item2;
					float_1 = item;
					float_2 = item2;
					@bool = true;
				}
			}
		}
		if (!bool_1)
		{
			bool flag = UtilityHelper.smethod_4000(CardId);
			if (flag != bool_2)
			{
				bool_2 = default!;
				smethod_4663(flag);
			}
		}
	}

	internal static void smethod_4662(bool P_0)
	{
		if (bool_1)
		{
			smethod_4663(P_0);
		}
	}

	internal static void smethod_4663(bool P_0)
	{
		long @long = Environment.TickCount64;
		lock (@object)
		{
			if (!@bool)
			{
				return;
			}
			Class1001.Struct440? @struct = Class1001.smethod_4656(@string);
			if (!@struct.HasValue)
			{
				return;
			}
			Class1001.Struct440 valueOrDefault = @struct.GetValueOrDefault();
			if ((valueOrDefault.method_2513() == Class1001.Enum50.enum50) ? P_0 : (!P_0))
			{
				list_1.RemoveAll((Class1003 @class) => @long - @class.@long > 800);
				list_1.Add(new Class1003
				{
					@long = @long,
					@string = valueOrDefault.method_2511(),
					vector3 = vector3,
					vector3_0 = Class1001.smethod_4659(Math.Clamp(float_2 + valueOrDefault.method_2515(), -90f, 90f), float_1)
				});
			}
		}
	}

	public static void smethod_4664(IReadOnlyList<ClientCore.Struct28> P_0)
	{
		long @long = Environment.TickCount64;
		lock (@object)
		{
			HashSet<nint> hashSet = new HashSet<nint>();
			foreach (ClientCore.Struct28 item in P_0)
			{
				ClientCore.Struct28 a = item;
				if (!Class1001.dictionary_2.TryGetValue(a.method_340(), out var value))
				{
					continue;
				}
				hashSet.Add(a.method_338());
				if (hashSet_1.Add(a.method_338()))
				{
					Class1003 @class = smethod_4665(in a, value, @long);
					if (@class != null)
					{
						@class.@bool = true;
						dictionary_2[a.method_338()] = (a.method_340(), @long);
					}
				}
			}
			hashSet_1.IntersectWith(hashSet);
			foreach (nint item2 in new List<nint>(dictionary_2.Keys))
			{
				if (!hashSet.Contains(item2))
				{
					dictionary_2.Remove(item2);
				}
			}
			list_1.RemoveAll((Class1003 class2) => @long - class2.@long > 800);
		}
	}

	internal static Class1003? smethod_4665(in ClientCore.Struct28 a, Class1001.Struct439 P_1, long P_2)
	{
		Vector3 vector = new Vector3(a.method_342(), a.method_344(), a.method_346());
		Vector3 vector2 = new Vector3(a.method_348(), a.method_350(), a.method_352());
		Class1003 result = null;
		float num = float.MaxValue;
		foreach (Class1003 item in list_1)
		{
			if (!item.@bool && !(item.@string != a.method_340()) && P_2 - item.@long <= 800 && (!(vector2.Length() > 0.1f) || !(Vector3.Dot(Vector3.Normalize(vector2), item.vector3_0) < MathF.Cos(MathF.PI * 7f / 36f))))
			{
				float num2 = smethod_4666(vector, vector2, P_1, item.vector3);
				if (num2 <= 1.5f && num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	internal static float smethod_4666(Vector3 P_0, Vector3 P_1, Class1001.Struct439 P_2, Vector3 P_3)
	{
		float num = Vector3.Distance(P_0, P_3);
		float num2 = ((P_2.method_2503() > 0.01f) ? P_2.method_2503() : 1f);
		for (int i = 0; i < 6; i++)
		{
			P_1 = new Vector3(P_1.X / num2, (P_1.Y + P_2.method_2501()) / num2, P_1.Z / num2);
			P_0 -= P_1;
			num = Math.Min(num, Vector3.Distance(P_0, P_3));
		}
		return num;
	}

	public static bool smethod_4667(nint P_0)
	{
		lock (@object)
		{
			return dictionary_2.ContainsKey(P_0);
		}
	}

	public static bool smethod_4668(string P_0)
	{
		lock (@object)
		{
			foreach (var value in dictionary_2.Values)
			{
				if (value.Type == P_0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static nint smethod_4669(string P_0)
	{
		nint result = 0;
		long num = long.MinValue;
		lock (@object)
		{
			foreach (var (num3, tuple2) in dictionary_2)
			{
				if (tuple2.Item1 == P_0 && tuple2.Item2 > num)
				{
					num = tuple2.Item2;
					result = num3;
				}
			}
			return result;
		}
	}
}
