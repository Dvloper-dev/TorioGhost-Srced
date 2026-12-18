namespace ns0;

public static class Class14
{
	public const Enum0 enum0 = Enum0.enum0_4;

	internal const int @int = 26;

	public static Enum0 smethod_54(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return Enum0.enum0;
		}
		string[] array = P_0.Split('.');
		if (array.Length < 3 || !int.TryParse(array[1], out var result))
		{
			return Enum0.enum0;
		}
		if (result > 26)
		{
			return Enum0.enum0_4;
		}
		if (result < 26)
		{
			return Enum0.enum0;
		}
		int num = smethod_55(P_0);
		if (num < 0)
		{
			return Enum0.enum0;
		}
		int num2 = num / 1000;
		if (num2 > 7)
		{
			return Enum0.enum0_4;
		}
		if (num2 < 3)
		{
			return Enum0.enum0;
		}
		return (Enum0)num2;
	}

	public static int smethod_55(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return -1;
		}
		string[] array = P_0.Split('.');
		if (array.Length < 3 || array[2].Length != 4)
		{
			return -1;
		}
		if (!int.TryParse(array[2], out var result))
		{
			return -1;
		}
		return result;
	}
}
