using ns4;

namespace ns0;

internal static class Class102
{
	internal const int @int = 5;

	internal const int int_0 = 11;

	public const int int_1 = 7;

	public static byte?[]? smethod_150(byte?[] P_0)
	{
		Class1060.smethod_4791(86256952L);
		if (P_0.Length < 16)
		{
			return null;
		}
		for (int i = 0; i < 5; i++)
		{
			if (!P_0[i].HasValue)
			{
				return null;
			}
		}
		if (P_0[0] == 233)
		{
			return null;
		}
		byte?[] array = (byte?[])P_0.Clone();
		array[0] = (byte)233;
		for (int j = 1; j < 5; j++)
		{
			array[j] = null;
		}
		return array;
	}

	public static byte?[]? smethod_151(byte?[] P_0)
	{
		if (P_0.Length >= 18 && P_0[5].HasValue && P_0[6].HasValue)
		{
			byte?[] array = smethod_150(P_0);
			if (array != null)
			{
				array[5] = (array[6] = (byte)144);
				return array;
			}
		}
		return null;
	}
}
