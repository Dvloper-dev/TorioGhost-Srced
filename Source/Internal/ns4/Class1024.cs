using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns3;

namespace ns4;

internal sealed class Class1024
{
	[CompilerGenerated]
	internal static class Class1025
	{
		public static Class868.Delegate2 delegate2;

		public static Class868.Delegate2 delegate2_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class1026
	{
		public static readonly Class1026 class1026 = new Class1026();

		public static WaitCallback waitCallback;

		public static Action action;

		public static Action action_0;

		public static Action action_1;

		internal void method_2551()
		{
			hashSet_1 = Class887.smethod_4181();
			hashSet_1_0 = Class887.smethod_4183();
		}

		internal Class1024 method_2552()
		{
			return new Class1024();
		}

		internal void method_2553(object? P_0)
		{
			if (!@bool && !bool_2)
			{
				smethod_4753().method_2545();
			}
		}

		internal void method_2554()
		{
			GuiOverlayManager.Instance.ToggleOverlayVisibility();
		}

		internal void method_2555()
		{
			GuiOverlayManager.Instance.HandleEscape();
		}

		internal void method_2556()
		{
			OverlayTextBoxHelper.StopListening();
			Keyboard.ClearFocus();
		}
	}

	[CompilerGenerated]
	internal sealed class Class1027
	{
		public uint @uint;

		public OverlayTextBoxHelper.Modifiers modifiers;

		internal void method_2557()
		{
			OverlayTextBoxHelper.HandleKey(@uint, isKeyDown: true, modifiers);
		}
	}

	internal static readonly Lazy<Class1024> lazy_1;

	internal static volatile bool @bool;

	internal static ProcessManager.Struct393[] array;

	internal static HashSet<uint> hashSet_1;

	internal static HashSet<uint> hashSet_1_0;

	internal static volatile bool bool_0;

	internal static volatile bool bool_1;

	internal static IDisposable? iDisposable;

	internal static IDisposable? iDisposable_0;

	internal static readonly object @object;

	internal static volatile bool bool_2;

	[SpecialName]
	public static Class1024 smethod_4753()
	{
		return lazy_1.Value;
	}

	[SpecialName]
	public static bool smethod_4754()
	{
		return @bool;
	}

	static Class1024()
	{
		lazy_1 = new Lazy<Class1024>(() => new Class1024());
		@bool = false;
		array = Array.Empty<ProcessManager.Struct393>();
		hashSet_1 = new HashSet<uint>();
		hashSet_1_0 = new HashSet<uint>();
		bool_0 = true;
		bool_1 = false;
		@object = new object();
		hashSet_1 = Class887.smethod_4181();
		hashSet_1_0 = Class887.smethod_4183();
		Class887.smethod_4174();
		Class887.smethod_4170(delegate
		{
			hashSet_1 = Class887.smethod_4181();
			hashSet_1_0 = Class887.smethod_4183();
		});
	}

	internal Class1024()
	{
	}

	public void method_2543()
	{
		if (!GuiOverlayManager.Instance.OverlayModeEnabled || !GuiOverlayManager.Instance.OverlayShown)
		{
			method_2544();
			return;
		}
		hashSet_1 = Class887.smethod_4181();
		hashSet_1_0 = Class887.smethod_4183();
		string hotkey = GuiOverlayManager.Instance.Hotkey;
		bool_1 = !string.IsNullOrWhiteSpace(hotkey) && UtilityHelper.smethod_4000(hotkey);
		if (!bool_1)
		{
			GuiOverlayManager.Instance.NotifyHotkeyReleased();
		}
		lock (@object)
		{
			bool_2 = false;
			@bool = true;
			if (iDisposable == null)
			{
				iDisposable = Class868.smethod_4066(StringDecryptor.Decode_3314(), 500, smethod_4759);
				iDisposable_0 = Class868.smethod_4067(StringDecryptor.Decode_3314(), 500, smethod_4761);
			}
		}
	}

	[SpecialName]
	public static bool smethod_4755()
	{
		return bool_2;
	}

	public void method_2544()
	{
		if (bool_2)
		{
			return;
		}
		bool num = @bool && bool_1 && iDisposable != null;
		@bool = false;
		bool_1 = false;
		if (num)
		{
			bool_2 = true;
			array = Array.Empty<ProcessManager.Struct393>();
			UtilityHelper.smethod_3988();
			ClientCore.smethod_1001(true);
			if (bool_0)
			{
				UtilityHelper.smethod_4004();
			}
		}
		else
		{
			method_2545();
		}
	}

