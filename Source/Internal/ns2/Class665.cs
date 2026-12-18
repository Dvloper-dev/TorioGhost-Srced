using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace ns2;

internal static class StringHelper
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class666
	{
		public static readonly Class666 class666 = new Class666();

		public static Predicate<(nint Map, nint Cape, nint Head, nint Root, nint Body, nint Actor)> predicate_1;

		internal bool method_1739((nint Map, nint Cape, nint Head, nint Root, nint Body, nint Actor) p)
		{
			return p.Map == nint;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct308
	{
		public float[] array;
	}

	[CompilerGenerated]
	internal sealed class Class667
	{
		public string @string;

		internal bool method_1740(string P_0)
		{
			return P_0.Equals(@string, StringComparison.OrdinalIgnoreCase);
		}
	}

	internal static nint nint;

	internal static nint nint_0;

	internal static nint nint_1;

	internal static nint nint_2;

	internal static nint nint_3;

	internal static long @long;

	internal static float @float = 12f;

	internal static float float_0;

	internal static float float_1;

	internal static bool @bool;

	internal static bool bool_0;

	internal static readonly Dictionary<nint, (nint Cape, nint Head, nint Root, nint Body, long Ms)> dictionary_2 = new Dictionary<nint, (nint, nint, nint, nint, long)>();

	internal const float float_2 = 28f;

	internal static float float_3;

	internal static int @int;

	internal static float[]? array;

	internal static float[]? array_0;

	internal static int int_0;

	public const float float_4 = 0.05859375f;

	internal static float float_5;

	internal const float float_6 = 1.62f;

	internal const float float_7 = 0.3f;

	internal const float float_8 = 0.4f;

	internal static float? nullable_1;

	internal static float float_9;

	internal static float float_10;

	internal static float float_11;

	internal static float float_12;

	[CompilerGenerated]
	internal static bool bool_1;

	internal const ulong @ulong = 4294967296uL;

	internal static nint nint_4;

	internal static readonly string[] array_1 = new string[4]
	{
		StringDecryptor.Decode_1393(),
		StringDecryptor.Decode_1403(),
		StringDecryptor.Decode_1394(),
		StringDecryptor.Decode_1404()
	};

	internal static readonly nint[] array_2 = new nint[4];

	internal static nint nint_5;

	internal static long long_0;

	internal static float[]? array_3;

	[CompilerGenerated]
	internal static bool bool_2 = false;

	internal static readonly HashSet<nint> hashSet_1 = new HashSet<nint>();

	internal static long long_1;

	internal static int int_1;

	[SpecialName]
	public static nint smethod_3146()
	{
		return nint_1;
	}

	[SpecialName]
	public static nint smethod_3147()
	{
		return nint_3;
	}

	[SpecialName]
	public static nint smethod_3148()
	{
		return nint_2;
	}

	public static bool smethod_3149(out Vector3 P_0, out Matrix4x4 P_1)
	{
		P_0 = default(Vector3);
		P_1 = Matrix4x4.Identity;
		float[] array = StringHelper.array;
		if (array == null || nint == IntPtr.Zero)
		{
			return false;
		}
		P_1 = new Matrix4x4(array[0], array[1], array[2], 0f, array[4], array[5], array[6], 0f, array[8], array[9], array[10], 0f, 0f, 0f, 0f, 1f);
		P_0 = new Vector3(0f - array[12], 24f - array[13], 0f - array[14]) * 0.05859375f;
		smethod_3172(ref P_0, ref P_1);
		return true;
	}

	public static void smethod_3150(float P_0)
	{
		float_5 = P_0;
	}

	[SpecialName]
	public static nint smethod_3151()
	{
		return nint;
	}

	[SpecialName]
	public static bool smethod_3152()
	{
		if (nint != IntPtr.Zero && nint_0 != IntPtr.Zero)
		{
			return @bool;
		}
		return false;
	}

	[SpecialName]
	public static float smethod_3153()
	{
		if (nint_2 != IntPtr.Zero)
		{
			return Math.Clamp(float_3 / 28f, 0f, 1f);
		}
		return 0f;
	}

	[SpecialName]
	public static bool smethod_3154()
	{
		if (nint != IntPtr.Zero)
		{
			return nint_2 != IntPtr.Zero;
		}
		return false;
	}

	[SpecialName]
	public static float smethod_3155()
	{
		if (nint_2 != IntPtr.Zero)
		{
			return float_3;
		}
		return 0f;
	}

	[SpecialName]
	public static float smethod_3156()
	{
		float num = Math.Clamp((smethod_3155() - 40f) / 35f, 0f, 1f);
		return num * num * (3f - 2f * num);
	}

	[SpecialName]
	public static float smethod_3157()
	{
		return nullable_1 ?? smethod_3159();
	}

	public static void smethod_3158(float? P_0)
	{
		nullable_1 = P_0;
	}

	[SpecialName]
	public static float smethod_3159()
	{
		return 0.3f * smethod_3153() + 0.92f * smethod_3156() + 1.22f * float_9 * (1f - smethod_3156());
	}

	public static void smethod_3160(float P_0, float P_1, float P_2 = 0f, float P_3 = 0f)
	{
		float_9 = Math.Clamp(P_0, 0f, 1f);
		float_10 = P_1;
		float_11 = P_2;
		float_12 = Math.Clamp(P_3, 0f, 1f);
	}

	[SpecialName]
	public static Matrix4x4 smethod_3161()
	{
		return Matrix4x4.CreateRotationX(smethod_3170() * (MathF.PI / 180f));
	}

	[SpecialName]
	public static float smethod_3162()
	{
		return float_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_3163()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void smethod_3164(bool P_0)
	{
		bool_1 = P_0;
	}

	[SpecialName]
	internal static int smethod_3165()
	{
		return ClientCore.smethod_178(304);
	}

	[SpecialName]
	public static nint smethod_3166()
	{
		return nint_4;
	}

	public static ulong? smethod_3167()
	{
		return smethod_3168(nint_4);
	}

	public static ulong? smethod_3168(nint P_0)
	{
		if (P_0 == IntPtr.Zero)
		{
			return null;
		}
		byte[] array = ClientCore.smethod_160(P_0 + smethod_3165(), 8);
		long num = ((array == null) ? 0 : BitConverter.ToInt64(array, 0));
		if (!Class662.smethod_3139(num))
		{
			return null;
		}
		byte[] array2 = ClientCore.smethod_160((nint)num, 8);
		if (array2 == null)
		{
			return null;
		}
		ulong num2 = BitConverter.ToUInt64(array2, 0);
		if (num2 == 0L || num2 >> 62 != 0L)
		{
			return null;
		}
		return num2;
	}

	internal static void smethod_3169(float[] P_0, float P_1)
	{
		ulong? num = smethod_3167();
		if (num.HasValue)
		{
			ulong valueOrDefault = num.GetValueOrDefault();
			smethod_3164((valueOrDefault & 0x100000000L) != 0);
			return;
		}
		if (float_3 > 40f)
		{
			smethod_3164(false);
			return;
		}
		if (float_3 > 10f)
		{
			float? num2 = Class661.smethod_3129();
			if (num2.HasValue)
			{
				float valueOrDefault2 = num2.GetValueOrDefault();
				if (valueOrDefault2 < 1f)
				{
					goto IL_0071;
				}
			}
			smethod_3164(false);
			return;
		}
		goto IL_0071;
		IL_0071:
		if (!(Math.Abs(P_1 + 45f) < 4f))
		{
			smethod_3164(Math.Abs(P_0[5] - 0.70710677f) < 0.006f && P_0[6] < 0.05f);
		}
	}

	[SpecialName]
	public static float smethod_3170()
	{
		return float_9 * float_10;
	}

	[SpecialName]
	public static float smethod_3171()
	{
		return Class703.sproperty_9.BodyDeg.X;
	}

	internal static void smethod_3172(ref Vector3 P_0, ref Matrix4x4 P_1)
	{
		if (!(float_9 < 0.001f))
		{
			Matrix4x4 matrix4x = smethod_3161();
			P_1 *= matrix4x;
			P_0 = Vector3.Transform(P_0, matrix4x);
		}
	}

	public static bool smethod_3173(out Vector3 P_0, out Matrix4x4 P_1)
	{
		P_0 = default(Vector3);
		P_1 = Matrix4x4.Identity;
		float[] array = array_0;
		if (array == null || nint == IntPtr.Zero)
		{
			return false;
		}
		P_1 = new Matrix4x4(array[0], array[1], array[2], 0f, array[4], array[5], array[6], 0f, array[8], array[9], array[10], 0f, 0f, 0f, 0f, 1f);
		P_0 = new Vector3(0f - array[12], 24f - array[13], 0f - array[14]) * 0.05859375f;
		smethod_3172(ref P_0, ref P_1);
		return true;
	}

	public static bool smethod_3174(int P_0, float P_1, out Vector3 P_2, out Vector3 P_3, out Vector3 P_4, out Vector3 P_5, out Vector3 P_6)
	{
		P_2 = (P_3 = (P_4 = (P_5 = (P_6 = default(Vector3)))));
		if (nint == IntPtr.Zero)
		{
			return false;
		}
		long tickCount = Environment.TickCount64;
		if (nint_5 != nint || tickCount - long_0 > 3000)
		{
			Array.Clear(array_2);
			foreach (var item2 in Class662.smethod_3140(nint))
			{
				nint item = item2.Bone;
				string @string = item2.Name;
				int num = Array.FindIndex(array_1, (string text) => text.Equals(@string, StringComparison.OrdinalIgnoreCase));
				if (num >= 0 && array_2[num] == IntPtr.Zero)
				{
					array_2[num] = item;
				}
			}
			nint_5 = nint;
			long_0 = tickCount;
		}
		Struct308 @struct = default(Struct308);
		@struct.array = smethod_3178(array_2[P_0]);
		if (@struct.array == null)
		{
			return false;
		}
		Vector3 vector;
		Vector3 vector2;
		if (P_0 < 2)
		{
			vector = new Vector3(-1f, -2f, -2f);
			vector2 = new Vector3(3f, 10f, 2f);
			float[] array = array_0;
			if (array != null && @struct.array[12] < array[12])
			{
				ref float x = ref vector.X;
				ref float x2 = ref vector2.X;
				float num2 = 0f - vector2.X;
				float num3 = 0f - vector.X;
				x = num2;
				x2 = num3;
			}
		}
		else
		{
			vector = new Vector3(-2f, 0f, -2f);
			vector2 = new Vector3(2f, 12f, 2f);
		}
		Vector3 vector3 = smethod_3185(vector.X, vector.Y, vector.Z, ref @struct);
		Vector3 vector4 = smethod_3185(vector2.X, vector.Y, vector.Z, ref @struct) - vector3;
		Vector3 vector5 = smethod_3185(vector.X, vector2.Y, vector.Z, ref @struct) - vector3;
		Vector3 vector6 = smethod_3185(vector.X, vector.Y, vector2.Z, ref @struct) - vector3;
		float num4 = vector4.Length();
		float num5 = vector5.Length();
		float num6 = vector6.Length();
		if (!(num4 > 0.0001f) || !(num5 > 0.0001f) || !(num6 > 0.0001f))
		{
			return false;
		}
		P_3 = vector4 / num4;
		P_4 = vector5 / num5;
		P_5 = vector6 / num6;
		P_2 = vector3 + (vector4 + vector5 + vector6) * 0.5f;
		P_6 = new Vector3(MathF.Max(0.001f, num4 * 0.5f - P_1), MathF.Max(0.001f, num5 * 0.5f - P_1), MathF.Max(0.001f, num6 * 0.5f - P_1));
		return true;
	}

	public static bool smethod_3175(float P_0, out float P_1, out float P_2)
	{
		float_1 = P_0;
		P_1 = @float;
		P_2 = smethod_3176();
		if (!ClientCore.smethod_371())
		{
			return false;
		}
		long tickCount = Environment.TickCount64;
		if (nint == IntPtr.Zero || tickCount - @long > 1000)
		{
			@long = tickCount;
			smethod_3179(P_0);
		}
		if (nint == IntPtr.Zero)
		{
			return false;
		}
		float[] array = ((nint_0 == IntPtr.Zero) ? null : smethod_3178(nint_0));
		if (array != null && (array[5] != 1f || array[6] != 0f))
		{
			array_3 = array;
			@bool = true;
		}
		float[] array2 = smethod_3178(nint_1);
		if (array2 == null)
		{
			dictionary_2.Remove(nint);
			nint_5 = IntPtr.Zero;
			@long = Math.Min(@long, tickCount - 800);
		}
		float[] array3 = StringHelper.array;
		bool flag = array2 != null && array3 != null && smethod_3156() < 0.05f && float_9 < 0.5f && Math.Abs(Math.Asin(Math.Clamp(0f - array2[9], -1f, 1f)) * (180.0 / Math.PI) - (double)P_0) > 25.0 && MathF.Abs(array2[13] - array3[13]) + MathF.Abs(array2[14] - array3[14]) > 3f;
		if (array2 != null && (array2[0] != -1f || array2[10] != -1f) && !flag)
		{
			StringHelper.array = array2;
			double num = (double)float_3 * (Math.PI / 180.0);
			float[] array4 = array_0;
			if (array4 != null)
			{
				num += Math.Atan2(array4[6], array4[5]);
			}
			float num2 = (float)(Math.Atan2((double)array2[1] * Math.Sin(num) - (double)array2[2] * Math.Cos(num), array2[0]) * (180.0 / Math.PI));
			float num3 = smethod_3156();
			double num4 = Math.Sqrt(array2[8] * array2[8] + array2[10] * array2[10]);
			if (num3 > 0f && num4 > 0.2)
			{
				float num5 = ((float)(Math.Atan2(array2[8], array2[10]) * (180.0 / Math.PI)) - num2) % 360f;
				if (num5 > 180f)
				{
					num5 -= 360f;
				}
				if (num5 < -180f)
				{
					num5 += 360f;
				}
				num2 += num5 * num3;
			}
			if (num3 > 0f)
			{
				float num6 = Math.Clamp((float_3 - 90f) / 20f, 0f, 1f) * num3;
				num2 *= 1f - num6;
			}
			float_0 = num2;
			bool_0 = true;
			smethod_3169(array2, P_0);
		}
		float[] array5 = ((nint_3 == IntPtr.Zero) ? null : smethod_3178(nint_3));
		if (array5 != null)
		{
			bool num7 = array5[0] == 1f && array5[5] == 1f && array5[10] == 1f && array5[12] == 0f && array5[13] == 0f;
			bool flag2 = array_0 != null && array_0[5] < 0.99f;
			if (!num7 || !flag2 || ++int_0 >= 3)
			{
				array_0 = array5;
				int_0 = 0;
			}
		}
		float[] array6 = ((nint_2 == IntPtr.Zero) ? null : smethod_3178(nint_2));
		if (array6 != null)
		{
			float num8 = (float)(Math.Atan2(array6[6], array6[5]) * (180.0 / Math.PI));
			if (array6[5] != 1f || array6[6] != 0f || float_3 < 1f || ++@int >= 3)
			{
				float_3 = num8;
				@int = 0;
			}
		}
		if (@bool && array_3 != null)
		{
			@float = smethod_3177(array_3, array_0, 0f);
		}
		P_1 = @float;
		P_2 = smethod_3176();
		return bool_0;
	}

	[SpecialName]
	internal static float smethod_3176()
	{
		if (float_9 <= 0f)
		{
			return float_0;
		}
		float num = float_0;
		if (float_12 > 0f)
		{
			float num2 = (float_11 - num) % 360f;
			if (num2 > 180f)
			{
				num2 -= 360f;
			}
			if (num2 < -180f)
			{
				num2 += 360f;
			}
			num += num2 * float_12 * Math.Clamp((25f - Math.Abs(num2)) / 10f, 0f, 1f);
		}
		float num3 = Math.Clamp((0f - float_1 - 70f) / 15f, 0f, 1f);
		return num * (1f - num3);
	}

	internal static float smethod_3177(float[] P_0, float[]? body, float P_2)
	{
		if (body == null)
		{
			return P_2 + (float)(Math.Abs(Math.Atan2(P_0[6], Math.Abs(P_0[5]))) * (180.0 / Math.PI));
		}
		float num = P_0[4];
		float num2 = P_0[5];
		float num3 = P_0[6];
		double num4 = Math.Abs(Math.Atan2(x: Math.Abs(num * body[4] + num2 * body[5] + num3 * body[6]), y: num * body[8] + num2 * body[9] + num3 * body[10]));
		double num5 = Math.Atan2(body[6], body[5]);
		return P_2 + (float)((num5 + num4) * (180.0 / Math.PI));
	}

	internal static float[]? smethod_3178(nint P_0)
	{
		float[] array = Class662.smethod_3144(P_0);
		if (array == null || !Class668.smethod_3192(array, null))
		{
			return null;
		}
		return array;
	}

	internal static void smethod_3179(float P_0)
	{
		nint num = ClientCore.smethod_384();
		(nint, nint, nint, nint, nint) tuple = default((nint, nint, nint, nint, nint));
		nint num2 = IntPtr.Zero;
		List<(nint, nint, nint, nint, nint, nint)> list = new List<(nint, nint, nint, nint, nint, nint)>();
		long tickCount = Environment.TickCount64;
		int num3 = 0;
		int num4 = 0;
		foreach (var item6 in ClientCore.smethod_385())
		{
			nint item = item6.Map;
			nint item2 = item6.Actor;
			num3++;
			if (smethod_3180())
			{
				smethod_3182(item, item2, num);
			}
			bool flag = smethod_3183(item2, num);
			if (!flag && num != IntPtr.Zero && item2 != IntPtr.Zero)
			{
				num4++;
				continue;
			}
			if (!dictionary_2.TryGetValue(item, out (nint, nint, nint, nint, long) value) || tickCount - value.Item5 > (flag ? 900 : 5000))
			{
				nint num5;
				nint num6;
				nint num7;
				nint num8;
				bool flag2 = smethod_3184(item, out num5, out num6, out num7, out num8);
				value = (flag2 ? num5 : IntPtr.Zero, flag2 ? num6 : IntPtr.Zero, flag2 ? num7 : IntPtr.Zero, flag2 ? num8 : IntPtr.Zero, tickCount);
				dictionary_2[item] = value;
			}
			var (item3, num9, item4, item5, _) = value;
			if (num9 != IntPtr.Zero)
			{
				list.Add((item, item3, num9, item4, item5, item2));
				if ((tuple.Item1 == IntPtr.Zero || item == nint) && flag)
				{
					tuple = (item, item3, num9, item4, item5);
					num2 = item2;
				}
			}
		}
		if (dictionary_2.Count > 64)
		{
			List<nint> list2 = new List<nint>();
			foreach (KeyValuePair<nint, (nint, nint, nint, nint, long)> item7 in dictionary_2)
			{
				if (tickCount - item7.Value.Item5 > 5000)
				{
					list2.Add(item7.Key);
				}
			}
			foreach (nint item8 in list2)
			{
				dictionary_2.Remove(item8);
			}
			if (dictionary_2.Count > 256)
			{
				dictionary_2.Clear();
			}
		}
		if (tuple.Item1 == IntPtr.Zero && list.Count == 1 && num4 == 0)
		{
			tuple = (list[0].Item1, list[0].Item2, list[0].Item3, list[0].Item4, list[0].Item5);
			num2 = list[0].Item6;
		}
		if (tuple.Item1 != IntPtr.Zero)
		{
			if (tuple.Item1 != nint)
			{
				@bool = (bool_0 = false);
				float_3 = 0f;
				array = (array_0 = null);
			}
			(nint, nint, nint, nint, nint) tuple3 = tuple;
			nint = tuple3.Item1;
			nint_0 = tuple3.Item2;
			nint_1 = tuple3.Item3;
			nint_2 = tuple3.Item4;
			nint_3 = tuple3.Item5;
			nint_4 = num2;
		}
		else
		{
			if (smethod_3180() && tickCount - long_1 > 2000)
			{
				long_1 = tickCount;
			}
			if (!list.Exists(((nint Map, nint Cape, nint Head, nint Root, nint Body, nint Actor) p) => p.Map == nint))
			{
				nint = (nint_0 = (nint_1 = (nint_2 = (nint_3 = (nint_4 = IntPtr.Zero)))));
				@bool = (bool_0 = false);
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_3180()
	{
		return bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3181(bool P_0)
	{
		bool_2 = P_0;
	}

	internal static void smethod_3182(nint P_0, nint P_1, nint P_2)
	{
		if (hashSet_1.Count > 256)
		{
			hashSet_1.Clear();
		}
		if (!hashSet_1.Add(P_0))
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (var item2 in Class662.smethod_3140(P_0))
		{
			string item = item2.Name;
			list.Add(item);
			if (list.Count >= 60)
			{
				list.Add(StringDecryptor.Decode_1541());
				break;
			}
		}
		smethod_3184(P_0, out var _, out var _, out var _, out var _);
		if (P_1 != IntPtr.Zero)
		{
			byte[] array = ClientCore.smethod_160(P_1, 8);
			if (array != null)
			{
				BitConverter.ToInt64(array, 0);
			}
		}
		if (list.Count != 0 || int_1++ >= 4)
		{
			return;
		}
		foreach (string item3 in Class662.smethod_3142(P_0))
		{
			_ = item3;
		}
	}

	internal static bool smethod_3183(nint P_0, nint P_1)
	{
		if (P_0 == IntPtr.Zero || P_1 == IntPtr.Zero)
		{
			return false;
		}
		byte[] array = ClientCore.smethod_160(P_0, 8);
		if (array != null)
		{
			return BitConverter.ToInt64(array, 0) == P_1;
		}
		return false;
	}

	internal static bool smethod_3184(nint P_0, out nint P_1, out nint P_2, out nint P_3, out nint P_4)
	{
		P_1 = (P_2 = (P_3 = (P_4 = IntPtr.Zero)));
		bool flag = false;
		foreach (var (num, text) in Class662.smethod_3140(P_0))
		{
			if (P_1 == IntPtr.Zero && text.Equals(StringDecryptor.Decode_1454(), StringComparison.OrdinalIgnoreCase))
			{
				P_1 = default!;
			}
			else if (P_2 == IntPtr.Zero && text.Equals(StringDecryptor.Decode_1390(), StringComparison.OrdinalIgnoreCase))
			{
				P_2 = default!;
			}
			else if (text.Equals(StringDecryptor.Decode_1542(), StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			else if (P_3 == IntPtr.Zero && text.Equals(StringDecryptor.Decode_1392(), StringComparison.OrdinalIgnoreCase))
			{
				P_3 = default!;
			}
			else if (P_4 == IntPtr.Zero && text.Equals(StringDecryptor.Decode_1391(), StringComparison.OrdinalIgnoreCase))
			{
				P_4 = default!;
			}
		}
		if (!flag && P_1 == IntPtr.Zero)
		{
			P_2 = IntPtr.Zero;
		}
		return P_2 != IntPtr.Zero;
	}

	[CompilerGenerated]
	internal static Vector3 smethod_3185(float P_0, float P_1, float P_2, ref Struct308 P_3)
	{
		Vector3 vector = new Vector3(P_3.array[12] + P_3.array[0] * P_0 + P_3.array[4] * P_1 + P_3.array[8] * P_2, P_3.array[13] + P_3.array[1] * P_0 + P_3.array[5] * P_1 + P_3.array[9] * P_2, P_3.array[14] + P_3.array[2] * P_0 + P_3.array[6] * P_1 + P_3.array[10] * P_2);
		Vector3 vector2 = new Vector3(0f - vector.X, 24f - vector.Y, 0f - vector.Z) * 0.05859375f;
		if (!(float_9 < 0.001f))
		{
			return Vector3.Transform(vector2, smethod_3161());
		}
		return vector2;
	}
}
