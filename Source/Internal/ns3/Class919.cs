using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class Class919
{
	internal sealed class Class920
	{
		public bool @bool;

		public long @long;

		public long long_0;

		public List<(string What, long Ticks)> list_1 = new List<(string, long)>(64);

		public long long_1;

		public int @int;

		public int int_0;

		public TimeSpan timeSpan;

		public TimeSpan timeSpan_0;

		public uint @uint;

		public long long_2;

		public DateTime dateTime;

		public long long_3;

		public int int_1;

		public Dictionary<string, Class921> dictionary_2 = new Dictionary<string, Class921>();

		public long long_4;

		public long long_5;

		public long long_6;

		public long long_7;
	}

	internal sealed class Class921
	{
		public long @long;

		public long long_0;

		public int @int;
	}

	internal struct Struct391
	{
		public uint @uint;

		public uint uint_0;

		public nuint nuint;

		public nuint nuint_0;

		public nuint nuint_1;

		public nuint nuint_2;

		public nuint nuint_3;

		public nuint nuint_4;

		public nuint nuint_5;

		public nuint nuint_6;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class922
	{
		public static readonly Class922 class922 = new Class922();

		public static Comparison<(string What, long Ticks)> comparison_1;

		public static Comparison<KeyValuePair<string, Class921>> comparison_1_0;

		internal int method_2296((string What, long Ticks) a, (string What, long Ticks) b)
		{
			return b.Ticks.CompareTo(a.Ticks);
		}

		internal int method_2297(KeyValuePair<string, Class921> a, KeyValuePair<string, Class921> b)
		{
			return b.Value.@long.CompareTo(a.Value.@long);
		}
	}

	internal const double @double = 20.0;

	internal const double double_0 = 50.0;

	internal const long @long = 10000L;

	internal const int @int = 6;

	internal const long long_0 = 10000L;

	internal const int int_0 = 8;

	[ThreadStatic]
	internal static Class920? class920;

	public static long smethod_4231()
	{
		return Stopwatch.GetTimestamp();
	}

	[SpecialName]
	public static bool smethod_4232()
	{
		return class920?.@bool ?? false;
	}

	public static void smethod_4233()
	{
		if (Class915.bool_0)
		{
			Class920 @class = class920 ?? (class920 = new Class920());
			@class.list_1.Clear();
			@class.long_0 = 0L;
			@class.long_1 = JitInfo.GetCompiledMethodCount();
			@class.timeSpan = JitInfo.GetCompilationTime();
			@class.@int = GC.CollectionCount(0);
			@class.int_0 = GC.CollectionCount(2);
			@class.timeSpan_0 = GC.GetTotalPauseDuration();
			@class.@uint = smethod_4238();
			if (@class.long_3 == 0L)
			{
				@class.long_3 = Class923.smethod_4242();
			}
			@class.@bool = true;
			@class.dateTime = DateTime.UtcNow;
			@class.@long = Stopwatch.GetTimestamp();
		}
	}

	public static void smethod_4234(string P_0, long P_1)
	{
		Class920 @class = class920;
		if (@class != null && @class.@bool)
		{
			@class.list_1.Add((P_0, Stopwatch.GetTimestamp() - P_1));
		}
	}

	public static void smethod_4235(long P_0)
	{
		Class920 @class = class920;
		if (@class != null && @class.@bool)
		{
			@class.long_0 += Stopwatch.GetTimestamp() - P_0;
		}
	}

	public static void smethod_4236(string P_0)
	{
		Class920 @class = class920;
		if (@class == null || !@class.@bool)
		{
			return;
		}
		@class.@bool = false;
		double num = 1000.0 / (double)Stopwatch.Frequency;
		double num2 = (double)@class.long_0 * num;
		double num3 = (double)(Stopwatch.GetTimestamp() - @class.@long) * num - num2;
		smethod_4237(@class, P_0, (long)(num3 / num));
		if (num3 < 20.0 && num2 < 50.0)
		{
			return;
		}
		if (JitInfo.GetCompiledMethodCount() - @class.long_1 > 0)
		{
			DateTime dateTime = @class.dateTime;
			DateTime utcNow = DateTime.UtcNow;
			long long_ = @class.long_3;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(10, 2);
			defaultInterpolatedStringHandler.AppendFormatted(P_0);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3072());
			defaultInterpolatedStringHandler.AppendFormatted(num3, StringDecryptor.Decode_1048());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1094());
			Class923.smethod_4243(dateTime, utcNow, long_, defaultInterpolatedStringHandler.ToStringAndClear());
		}
		@class.int_1++;
		long tickCount = Environment.TickCount64;
		if (tickCount - @class.long_2 < 10000)
		{
			return;
		}
		@class.long_2 = tickCount;
		StringBuilder stringBuilder = new StringBuilder(256);
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(48, 3, stringBuilder2);
		handler.AppendLiteral(StringDecryptor.Decode_3073());
		handler.AppendFormatted(P_0);
		handler.AppendLiteral(StringDecryptor.Decode_3074());
		handler.AppendFormatted(num3, StringDecryptor.Decode_1048());
		handler.AppendLiteral(StringDecryptor.Decode_3075());
		handler.AppendFormatted(num2, StringDecryptor.Decode_1048());
		handler.AppendLiteral(StringDecryptor.Decode_3076());
		stringBuilder3.Append(ref handler);
		long num4 = 0L;
		foreach (var item in @class.list_1)
		{
			if (!item.What.StartsWith(StringDecryptor.Decode_3077(), StringComparison.Ordinal))
			{
				num4 += item.Ticks;
			}
		}
		@class.list_1.Sort(((string What, long Ticks) a, (string What, long Ticks) b) => b.Ticks.CompareTo(a.Ticks));
		int num5 = 0;
		foreach (var item2 in @class.list_1)
		{
			if (num5 == 6 || (double)item2.Ticks * num < 1.0)
			{
				break;
			}
			stringBuilder2 = stringBuilder.Append((num5 == 0) ? StringDecryptor.Decode_73() : StringDecryptor.Decode_248());
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1, 2, stringBuilder2);
			handler.AppendFormatted(item2.What);
			handler.AppendLiteral(StringDecryptor.Decode_73());
			handler.AppendFormatted((double)item2.Ticks * num, StringDecryptor.Decode_1048());
			stringBuilder4.Append(ref handler);
			num5++;
		}
		double num6 = num3 - (double)num4 * num;
		if (num6 >= 1.0)
		{
			stringBuilder2 = stringBuilder.Append((num5 == 0) ? StringDecryptor.Decode_73() : StringDecryptor.Decode_248());
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder2);
			handler.AppendLiteral(StringDecryptor.Decode_3078());
			handler.AppendFormatted(num6, StringDecryptor.Decode_1048());
			stringBuilder5.Append(ref handler);
		}
		long num7 = JitInfo.GetCompiledMethodCount() - @class.long_1;
		if (num7 > 0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(32, 2, stringBuilder2);
			handler.AppendLiteral(StringDecryptor.Decode_3079());
			handler.AppendFormatted(num7);
			handler.AppendLiteral(StringDecryptor.Decode_3080());
			handler.AppendFormatted((JitInfo.GetCompilationTime() - @class.timeSpan).TotalMilliseconds, StringDecryptor.Decode_1048());
			handler.AppendLiteral(StringDecryptor.Decode_3081());
			stringBuilder6.Append(ref handler);
		}
		int num8 = GC.CollectionCount(0) - @class.@int;
		int num9 = GC.CollectionCount(2) - @class.int_0;
		if (num8 > 0 || num9 > 0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(26, 3, stringBuilder2);
			handler.AppendLiteral(StringDecryptor.Decode_3082());
			handler.AppendFormatted(num8);
			handler.AppendLiteral(StringDecryptor.Decode_3083());
			handler.AppendFormatted(num9);
			handler.AppendLiteral(StringDecryptor.Decode_3084());
			handler.AppendFormatted((GC.GetTotalPauseDuration() - @class.timeSpan_0).TotalMilliseconds, StringDecryptor.Decode_1048());
			handler.AppendLiteral(StringDecryptor.Decode_1094());
			stringBuilder7.Append(ref handler);
		}
		uint num10 = smethod_4238() - @class.@uint;
		if (num10 != 0)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
			handler.AppendLiteral(StringDecryptor.Decode_3085());
			handler.AppendFormatted(num10);
			stringBuilder8.Append(ref handler);
		}
		if (@class.int_1 > 1)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
			handler.AppendLiteral(StringDecryptor.Decode_1050());
			handler.AppendFormatted(@class.int_1);
			handler.AppendLiteral(StringDecryptor.Decode_3086());
			stringBuilder9.Append(ref handler);
		}
		@class.int_1 = 0;
		Console.WriteLine(stringBuilder.ToString());
	}

	internal static void smethod_4237(Class920 P_0, string P_1, long P_2)
	{
		long tickCount = Environment.TickCount64;
		if (P_0.long_7 == 0L)
		{
			P_0.long_7 = tickCount;
		}
		P_0.long_4++;
		P_0.long_5 += P_2;
		if (P_2 > P_0.long_6)
		{
			P_0.long_6 = P_2;
		}
		foreach (var item in P_0.list_1)
		{
			if (!P_0.dictionary_2.TryGetValue(item.What, out Class921 value))
			{
				value = (P_0.dictionary_2[item.What] = new Class921());
			}
			value.@long += item.Ticks;
			value.@int++;
			if (item.Ticks > value.long_0)
			{
				value.long_0 = item.Ticks;
			}
		}
		if (tickCount - P_0.long_7 < 10000)
		{
			return;
		}
		double num = 1000.0 / (double)Stopwatch.Frequency;
		StringBuilder stringBuilder = new StringBuilder(512);
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(53, 5, stringBuilder2);
		handler.AppendLiteral(StringDecryptor.Decode_3087());
		handler.AppendFormatted(P_1);
		handler.AppendLiteral(StringDecryptor.Decode_1054());
		handler.AppendFormatted(P_0.long_4);
		handler.AppendLiteral(StringDecryptor.Decode_3088());
		handler.AppendFormatted((double)(tickCount - P_0.long_7) / 1000.0, StringDecryptor.Decode_1093());
		handler.AppendLiteral(StringDecryptor.Decode_3089());
		handler.AppendLiteral(StringDecryptor.Decode_3090());
		handler.AppendFormatted((double)P_0.long_5 * num / (double)P_0.long_4, StringDecryptor.Decode_1013());
		handler.AppendLiteral(StringDecryptor.Decode_3091());
		handler.AppendFormatted((double)P_0.long_6 * num, StringDecryptor.Decode_1048());
		handler.AppendLiteral(StringDecryptor.Decode_3076());
		stringBuilder3.Append(ref handler);
		List<KeyValuePair<string, Class921>> list = new List<KeyValuePair<string, Class921>>(P_0.dictionary_2);
		list.Sort((KeyValuePair<string, Class921> a, KeyValuePair<string, Class921> b) => b.Value.@long.CompareTo(a.Value.@long));
		int num2 = 0;
		string key;
		Class921 value2;
		foreach (KeyValuePair<string, Class921> item2 in list)
		{
			item2.Deconstruct(out key, out value2);
			string text = key;
			Class921 class2 = value2;
			if (num2 == 8)
			{
				break;
			}
			if (!text.StartsWith(StringDecryptor.Decode_3077(), StringComparison.Ordinal))
			{
				stringBuilder2 = stringBuilder.Append((num2 == 0) ? StringDecryptor.Decode_73() : StringDecryptor.Decode_248());
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(12, 3, stringBuilder2);
				handler.AppendFormatted(text);
				handler.AppendLiteral(StringDecryptor.Decode_73());
				handler.AppendFormatted((double)class2.@long * num / (double)P_0.long_4, StringDecryptor.Decode_1013());
				handler.AppendLiteral(StringDecryptor.Decode_3092());
				handler.AppendFormatted((double)class2.long_0 * num, StringDecryptor.Decode_1048());
				handler.AppendLiteral(StringDecryptor.Decode_3093());
				stringBuilder4.Append(ref handler);
				num2++;
			}
		}
		Console.WriteLine(stringBuilder.ToString());
		StringBuilder stringBuilder5 = new StringBuilder(512);
		num2 = 0;
		foreach (KeyValuePair<string, Class921> item3 in list)
		{
			item3.Deconstruct(out key, out value2);
			string text2 = key;
			Class921 class3 = value2;
			if (num2 == 8)
			{
				break;
			}
			if (text2.StartsWith(StringDecryptor.Decode_3077(), StringComparison.Ordinal) && !((double)class3.@long * num / (double)P_0.long_4 < 0.01))
			{
				stringBuilder2 = stringBuilder5.Append((num2 == 0) ? StringDecryptor.Decode_0() : StringDecryptor.Decode_248());
				StringBuilder stringBuilder6 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(12, 3, stringBuilder2);
				handler.AppendFormatted(text2.Substring(5));
				handler.AppendLiteral(StringDecryptor.Decode_73());
				handler.AppendFormatted((double)class3.@long * num / (double)P_0.long_4, StringDecryptor.Decode_1013());
				handler.AppendLiteral(StringDecryptor.Decode_3092());
				handler.AppendFormatted((double)class3.long_0 * num, StringDecryptor.Decode_1048());
				handler.AppendLiteral(StringDecryptor.Decode_3093());
				stringBuilder6.Append(ref handler);
				num2++;
			}
		}
		if (num2 > 0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(27, 2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3087());
			defaultInterpolatedStringHandler.AppendFormatted(P_1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3094());
			defaultInterpolatedStringHandler.AppendFormatted(stringBuilder5);
			Console.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
		}
		P_0.dictionary_2.Clear();
		P_0.long_4 = (P_0.long_5 = (P_0.long_6 = 0L));
		P_0.long_7 = tickCount;
	}

	internal static uint smethod_4238()
	{
		try
		{
			Struct391 @struct;
			return smethod_4239(ProcessManager.smethod_4405(), out @struct, (uint)Marshal.SizeOf<Struct391>()) ? @struct.uint_0 : 0u;
		}
		catch
		{
			return 0u;
		}
	}

	[DllImport("kernel32.dll", EntryPoint = "K32GetProcessMemoryInfo")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool smethod_4239(nint P_0, out Struct391 P_1, uint P_2);
}