	internal static void smethod_4756()
	{
		if (!bool_2)
		{
			return;
		}
		bool_2 = false;
		GuiOverlayManager.Instance.NotifyHotkeyReleased();
		ThreadPool.QueueUserWorkItem(delegate
		{
			if (!@bool && !bool_2)
			{
				smethod_4753().method_2545();
			}
		});
	}

	internal void method_2545()
	{
		@bool = false;
		bool_1 = false;
		array = Array.Empty<ProcessManager.Struct393>();
		UtilityHelper.smethod_3988();
		ClientCore.smethod_1001(true);
		lock (@object)
		{
			iDisposable?.Dispose();
			iDisposable_0?.Dispose();
			iDisposable = (iDisposable_0 = null);
		}
		if (bool_0)
		{
			UtilityHelper.smethod_4004();
		}
	}

	public void method_2546()
	{
		hashSet_1 = Class887.smethod_4181();
		hashSet_1_0 = Class887.smethod_4183();
	}

	[SpecialName]
	public bool method_2547()
	{
		return bool_0;
	}

	public void method_2548(bool P_0)
	{
		bool_0 = P_0;
		if (P_0 && @bool && GuiOverlayManager.Instance.OverlayShown)
		{
			UtilityHelper.smethod_4004();
		}
	}

	public void method_2549(List<ProcessManager.Struct393>? P_0)
	{
		if (P_0 == null || P_0.Count == 0)
		{
			array = Array.Empty<ProcessManager.Struct393>();
		}
		else
		{
			array = P_0.ToArray();
		}
	}

	public void method_2550()
	{
		array = Array.Empty<ProcessManager.Struct393>();
	}

