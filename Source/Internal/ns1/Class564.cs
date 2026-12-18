using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns11;
using ns4;

namespace ns1;

internal static class Class564
{
	internal static volatile bool @bool;

	[CompilerGenerated]
	internal static double @double = 64.0;

	[CompilerGenerated]
	internal static bool bool_0 = true;

	[CompilerGenerated]
	internal static bool bool_1 = true;

	[CompilerGenerated]
	internal static bool bool_2 = true;

	[CompilerGenerated]
	internal static bool bool_3 = true;

	[CompilerGenerated]
	internal static bool bool_4 = false;

	[CompilerGenerated]
	internal static int @int = 0;

	[CompilerGenerated]
	internal static bool bool_5 = true;

	[SpecialName]
	public static bool smethod_2521()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public static double smethod_2522()
	{
		return @double;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2523(double P_0)
	{
		@double = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2524()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2525(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2526()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2527(bool P_0)
	{
		bool_1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2528()
	{
		return bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2529(bool P_0)
	{
		bool_2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2530()
	{
		return bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2531(bool P_0)
	{
		bool_3 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2532()
	{
		return bool_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2533(bool P_0)
	{
		bool_4 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static int smethod_2534()
	{
		return @int;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2535(int P_0)
	{
		@int = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_2536()
	{
		return bool_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2537(bool P_0)
	{
		bool_5 = P_0;
	}

	public static void smethod_2538(IEnumerable<string> P_0)
	{
		HashSet<string> hashSet = new HashSet<string>(P_0, StringComparer.OrdinalIgnoreCase);
		smethod_2525(hashSet.Contains(StringDecryptor.Decode_148()) || hashSet.Contains(StringDecryptor.Decode_1349()) || hashSet.Contains(StringDecryptor.Decode_1350()));
		smethod_2527(hashSet.Contains(StringDecryptor.Decode_149()) || hashSet.Contains(StringDecryptor.Decode_1351()) || hashSet.Contains(StringDecryptor.Decode_1352()));
		smethod_2529(hashSet.Contains(StringDecryptor.Decode_151()) || hashSet.Contains(StringDecryptor.Decode_1353()) || hashSet.Contains(StringDecryptor.Decode_1354()));
		smethod_2531(hashSet.Contains(StringDecryptor.Decode_150()) || hashSet.Contains(StringDecryptor.Decode_1355()));
	}

	public static bool smethod_2539(bool P_0)
	{
		@bool = P_0;
		Class565.smethod_2595();
		HashHelper.smethod_2389(StringDecryptor.Decode_1356(), P_0);
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_1356(), P_0);
		return true;
	}

	public static bool smethod_2540(bool P_0, double P_1)
	{
		smethod_2523(P_1);
		return smethod_2539(P_0);
	}

	internal static void smethod_2541()
	{
		Class571 @class = Class571.smethod_2623();
		smethod_2523(@class.property_282);
		smethod_2538(@class.property_281.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
		smethod_2535(@class.property_285);
		smethod_2537(@class.property_283);
		smethod_2533(@class.property_284);
		smethod_2540(NotificationState.smethod_4609(StringDecryptor.Decode_147()), @class.property_282);
	}
}
