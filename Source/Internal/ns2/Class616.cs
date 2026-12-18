using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace ns2;

internal static class Class616
{
	internal sealed class Class617
	{
		public double @double = -1.0;

		public double double_0 = 6.0;

		public double double_1;

		public double double_2;
	}

	[CompilerGenerated]
	internal sealed class Class618
	{
		public Class841 class841;

		internal bool method_1612((float X, float Y, float Z, nint Ptr, string Name) e)
		{
			if (!smethod_2876(e.Name))
			{
				return class841.method_2074(e.Name);
			}
			return true;
		}
	}

	[CompilerGenerated]
	internal sealed class Class619
	{
		public Class841 class841;

		internal bool method_1613((float X, float Y, float Z, nint Ptr, string Name) e)
		{
			if (!smethod_2876(e.Name))
			{
				return class841.method_2074(e.Name);
			}
			return true;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct267
	{
		public float[] array;
	}

	internal const float @float = 64f;

	internal const float float_0 = 28f;

	internal static readonly Class668 class668 = new Class668();

	internal static readonly Dictionary<nint, Class617> dictionary_2 = new Dictionary<nint, Class617>();

	internal static readonly List<Struct316> list_1 = new List<Struct316>(512);

	internal static readonly string[] array = new string[4]
	{
		StringDecryptor.Decode_1393(),
		StringDecryptor.Decode_1403(),
		StringDecryptor.Decode_1394(),
		StringDecryptor.Decode_1404()
	};

	internal const long @long = 300L;

	internal static long long_0 = -300L;

	internal static volatile bool @bool;

	internal static bool smethod_2876(string? P_0)
	{
		return Class906.smethod_4198(P_0);
	}

	public static bool smethod_2877()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - long_0 < 300)
		{
			return @bool;
		}
		long_0 = tickCount;
		Class841 class841 = Class841.smethod_3928();
		bool flag = false;
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (tuple.HasValue)
		{
			List<(float, float, float, nint, string)> item = ClientCore.smethod_838(tuple.GetValueOrDefault().Item4).Entities;
			if (item != null)
			{
				flag = item.Exists(((float X, float Y, float Z, nint Ptr, string Name) e) => smethod_2876(e.Name) || class841.method_2074(e.Name));
			}
		}
		return @bool = default!;
	}

