using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using ns2;

namespace ns1;

internal static class Class578
{
	internal static readonly ConcurrentDictionary<string, float> concurrentDictionary_2 = new ConcurrentDictionary<string, float>();

	public static float smethod_2655(string P_0)
	{
		if (!concurrentDictionary_2.TryGetValue(P_0, out var value))
		{
			return 0f;
		}
		return value;
	}

	public static void smethod_2656(string P_0, float P_1)
	{
		P_1 = (P_1 % 360f + 360f) % 360f;
		if (P_1 < 0.5f || P_1 > 359.5f)
		{
			concurrentDictionary_2.TryRemove(P_0, out var _);
		}
		else
		{
			concurrentDictionary_2[P_0] = P_1;
		}
	}

	public static IReadOnlyDictionary<string, float> smethod_2657()
	{
		return new Dictionary<string, float>(concurrentDictionary_2);
	}

	public static void smethod_2658()
	{
		concurrentDictionary_2.Clear();
	}

	public static void smethod_2659(List<Struct316> P_0, int P_1, string P_2)
	{
		float num = smethod_2655(P_2);
		if (num == 0f)
		{
			return;
		}
		Span<Struct316> span = CollectionsMarshal.AsSpan(P_0);
		Span<Struct316> span2 = span.Slice(P_1, span.Length - P_1);
		for (int i = 0; i < span2.Length; i++)
		{
			ref Struct316 reference = ref span2[i];
			if (reference.class691 == null && !reference.bool_0)
			{
				reference.vector4 = smethod_2663(reference.vector4, num);
			}
		}
	}

	public static void smethod_2660(List<Struct228> P_0, int P_1, string P_2)
	{
		float num = smethod_2655(P_2);
		if (num != 0f)
		{
			for (int i = P_1; i < P_0.Count; i++)
			{
				Struct228 @struct = P_0[i];
				P_0[i] = new Struct228(@struct.vector3, @struct.vector3_0, smethod_2663(@struct.vector4, num), @struct.@float);
			}
		}
	}

	public static void smethod_2661(List<Struct229> P_0, int P_1, string P_2)
	{
		float num = smethod_2655(P_2);
		if (num != 0f)
		{
			for (int i = P_1; i < P_0.Count; i++)
			{
				Struct229 @struct = P_0[i];
				P_0[i] = new Struct229(@struct.vector3, smethod_2663(@struct.vector4, num), @struct.@float, @struct.@bool, @struct.bool_0);
			}
		}
	}

	public static Vector4? smethod_2662(List<Struct316> P_0, out float P_1)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		foreach (Struct316 item in P_0)
		{
			if (item.class691 == null && !item.bool_0)
			{
				Vector4 vector = item.vector4;
				float num6 = MathF.Max(vector.X, MathF.Max(vector.Y, vector.Z));
				float num7 = MathF.Min(vector.X, MathF.Min(vector.Y, vector.Z));
				float num8 = num6 - num7;
				if (!(num8 < 0.05f))
				{
					float num9 = ((num6 == vector.X) ? ((vector.Y - vector.Z) / num8) : ((num6 != vector.Y) ? ((vector.X - vector.Y) / num8 + 4f) : ((vector.Z - vector.X) / num8 + 2f)));
					float x = num9 * 60f * MathF.PI / 180f;
					float num10 = num8 / num6;
					float num11 = num10 * num6;
					num += MathF.Cos(x) * num11;
					num2 += MathF.Sin(x) * num11;
					num3 += num11;
					num4 += num10 * num11;
					num5 += num6 * num11;
				}
			}
		}
		P_1 = 0f;
		if (num3 < 0.0001f)
		{
			return null;
		}
		P_1 = (MathF.Atan2(num2, num) * 180f / MathF.PI + 360f) % 360f;
		float num12 = num4 / num3;
		float num13 = num5 / num3;
		return smethod_2663(new Vector4(num13, num13 * (1f - num12), num13 * (1f - num12), 1f), P_1);
	}

	public static Vector4 smethod_2663(Vector4 P_0, float P_1)
	{
		float num = MathF.Max(P_0.X, MathF.Max(P_0.Y, P_0.Z));
		float num2 = MathF.Min(P_0.X, MathF.Min(P_0.Y, P_0.Z));
		float num3 = num - num2;
		if (num3 < 0.0001f)
		{
			return P_0;
		}
		float num4 = ((num == P_0.X) ? ((P_0.Y - P_0.Z) / num3 % 6f) : ((num != P_0.Y) ? ((P_0.X - P_0.Y) / num3 + 4f) : ((P_0.Z - P_0.X) / num3 + 2f)));
		num4 = num4 * 60f + P_1;
		num4 = (num4 % 360f + 360f) % 360f;
		float num5 = num3 / num;
		float num6 = num * num5;
		float num7 = num6 * (1f - MathF.Abs(num4 / 60f % 2f - 1f));
		float num8 = num - num6;
		var (num9, num10, num11) = ((num4 < 60f) ? (num6, num7, 0f) : ((num4 < 120f) ? (num7, num6, 0f) : ((num4 < 180f) ? (0f, num6, num7) : ((num4 < 240f) ? (0f, num7, num6) : ((!(num4 < 300f)) ? (num6, 0f, num7) : (num7, 0f, num6))))));
		return new Vector4(num9 + num8, num10 + num8, num11 + num8, P_0.W);
	}
}
