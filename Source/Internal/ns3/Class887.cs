using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

public static class Class887
{
	public sealed class Class888(uint[], uint[], uint[], uint[], uint[], uint[], uint[]) : IEquatable<Class888>
	{
		[CompilerGenerated]
		private readonly uint[] array;

		[CompilerGenerated]
		private readonly uint[] array_0;

		[CompilerGenerated]
		private readonly uint[] array_1;

		[CompilerGenerated]
		private readonly uint[] array_2;

		[CompilerGenerated]
		private readonly uint[] array_3;

		[CompilerGenerated]
		private readonly uint[] array_4;

		[CompilerGenerated]
		private readonly uint[] array_5;

		[CompilerGenerated]
		private Type property_437
		{
			[CompilerGenerated]
			get
			{
				return typeof(Class888);
			}
		}

		public Class888(uint[] P_0, uint[] P_1, uint[] P_2, uint[] P_3, uint[] P_4, uint[] P_5, uint[] P_6)
		{
			array = P_0;
			array_0 = P_1;
			array_1 = P_2;
			array_2 = P_3;
			array_3 = P_4;
			array_4 = P_5;
			array_5 = P_6;
			base._002Ector();
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_2166()
		{
			return P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2167(uint[] P_0)
		{
			P_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_2168()
		{
			return array_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2169(uint[] P_0)
		{
			array_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_2170()
		{
			return array_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2171(uint[] P_0)
		{
			array_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_2172()
		{
			return array_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2173(uint[] P_0)
		{
			array_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_2174()
		{
			return array_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2175(uint[] P_0)
		{
			array_3 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_2176()
		{
			return array_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2177(uint[] P_0)
		{
			array_4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint[] method_2178()
		{
			return array_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2179(uint[] P_0)
		{
			array_5 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3834());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_2180(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool method_2180(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append(StringDecryptor.Decode_3727());
			P_0.Append(method_2166());
			P_0.Append(StringDecryptor.Decode_3728());
			P_0.Append(method_2168());
			P_0.Append(StringDecryptor.Decode_3659());
			P_0.Append(method_2170());
			P_0.Append(StringDecryptor.Decode_3729());
			P_0.Append(method_2172());
			P_0.Append(StringDecryptor.Decode_3742());
			P_0.Append(method_2174());
			P_0.Append(StringDecryptor.Decode_3743());
			P_0.Append(method_2176());
			P_0.Append(StringDecryptor.Decode_3744());
			P_0.Append(method_2178());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Class888? P_0, Class888? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Class888? P_0, Class888? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((EqualityComparer<Type>.Default.GetHashCode(property_437) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(P_0)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_0)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_1)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_2)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_3)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_4)) * -1521134295 + EqualityComparer<uint[]>.Default.GetHashCode(array_5);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Class888);
		}

		[CompilerGenerated]
		public bool Equals(Class888? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && property_437 == P_0.property_437 && EqualityComparer<uint[]>.Default.Equals(P_0, P_0.P_0) && EqualityComparer<uint[]>.Default.Equals(array_0, P_0.array_0) && EqualityComparer<uint[]>.Default.Equals(array_1, P_0.array_1) && EqualityComparer<uint[]>.Default.Equals(array_2, P_0.array_2) && EqualityComparer<uint[]>.Default.Equals(array_3, P_0.array_3) && EqualityComparer<uint[]>.Default.Equals(array_4, P_0.array_4))
				{
					return EqualityComparer<uint[]>.Default.Equals(array_5, P_0.array_5);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Class888 method_2181()
		{
			return new Class888(this);
		}

		[CompilerGenerated]
		private Class888(Class888 P_0)
		{
			array = P_0.array;
			array_0 = P_0.array_0;
			array_1 = P_0.array_1;
			array_2 = P_0.array_2;
			array_3 = P_0.array_3;
			array_4 = P_0.array_4;
			array_5 = P_0.array_5;
		}

		[CompilerGenerated]
		public void method_2182(out uint[] P_0, out uint[] P_1, out uint[] P_2, out uint[] P_3, out uint[] P_4, out uint[] P_5, out uint[] P_6)
		{
			P_0 = method_2166();
			P_1 = method_2168();
			P_2 = method_2170();
			P_3 = method_2172();
			P_4 = method_2174();
			P_5 = method_2176();
			P_6 = method_2178();
		}
	}

	[CompilerGenerated]
	private static class Class889
	{
		public static FileSystemEventHandler fileSystemEventHandler;
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class Class890
	{
		public static readonly Class890 class890 = new Class890();

		public static Func<string, FileInfo> func_2;

		public static Func<FileInfo, DateTime> func_2_0;

		internal FileInfo method_2183(string P_0)
		{
			return new FileInfo(P_0);
		}

		internal DateTime method_2184(FileInfo P_0)
		{
			return P_0.LastWriteTimeUtc;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct Struct383
	{
		public Dictionary<string, List<uint>> dictionary_2;
	}

	private static FileSystemWatcher? fileSystemWatcher;

	private static string? @string;

	private static DateTime dateTime = DateTime.MinValue;

	[CompilerGenerated]
	private static Action? action;

	private static readonly object @object = new object();

	private static Dictionary<string, string>? dictionary_2;

	private static DateTime dateTime_0;

	private static readonly TimeSpan timeSpan = TimeSpan.FromSeconds(30L);

	private static Dictionary<string, string>? dictionary_2_0;

	private static DateTime dateTime_1;

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4170(Action? P_0)
	{
		Action action = Class887.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref Class887.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4171(Action? P_0)
	{
		Action action = Class887.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref Class887.action, value, action2);
		}
		while ((object)action != action2);
	}

	public static string? smethod_4172()
	{
		string text = @string;
		if (!string.IsNullOrEmpty(text) && File.Exists(text))
		{
			return text;
		}
		return smethod_4173();
	}

	private static string? smethod_4173()
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), StringDecryptor.Decode_806(), StringDecryptor.Decode_3025());
			if (!Directory.Exists(path))
			{
				return null;
			}
			string[] files = Directory.GetFiles(path, StringDecryptor.Decode_3026(), SearchOption.AllDirectories);
			if (files.Length == 0)
			{
				return null;
			}
			return (from P_0 in files
				select new FileInfo(P_0) into P_0
				orderby P_0.LastWriteTimeUtc descending
				select P_0).FirstOrDefault()?.FullName;
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static void smethod_4174()
	{
		try
		{
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), StringDecryptor.Decode_806(), StringDecryptor.Decode_3025());
			if (Directory.Exists(path))
			{
				fileSystemWatcher?.Dispose();
				fileSystemWatcher = new FileSystemWatcher(path, StringDecryptor.Decode_3026())
				{
					IncludeSubdirectories = true,
					NotifyFilter = (NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.LastWrite)
				};
				fileSystemWatcher.Changed += smethod_4175;
				fileSystemWatcher.Created += smethod_4175;
				fileSystemWatcher.EnableRaisingEvents = true;
				@string = smethod_4173();
			}
		}
		catch (Exception)
		{
		}
	}

	private static void smethod_4175(object P_0, FileSystemEventArgs P_1)
	{
		smethod_4176();
		if ((DateTime.UtcNow - dateTime).TotalMilliseconds < 500.0)
		{
			return;
		}
		dateTime = DateTime.UtcNow;
		@string = smethod_4173();
		try
		{
			action?.Invoke();
		}
		catch (Exception)
		{
		}
	}

	public static void smethod_4176()
	{
		lock (@object)
		{
			dictionary_2 = null;
			dictionary_2_0 = null;
		}
	}

	public static Dictionary<string, string> smethod_4177()
	{
		lock (@object)
		{
			if (dictionary_2_0 == null || DateTime.UtcNow - dateTime_1 > timeSpan)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
				string text = smethod_4172();
				if (!string.IsNullOrEmpty(text) && File.Exists(text))
				{
					try
					{
						using FileStream stream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
						using StreamReader streamReader = new StreamReader(stream);
						string text2;
						while ((text2 = streamReader.ReadLine()) != null)
						{
							int num = text2.IndexOf(':');
							if (num > 0)
							{
								dictionary[text2.Substring(0, num).Trim()] = text2.Substring(num + 1).Trim();
							}
						}
					}
					catch (Exception ex)
					{
						Class918.smethod_4230(ex, StringDecryptor.Decode_3027(), 135, StringDecryptor.Decode_3028());
					}
				}
				dictionary_2_0 = dictionary;
				dateTime_1 = DateTime.UtcNow;
			}
			return new Dictionary<string, string>(dictionary_2_0, StringComparer.OrdinalIgnoreCase);
		}
	}

	public static Dictionary<string, string> smethod_4178()
	{
		lock (@object)
		{
			if (dictionary_2 == null || DateTime.UtcNow - dateTime_0 > timeSpan)
			{
				dictionary_2 = smethod_4179();
				dateTime_0 = DateTime.UtcNow;
			}
			return new Dictionary<string, string>(dictionary_2, StringComparer.OrdinalIgnoreCase);
		}
	}

	private static Dictionary<string, string> smethod_4179()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string text = smethod_4172();
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			return dictionary;
		}
		try
		{
			using FileStream stream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			using StreamReader streamReader = new StreamReader(stream);
			string text2;
			while ((text2 = streamReader.ReadLine()) != null)
			{
				if (string.IsNullOrWhiteSpace(text2))
				{
					continue;
				}
				int num = text2.IndexOf(':');
				if (num <= 0 || num >= text2.Length - 1)
				{
					continue;
				}
				string text3 = text2.Substring(0, num).Trim();
				string text4 = text2.Substring(num + 1).Trim();
				if (text4.Contains(','))
				{
					text4 = text4.Split(',')[0].Trim();
				}
				if (int.TryParse(text4, out var result))
				{
					string value = smethod_4180(result);
					if (text3.Equals(StringDecryptor.Decode_3029(), StringComparison.OrdinalIgnoreCase))
					{
						dictionary[StringDecryptor.Decode_77()] = value;
						dictionary[StringDecryptor.Decode_75()] = value;
					}
					else if (text3.Equals(StringDecryptor.Decode_3030(), StringComparison.OrdinalIgnoreCase))
					{
						dictionary[StringDecryptor.Decode_76()] = value;
					}
					else if (text3.Equals(StringDecryptor.Decode_3031(), StringComparison.OrdinalIgnoreCase))
					{
						dictionary[StringDecryptor.Decode_79()] = value;
					}
					else if (text3.Equals(StringDecryptor.Decode_3032(), StringComparison.OrdinalIgnoreCase))
					{
						dictionary[StringDecryptor.Decode_80()] = value;
					}
					else if (text3.Equals(StringDecryptor.Decode_3033(), StringComparison.OrdinalIgnoreCase))
					{
						dictionary[StringDecryptor.Decode_82()] = value;
						dictionary[StringDecryptor.Decode_83()] = value;
						dictionary[StringDecryptor.Decode_84()] = value;
					}
					else if (text3.Equals(StringDecryptor.Decode_3034(), StringComparison.OrdinalIgnoreCase))
					{
						dictionary[StringDecryptor.Decode_85()] = value;
						dictionary[StringDecryptor.Decode_86()] = value;
					}
					else if (text3.Equals(StringDecryptor.Decode_3035(), StringComparison.OrdinalIgnoreCase))
					{
						dictionary[StringDecryptor.Decode_2946()] = value;
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return dictionary;
	}

	public static string smethod_4180(int P_0)
	{
		switch (P_0)
		{
		case -100:
		case -99:
			return StringDecryptor.Decode_965();
		case -98:
			return StringDecryptor.Decode_966();
		case -97:
			return StringDecryptor.Decode_967();
		case -96:
		case -95:
			return StringDecryptor.Decode_2919();
		case -94:
			return StringDecryptor.Decode_2920();
		case 32:
			return StringDecryptor.Decode_1132();
		case 16:
			return StringDecryptor.Decode_2892();
		case 17:
			return StringDecryptor.Decode_2893();
		case 18:
			return StringDecryptor.Decode_2895();
		case 9:
			return StringDecryptor.Decode_2009();
		case 20:
			return StringDecryptor.Decode_2930();
		case 27:
			return StringDecryptor.Decode_2843();
		case 13:
			return StringDecryptor.Decode_2844();
		case 8:
			return StringDecryptor.Decode_2845();
		case 45:
			return StringDecryptor.Decode_2846();
		case 46:
			return StringDecryptor.Decode_2776();
		case 36:
			return StringDecryptor.Decode_2847();
		case 35:
			return StringDecryptor.Decode_2848();
		case 33:
			return StringDecryptor.Decode_2849();
		case 34:
			return StringDecryptor.Decode_2850();
		case 37:
			return StringDecryptor.Decode_259();
		case 38:
			return StringDecryptor.Decode_2851();
		case 39:
			return StringDecryptor.Decode_260();
		case 40:
			return StringDecryptor.Decode_2852();
		default:
			if (P_0 >= 65 && P_0 <= 90)
			{
				return ((char)(P_0 + 32)).ToString();
			}
			if (P_0 >= 48 && P_0 <= 57)
			{
				return ((char)P_0).ToString();
			}
			if (P_0 >= 112 && P_0 <= 123)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_512());
				defaultInterpolatedStringHandler.AppendFormatted(P_0 - 111);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			return StringDecryptor.Decode_55();
		}
	}

	public static HashSet<uint> smethod_4181()
	{
		HashSet<uint> hashSet = new HashSet<uint> { 27u, 69u, 84u, 191u, 66u, 13u };
		string text = smethod_4172();
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			return hashSet;
		}
		try
		{
			using FileStream stream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			using StreamReader streamReader = new StreamReader(stream);
			string text2;
			while ((text2 = streamReader.ReadLine()) != null)
			{
				if (string.IsNullOrWhiteSpace(text2))
				{
					continue;
				}
				int num = text2.IndexOf(':');
				if (num <= 0 || num >= text2.Length - 1)
				{
					continue;
				}
				string text3 = text2.Substring(0, num).Trim();
				string text4 = text2.Substring(num + 1).Trim();
				if (!text3.StartsWith(StringDecryptor.Decode_3036(), StringComparison.OrdinalIgnoreCase) || (!text3.Contains(StringDecryptor.Decode_3037(), StringComparison.OrdinalIgnoreCase) && !text3.Contains(StringDecryptor.Decode_3038(), StringComparison.OrdinalIgnoreCase) && !text3.Contains(StringDecryptor.Decode_3039(), StringComparison.OrdinalIgnoreCase) && !text3.Contains(StringDecryptor.Decode_3040(), StringComparison.OrdinalIgnoreCase) && !text3.Contains(StringDecryptor.Decode_3041(), StringComparison.OrdinalIgnoreCase)))
				{
					continue;
				}
				string[] array = text4.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i].Trim(), out var result) && result > 0)
					{
						hashSet.Add((uint)result);
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return hashSet;
	}

	public static Class888 smethod_4182()
	{
		Struct383 @struct = default(Struct383);
		@struct.dictionary_2 = new Dictionary<string, List<uint>>(StringComparer.OrdinalIgnoreCase);
		string text = smethod_4172();
		if (!string.IsNullOrEmpty(text) && File.Exists(text))
		{
			try
			{
				using FileStream stream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				using StreamReader streamReader = new StreamReader(stream);
				string text2;
				while ((text2 = streamReader.ReadLine()) != null)
				{
					int num = text2.IndexOf(':');
					if (num <= 0)
					{
						continue;
					}
					string text3 = text2.Substring(0, num).Trim();
					if (!text3.StartsWith(StringDecryptor.Decode_2821(), StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					string text4 = text3;
					int length = StringDecryptor.Decode_2821().Length;
					string key = text4.Substring(length, text4.Length - length);
					List<uint> list = new List<uint>();
					text4 = text2;
					int num2 = num + 1;
					string[] array = text4.Substring(num2, text4.Length - num2).Split(',');
					for (length = 0; length < array.Length; length++)
					{
						if (int.TryParse(array[length].Trim(), out var result) && result > 0 && result <= 254)
						{
							list.Add((uint)result);
							switch (result)
							{
							case 16:
								list.Add(160u);
								list.Add(161u);
								break;
							case 17:
								list.Add(162u);
								list.Add(163u);
								break;
							case 18:
								list.Add(164u);
								list.Add(165u);
								break;
							}
						}
					}
					if (list.Count > 0)
					{
						@struct.dictionary_2[key] = list;
					}
				}
			}
			catch (Exception ex)
			{
				Class918.smethod_4230(ex, StringDecryptor.Decode_3027(), 407, StringDecryptor.Decode_3042());
			}
		}
		return new Class888(smethod_4184(StringDecryptor.Decode_1107(), new uint[1] { 87u }, ref @struct), smethod_4184(StringDecryptor.Decode_1108(), new uint[1] { 83u }, ref @struct), smethod_4184(StringDecryptor.Decode_259(), new uint[1] { 65u }, ref @struct), smethod_4184(StringDecryptor.Decode_260(), new uint[1] { 68u }, ref @struct), smethod_4184(StringDecryptor.Decode_77(), new uint[1] { 32u }, ref @struct), smethod_4184(StringDecryptor.Decode_1142(), new uint[3] { 16u, 160u, 161u }, ref @struct), smethod_4184(StringDecryptor.Decode_1055(), new uint[3] { 17u, 162u, 163u }, ref @struct));
	}

	public static HashSet<uint> smethod_4183()
	{
		HashSet<uint> hashSet = new HashSet<uint>
		{
			87u, 65u, 83u, 68u, 32u, 16u, 160u, 161u, 17u, 162u,
			163u, 38u, 40u, 37u, 39u
		};
		string text = smethod_4172();
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			return hashSet;
		}
		try
		{
			using FileStream stream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			using StreamReader streamReader = new StreamReader(stream);
			string text2;
			while ((text2 = streamReader.ReadLine()) != null)
			{
				if (string.IsNullOrWhiteSpace(text2))
				{
					continue;
				}
				int num = text2.IndexOf(':');
				if (num <= 0 || num >= text2.Length - 1)
				{
					continue;
				}
				string text3 = text2.Substring(0, num).Trim();
				string text4 = text2.Substring(num + 1).Trim();
				if (!text3.StartsWith(StringDecryptor.Decode_3036(), StringComparison.OrdinalIgnoreCase) || (!text3.Contains(StringDecryptor.Decode_3043(), StringComparison.OrdinalIgnoreCase) && !text3.Contains(StringDecryptor.Decode_3044(), StringComparison.OrdinalIgnoreCase) && !text3.Contains(StringDecryptor.Decode_3045(), StringComparison.OrdinalIgnoreCase) && !text3.Contains(StringDecryptor.Decode_3046(), StringComparison.OrdinalIgnoreCase) && !text3.Contains(StringDecryptor.Decode_3047(), StringComparison.OrdinalIgnoreCase) && !text3.Contains(StringDecryptor.Decode_3048(), StringComparison.OrdinalIgnoreCase) && !text3.Contains(StringDecryptor.Decode_3049(), StringComparison.OrdinalIgnoreCase)))
				{
					continue;
				}
				string[] array = text4.Split(',');
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i].Trim(), out var result) && result > 0)
					{
						hashSet.Add((uint)result);
						switch (result)
						{
						case 16:
							hashSet.Add(160u);
							hashSet.Add(161u);
							break;
						case 17:
							hashSet.Add(162u);
							hashSet.Add(163u);
							break;
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return hashSet;
	}

	[CompilerGenerated]
	internal static uint[] smethod_4184(string P_0, uint[] P_1, ref Struct383 P_2)
	{
		if (!P_2.dictionary_2.TryGetValue(P_0, out List<uint> value))
		{
			return P_1;
		}
		return value.ToArray();
	}
}
