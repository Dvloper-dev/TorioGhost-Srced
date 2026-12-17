using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using TorioClient.GUI;
using ns0;
using ns4;

namespace ns3;

public sealed class Class896
{
	private struct Struct385
	{
		public int @int;

		public int int_0;

		public nint nint;

		public Class937.Struct392 struct392;
	}

	public enum Enum46
	{
		enum46,
		enum46_0,
		enum46_1,
		enum46_2,
		enum46_3
	}

	private static readonly object @object = new object();

	private static Class896? class896;

	private bool @bool;

	private bool bool_0;

	private bool bool_1;

	private Timer? timer;

	private const int @int = 1;

	private const long @long = 150L;

	private long long_0;

	[CompilerGenerated]
	private Action<bool>? action_1;

	public static Class896 sproperty_11
	{
		get
		{
			lock (@object)
			{
				return class896 ?? (class896 = new Class896());
			}
		}
	}

	[DllImport("user32.dll", EntryPoint = "GetCursorInfo")]
	private static extern bool smethod_4188(ref Struct385 P_0);

	public static bool smethod_4189()
	{
		try
		{
			Struct385 @struct = new Struct385
			{
				@int = Marshal.SizeOf<Struct385>()
			};
			if (smethod_4188(ref @struct))
			{
				return (@struct.int_0 & 1) != 0;
			}
		}
		catch
		{
		}
		return false;
	}

	internal static bool smethod_4190(out Class937.Struct392 P_0)
	{
		P_0 = default(Class937.Struct392);
		nint num = Class900.sproperty_12.method_2250();
		if (num == IntPtr.Zero || !Class937.smethod_4305(num))
		{
			return false;
		}
		Struct385 @struct = new Struct385
		{
			@int = Marshal.SizeOf<Struct385>()
		};
		if (!smethod_4188(ref @struct))
		{
			return false;
		}
		if ((@struct.int_0 & 1) == 0)
		{
			return false;
		}
		P_0 = @struct.struct392;
		if (!Class937.smethod_4306(num, out var struct2))
		{
			return false;
		}
		Class937.Struct392 struct3 = new Class937.Struct392
		{
			@int = 0,
			int_0 = 0
		};
		if (!Class937.smethod_4307(num, ref struct3))
		{
			return false;
		}
		int num2 = struct3.@int;
		int int_ = struct3.int_0;
		int num3 = struct3.@int + (struct2.int_1 - struct2.@int);
		int num4 = struct3.int_0 + (struct2.int_2 - struct2.int_0);
		if (P_0.@int >= num2 + 4 && P_0.@int <= num3 - 4 && P_0.int_0 >= int_ + 4)
		{
			return P_0.int_0 <= num4 - 4;
		}
		return false;
	}

	private bool method_2207()
	{
		Class937.Struct392 @struct;
		if (Class900.sproperty_12.method_2244())
		{
			return smethod_4190(out @struct);
		}
		return false;
	}

	private bool method_2208()
	{
		if (!method_2207())
		{
			Interlocked.Exchange(ref long_0, 0L);
			return false;
		}
		long tickCount = Environment.TickCount64;
		long num = Interlocked.CompareExchange(ref long_0, tickCount, 0L);
		if (num == 0L)
		{
			num = tickCount;
		}
		return tickCount - num >= 150;
	}

	[SpecialName]
	public Enum46 method_2209()
	{
		if (GuiOverlayManager.Instance.OverlayShown)
		{
			return Enum46.enum46_0;
		}
		if (Class905.sproperty_14.method_2281() == 0)
		{
			return Enum46.enum46_1;
		}
		if (@bool ? Class103.smethod_698() : bool_0)
		{
			return Enum46.enum46_2;
		}
		if (!method_2208())
		{
			return Enum46.enum46;
		}
		return Enum46.enum46_3;
	}

	[SpecialName]
	public bool method_2210()
	{
		if (GuiOverlayManager.Instance.OverlayShown)
		{
			return true;
		}
		if (Class905.sproperty_14.method_2281() == 0)
		{
			return true;
		}
		if (@bool)
		{
			if (!Class103.smethod_698())
			{
				return method_2208();
			}
			return true;
		}
		if (!bool_0)
		{
			return method_2208();
		}
		return true;
	}

	[SpecialName]
	public bool method_2211()
	{
		if (!GuiOverlayManager.Instance.OverlayShown || Class1024.smethod_4753().method_2547())
		{
			return method_2210();
		}
		if (Class905.sproperty_14.method_2281() == 0)
		{
			return true;
		}
		if (!@bool)
		{
			return bool_0;
		}
		return Class103.smethod_698();
	}

	[SpecialName]
	public bool method_2212()
	{
		if (Class905.sproperty_14.method_2281() == 0)
		{
			return true;
		}
		if (@bool)
		{
			if (!Class103.smethod_698())
			{
				return method_2208();
			}
			return true;
		}
		if (!bool_0)
		{
			return method_2208();
		}
		return true;
	}

	[SpecialName]
	public bool method_2213()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2214(Action<bool>? P_0)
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
	public void method_2215(Action<bool>? P_0)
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

	private Class896()
	{
		Class103.smethod_700(delegate
		{
			@bool = true;
			method_2216();
		});
		timer = new Timer(delegate
		{
			method_2216();
		}, null, 50, 50);
	}

	private void method_2216()
	{
		bool flag = method_2212();
		if (flag != bool_1)
		{
			bool_1 = flag;
			action_1?.Invoke(flag);
		}
	}

	public void method_2217(bool P_0)
	{
		if (!@bool)
		{
			bool_0 = P_0;
			method_2216();
		}
	}

	public void method_2218()
	{
		@bool = false;
		bool_0 = true;
		method_2216();
	}

	public bool method_2219()
	{
		return Class103.smethod_704();
	}

	public void method_2220()
	{
		Class103.smethod_705();
	}

	[CompilerGenerated]
	private void method_2221(bool P_0)
	{
		@bool = true;
		method_2216();
	}

	[CompilerGenerated]
	private void method_2222(object? P_0)
	{
		method_2216();
	}
}
