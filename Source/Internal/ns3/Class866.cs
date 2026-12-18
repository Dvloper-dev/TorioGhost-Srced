using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;

namespace ns3;

internal static class Class866
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class867
	{
		public static readonly Class867 class867 = new Class867();

		public static Class868.Delegate2 delegate2;

		public static Class868.Delegate2 delegate2_0;

		internal bool method_2143(int P_0, nint P_1, nint P_2)
		{
			bool flag = @bool && P_0 >= 0;
			if (flag)
			{
				int num = (int)P_1;
				bool flag2 = ((num == 256 || num == 260) ? true : false);
				flag = flag2;
			}
			if (flag && (Marshal.ReadInt32(P_2, 8) & 0x10) == 0)
			{
				smethod_4064(false);
			}
			return false;
		}

		internal bool method_2144(int P_0, nint P_1, nint P_2)
		{
			if (!@bool || P_0 < 0 || (Marshal.ReadInt32(P_2, 12) & 1) != 0)
			{
				return false;
			}
			if ((int)P_1 == 512 && GamepadFocus.IsOwnCursorAt(Marshal.ReadInt32(P_2, 0), Marshal.ReadInt32(P_2, 4)))
			{
				return false;
			}
			smethod_4064(false);
			return false;
		}
	}

	internal static volatile bool @bool;

	internal static IDisposable? iDisposable;

	internal static IDisposable? iDisposable_0;

	[CompilerGenerated]
	internal static Action? action;

	internal const int @int = 512;

	internal const int int_0 = 256;

	internal const int int_1 = 260;

	internal const int int_2 = 16;

	internal const int int_3 = 1;

	[SpecialName]
	public static bool smethod_4061()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4062(Action? P_0)
	{
		Action action = Class866.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Combine(action2, P_0);
			action = Interlocked.CompareExchange(ref Class866.action, value, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4063(Action? P_0)
	{
		Action action = Class866.action;
		Action action2;
		do
		{
			action2 = action;
			Action value = (Action)Delegate.Remove(action2, P_0);
			action = Interlocked.CompareExchange(ref Class866.action, value, action2);
		}
		while ((object)action != action2);
	}

	public static void smethod_4064(bool P_0)
	{
		if (@bool == P_0)
		{
			return;
		}
		@bool = P_0;
		try
		{
			action?.Invoke();
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2949(), 79, StringDecryptor.Decode_2950());
		}
	}

	public static void smethod_4065()
	{
		if (iDisposable == null)
		{
			iDisposable = Class868.smethod_4066(StringDecryptor.Decode_2951(), 1000, delegate(int P_0, nint P_1, nint P_2)
			{
				bool flag = @bool && P_0 >= 0;
				if (flag)
				{
					int num = (int)P_1;
					bool flag2 = ((num == 256 || num == 260) ? true : false);
					flag = flag2;
				}
				if (flag && (Marshal.ReadInt32(P_2, 8) & 0x10) == 0)
				{
					smethod_4064(false);
				}
				return false;
			});
		}
		if (iDisposable_0 != null)
		{
			return;
		}
		iDisposable_0 = Class868.smethod_4067(StringDecryptor.Decode_2951(), 1000, delegate(int P_0, nint P_1, nint P_2)
		{
			if (!@bool || P_0 < 0 || (Marshal.ReadInt32(P_2, 12) & 1) != 0)
			{
				return false;
			}
			if ((int)P_1 == 512 && GamepadFocus.IsOwnCursorAt(Marshal.ReadInt32(P_2, 0), Marshal.ReadInt32(P_2, 4)))
			{
				return false;
			}
			smethod_4064(false);
			return false;
		});
	}
}
