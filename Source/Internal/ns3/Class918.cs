using System;
using System.Collections.Concurrent;
using System.IO;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class MemoryManager
{
	internal const long @long = 30000L;

	internal static readonly ConcurrentDictionary<string, long> concurrentDictionary_2 = new ConcurrentDictionary<string, long>();

	public static void smethod_4230(Exception P_0, [CallerFilePath] string file = "", [CallerLineNumber] int line = 0, [CallerMemberName] string member = "")
	{
		try
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(Path.GetFileNameWithoutExtension(file));
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3());
			defaultInterpolatedStringHandler.AppendFormatted(member);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1930());
			defaultInterpolatedStringHandler.AppendFormatted(line);
			string key = defaultInterpolatedStringHandler.ToStringAndClear();
			long tickCount = Environment.TickCount64;
			if (!concurrentDictionary_2.TryGetValue(key, out var value) || tickCount - value >= 30000)
			{
				concurrentDictionary_2[key] = tickCount;
			}
		}
		catch
		{
		}
	}
}
