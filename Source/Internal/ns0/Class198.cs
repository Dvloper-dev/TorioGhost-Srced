using ns4;

namespace ns0;

internal static class Class198
{
	public static string? smethod_1226(string? P_0)
	{
		Class1069.smethod_4813(1082662773L);
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return null;
		}
		string text = P_0.Trim();
		string[] array = text.Split('.');
		if (array.Length < 3)
		{
			return text;
		}
		return array[2];
	}
}
