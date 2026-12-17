using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

internal static class Class17
{
	private const string @string = "@file";

	private const string string_0 = "debug_output.txt";

	private static readonly object @object = new object();

	private static StreamWriter? streamWriter;

	private const string string_1 = "debug_log.txt";

	private const long @long = 2000L;

	private static volatile HashSet<string> hashSet_1 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

	private static long long_0 = -4611686018427387904L;

	private static DateTime dateTime;

	private static int @int;

	private static bool @bool;

	[Conditional("DEBUG")]
	public static void smethod_59(string P_0, string P_1)
	{
	}

	[Conditional("DEBUG")]
	public static void smethod_60(string P_0, string P_1)
	{
		smethod_62(P_0);
	}

	[Conditional("DEBUG")]
	private static void smethod_61(string P_0, string P_1)
	{
		Console.WriteLine(StringDecryptor.Decode_363() + P_0 + StringDecryptor.Decode_364() + P_1);
		smethod_63();
		if (!hashSet_1.Contains(StringDecryptor.Decode_365()))
		{
			return;
		}
		try
		{
			lock (@object)
			{
				if (streamWriter == null)
				{
					streamWriter = new StreamWriter(new FileStream(Path.Combine(AppContext.BaseDirectory, StringDecryptor.Decode_366()), FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
					{
						AutoFlush = true
					};
				}
				StreamWriter? obj = streamWriter;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 3);
				defaultInterpolatedStringHandler.AppendFormatted(DateTime.Now, StringDecryptor.Decode_367());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_368());
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_364());
				defaultInterpolatedStringHandler.AppendFormatted(P_1);
				obj.WriteLine(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		catch
		{
		}
	}

	public static bool smethod_62(string P_0)
	{
		return false;
	}

	private static void smethod_63()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - Interlocked.Read(in long_0) < 2000 || Interlocked.Exchange(ref @int, 1) == 1)
		{
			return;
		}
		try
		{
			Interlocked.Exchange(ref long_0, tickCount);
			string path = Path.Combine(AppContext.BaseDirectory, StringDecryptor.Decode_369());
			DateTime dateTime = (File.Exists(path) ? File.GetLastWriteTimeUtc(path) : default(DateTime));
			if (@bool && dateTime == Class17.dateTime)
			{
				return;
			}
			Class17.dateTime = dateTime;
			@bool = true;
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			string[] array = (Environment.GetEnvironmentVariable(StringDecryptor.Decode_370()) ?? StringDecryptor.Decode_0()).Split((ReadOnlySpan<char>)new char[3] { ',', ';', ' ' });
			foreach (string text in array)
			{
				if (text.Trim().Length > 0)
				{
					hashSet.Add(text.Trim());
				}
			}
			if (dateTime != default(DateTime))
			{
				array = File.ReadAllLines(path);
				for (int i = 0; i < array.Length; i++)
				{
					string text2 = array[i].Split('#')[0].Trim();
					if (text2.Length > 0)
					{
						hashSet.Add(text2);
					}
				}
			}
			hashSet_1 = hashSet;
		}
		catch
		{
		}
		finally
		{
			Volatile.Write(ref @int, 0);
		}
	}
}
