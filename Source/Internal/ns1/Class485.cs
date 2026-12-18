using System;
using System.Runtime.CompilerServices;
using ns0;

namespace ns1;

internal static class Class485
{
	public const float @float = 5.7f;

	public const float float_0 = 5.7f;

	public const float float_1 = 12f;

	internal static bool @bool;

	internal static float float_2 = 7f;

	[SpecialName]
	public static bool smethod_2240()
	{
		return @bool;
	}

	[SpecialName]
	public static float smethod_2241()
	{
		return float_2;
	}

	public static bool smethod_2242(double P_0)
	{
		return P_0 > 5.704999809265137;
	}

	public static bool smethod_2243(bool P_0, bool P_1, float P_2)
	{
		@bool = P_1;
		float_2 = Math.Clamp(P_2, 5.7f, 12f);
		return ClientCore.smethod_362(P_0 && @bool, float_2);
	}
}
