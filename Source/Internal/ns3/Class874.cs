using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class Class874
{
	[CompilerGenerated]
	internal static class Class875
	{
		public static Class868.Delegate2 delegate2;
	}

	internal const int @int = 513;

	internal const int int_0 = 514;

	internal const int int_1 = 516;

	internal const int int_2 = 517;

	internal static readonly object @object = new object();

	internal static IDisposable? iDisposable;

	internal static volatile bool @bool;

	internal static volatile bool bool_0;

	[CompilerGenerated]
	internal static Action<bool>? action_1;

	internal static int int_3;

	[SpecialName]
	public static bool smethod_4077()
	{
		if (!@bool)
		{
			return Class879.smethod_4118();
		}
		return true;
	}

	[SpecialName]
	internal static void smethod_4078(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	public static bool smethod_4079()
	{
		if (!bool_0)
		{
			return Class879.smethod_4119();
		}
		return true;
	}

	[SpecialName]
	internal static void smethod_4080(bool P_0)
	{
		bool_0 = P_0;
	}

	internal static void smethod_4081(bool P_0)
	{
		try
		{
			action_1?.Invoke(P_0);
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2955(), 29, StringDecryptor.Decode_2956());
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4082(Action<bool>? P_0)
	{
		Action<bool> action = action_1;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4083(Action<bool>? P_0)
	{
		Action<bool> action = action_1;
		Action<bool> action2;
		do
		{
			action2 = action;
			Action<bool> value = (Action<bool>)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref action_1, value, action2);
		}
		while ((object)action != action2);
	}

	public static void smethod_4084()
	{
		Interlocked.Increment(ref int_3);
		Class879.smethod_4109();
	}

	public static void smethod_4085()
	{
		Interlocked.Decrement(ref int_3);
		Class879.smethod_4110();
	}

	public static void smethod_4086()
	{
		if (Volatile.Read(in iDisposable) == null)
		{
			IDisposable disposable = Class868.smethod_4067(StringDecryptor.Decode_2957(), 100, smethod_4088);
			if (Interlocked.CompareExchange(ref iDisposable, disposable, null) != null)
			{
				disposable.Dispose();
			}
		}
	}

	public static void smethod_4087()
	{
		Interlocked.Exchange(ref iDisposable, null)?.Dispose();
		lock (@object)
		{
			smethod_4080(false);
			smethod_4078(false);
		}
	}

	internal static bool smethod_4088(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0)
		{
			ProcessManager.Struct395 @struct = Marshal.PtrToStructure<ProcessManager.Struct395>(P_2);
			if (P_1 == 516 || P_1 == 517)
			{
				try
				{
					action_1?.Invoke(P_1 == 516);
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2955(), 64, StringDecryptor.Decode_2958());
				}
			}
			if (@struct.nint != unchecked((nint)2882343476u))
			{
				lock (@object)
				{
					switch (P_1)
					{
					case 513:
						smethod_4078(true);
						break;
					case 514:
						smethod_4078(false);
						break;
					case 516:
						smethod_4080(true);
						break;
					case 517:
						smethod_4080(false);
						break;
					}
				}
				if ((P_1 == 516 || P_1 == 517) && Volatile.Read(in int_3) > 0)
				{
					return true;
				}
			}
		}
		return false;
	}
}
