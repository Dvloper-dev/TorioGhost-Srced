using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using TorioClient;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using ns2;
using ns3;

namespace ns0;

internal static class Class283
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class284
	{
		public static readonly Class284 class284 = new Class284();

		public static Action action;

		public static Action action_0;

		public static Action action_1;

		public static Action action_2;

		internal void method_1049()
		{
			smethod_1523();
		}

		internal void method_1050()
		{
			smethod_1523();
			if (nint != IntPtr.Zero)
			{
				smethod_1534(0u);
				GuiOverlayManager.Instance.ApplyStreamProtectToBlur(enabled: false);
				NotificationManager.SyncStreamProtect();
				Class720.smethod_3486();
				Class694.smethod_3330();
				Class699.smethod_3358();
				smethod_1526();
				smethod_1524(false);
			}
			lock (@object)
			{
				@bool = false;
			}
		}

		internal void method_1051()
		{
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			if (window == null)
			{
				return;
			}
			smethod_1523();
			if (nint != IntPtr.Zero && @bool)
			{
				smethod_1525();
				smethod_1534(17u);
			}
			window.Visibility = Visibility.Visible;
			window.UpdateLayout();
			if (nint != IntPtr.Zero && @bool)
			{
				smethod_1524(true);
			}
			if (window.WindowState == WindowState.Minimized)
			{
				window.WindowState = WindowState.Normal;
				if (nullable_1_0.HasValue && nullable_1_1.HasValue)
				{
					window.Width = nullable_1_0.Value;
					window.Height = nullable_1_1.Value;
				}
			}
			window.UpdateLayout();
			if (window is MainWindow mainWindow)
			{
				mainWindow.ResetMainClientAreaAnimation();
				mainWindow.UpdateWindowRegion();
			}
			window.Activate();
			Action action;
			lock (@object)
			{
				action = Class283.action;
			}
			action?.Invoke();
			lock (@object)
			{
				bool_0 = true;
			}
		}

		internal void method_1052()
		{
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			if (window != null)
			{
				lock (@object)
				{
					bool_0 = false;
				}
				smethod_1524(false);
				window.Visibility = Visibility.Collapsed;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class285
	{
		public bool @bool;

		internal void method_1053()
		{
			smethod_1523();
			if (@bool)
			{
				smethod_1534(17u);
			}
			else
			{
				smethod_1534(0u);
			}
			GuiOverlayManager.Instance.ApplyStreamProtectToBlur(@bool);
			NotificationManager.SyncStreamProtect();
			Class720.smethod_3486();
			Class694.smethod_3330();
			Class699.smethod_3358();
			if (GuiOverlayManager.Instance.OverlayModeEnabled)
			{
				return;
			}
			if (@bool)
			{
				smethod_1525();
				if (bool_0)
				{
					smethod_1524(true);
				}
				lock (@object)
				{
					bool_0 = true;
					return;
				}
			}
			smethod_1526();
			if (!App.IsDisguised)
			{
				if (window == null)
				{
					window = Application.Current?.MainWindow;
				}
				if (window != null)
				{
					window.ShowInTaskbar = true;
				}
			}
			smethod_1524(false);
			lock (@object)
			{
				bool_0 = true;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class286
	{
		public bool @bool;

		internal void method_1054()
		{
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			if (window == null)
			{
				return;
			}
			bool flag;
			lock (@object)
			{
				flag = (bool_0 = window.Visibility != Visibility.Visible || window.WindowState == WindowState.Minimized || !smethod_1522());
				if (@bool)
				{
					Class946.smethod_4531(flag);
				}
			}
			if (flag)
			{
				smethod_1523();
				if (nint != IntPtr.Zero && (Class283.@bool || App.IsDisguised))
				{
					smethod_1525();
					if (Class283.@bool)
					{
						smethod_1534(17u);
					}
				}
				window.Visibility = Visibility.Visible;
				window.UpdateLayout();
				if (nint != IntPtr.Zero)
				{
					if (Class283.@bool || App.IsDisguised)
					{
						smethod_1524(true);
					}
					else
					{
						smethod_1534(0u);
						smethod_1524(false);
					}
				}
				if (window.WindowState == WindowState.Minimized)
				{
					window.WindowState = WindowState.Normal;
					if (nullable_1_0.HasValue && nullable_1_1.HasValue)
					{
						window.Width = nullable_1_0.Value;
						window.Height = nullable_1_1.Value;
					}
				}
				window.UpdateLayout();
				if (window is MainWindow mainWindow)
				{
					mainWindow.ResetMainClientAreaAnimation();
					mainWindow.UpdateWindowRegion();
				}
				window.Activate();
				smethod_1523();
				if (nint != IntPtr.Zero)
				{
					App.ForceForegroundWindow(nint);
				}
				Action action;
				lock (@object)
				{
					action = Class283.action;
				}
				action?.Invoke();
			}
			else
			{
				smethod_1524(false);
				if (Class283.@bool || App.IsDisguised)
				{
					window.Visibility = Visibility.Collapsed;
				}
				else
				{
					window.WindowState = WindowState.Minimized;
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class287
	{
		public bool @bool;

		internal void method_1055()
		{
			action_1?.Invoke(@bool);
		}
	}

	[CompilerGenerated]
	internal sealed class Class288
	{
		public bool @bool;

		internal void method_1056()
		{
			foreach (PresentationSource currentSource in PresentationSource.CurrentSources)
			{
				if (currentSource is HwndSource { IsDisposed: false } hwndSource && hwndSource.Handle != IntPtr.Zero)
				{
					smethod_1532(hwndSource.Handle, @bool);
				}
			}
		}
	}

	internal static readonly object @object = new object();

	internal static Window? window;

	internal static nint nint;

	internal static bool @bool;

	internal static bool bool_0 = true;

	internal static nint? nullable_1;

	internal static double? nullable_1_0;

	internal static double? nullable_1_1;

	internal static Action? action;

	internal static bool bool_1;

	[CompilerGenerated]
	internal static Action<bool>? action_1;

	[SpecialName]
	public static bool smethod_1514()
	{
		lock (@object)
		{
			return bool_0;
		}
	}

	public static void smethod_1515()
	{
		lock (@object)
		{
			bool_0 = true;
		}
	}

	public static void smethod_1516(Window P_0, Action? onShowCallback = null)
	{
		lock (@object)
		{
			window = P_0;
			if (onShowCallback != null)
			{
				action = onShowCallback;
			}
		}
		smethod_1535(delegate
		{
			smethod_1523();
		});
	}

	public static bool smethod_1517(bool P_0)
	{
		lock (@object)
		{
			@bool = P_0;
		}
		InGameOverlay.Sync();
		smethod_1535(delegate
		{
			smethod_1523();
			if (P_0)
			{
				smethod_1534(17u);
			}
			else
			{
				smethod_1534(0u);
			}
			GuiOverlayManager.Instance.ApplyStreamProtectToBlur(P_0);
			NotificationManager.SyncStreamProtect();
			Class720.smethod_3486();
			Class694.smethod_3330();
			Class699.smethod_3358();
			if (!GuiOverlayManager.Instance.OverlayModeEnabled)
			{
				if (P_0)
				{
					smethod_1525();
					if (bool_0)
					{
						smethod_1524(true);
					}
					lock (@object)
					{
						bool_0 = true;
						return;
					}
				}
				smethod_1526();
				if (!App.IsDisguised)
				{
					if (window == null)
					{
						window = Application.Current?.MainWindow;
					}
					if (window != null)
					{
						window.ShowInTaskbar = true;
					}
				}
				smethod_1524(false);
				lock (@object)
				{
					bool_0 = true;
				}
			}
		});
		return true;
	}

	public static void smethod_1518()
	{
		smethod_1535(delegate
		{
			smethod_1523();
			if (nint != IntPtr.Zero)
			{
				smethod_1534(0u);
				GuiOverlayManager.Instance.ApplyStreamProtectToBlur(enabled: false);
				NotificationManager.SyncStreamProtect();
				Class720.smethod_3486();
				Class694.smethod_3330();
				Class699.smethod_3358();
				smethod_1526();
				smethod_1524(false);
			}
			lock (@object)
			{
				@bool = false;
			}
		});
	}

	public static void smethod_1519()
	{
		smethod_1535(delegate
		{
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			if (window == null)
			{
				return;
			}
			smethod_1523();
			if (nint != IntPtr.Zero && @bool)
			{
				smethod_1525();
				smethod_1534(17u);
			}
			window.Visibility = Visibility.Visible;
			window.UpdateLayout();
			if (nint != IntPtr.Zero && @bool)
			{
				smethod_1524(true);
			}
			if (window.WindowState == WindowState.Minimized)
			{
				window.WindowState = WindowState.Normal;
				if (nullable_1_0.HasValue && nullable_1_1.HasValue)
				{
					window.Width = nullable_1_0.Value;
					window.Height = nullable_1_1.Value;
				}
			}
			window.UpdateLayout();
			if (window is MainWindow mainWindow)
			{
				mainWindow.ResetMainClientAreaAnimation();
				mainWindow.UpdateWindowRegion();
			}
			window.Activate();
			Action action;
			lock (@object)
			{
				action = Class283.action;
			}
			action?.Invoke();
			lock (@object)
			{
				bool_0 = true;
			}
		});
	}

	public static void smethod_1520()
	{
		smethod_1535(delegate
		{
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			if (window != null)
			{
				lock (@object)
				{
					bool_0 = false;
				}
				smethod_1524(false);
				window.Visibility = Visibility.Collapsed;
			}
		});
	}

	public static void smethod_1521(bool P_0 = false)
	{
		if (GuiOverlayManager.Instance.HideUntilReady)
		{
			return;
		}
		if (GuiOverlayManager.Instance.OverlayModeEnabled && GuiOverlayManager.Instance.IsMainScreenActive)
		{
			GuiOverlayManager.Instance.ToggleOverlayVisibility();
			return;
		}
		smethod_1535(delegate
		{
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			if (window != null)
			{
				bool flag;
				lock (@object)
				{
					flag = (bool_0 = window.Visibility != Visibility.Visible || window.WindowState == WindowState.Minimized || !smethod_1522());
					if (P_0)
					{
						Class946.smethod_4531(flag);
					}
				}
				if (flag)
				{
					smethod_1523();
					if (nint != IntPtr.Zero && (@bool || App.IsDisguised))
					{
						smethod_1525();
						if (@bool)
						{
							smethod_1534(17u);
						}
					}
					window.Visibility = Visibility.Visible;
					window.UpdateLayout();
					if (nint != IntPtr.Zero)
					{
						if (@bool || App.IsDisguised)
						{
							smethod_1524(true);
						}
						else
						{
							smethod_1534(0u);
							smethod_1524(false);
						}
					}
					if (window.WindowState == WindowState.Minimized)
					{
						window.WindowState = WindowState.Normal;
						if (nullable_1_0.HasValue && nullable_1_1.HasValue)
						{
							window.Width = nullable_1_0.Value;
							window.Height = nullable_1_1.Value;
						}
					}
					window.UpdateLayout();
					if (window is MainWindow mainWindow)
					{
						mainWindow.ResetMainClientAreaAnimation();
						mainWindow.UpdateWindowRegion();
					}
					window.Activate();
					smethod_1523();
					if (nint != IntPtr.Zero)
					{
						App.ForceForegroundWindow(nint);
					}
					Action action;
					lock (@object)
					{
						action = Class283.action;
					}
					action?.Invoke();
				}
				else
				{
					smethod_1524(false);
					if (@bool || App.IsDisguised)
					{
						window.Visibility = Visibility.Collapsed;
					}
					else
					{
						window.WindowState = WindowState.Minimized;
					}
				}
			}
		}, true);
	}

	internal static bool smethod_1522()
	{
		smethod_1523();
		if (nint == IntPtr.Zero || window == null)
		{
			return true;
		}
		if (!ProcessManager.smethod_4297(nint, out var @struct) || @struct.int_1 - @struct.@int < 20 || @struct.int_2 - @struct.int_0 < 20)
		{
			return true;
		}
		int num = @struct.int_1 - @struct.@int;
		int num2 = @struct.int_2 - @struct.int_0;
		(int, int)[] obj = new(int, int)[5]
		{
			(@struct.@int + num / 2, @struct.int_0 + num2 / 2),
			(@struct.@int + num / 5, @struct.int_0 + num2 / 5),
			(@struct.int_1 - num / 5, @struct.int_0 + num2 / 5),
			(@struct.@int + num / 5, @struct.int_2 - num2 / 5),
			(@struct.int_1 - num / 5, @struct.int_2 - num2 / 5)
		};
		uint processId = (uint)Environment.ProcessId;
		int num3 = 0;
		(int, int)[] array = obj;
		for (int i = 0; i < array.Length; i++)
		{
			(int, int) tuple = array[i];
			int item = tuple.Item1;
			int item2 = tuple.Item2;
			nint num4 = ProcessManager.smethod_4299(new ProcessManager.Struct392
			{
				@int = item,
				int_0 = item2
			});
			nint num5 = ((num4 == IntPtr.Zero) ? IntPtr.Zero : ProcessManager.smethod_4296(num4, 2u));
			if (num5 != IntPtr.Zero && num5 != nint)
			{
				ProcessManager.smethod_4300(num5, out var num6);
				if (num6 != processId)
				{
					num3++;
				}
			}
		}
		return num3 < 3;
	}

	internal static void smethod_1523()
	{
		if (nint == IntPtr.Zero || !ProcessManager.smethod_4305(nint))
		{
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			if (window != null)
			{
				nint = new WindowInteropHelper(window).Handle;
			}
		}
	}

	internal static void smethod_1524(bool P_0)
	{
		if (nint == IntPtr.Zero)
		{
			return;
		}
		try
		{
			ProcessManager.smethod_4289(nint, P_0 ? ProcessManager.nint : ProcessManager.nint_0, 0, 0, 0, 0, 19u);
		}
		catch (Exception)
		{
		}
	}

	internal static void smethod_1525()
	{
		if (nint == IntPtr.Zero)
		{
			return;
		}
		try
		{
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			if (window != null)
			{
				double valueOrDefault = nullable_1_0.GetValueOrDefault();
				if (!nullable_1_0.HasValue)
				{
					valueOrDefault = window.Width;
					nullable_1_0 = valueOrDefault;
				}
				valueOrDefault = nullable_1_1.GetValueOrDefault();
				if (!nullable_1_1.HasValue)
				{
					valueOrDefault = window.Height;
					nullable_1_1 = valueOrDefault;
				}
				window.ShowInTaskbar = false;
			}
			nint num = ProcessManager.smethod_4286(nint, -20);
			nint valueOrDefault2 = nullable_1.GetValueOrDefault();
			if (!nullable_1.HasValue)
			{
				valueOrDefault2 = default!;
				nullable_1 = valueOrDefault2;
			}
			long num2 = ((IntPtr)num).ToInt64();
			num2 &= 0xFFFBFFFFu;
			num2 |= 0x80;
			ProcessManager.smethod_4287(nint, -20, new IntPtr(num2));
			smethod_1527(nint);
			ProcessManager.smethod_4401(nint);
		}
		catch (Exception)
		{
		}
	}

	internal static void smethod_1526()
	{
		if (nint == IntPtr.Zero)
		{
			return;
		}
		try
		{
			if (window is MainWindow mainWindow)
			{
				mainWindow.UpdateTaskbarVisibility();
				return;
			}
			if (App.IsDisguised)
			{
				long num = ((IntPtr)ProcessManager.smethod_4286(nint, -20)).ToInt64();
				num |= 0x80;
				num &= 0xFFFBFFFFu;
				ProcessManager.smethod_4287(nint, -20, new IntPtr(num));
				nullable_1 = null;
				smethod_1527(nint);
				ProcessManager.smethod_4401(nint);
				return;
			}
			long num2 = ((IntPtr)ProcessManager.smethod_4286(nint, -20)).ToInt64();
			num2 |= 0x40000;
			num2 &= 0xFFFFFF7Fu;
			ProcessManager.smethod_4287(nint, -20, new IntPtr(num2));
			nullable_1 = null;
			if (window == null)
			{
				window = Application.Current?.MainWindow;
			}
			if (window != null)
			{
				window.ShowInTaskbar = true;
			}
			smethod_1527(nint);
		}
		catch (Exception)
		{
		}
	}

	internal static void smethod_1527(nint P_0)
	{
		ProcessManager.smethod_4289(P_0, IntPtr.Zero, 0, 0, 0, 0, 55u);
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_1528(Action<bool>? P_0)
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
	public static void smethod_1529(Action<bool>? P_0)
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

	[SpecialName]
	public static bool smethod_1530()
	{
		lock (@object)
		{
			return bool_1;
		}
	}

	[SpecialName]
	internal static void smethod_1531(bool P_0)
	{
		bool flag = false;
		lock (@object)
		{
			if (bool_1 != P_0)
			{
				bool_1 = P_0;
				flag = true;
			}
		}
		if (flag)
		{
			smethod_1535(delegate
			{
				action_1?.Invoke(P_0);
			}, true);
		}
	}

	public static bool smethod_1532(nint P_0, bool P_1)
	{
		if (P_0 == IntPtr.Zero || !ProcessManager.smethod_4305(P_0))
		{
			return true;
		}
		try
		{
			if (((int)((IntPtr)ProcessManager.smethod_4286(P_0, -16)).ToInt64() & 0x40000000) != 0)
			{
				return true;
			}
			bool flag = ProcessManager.smethod_4288(P_0, P_1 ? 17u : 0u);
			if (!flag && P_1)
			{
				if (Marshal.GetLastWin32Error() != 87)
				{
					smethod_1531(true);
				}
				return false;
			}
			if (flag && P_1)
			{
				smethod_1531(false);
			}
			return flag;
		}
		catch (Exception)
		{
			if (P_1)
			{
				smethod_1531(true);
			}
			return false;
		}
	}

	public static void smethod_1533(bool P_0)
	{
		smethod_1535(delegate
		{
			foreach (PresentationSource currentSource in PresentationSource.CurrentSources)
			{
				if (currentSource is HwndSource { IsDisposed: false } hwndSource && hwndSource.Handle != IntPtr.Zero)
				{
					smethod_1532(hwndSource.Handle, P_0);
				}
			}
		});
	}

	internal static void smethod_1534(uint P_0)
	{
		if (nint != IntPtr.Zero)
		{
			smethod_1533(P_0 == 17);
		}
	}

	internal static void smethod_1535(Action P_0, bool P_1 = false)
	{
		Dispatcher dispatcher = window?.Dispatcher ?? Application.Current?.Dispatcher;
		if (dispatcher != null && !dispatcher.HasShutdownStarted && !dispatcher.HasShutdownFinished)
		{
			if (dispatcher.CheckAccess())
			{
				P_0();
			}
			else if (P_1)
			{
				dispatcher.BeginInvoke(P_0, DispatcherPriority.Normal);
			}
			else
			{
				dispatcher.Invoke(P_0, DispatcherPriority.Normal);
			}
		}
	}

	[SpecialName]
	public static bool smethod_1536()
	{
		lock (@object)
		{
			return @bool;
		}
	}

	[SpecialName]
	public static bool smethod_1537()
	{
		lock (@object)
		{
			return @bool && bool_0;
		}
	}
}
