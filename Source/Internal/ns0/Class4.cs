using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

public sealed class Class4 : IComparer<string>
{
	public static readonly Class4 class4 = new Class4();

	public int Compare(string? P_0, string? P_1)
	{
		(Version Main, (string Label, int Number)? Pre) tuple = smethod_0(P_0 ?? StringDecryptor.Decode_0());
		Version item = tuple.Main;
		(string, int)? item2 = tuple.Pre;
		(Version Main, (string Label, int Number)? Pre) tuple2 = smethod_0(P_1 ?? StringDecryptor.Decode_0());
		Version item3 = tuple2.Main;
		(string, int)? item4 = tuple2.Pre;
		int num = item.CompareTo(item3);
		if (num != 0)
		{
			return num;
		}
		if (!item2.HasValue && !item4.HasValue)
		{
			return 0;
		}
		if (!item2.HasValue)
		{
			return 1;
		}
		if (!item4.HasValue)
		{
			return -1;
		}
		int num2 = string.CompareOrdinal(item2.Value.Item1, item4.Value.Item1);
		if (num2 != 0)
		{
			return num2;
		}
		return item2.Value.Item2.CompareTo(item4.Value.Item2);
	}

	internal static (Version Main, (string Label, int Number)? Pre) smethod_0(string P_0)
	{
		P_0 = P_0.Trim().TrimStart('v', 'V');
		int num = P_0.IndexOf('+');
		if (num >= 0)
		{
			P_0 = P_0.Substring(0, num);
		}
		string text = P_0;
		string text2 = null;
		int num2 = P_0.IndexOf('-');
		if (num2 >= 0)
		{
			text = P_0.Substring(0, num2);
			text2 = P_0.Substring(num2 + 1);
		}
		if (!Version.TryParse(text, out Version result) && !Version.TryParse(string.Join(StringDecryptor.Decode_3(), text.Split('.').Concat(new string[3]
		{
			StringDecryptor.Decode_4(),
			StringDecryptor.Decode_4(),
			StringDecryptor.Decode_4()
		}).Take(3)), out result))
		{
			result = new Version(0, 0, 0);
		}
		(string, int)? item = null;
		if (!string.IsNullOrEmpty(text2))
		{
			string[] array = text2.Split('.');
			string item2 = array[0];
			int result2;
			int item3 = ((array.Length > 1 && int.TryParse(array[1], out result2)) ? result2 : 0);
			item = (item2, item3);
		}
		return (Main: result, Pre: item);
	}
}
