using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Text.RegularExpressions;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Windows.ApplicationModel;
using Windows.Management.Deployment;
using ns3;

namespace ns0;

[SupportedOSPlatform("windows10.0.10240")]
public static class Class16
{
	public const string @string = "Microsoft.MinecraftUWP_8wekyb3d8bbwe";

	public static readonly string[] array = new string[4]
	{
		StringDecryptor.Decode_347(),
		StringDecryptor.Decode_348(),
		StringDecryptor.Decode_349(),
		StringDecryptor.Decode_350()
	};

	public static readonly string[] array_0 = new string[4]
	{
		StringDecryptor.Decode_351(),
		StringDecryptor.Decode_352(),
		StringDecryptor.Decode_353(),
		StringDecryptor.Decode_354()
	};

	public static readonly string[] array_1 = new string[3]
	{
		StringDecryptor.Decode_355(),
		StringDecryptor.Decode_356(),
		StringDecryptor.Decode_357()
	};

	public static readonly string[] array_2 = new string[4]
	{
		StringDecryptor.Decode_358(),
		StringDecryptor.Decode_359(),
		StringDecryptor.Decode_360(),
		StringDecryptor.Decode_361()
	};

	public static readonly string[] array_3 = new string[1] { StringDecryptor.Decode_362() };

	public static readonly string[] array_4;

	public static string? smethod_56(string P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return null;
		}
		Match match = Regex.Match(P_0.Trim(), StringDecryptor.Decode_340());
		if (!match.Success)
		{
			return null;
		}
		string value = match.Groups[1].Value;
		string value2 = match.Groups[2].Value;
		if (value2.Length >= 4 && Array.IndexOf(array_4, value + value2.Substring(0, 4)) >= 0)
		{
			return value + value2.Substring(0, 4);
		}
		if (value2.Length == 4)
		{
			return value + value2;
		}
		return value + value2.Substring(0, Math.Min(3, value2.Length));
	}

	public static string? smethod_57()
	{
		try
		{
			using IEnumerator<Package> enumerator = new PackageManager().FindPackagesForUser(StringDecryptor.Decode_0(), StringDecryptor.Decode_341()).GetEnumerator();
			if (enumerator.MoveNext())
			{
				PackageVersion version = enumerator.Current.Id.Version;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 4);
				defaultInterpolatedStringHandler.AppendFormatted(version.Major);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3());
				defaultInterpolatedStringHandler.AppendFormatted(version.Minor);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3());
				defaultInterpolatedStringHandler.AppendFormatted(version.Build);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3());
				defaultInterpolatedStringHandler.AppendFormatted(version.Revision);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_342(), 73, StringDecryptor.Decode_343());
		}
		return null;
	}

	public static Class15 smethod_58()
	{
		string text = smethod_57();
		if (text == null)
		{
			Class15 @class = new Class15();
			@class.property_4 = null;
			@class.method_59(false);
			@class.method_61(StringDecryptor.Decode_344());
			return @class;
		}
		string text2 = smethod_56(text);
		bool flag = text2 != null && Array.IndexOf(array_4, text2) >= 0;
		Class15 class2 = new Class15();
		class2.property_4 = text2 ?? text;
		class2.method_59(flag);
		class2.method_61((!flag) ? (StringDecryptor.Decode_345() + (text2 ?? text) + StringDecryptor.Decode_346()) : StringDecryptor.Decode_0());
		return class2;
	}

	static Class16()
	{
		List<string> list = new List<string>();
		list.AddRange(array);
		list.AddRange(array_0);
		list.AddRange(array_1);
		list.AddRange(array_2);
		list.AddRange(array_3);
		array_4 = list.ToArray();
	}
}
