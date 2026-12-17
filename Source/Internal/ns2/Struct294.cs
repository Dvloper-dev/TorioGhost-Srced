using System.Numerics;
using System.Runtime.CompilerServices;

namespace ns2;

internal readonly struct Struct294
{
	public readonly Vector2 vector2;

	public readonly Vector2 vector2_0;

	public readonly Vector2 vector2_1;

	public readonly Vector4 vector4;

	public readonly Class691? class691;

	public readonly Vector2 vector2_2;

	public readonly Vector2 vector2_3;

	public readonly Vector2 vector2_4;

	[CompilerGenerated]
	private readonly Vector3 vector3;

	[CompilerGenerated]
	private readonly Vector3 vector3_0;

	[CompilerGenerated]
	private readonly bool @bool;

	[CompilerGenerated]
	private readonly bool bool_0;

	[CompilerGenerated]
	private readonly Vector3 vector3_1;

	[SpecialName]
	[CompilerGenerated]
	public Vector3 method_1671()
	{
		return vector3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1672(Vector3 P_0)
	{
		vector3 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 method_1673()
	{
		return vector3_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1674(Vector3 P_0)
	{
		vector3_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_1675()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1676(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_1677()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1678(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 method_1679()
	{
		return vector3_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1680(Vector3 P_0)
	{
		vector3_1 = P_0;
	}

	public Struct294(Vector2 P_0, Vector2 P_1, Vector2 P_2, Vector4 P_3)
	{
		vector3 = default(Vector3);
		vector3_0 = default(Vector3);
		@bool = false;
		bool_0 = false;
		vector3_1 = default(Vector3);
		vector2 = P_0;
		vector2_0 = P_1;
		vector2_1 = P_2;
		vector4 = P_3;
		class691 = null;
		vector2_2 = (vector2_3 = (vector2_4 = default(Vector2)));
	}

	public Struct294(Vector2 P_0, Vector2 P_1, Vector2 P_2, Vector4 P_3, Class691 P_4, Vector2 P_5, Vector2 P_6, Vector2 P_7)
	{
		vector3 = default(Vector3);
		vector3_0 = default(Vector3);
		@bool = false;
		bool_0 = false;
		vector3_1 = default(Vector3);
		vector2 = P_0;
		vector2_0 = P_1;
		vector2_1 = P_2;
		vector4 = P_3;
		class691 = P_4;
		vector2_2 = P_5;
		vector2_3 = P_6;
		vector2_4 = P_7;
	}
}
