using System;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace ns4;

internal static class Class976
{
	[CompilerGenerated]
	internal static class Class977
	{
		public static ThreadStart threadStart;
	}

	internal static readonly object @object = new object();

	internal static (int X, int Y, int Z, int Face, float Hx, float Hy, float Hz) valueTuple_7;

	internal static double @double;

	internal static bool @bool;

	internal static int @int;

	internal static int int_0;

	[SpecialName]
	public static string smethod_4611()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(32, 2);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3218());
		defaultInterpolatedStringHandler.AppendFormatted(@int);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3219());
		defaultInterpolatedStringHandler.AppendFormatted(int_0);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public static bool smethod_4612(int P_0, int P_1, int P_2, int P_3, double P_4, double P_5, double P_6, int P_7)
	{
		lock (@object)
		{
			if (!ClientCore.smethod_575(P_0, P_1, P_2, P_3, (float)P_4, (float)P_5, (float)P_6))
			{
				return false;
			}
			@int = (int_0 = 0);
			valueTuple_7 = (X: P_0, Y: P_1, Z: P_2, Face: P_3, Hx: (float)P_4, Hy: (float)P_5, Hz: (float)P_6);
			@double = Class941.smethod_4503() + (double)P_7 / 1000.0;
			if (@bool)
			{
				return true;
			}
			@bool = true;
		}
		Thread thread = new Thread(smethod_4614);
		thread.IsBackground = true;
		thread.Name = StringDecryptor.Decode_3220();
		thread.Priority = ThreadPriority.AboveNormal;
		thread.Start();
		return true;
	}

	public static void smethod_4613()
	{
		lock (@object)
		{
			@double = 0.0;
			ClientCore.smethod_580();
		}
	}

	internal static void smethod_4614()
	{
		try
		{
			while (true)
			{
				(int, int, int, int, float, float, float) tuple;
				lock (@object)
				{
					if (Class941.smethod_4503() >= @double)
					{
						@bool = false;
						ClientCore.smethod_580();
						break;
					}
					tuple = valueTuple_7;
				}
				if (ClientCore.smethod_579(tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4, tuple.Item5, tuple.Item6, tuple.Item7))
				{
					@int++;
				}
				else
				{
					int_0++;
				}
				Class941.smethod_4504(0.5);
			}
		}
		catch (Exception ex)
		{
			lock (@object)
			{
				@bool = false;
			}
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3221(), 76, StringDecryptor.Decode_3222());
		}
		finally
		{
			Class941.smethod_4508();
		}
	}
}
