using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using ns0;

namespace ns2;

internal static class Class661
{
	[CompilerGenerated]
	internal static float? nullable_1;

	internal static readonly float[] array = new float[3] { 0f, -0.3f, -1.22f };

	internal static float @float = float.NaN;

	internal static long @long;

	[CompilerGenerated]
	internal static float? nullable_1_0;

	[CompilerGenerated]
	internal static bool @bool;

	[SpecialName]
	[CompilerGenerated]
	public static float? smethod_3129()
	{
		return nullable_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void smethod_3130(float? P_0)
	{
		nullable_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static float? smethod_3131()
	{
		return nullable_1_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void smethod_3132(float? P_0)
	{
		nullable_1_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_3133()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static void smethod_3134(bool P_0)
	{
		@bool = P_0;
	}

	public static bool smethod_3135(out Vector3 P_0, out Vector3 P_1, out float P_2)
	{
		P_0 = (P_1 = default(Vector3));
		P_2 = 0f;
		nint num = StringHelper.smethod_3166();
		if (num == IntPtr.Zero)
		{
			return false;
		}
		ClientCore.Struct26? @struct = ClientCore.smethod_193(num);
		if (@struct.HasValue)
		{
			ClientCore.Struct26 valueOrDefault = @struct.GetValueOrDefault();
			float x = valueOrDefault.method_322().X;
			float y = valueOrDefault.method_322().Y;
			float z = valueOrDefault.method_322().Z;
			float num2 = valueOrDefault.method_324();
			P_0 = valueOrDefault.method_316();
			P_1 = valueOrDefault.method_318();
			P_2 = y;
			float num3 = P_0.Y - y;
			if (Math.Abs(num2 - 0.6f) < 0.01f && Math.Abs(x + 0.3f - P_0.X) < 0.05f && Math.Abs(z + 0.3f - P_0.Z) < 0.05f && num3 > 0.1f && num3 < 1.9f && float.IsFinite(P_1.X) && float.IsFinite(P_1.Y) && float.IsFinite(P_1.Z))
			{
				return (P_0 - P_1).Length() < 8f;
			}
			return false;
		}
		return false;
	}

	public static float? smethod_3136(float P_0, float P_1, float P_2)
	{
		smethod_3132(null);
		smethod_3134(false);
		nint num = StringHelper.smethod_3166();
		if (num == IntPtr.Zero)
		{
			return null;
		}
		ClientCore.Struct26? @struct = ClientCore.smethod_193(num);
		float y2;
		float y3;
		float y4;
		float num4;
		int num6;
		if (@struct.HasValue)
		{
			ClientCore.Struct26 valueOrDefault = @struct.GetValueOrDefault();
			float x = valueOrDefault.method_322().X;
			float y = valueOrDefault.method_322().Y;
			float z = valueOrDefault.method_322().Z;
			float num2 = valueOrDefault.method_324();
			float num3 = valueOrDefault.method_326();
			float x2 = valueOrDefault.method_316().X;
			y2 = valueOrDefault.method_316().Y;
			float z2 = valueOrDefault.method_316().Z;
			y3 = valueOrDefault.method_318().Y;
			y4 = valueOrDefault.method_320().Y;
			if (!(Math.Abs(num2 - 0.6f) < 0.01f) || !(num3 > 0.2f) || !(num3 < 2f) || !(Math.Abs(x + 0.3f - x2) < 0.05f) || !(Math.Abs(z + 0.3f - z2) < 0.05f) || !(Math.Abs(x2 - P_0) < 16f) || !(Math.Abs(z2 - P_2) < 16f))
			{
				return null;
			}
			num4 = y2 - y;
			if (!(num4 > 0.1f) || !(num4 < 1.9f))
			{
				return null;
			}
			smethod_3130(num3);
			smethod_3132(y);
			smethod_3134(Math.Abs(y2 - y3) < 0.0001f && Math.Abs(y4) < 0.0001f);
			if (!(num3 < 1f))
			{
				ulong? num5 = StringHelper.smethod_3167();
				if (num5.HasValue)
				{
					ulong valueOrDefault2 = num5.GetValueOrDefault();
					if ((valueOrDefault2 & 2) != 0L)
					{
						num6 = 1;
						goto IL_01df;
					}
				}
				num6 = 0;
			}
			else
			{
				num6 = 2;
			}
			goto IL_01df;
		}
		return null;
		IL_01df:
		int num7 = num6;
		long tickCount = Environment.TickCount64;
		if (!(Math.Abs(P_1 - @float) < 0.0001f))
		{
			@long = tickCount;
		}
		@float = P_1;
		if (Math.Abs(y2 - y3) < 0.0001f && Math.Abs(y4) < 0.0001f && tickCount - @long > 120)
		{
			float num8 = P_1 - y2;
			if (Math.Abs(num8) < 0.6f)
			{
				array[num7] = num8;
			}
		}
		return num4 + array[num7];
	}
}
