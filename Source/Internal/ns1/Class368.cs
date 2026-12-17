using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;
using ns4;

namespace ns1;

internal static class Class368
{
	[CompilerGenerated]
	private static class Class369
	{
		public static Class868.Delegate2 delegate2;

		public static ThreadStart threadStart;
	}

	private const int @int = 50;

	private const int int_0 = 17;

	private const int int_1 = 67;

	private static readonly ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim(initialState: false);

	private const int int_2 = 256;

	private const int int_3 = 257;

	private const int int_4 = 260;

	private const int int_5 = 261;

	private static readonly object @object = new object();

	private static Thread? thread;

	private static IDisposable? iDisposable;

	private static volatile bool @bool;

	private static volatile bool bool_0;

	private static volatile bool bool_1;

	private static volatile short @short = 32;

	private static string @string = StringDecryptor.Decode_1132();

	private const int int_6 = 2;

	private const int int_7 = 150;

	private static bool bool_2;

	private const double @double = -0.05;

	private static bool bool_3;

	public static void smethod_1816()
	{
		lock (@object)
		{
			if (!@bool)
			{
				@bool = true;
				bool_0 = false;
				@string = smethod_1826();
				Class103.smethod_560();
				short num = Class848.smethod_4012(@string);
				@short = (short)((num != 0) ? num : 32);
				try
				{
					Class937.smethod_4392(1u);
				}
				catch
				{
				}
				if (iDisposable == null)
				{
					iDisposable = Class868.smethod_4066(StringDecryptor.Decode_1138(), 200, smethod_1825);
				}
				thread = new Thread(smethod_1820)
				{
					IsBackground = true,
					Name = StringDecryptor.Decode_1139(),
					Priority = ThreadPriority.AboveNormal
				};
				thread.Start();
			}
		}
	}

	public static void smethod_1817()
	{
		lock (@object)
		{
			if (!@bool)
			{
				return;
			}
			@bool = false;
			manualResetEventSlim.Set();
			iDisposable?.Dispose();
			iDisposable = null;
		}
		try
		{
			thread?.Join(200);
		}
		catch
		{
		}
		thread = null;
		try
		{
			Class937.smethod_4393(1u);
		}
		catch
		{
		}
	}

	private static bool smethod_1818()
	{
		if (!Class896.sproperty_11.method_2210())
		{
			return Class900.sproperty_12.method_2244();
		}
		return false;
	}

	private static bool smethod_1819()
	{
		if (Class103.smethod_644())
		{
			return Class103.smethod_649();
		}
		return false;
	}

	private static void smethod_1820()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool flag = false;
		while (@bool)
		{
			bool flag2 = (bool_1 = smethod_1818() && !smethod_1819());
			if (!bool_0 || !flag2)
			{
				flag = false;
				manualResetEventSlim.Wait(10);
				manualResetEventSlim.Reset();
			}
			else if (!flag)
			{
				flag = true;
				Thread.Sleep(50);
				Class856.smethod_4017(@short, false);
				Thread.Sleep(17);
				smethod_1824();
			}
			else if (smethod_1823())
			{
				long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
				Class856.smethod_4017(@short, true);
				Thread.Sleep(50);
				Class856.smethod_4017(@short, false);
				int num = 67 - (int)(stopwatch.ElapsedMilliseconds - elapsedMilliseconds);
				if (num > 0)
				{
					Thread.Sleep(num);
				}
				smethod_1824();
			}
		}
	}

	private static bool smethod_1821()
	{
		if (!bool_2)
		{
			Class103.smethod_453();
			bool_2 = true;
		}
		Class978.Struct424? @struct = Class978.smethod_4615();
		if (@struct.HasValue)
		{
			Class978.Struct424 valueOrDefault = @struct.GetValueOrDefault();
			if (Class978.smethod_4617(valueOrDefault))
			{
				return true;
			}
			if (valueOrDefault.double_3 <= 0.01 && valueOrDefault.double_3 >= -0.1)
			{
				return Math.Abs(valueOrDefault.double_0 - valueOrDefault.double_6) < 0.001;
			}
			return false;
		}
		return true;
	}

	private static void smethod_1822(bool P_0)
	{
		if (P_0 != bool_3)
		{
			bool_3 = P_0;
			Class856.smethod_4017(@short, P_0);
		}
	}

	private static bool smethod_1823()
	{
		try
		{
			int num;
			for (; @bool && !smethod_1821(); smethod_1822((byte)num != 0), Thread.Sleep(2), bool_1 = smethod_1818() && !smethod_1819())
			{
				if (!bool_0 || !bool_1)
				{
					return false;
				}
				Class978.Struct424? @struct = Class978.smethod_4615();
				if (@struct.HasValue)
				{
					Class978.Struct424 valueOrDefault = @struct.GetValueOrDefault();
					if (valueOrDefault.bool_0)
					{
						num = ((valueOrDefault.double_3 > -0.05) ? 1 : 0);
						continue;
					}
				}
				num = 0;
			}
			if (!@bool || !bool_0 || !bool_1)
			{
				return false;
			}
			if (bool_3)
			{
				smethod_1822(false);
				Thread.Sleep(17);
			}
			return true;
		}
		finally
		{
			if (bool_3)
			{
				smethod_1822(false);
			}
		}
	}

	private static void smethod_1824()
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (@bool && bool_0 && smethod_1821() && stopwatch.ElapsedMilliseconds < 150)
		{
			Thread.Sleep(2);
		}
	}

	private static bool smethod_1825(int P_0, nint P_1, nint P_2)
	{
		bool flag;
		int num2;
		if (P_0 >= 0)
		{
			Class937.Struct394 @struct = Marshal.PtrToStructure<Class937.Struct394>(P_2);
			if (@struct.nint != 2882343476u && @struct.@uint == (uint)@short)
			{
				int num = (int)P_1;
				flag = bool_0;
				if (num != 256)
				{
					num2 = ((num == 260) ? 1 : 0);
					if (num2 == 0)
					{
						if (num == 257 || num == 261)
						{
							bool_0 = false;
						}
						goto IL_006f;
					}
				}
				else
				{
					num2 = 1;
				}
				bool_0 = true;
				goto IL_006f;
			}
		}
		goto IL_0097;
		IL_0097:
		return false;
		IL_006f:
		if (num2 != 0 && !flag)
		{
			manualResetEventSlim.Set();
			return false;
		}
		if (bool_1 && (bool_0 || !flag))
		{
			return true;
		}
		goto IL_0097;
	}

	private static string smethod_1826()
	{
		try
		{
			if (Class887.smethod_4178().TryGetValue(StringDecryptor.Decode_77(), out string value) && !string.IsNullOrEmpty(value) && Class848.smethod_4012(value) != 0)
			{
				return value;
			}
		}
		catch (Exception ex)
		{
			Class918.smethod_4230(ex, StringDecryptor.Decode_1140(), 264, StringDecryptor.Decode_1141());
		}
		return StringDecryptor.Decode_1132();
	}
}
