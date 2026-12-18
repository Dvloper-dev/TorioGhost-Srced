using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns3;

internal static class Class868
{
	public delegate bool Delegate2(int P_0, nint P_1, nint P_2);

	public static class Class869
	{
		public const int @int = 1000;

		public const int int_0 = 500;

		public const int int_1 = 450;

		public const int int_2 = 400;

		public const int int_3 = 350;

		public const int int_4 = 300;

		public const int int_5 = 250;

		public const int int_6 = 200;

		public const int int_7 = 100;
	}

	internal sealed class Class870
	{
		public Delegate2 delegate2;

		public int @int;

		public long @long;

		public string @string;
	}

	internal sealed class Class871(bool P_0, Class870 P_1) : IDisposable
	{
		[CompilerGenerated]
		internal bool @bool = P_0;

		[CompilerGenerated]
		internal Class870 class870 = P_1;

		internal int @int;

		public void Dispose()
		{
			if (Interlocked.Exchange(ref @int, 1) == 0)
			{
				smethod_4069(P_0, P_1);
			}
		}
	}

	[CompilerGenerated]
	internal static class Class872
	{
		public static ThreadStart threadStart;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class873
	{
		public static readonly Class873 class873 = new Class873();

		public static Comparison<Class870> comparison_1;

		internal int method_2145(Class870 P_0, Class870 P_1)
		{
			if (P_0.@int == P_1.@int)
			{
				return P_0.@long.CompareTo(P_1.@long);
			}
			return P_1.@int.CompareTo(P_0.@int);
		}
	}

	internal const int @int = 18;

	internal const int int_0 = 32849;

	internal static readonly object @object = new object();

	internal static Class870[] array = Array.Empty<Class870>();

	internal static Class870[] array_0 = Array.Empty<Class870>();

	internal static long @long;

	internal static Thread? thread;

	internal static uint @uint;

	internal static readonly ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim(initialState: false);

	internal static readonly AutoResetEvent autoResetEvent = new AutoResetEvent(initialState: false);

	internal static readonly ProcessManager.Delegate3 delegate3 = smethod_4074;

	internal static readonly ProcessManager.Delegate4 delegate4 = smethod_4075;

	internal static nint nint;

	internal static nint nint_0;

	public static IDisposable smethod_4066(string P_0, int P_1, Delegate2 P_2)
	{
		return smethod_4068(false, P_0, P_1, P_2);
	}

	public static IDisposable smethod_4067(string P_0, int P_1, Delegate2 P_2)
	{
		return smethod_4068(true, P_0, P_1, P_2);
	}

	internal static IDisposable smethod_4068(bool P_0, string P_1, int P_2, Delegate2 P_3)
	{
		Class870 @class = new Class870
		{
			delegate2 = P_3,
			@int = P_2,
			@long = Interlocked.Increment(ref @long),
			@string = P_1
		};
		lock (@object)
		{
			List<Class870> list = new List<Class870>(P_0 ? array_0 : array) { @class };
			list.Sort((Class870 class2, Class870 class3) => (class2.@int == class3.@int) ? class2.@long.CompareTo(class3.@long) : class3.@int.CompareTo(class2.@int));
			if (P_0)
			{
				array_0 = list.ToArray();
			}
			else
			{
				array = list.ToArray();
			}
			smethod_4070();
		}
		smethod_4071();
		return new Class871(P_0, @class);
	}

	internal static void smethod_4069(bool P_0, Class870 P_1)
	{
		lock (@object)
		{
			List<Class870> list = new List<Class870>(P_0 ? array_0 : array);
			list.Remove(P_1);
			if (P_0)
			{
				array_0 = list.ToArray();
			}
			else
			{
				array = list.ToArray();
			}
		}
		smethod_4071();
	}

	internal static void smethod_4070()
	{
		if (thread == null)
		{
			thread = new Thread(smethod_4073)
			{
				IsBackground = true,
				Name = StringDecryptor.Decode_2952(),
				Priority = ThreadPriority.Highest
			};
			thread.Start();
			manualResetEventSlim.Wait(2000);
		}
	}

	internal static void smethod_4071()
	{
		if (@uint != 0)
		{
			if (ProcessManager.smethod_4350() == @uint)
			{
				smethod_4072();
			}
			else if (ProcessManager.smethod_4341(@uint, 32849, 0u, 0))
			{
				autoResetEvent.WaitOne(1000);
			}
		}
	}

	internal static void smethod_4072()
	{
		bool flag = Volatile.Read(in array).Length != 0;
		bool flag2 = Volatile.Read(in array_0).Length != 0;
		if (flag && nint == 0)
		{
			nint = ProcessManager.smethod_4327(13, delegate3, 0, 0u);
			if (nint != 0)
			{
			}
		}
		else if (!flag && nint != 0)
		{
			ProcessManager.smethod_4330(nint);
			nint = 0;
		}
		if (flag2 && nint_0 == 0)
		{
			nint_0 = ProcessManager.smethod_4328(14, delegate4, 0, 0u);
			_ = nint_0;
		}
		else if (!flag2 && nint_0 != 0)
		{
			ProcessManager.smethod_4330(nint_0);
			nint_0 = 0;
		}
	}

	internal static void smethod_4073()
	{
		@uint = ProcessManager.smethod_4350();
		ProcessManager.smethod_4337(out var _, 0, 0u, 0u, 0u);
		manualResetEventSlim.Set();
		ProcessManager.Struct396 struct2;
		while (ProcessManager.smethod_4334(out struct2, 0, 0u, 0u) > 0)
		{
			if (struct2.@uint == 32849)
			{
				smethod_4072();
				autoResetEvent.Set();
			}
			else
			{
				ProcessManager.smethod_4335(ref struct2);
				ProcessManager.smethod_4336(ref struct2);
			}
		}
		if (nint != 0)
		{
			ProcessManager.smethod_4330(nint);
		}
		if (nint_0 != 0)
		{
			ProcessManager.smethod_4330(nint_0);
		}
		nint = (nint_0 = 0);
	}

	internal static nint smethod_4074(int P_0, nint P_1, nint P_2)
	{
		if (P_0 < 0 || !smethod_4076(Volatile.Read(in array), P_0, P_1, P_2))
		{
			return ProcessManager.smethod_4331(nint, P_0, P_1, P_2);
		}
		return 1;
	}

	internal static nint smethod_4075(int P_0, nint P_1, nint P_2)
	{
		if (P_0 < 0 || !smethod_4076(Volatile.Read(in array_0), P_0, P_1, P_2))
		{
			return ProcessManager.smethod_4331(nint_0, P_0, P_1, P_2);
		}
		return 1;
	}

	internal static bool smethod_4076(Class870[] P_0, int P_1, nint P_2, nint P_3)
	{
		foreach (Class870 @class in P_0)
		{
			try
			{
				if (@class.delegate2(P_1, P_2, P_3))
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2953(), 171, StringDecryptor.Decode_2954());
			}
		}
		return false;
	}
}
