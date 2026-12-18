using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class624
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct272
	{
		public Vector3 vector3;
	}

	public static void smethod_2902(List<Struct316> P_0, IReadOnlyList<Vector3> P_1, Vector4 P_2)
	{
		int count = P_0.Count;
		Class591.smethod_2705(P_0, P_1, Vector3.UnitY, P_2, false);
		smethod_2906(P_0, count);
	}

	public static void smethod_2903(List<Struct316> P_0, Vector3 P_1, float P_2, float P_3, Vector4 P_4, int P_5 = 12)
	{
		Vector3[] array = new Vector3[P_5];
		for (int i = 0; i < P_5; i++)
		{
			float x = (float)i * (MathF.PI * 2f) / (float)P_5;
			array[i] = P_1 + new Vector3(MathF.Cos(x) * P_2, 0f, MathF.Sin(x) * P_3);
		}
		smethod_2902(P_0, array, P_4);
	}

	public static void smethod_2904(List<Struct316> P_0, Vector3 P_1, float P_2, float P_3, Vector4 P_4, int P_5 = 48)
	{
		Struct272 @struct = default(Struct272);
		@struct.vector3 = P_1;
		int count = P_0.Count;
		for (int i = 0; i < P_5; i++)
		{
			float num = (float)i * (MathF.PI * 2f) / (float)P_5;
			float num2 = (float)(i + 1) * (MathF.PI * 2f) / (float)P_5;
			Class591.smethod_2704(P_0, smethod_2907(P_2, num, ref @struct), smethod_2907(P_3, num, ref @struct), smethod_2907(P_3, num2, ref @struct), Vector3.UnitY, P_4, false);
			Class591.smethod_2704(P_0, smethod_2907(P_2, num, ref @struct), smethod_2907(P_3, num2, ref @struct), smethod_2907(P_2, num2, ref @struct), Vector3.UnitY, P_4, false);
		}
		smethod_2906(P_0, count);
	}

	public static void smethod_2905(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, float P_3, Vector4 P_4)
	{
		Vector3 vector = P_2 - P_1;
		Vector3 vector2 = Vector3.Normalize(new Vector3(0f - vector.Z, 0f, vector.X)) * (P_3 * 0.5f);
		smethod_2902(P_0, new Vector3[4]
		{
			P_1 - vector2,
			P_2 - vector2,
			P_2 + vector2,
			P_1 + vector2
		}, P_4);
	}

	internal static void smethod_2906(List<Struct316> P_0, int P_1)
	{
		for (int i = P_1; i < P_0.Count; i++)
		{
			Struct316 value = P_0[i];
			value.@bool = true;
			P_0[i] = value;
		}
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2907(float P_0, float P_1, ref Struct272 P_2)
	{
		return P_2.vector3 + new Vector3(MathF.Cos(P_1) * P_0, 0f, MathF.Sin(P_1) * P_0);
	}
}