	public static bool smethod_4757(ProcessManager.Struct392 P_0)
	{
		ProcessManager.Struct393[] array = Class1024.array;
		if (array == null || array.Length == 0)
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (P_0.@int >= array[i].@int - 4 && P_0.@int <= array[i].int_1 + 4 && P_0.int_0 >= array[i].int_0 - 4 && P_0.int_0 <= array[i].int_2 + 4)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool smethod_4758(uint P_0)
	{
		string hotkey = GuiOverlayManager.Instance.Hotkey;
		if (string.IsNullOrWhiteSpace(hotkey) || hotkey.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		short num = UtilityHelper.smethod_4012(hotkey);
		switch (num)
		{
		case 0:
			return false;
		case 16:
			if (P_0 != 16 && P_0 != 160)
			{
				return P_0 == 161;
			}
			return true;
		case 17:
			if (P_0 != 17 && P_0 != 162)
			{
				return P_0 == 163;
			}
			return true;
		case 18:
			if (P_0 != 18 && P_0 != 164)
			{
				return P_0 == 165;
			}
			return true;
		default:
			return P_0 == (uint)num;
		}
	}

	internal static bool smethod_4759(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0 && bool_2 && !@bool)
		{
			uint num = (uint)P_1;
			ProcessManager.Struct394 @struct = Marshal.PtrToStructure<ProcessManager.Struct394>(P_2);
			if (@struct.nint != 2882343476u && smethod_4758(@struct.@uint))
			{
				switch (num)
				{
				case 256u:
				case 260u:
					return true;
				case 257u:
				case 261u:
					smethod_4756();
					break;
				}
			}
			return false;
		}
		if (P_0 >= 0 && @bool)
		{
			if (!GuiOverlayManager.Instance.OverlayModeEnabled || !GuiOverlayManager.Instance.OverlayShown || !WindowManager.sproperty_12.method_2244())
			{
				if (@bool && (!GuiOverlayManager.Instance.OverlayModeEnabled || !GuiOverlayManager.Instance.OverlayShown))
				{
					smethod_4753().method_2544();
				}
				return false;
			}
			uint num2 = (uint)P_1;
			bool flag = num2 == 256 || num2 == 260;
			bool flag2 = num2 == 257 || num2 == 261;
			if (flag || flag2)
			{
				ProcessManager.Struct394 struct2 = Marshal.PtrToStructure<ProcessManager.Struct394>(P_2);
				uint @uint = struct2.@uint;
				if (@uint == 122)
				{
					return false;
				}
				if (struct2.nint == 2882343476u)
				{
					return false;
				}
				OverlayTextBoxHelper.TrackModifier(@uint, flag);
				if (flag)
				{
					if (smethod_4758(@uint))
					{
						if (!bool_1 && !GuiOverlayManager.Instance.RequireKeyRelease)
						{
							bool_1 = true;
							Application.Current?.Dispatcher.BeginInvoke((Action)delegate
							{
								GuiOverlayManager.Instance.ToggleOverlayVisibility();
							});
						}
						return true;
					}
					if (@uint == 27)
					{
						Application.Current?.Dispatcher.BeginInvoke((Action)delegate
						{
							GuiOverlayManager.Instance.HandleEscape();
						});
						return true;
					}
					if (OverlayTextBoxHelper.IsListening)
					{
						OverlayTextBoxHelper.Modifiers modifiers = OverlayTextBoxHelper.CurrentModifiers;
						Application.Current?.Dispatcher.BeginInvoke((Action)delegate
						{
							OverlayTextBoxHelper.HandleKey(@uint, isKeyDown: true, modifiers);
						});
						return true;
					}
					if (hashSet_1.Contains(@uint))
					{
						UtilityHelper.smethod_3986(@uint);
						return true;
					}
					if (bool_0 && hashSet_1_0.Contains(@uint))
					{
						UtilityHelper.smethod_3986(@uint);
						return true;
					}
				}
				else if (flag2)
				{
					UtilityHelper.smethod_3987(@uint);
					if (smethod_4758(@uint))
					{
						bool_1 = false;
						GuiOverlayManager.Instance.NotifyHotkeyReleased();
					}
				}
			}
		}
		return false;
	}

	internal static bool smethod_4760(nint P_0, ProcessManager.Struct392 P_1)
	{
		if (P_0 == IntPtr.Zero)
		{
			return false;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (tuple.HasValue)
		{
			(int, int, int, int) value = tuple.Value;
			if (P_1.@int < value.Item1 || P_1.@int >= value.Item1 + value.Item3 || P_1.int_0 < value.Item2 || P_1.int_0 >= value.Item2 + value.Item4)
			{
				return true;
			}
			if (P_1.@int < value.Item1 + 8 || P_1.@int >= value.Item1 + value.Item3 - 8 || P_1.int_0 < value.Item2 + 8 || P_1.int_0 >= value.Item2 + value.Item4 - 8)
			{
				try
				{
					nint num = (nint)(uint)((ushort)P_1.@int | ((ushort)P_1.int_0 << 16));
					if (ProcessManager.smethod_4308(P_0, 132u, IntPtr.Zero, num, 2u, 20u, out var num2) != IntPtr.Zero && num2 != 0 && num2 != 1)
					{
						return true;
					}
				}
				catch
				{
				}
			}
		}
		try
		{
			nint num3 = (nint)(uint)((ushort)P_1.@int | ((ushort)P_1.int_0 << 16));
			if (ProcessManager.smethod_4308(P_0, 132u, IntPtr.Zero, num3, 2u, 20u, out var num4) != IntPtr.Zero && num4 != 0 && num4 != 1)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	internal static bool smethod_4761(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0 && @bool)
		{
			if (!GuiOverlayManager.Instance.OverlayModeEnabled || !GuiOverlayManager.Instance.OverlayShown || !WindowManager.sproperty_12.method_2244())
			{
				if (@bool && (!GuiOverlayManager.Instance.OverlayModeEnabled || !GuiOverlayManager.Instance.OverlayShown))
				{
					smethod_4753().method_2544();
				}
				return false;
			}
			uint num = (uint)P_1;
			switch (num)
			{
			case 512u:
				return false;
			case 513u:
			case 514u:
			case 516u:
			case 517u:
			case 519u:
			case 520u:
			case 522u:
			case 523u:
			case 524u:
			{
				if (num == 514 || num == 517 || num == 520 || num == 524)
				{
					return false;
				}
				ProcessManager.Struct395 @struct = Marshal.PtrToStructure<ProcessManager.Struct395>(P_2);
				bool flag = smethod_4757(@struct.struct392);
				nint num2 = ProcessManager.smethod_4299(@struct.struct392);
				if (num2 != IntPtr.Zero)
				{
					ProcessManager.smethod_4300(num2, out var num3);
					if (num3 == (uint)Environment.ProcessId)
					{
						if (!GuiOverlayManager.Instance.IsOverlayBackgroundHwnd(num2))
						{
							flag = true;
						}
					}
					else
					{
						nint num4 = WindowManager.sproperty_12.method_2250();
						if (num4 != IntPtr.Zero)
						{
							ProcessManager.smethod_4300(num4, out var num5);
							if (num3 != num5)
							{
								return false;
							}
						}
					}
				}
				if (flag)
				{
					return false;
				}
				nint num6 = WindowManager.sproperty_12.method_2250();
				if (num6 != IntPtr.Zero && smethod_4760(num6, @struct.struct392))
				{
					return false;
				}
				if (num == 513 && OverlayTextBoxHelper.IsListening)
				{
					Application.Current?.Dispatcher.BeginInvoke((Action)delegate
					{
						OverlayTextBoxHelper.StopListening();
						Keyboard.ClearFocus();
					});
				}
				return true;
			}
			}
		}
		return false;
	}
}
