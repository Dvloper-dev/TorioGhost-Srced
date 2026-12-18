using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal sealed class Class923 : EventListener
{
	[CompilerGenerated]
	internal static class Class924
	{
		public static Func<string, string> func_2;

		public static Func<string, string> func_2_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class925
	{
		public static readonly Class925 class925 = new Class925();

		public static Func<(DateTime Time, long Thread, string Name), string> func_2;

		public static Func<IGrouping<string, string>, int> func_2_0;

		public static Func<(DateTime Time, long Thread, string Name), string> func_2_1;

		public static Func<IGrouping<string, (DateTime Time, long Thread, string Name)>, int> func_2_2;

		internal string method_2298((DateTime Time, long Thread, string Name) h)
		{
			return h.Name;
		}

		internal int method_2299(IGrouping<string, string> P_0)
		{
			return P_0.Count();
		}

		internal string method_2300((DateTime Time, long Thread, string Name) h)
		{
			return smethod_4245(h.Name);
		}

		internal int method_2301(IGrouping<string, (DateTime Time, long Thread, string Name)> g)
		{
			return g.Count();
		}
	}

	[CompilerGenerated]
	internal sealed class Class926
	{
		public DateTime dateTime;

		public DateTime dateTime_0;

		public long @long;

		public string @string;

		internal void method_2302(Task P_0)
		{
			smethod_4244(dateTime, dateTime_0, @long, @string);
		}
	}

	[CompilerGenerated]
	internal sealed class Class927
	{
		public DateTime dateTime;

		public DateTime dateTime_0;

		public long @long;

		internal bool method_2303((DateTime Time, long Thread, string Name) ev)
		{
			if (ev.Time >= dateTime)
			{
				return ev.Time <= dateTime_0;
			}
			return false;
		}

		internal bool method_2304((DateTime Time, long Thread, string Name) h)
		{
			return h.Thread == @long;
		}

		internal bool method_2305((DateTime Time, long Thread, string Name) h)
		{
			return h.Thread != @long;
		}
	}

	internal const string @string = "Microsoft-Windows-DotNETRuntime";

	internal const long @long = 16L;

	internal const int @int = 143;

	internal const int int_0 = 16384;

	internal const int int_1 = 5;

	internal const int int_2 = 60;

	internal const int int_3 = 15;

	internal static readonly object @object = new object();

	internal static readonly Queue<(DateTime Time, long Thread, string Name)> queue_1 = new Queue<(DateTime, long, string)>();

	internal static Class923? class923;

	internal static int int_4;

	public static void smethod_4240()
	{
		lock (@object)
		{
			if (class923 == null)
			{
				class923 = new Class923();
			}
		}
	}

	protected override void OnEventSourceCreated(EventSource P_0)
	{
		if (P_0.Name == StringDecryptor.Decode_3095())
		{
			EnableEvents(P_0, EventLevel.Verbose, (EventKeywords)16L);
		}
	}

	protected override void OnEventWritten(EventWrittenEventArgs P_0)
	{
		if (P_0.EventId != 143 || P_0.Payload == null || P_0.PayloadNames == null)
		{
			return;
		}
		int num = P_0.PayloadNames.IndexOf(StringDecryptor.Decode_3096());
		int num2 = P_0.PayloadNames.IndexOf(StringDecryptor.Decode_3097());
		if (num < 0 || num2 < 0)
		{
			return;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
		defaultInterpolatedStringHandler.AppendFormatted<object>(P_0.Payload[num]);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3098());
		defaultInterpolatedStringHandler.AppendFormatted<object>(P_0.Payload[num2]);
		string item = defaultInterpolatedStringHandler.ToStringAndClear();
		lock (@object)
		{
			if (queue_1.Count == 16384)
			{
				queue_1.Dequeue();
			}
			queue_1.Enqueue((P_0.TimeStamp.ToUniversalTime(), P_0.OSThreadId, item));
		}
	}

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentThreadId")]
	internal static extern uint smethod_4241();

	public static long smethod_4242()
	{
		return smethod_4241();
	}

	public static void smethod_4243(DateTime P_0, DateTime P_1, long P_2, string P_3)
	{
		if (class923 != null && int_4 < 5)
		{
			int_4++;
			Task.Delay(2000).ContinueWith(delegate
			{
				smethod_4244(P_0, P_1, P_2, P_3);
			});
		}
	}

	internal static void smethod_4244(DateTime P_0, DateTime P_1, long P_2, string P_3)
	{
		List<(DateTime, long, string)> source;
		lock (@object)
		{
			source = queue_1.Where<(DateTime, long, string)>(((DateTime Time, long Thread, string Name) ev) => ev.Time >= P_0 && ev.Time <= P_1).ToList();
		}
		List<string> list = (from h in source
			where h.Item2 == P_2
			select h.Item3).ToList();
		List<(DateTime, long, string)> list2 = source.Where<(DateTime, long, string)>(((DateTime Time, long Thread, string Name) h) => h.Thread != P_2).ToList();
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(52, 3, stringBuilder2);
		handler.AppendLiteral(StringDecryptor.Decode_3099());
		handler.AppendFormatted(P_3);
		handler.AppendLiteral(StringDecryptor.Decode_3100());
		handler.AppendFormatted(list.Count);
		handler.AppendLiteral(StringDecryptor.Decode_3101());
		handler.AppendFormatted(list2.Count);
		stringBuilder3.AppendLine(ref handler);
		if (list.Count > 0)
		{
			foreach (IGrouping<string, string> item in (from source2 in list.Take(240).GroupBy(smethod_4245)
				orderby source2.Count() descending
				select source2).Take(60))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(13, 4, stringBuilder2);
				handler.AppendLiteral(StringDecryptor.Decode_3102());
				handler.AppendFormatted(item.Count(), 3);
				handler.AppendLiteral(StringDecryptor.Decode_2018());
				handler.AppendFormatted(item.Key);
				handler.AppendLiteral(StringDecryptor.Decode_1054());
				handler.AppendFormatted(string.Join(StringDecryptor.Decode_248(), item.Select(smethod_4246).Distinct().Take(8)));
				handler.AppendFormatted((item.Count() > 8) ? StringDecryptor.Decode_3103() : StringDecryptor.Decode_0());
				stringBuilder4.AppendLine(ref handler);
			}
		}
		if (list2.Count > 0)
		{
			foreach (IGrouping<string, (DateTime, long, string)> item2 in (from h in list2
				group h by smethod_4245(h.Item3) into g
				orderby g.Count() descending
				select g).Take(15))
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(11, 2, stringBuilder2);
				handler.AppendLiteral(StringDecryptor.Decode_3104());
				handler.AppendFormatted(item2.Count(), 3);
				handler.AppendLiteral(StringDecryptor.Decode_2018());
				handler.AppendFormatted(item2.Key);
				stringBuilder5.AppendLine(ref handler);
			}
		}
		Console.Write(stringBuilder.ToString());
	}

	internal static string smethod_4245(string P_0)
	{
		int num = P_0.IndexOf(StringDecryptor.Decode_3098(), StringComparison.Ordinal);
		if (num <= 0)
		{
			return P_0;
		}
		return P_0.Substring(0, num);
	}

	internal static string smethod_4246(string P_0)
	{
		int num = P_0.IndexOf(StringDecryptor.Decode_3098(), StringComparison.Ordinal);
		if (num <= 0)
		{
			return P_0;
		}
		int num2 = num + 2;
		return P_0.Substring(num2, P_0.Length - num2);
	}
}
