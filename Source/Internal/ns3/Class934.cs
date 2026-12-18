using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal sealed class Class934 : EventListener
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class935
	{
		public static readonly Class935 class935 = new Class935();

		public static TimerCallback timerCallback;

		public static Func<KeyValuePair<(string Type, long Size), (long Bytes, int Count)>, long> func_2;

		public static Func<KeyValuePair<(string Type, long Size), (long Bytes, int Count)>, long> func_2_0;

		public static Func<KeyValuePair<(string Type, long Size), (long Bytes, int Count)>, string> func_2_1;

		internal void method_2312(object? P_0)
		{
			smethod_4255();
		}

		internal long method_2313(KeyValuePair<(string Type, long Size), (long Bytes, int Count)> kv)
		{
			return kv.Value.Bytes;
		}

		internal long method_2314(KeyValuePair<(string Type, long Size), (long Bytes, int Count)> kv)
		{
			return kv.Value.Bytes;
		}

		internal string method_2315(KeyValuePair<(string Type, long Size), (long Bytes, int Count)> kv)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 4);
			defaultInterpolatedStringHandler.AppendFormatted(kv.Key.Type);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1978());
			defaultInterpolatedStringHandler.AppendFormatted(kv.Key.Size / 1024);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3840());
			defaultInterpolatedStringHandler.AppendFormatted((double)kv.Value.Bytes / 1048576.0, StringDecryptor.Decode_1048());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3841());
			defaultInterpolatedStringHandler.AppendFormatted(kv.Value.Count);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3842());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	internal const string @string = "Microsoft-Windows-DotNETRuntime";

	internal const long @long = 1L;

	internal const int @int = 10;

	internal const uint @uint = 1u;

	internal const int int_0 = 30000;

	internal const int int_1 = 6;

	internal static readonly object @object = new object();

	internal static readonly Dictionary<(string Type, long Size), (long Bytes, int Count)> dictionary_2 = new Dictionary<(string, long), (long, int)>();

	internal static Class934? class934;

	internal static Timer? timer;

	public static void smethod_4254()
	{
		lock (@object)
		{
			if (class934 == null)
			{
				class934 = new Class934();
				timer = new Timer(delegate
				{
					smethod_4255();
				}, null, 30000, 30000);
			}
		}
	}

	protected override void OnEventSourceCreated(EventSource P_0)
	{
		if (P_0.Name == StringDecryptor.Decode_3095())
		{
			EnableEvents(P_0, EventLevel.Verbose, (EventKeywords)1L);
		}
	}

	protected override void OnEventWritten(EventWrittenEventArgs P_0)
	{
		if (P_0.EventId != 10 || P_0.Payload == null || P_0.PayloadNames == null)
		{
			return;
		}
		int num = P_0.PayloadNames.IndexOf(StringDecryptor.Decode_3108());
		if (num < 0 || Convert.ToUInt32(P_0.Payload[num]) != 1)
		{
			return;
		}
		int num2 = P_0.PayloadNames.IndexOf(StringDecryptor.Decode_3109());
		int num3 = P_0.PayloadNames.IndexOf(StringDecryptor.Decode_3110());
		int num4 = P_0.PayloadNames.IndexOf(StringDecryptor.Decode_3111());
		long num5 = ((num2 >= 0) ? Convert.ToInt64(P_0.Payload[num2]) : 0);
		string item = ((num3 >= 0) ? ((P_0.Payload[num3] as string) ?? StringDecryptor.Decode_490()) : StringDecryptor.Decode_490());
		long item2 = ((num4 >= 0) ? Convert.ToInt64(P_0.Payload[num4]) : 0);
		lock (@object)
		{
			dictionary_2.TryGetValue((item, item2), out (long, int) value);
			dictionary_2[(item, item2)] = (value.Item1 + num5, value.Item2 + 1);
		}
	}

	internal static void smethod_4255()
	{
		List<KeyValuePair<(string, long), (long, int)>> source;
		lock (@object)
		{
			if (dictionary_2.Count == 0)
			{
				return;
			}
			source = dictionary_2.ToList();
			dictionary_2.Clear();
		}
		source.Sum<KeyValuePair<(string, long), (long, int)>>((KeyValuePair<(string Type, long Size), (long Bytes, int Count)> kv) => kv.Value.Bytes);
		source.OrderByDescending<KeyValuePair<(string, long), (long, int)>, long>((KeyValuePair<(string Type, long Size), (long Bytes, int Count)> kv) => kv.Value.Bytes).Take(6).Select<KeyValuePair<(string, long), (long, int)>, string>(delegate(KeyValuePair<(string Type, long Size), (long Bytes, int Count)> kv)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 4);
			defaultInterpolatedStringHandler.AppendFormatted(kv.Key.Type);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1978());
			defaultInterpolatedStringHandler.AppendFormatted(kv.Key.Size / 1024);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3840());
			defaultInterpolatedStringHandler.AppendFormatted((double)kv.Value.Bytes / 1048576.0, StringDecryptor.Decode_1048());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3841());
			defaultInterpolatedStringHandler.AppendFormatted(kv.Value.Count);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3842());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		});
	}
}