	public static void smethod_2878(in Struct315 f, List<Struct294> P_1)
	{
		Class841 class841 = Class841.smethod_3928();
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return;
		}
		List<(float, float, float, nint, string)> list = (ClientCore.smethod_838(tuple.Value.Item4).Entities ?? new List<(float, float, float, nint, string)>()).FindAll(((float X, float Y, float Z, nint Ptr, string Name) e) => smethod_2876(e.Name) || class841.method_2074(e.Name));
		if (list.Count == 0)
		{
			dictionary_2.Clear();
			Class670.smethod_3207(in f, Array.Empty<(nint, Vector3)>());
		}
		else
		{
			if (!ClientCore.smethod_371())
			{
				return;
			}
			List<(nint, Vector3)> list2 = new List<(nint, Vector3)>();
			double num = Class608.smethod_2826();
			Vector3 value = (f.@bool ? f.vector3_2 : new Vector3((float)f.double_0, (float)f.double_1, (float)f.double_2));
			foreach (var item3 in class668.method_1741(list, num))
			{
				nint item = item3.Actor;
				Class668.Class669 item2 = item3.Track;
				Dictionary<string, nint> dictionary = item2.dictionary_2;
				if (Vector3.Distance(item2.vector3_0, value) > 64f)
				{
					continue;
				}
				if (!dictionary_2.TryGetValue(item, out Class617 value2))
				{
					value2 = (dictionary_2[item] = new Class617());
				}
				value2.double_2 = default!;
				list2.Add((item, item2.vector3_0));
				if (!Class670.smethod_3208(item))
				{
					continue;
				}
				if (!Class668.smethod_3194(dictionary, StringDecryptor.Decode_1391(), out var vector, out var identity))
				{
					vector = new Vector3(0f, 1.40625f, 0f);
					identity = Matrix4x4.Identity;
				}
				float num2 = 0f;
				if (dictionary.TryGetValue(StringDecryptor.Decode_1392(), out var value3))
				{
					float[] array = Class668.smethod_3191(value3);
					if (array != null)
					{
						num2 = (float)(Math.Atan2(array[6], array[5]) * (180.0 / Math.PI));
					}
				}
				float num3 = Math.Clamp(num2 / 28f, 0f, 1f);
				nint value4;
				float[] body = (dictionary.TryGetValue(StringDecryptor.Decode_1391(), out value4) ? Class668.smethod_3191(value4) : null);
				double? num4 = null;
				if (dictionary.TryGetValue(StringDecryptor.Decode_1454(), out var value5))
				{
					float[] array2 = Class668.smethod_3191(value5);
					if (array2 != null && (array2[5] != 1f || array2[6] != 0f))
					{
						num4 = StringHelper.smethod_3177(array2, body, 0f);
					}
				}
				smethod_2879(value2, item2, num);
				double num5;
				if (num4.HasValue)
				{
					double valueOrDefault = num4.GetValueOrDefault();
					num5 = valueOrDefault + (value2.double_0 - valueOrDefault) * (double)num3;
				}
				else
				{
					num5 = value2.double_0;
				}
				double num6 = num5 + 20.0 * (double)num3;
				float num7 = Math.Clamp(MathF.Sqrt(item2.vector3_2.X * item2.vector3_2.X + item2.vector3_2.Z * item2.vector3_2.Z) / 4.3f, 0f, 1.3f);
				list_1.Clear();
				Class608.smethod_2849(list_1, num, Class608.smethod_2848(vector, identity), num6, 0.0, value2.double_1, num7, smethod_2876(item2.@string) ? Enum22.enum22_6 : Enum22.enum22);
				smethod_2880(list_1, dictionary, vector, identity);
				RenderHelper.Struct318 place = new RenderHelper.Struct318(item2.vector3_0, item2.@float, 1f);
				RenderHelper.smethod_3278(list_1, in place, in f, P_1);
			}
			Class670.smethod_3207(in f, list2.ToArray());
			List<nint> list3 = null;
			foreach (KeyValuePair<nint, Class617> item4 in dictionary_2)
			{
				if (num - item4.Value.double_2 > 2.0)
				{
					(list3 ?? (list3 = new List<nint>())).Add(item4.Key);
				}
			}
			if (list3 == null)
			{
				return;
			}
			foreach (nint item5 in list3)
			{
				dictionary_2.Remove(item5);
			}
		}
	}

	internal static void smethod_2879(Class617 P_0, Class668.Class669 P_1, double P_2)
	{
		if (P_0.@double < 0.0)
		{
			P_0.@double = P_2;
			return;
		}
		double num = P_2 - P_0.@double;
		if (!(num < 0.004))
		{
			P_0.@double = P_2;
			double num2 = (double)P_1.@float * (Math.PI / 180.0);
			float value = (float)((0.0 - Math.Sin(num2)) * (double)P_1.vector3_2.X + Math.Cos(num2) * (double)P_1.vector3_2.Z);
			float value2 = (float)((0.0 - Math.Cos(num2)) * (double)P_1.vector3_2.X - Math.Sin(num2) * (double)P_1.vector3_2.Z);
			double num3 = 6.0 + (double)Math.Clamp(value, 0f, 8f) * 7.0;
			num3 += ((P_1.vector3_2.Y < 0f) ? Math.Min((double)(0f - P_1.vector3_2.Y) * 4.0, 35.0) : (0.0 - Math.Min((double)P_1.vector3_2.Y * 2.0, 6.0)));
			num3 = Math.Clamp(num3, 2.0, 80.0);
			P_0.double_0 += (num3 - P_0.double_0) * Math.Min(1.0, num * 6.0);
			double num4 = (double)Math.Clamp(value2, -6f, 6f) * 4.0;
			P_0.double_1 += (num4 - P_0.double_1) * Math.Min(1.0, num * 6.0);
		}
	}

	internal static void smethod_2880(List<Struct316> P_0, Dictionary<string, nint> P_1, Vector3 P_2, Matrix4x4 P_3)
	{
		int count = P_0.Count;
		Class591.smethod_2706(P_0, P_2 + Vector3.TransformNormal(new Vector3(0f, -45f / 128f, 0f), P_3), smethod_2881(Vector3.UnitX, P_3), smethod_2881(Vector3.UnitY, P_3), smethod_2881(Vector3.UnitZ, P_3), 0.226375f, 0.3475625f, 0.1091875f, default(Vector4));
		if (Class668.smethod_3194(P_1, StringDecryptor.Decode_1390(), out var vector, out var matrix4x))
		{
			Class591.smethod_2706(P_0, vector + Vector3.TransformNormal(new Vector3(0f, 15f / 64f, 0f), matrix4x), smethod_2881(Vector3.UnitX, matrix4x), smethod_2881(Vector3.UnitY, matrix4x), smethod_2881(Vector3.UnitZ, matrix4x), 0.224375f, 0.224375f, 0.224375f, default(Vector4));
		}
		float? obj;
		if (!P_1.TryGetValue(StringDecryptor.Decode_1391(), out var value))
		{
			obj = null;
		}
		else
		{
			float[]? obj2 = Class668.smethod_3191(value);
			obj = ((obj2 != null) ? new float?(obj2[12]) : ((float?)null));
		}
		float? num = obj;
		Struct267 @struct = default(Struct267);
		for (int i = 0; i < array.Length; i++)
		{
			if (!P_1.TryGetValue(array[i], out var value2))
			{
				continue;
			}
			@struct.array = Class668.smethod_3191(value2);
			if (@struct.array == null)
			{
				continue;
			}
			Vector3 vector2;
			Vector3 vector3;
			if (i < 2)
			{
				vector2 = new Vector3(-1f, -2f, -2f);
				vector3 = new Vector3(3f, 10f, 2f);
				if (@struct.array[12] < num.GetValueOrDefault())
				{
					ref float x = ref vector2.X;
					ref float x2 = ref vector3.X;
					float num2 = 0f - vector3.X;
					float num3 = 0f - vector2.X;
					x = num2;
					x2 = num3;
				}
			}
			else
			{
				vector2 = new Vector3(-2f, 0f, -2f);
				vector3 = new Vector3(2f, 12f, 2f);
			}
			Vector3 vector4 = smethod_2882(vector2.X, vector2.Y, vector2.Z, ref @struct);
			Vector3 vector5 = smethod_2882(vector3.X, vector2.Y, vector2.Z, ref @struct) - vector4;
			Vector3 vector6 = smethod_2882(vector2.X, vector3.Y, vector2.Z, ref @struct) - vector4;
			Vector3 vector7 = smethod_2882(vector2.X, vector2.Y, vector3.Z, ref @struct) - vector4;
			float num4 = vector5.Length();
			float num5 = vector6.Length();
			float num6 = vector7.Length();
			if (num4 > 0.0001f && num5 > 0.0001f && num6 > 0.0001f)
			{
				Class591.smethod_2706(P_0, vector4 + (vector5 + vector6 + vector7) * 0.5f, vector5 / num4, vector6 / num5, vector7 / num6, MathF.Max(0.001f, num4 * 0.5f - 0.008f), MathF.Max(0.001f, num5 * 0.5f - 0.008f), MathF.Max(0.001f, num6 * 0.5f - 0.008f), default(Vector4));
			}
		}
		for (int j = count; j < P_0.Count; j++)
		{
			Struct316 value3 = P_0[j];
			value3.bool_0 = true;
			value3.bool_1 = false;
			P_0[j] = value3;
		}
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2881(Vector3 P_0, Matrix4x4 P_1)
	{
		return Vector3.Normalize(Vector3.TransformNormal(P_0, P_1));
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2882(float P_0, float P_1, float P_2, ref Struct267 P_3)
	{
		return Class668.smethod_3193(new Vector3(P_3.array[12] + P_3.array[0] * P_0 + P_3.array[4] * P_1 + P_3.array[8] * P_2, P_3.array[13] + P_3.array[1] * P_0 + P_3.array[5] * P_1 + P_3.array[9] * P_2, P_3.array[14] + P_3.array[2] * P_0 + P_3.array[6] * P_1 + P_3.array[10] * P_2));
	}
}
