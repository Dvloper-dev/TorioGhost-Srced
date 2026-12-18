using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ns2;

internal static class Class591
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct230
	{
		public Vector3 vector3;

		public Vector3 vector3_0;

		public Vector3 vector3_1;

		public Vector3 vector3_2;

		public List<Struct316> list_1;

		public Vector4 vector4;
	}

	public static void smethod_2704(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, Vector4 P_5, bool P_6)
	{
		Vector3 vector = (P_1 + P_2 + P_3) / 3f;
		P_0.Add(new Struct316
		{
			vector3 = P_1,
			vector3_0 = P_2,
			vector3_1 = P_3,
			vector3_2 = vector - P_4 * 0.05f,
			vector4 = P_5,
			bool_1 = P_6
		});
		P_0.Add(new Struct316
		{
			vector3 = P_1,
			vector3_0 = P_3,
			vector3_1 = P_2,
			vector3_2 = vector + P_4 * 0.05f,
			vector4 = P_5,
			bool_1 = P_6
		});
	}

	public static void smethod_2705(List<Struct316> P_0, IReadOnlyList<Vector3> P_1, Vector3 P_2, Vector4 P_3, bool P_4)
	{
		for (int i = 1; i + 1 < P_1.Count; i++)
		{
			smethod_2704(P_0, P_1[0], P_1[i], P_1[i + 1], P_2, P_3, P_4);
		}
	}

	public static void smethod_2706(List<Struct316> P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, Vector3 P_4, float P_5, float P_6, float P_7, Vector4 P_8)
	{
		Struct230 @struct = default(Struct230);
		@struct.vector3 = P_1;
		@struct.list_1 = P_0;
		@struct.vector4 = P_8;
		@struct.vector3_0 = P_2 * P_5;
		@struct.vector3_1 = P_3 * P_6;
		@struct.vector3_2 = P_4 * P_7;
		smethod_2708(smethod_2707(-1, -1, -1, ref @struct), smethod_2707(1, -1, -1, ref @struct), smethod_2707(1, 1, -1, ref @struct), smethod_2707(-1, 1, -1, ref @struct), ref @struct);
		smethod_2708(smethod_2707(-1, -1, 1, ref @struct), smethod_2707(1, -1, 1, ref @struct), smethod_2707(1, 1, 1, ref @struct), smethod_2707(-1, 1, 1, ref @struct), ref @struct);
		smethod_2708(smethod_2707(-1, -1, -1, ref @struct), smethod_2707(-1, 1, -1, ref @struct), smethod_2707(-1, 1, 1, ref @struct), smethod_2707(-1, -1, 1, ref @struct), ref @struct);
		smethod_2708(smethod_2707(1, -1, -1, ref @struct), smethod_2707(1, 1, -1, ref @struct), smethod_2707(1, 1, 1, ref @struct), smethod_2707(1, -1, 1, ref @struct), ref @struct);
		smethod_2708(smethod_2707(-1, -1, -1, ref @struct), smethod_2707(1, -1, -1, ref @struct), smethod_2707(1, -1, 1, ref @struct), smethod_2707(-1, -1, 1, ref @struct), ref @struct);
		smethod_2708(smethod_2707(-1, 1, -1, ref @struct), smethod_2707(1, 1, -1, ref @struct), smethod_2707(1, 1, 1, ref @struct), smethod_2707(-1, 1, 1, ref @struct), ref @struct);
	}

	[CompilerGenerated]
	internal static Vector3 smethod_2707(int P_0, int P_1, int P_2, ref Struct230 P_3)
	{
		return P_3.vector3 + P_3.vector3_0 * P_0 + P_3.vector3_1 * P_1 + P_3.vector3_2 * P_2;
	}

	[CompilerGenerated]
	internal static void smethod_2708(Vector3 P_0, Vector3 P_1, Vector3 P_2, Vector3 P_3, ref Struct230 P_4)
	{
		P_4.list_1.Add(new Struct316
		{
			vector3 = P_0,
			vector3_0 = P_1,
			vector3_1 = P_2,
			vector3_2 = P_4.vector3,
			vector4 = P_4.vector4,
			bool_1 = true
		});
		P_4.list_1.Add(new Struct316
		{
			vector3 = P_0,
			vector3_0 = P_2,
			vector3_1 = P_3,
			vector3_2 = P_4.vector3,
			vector4 = P_4.vector4,
			bool_1 = true
		});
	}
}
