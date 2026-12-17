using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using TorioClient.GUI;
using TorioClient.GUI.Hud;

namespace ns3;

public sealed class Class900 : IDisposable
{
	[CompilerGenerated]
	private sealed class Class901
	{
		public int @int;

		public nint nint;

		internal bool method_2259(nint P_0, nint P_1)
		{
			Class937.smethod_4300(P_0, out var num);
			if (num == @int && Class937.smethod_4304(P_0))
			{
				(int, int, int, int)? tuple = smethod_4195(P_0);
				if (tuple.HasValue && tuple.Value.Item3 > 100 && tuple.Value.Item4 > 100)
				{
					nint = P_0;
					return false;
				}
			}
			return true;
		}
	}

	private static readonly object @object = new object();

	private static Class900? class900;

	private readonly object object_0 = new object();

	private readonly object object_1 = new object();

	private CancellationTokenSource? cancellationTokenSource;

	private Task? task;

	private nint nint;

	private bool @bool;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private (int Left, int Top, int Width, int Height)? nullable_1;

	[CompilerGenerated]
	private Action<bool>? action_1;

	public static Class900 sproperty_12
	{
		get
		{
			lock (@object)
			{
				if (class900 == null)
				{
					class900 = new Class900();
				}
				class900.method_2242();
				return class900;
			}
		}
	}

	public (int Left, int Top, int Width, int Height)? property_438
	{
		[CompilerGenerated]
		get
		{
			return nullable_1;
		}
		[CompilerGenerated]
		private set
		{
			nullable_1 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_2238()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_2239(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2240(Action<bool>? P_0)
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
	public void method_2241(Action<bool>? P_0)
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

	private Class900()
	{
	}

	public void method_2242()
	{
		if (task == null || task.IsCompleted)
		{
			cancellationTokenSource = new CancellationTokenSource();
			task = Task.Run(() => method_2253(cancellationTokenSource.Token));
		}
	}

	public void method_2243()
	{
		cancellationTokenSource?.Cancel();
		try
		{
			task?.Wait(1000);
		}
		catch
		{
		}
		task = null;
		cancellationTokenSource?.Dispose();
		cancellationTokenSource = null;
	}

	public bool method_2244()
	{
		lock (object_0)
		{
			return method_2238();
		}
	}

	public (int Left, int Top, int Width, int Height)? method_2245()
	{
		(int, int, int, int)? result;
		lock (object_0)
		{
			result = property_438;
			if (result.HasValue)
			{
				result = property_438;
				goto IL_0060;
			}
		}
		method_2247();
		lock (object_0)
		{
			result = property_438;
		}
		goto IL_0060;
		IL_0060:
		return result;
	}

	public void method_2246()
	{
		lock (object_0)
		{
			nint = IntPtr.Zero;
			method_2239(false);
			property_438 = null;
		}
		method_2257(false);
	}

	public void method_2247()
	{
		lock (object_0)
		{
			if (nint != IntPtr.Zero && Class937.smethod_4305(nint))
			{
				method_2248();
				return;
			}
			nint = IntPtr.Zero;
		}
		method_2254();
	}

	private void method_2248()
	{
		try
		{
			if (Class937.smethod_4291(nint))
			{
				method_2256(false, null);
			}
			else
			{
				method_2255();
			}
		}
		catch
		{
			lock (object_0)
			{
				nint = IntPtr.Zero;
			}
			method_2254();
		}
	}

	public void method_2249()
	{
		nint = IntPtr.Zero;
	}

	[SpecialName]
	public nint method_2250()
	{
		return nint;
	}

	public nint method_2251()
	{
		if (nint == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		return Class937.smethod_4309(nint, 2u);
	}

	public (uint DpiX, uint DpiY) method_2252()
	{
		nint num = method_2251();
		if (num != IntPtr.Zero)
		{
			try
			{
				if (Class937.smethod_4391(num, 0, out var item, out var item2) == 0)
				{
					return (DpiX: item, DpiY: item2);
				}
			}
			catch
			{
			}
		}
		return (DpiX: 96u, DpiY: 96u);
	}

	private async Task method_2253(CancellationToken P_0)
	{
		bool flag = method_2254();
		method_2257(flag);
		while (!P_0.IsCancellationRequested)
		{
			bool flag2 = method_2254();
			if (flag2 != flag)
			{
				flag = flag2;
				method_2257(flag2);
			}
			try
			{
				await Task.Delay(8, P_0);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	private bool method_2254()
	{
		try
		{
			if (nint == IntPtr.Zero || !Class937.smethod_4305(nint))
			{
				nint = smethod_4194();
			}
			if (nint == IntPtr.Zero || Class937.smethod_4291(nint))
			{
				method_2256(false, null);
				return false;
			}
			return method_2255();
		}
		catch
		{
			nint = IntPtr.Zero;
			method_2256(false, null);
			return false;
		}
	}

	private bool method_2255()
	{
		(int, int, int, int)? rect = smethod_4195(nint);
		if (!rect.HasValue)
		{
			method_2256(false, null);
			return false;
		}
		nint num = Class937.smethod_4298();
		if (num == IntPtr.Zero)
		{
			method_2256(false, rect);
			return false;
		}
		Class937.smethod_4300(nint, out var num2);
		Class937.smethod_4300(num, out var num3);
		if (num == nint || (num2 != 0 && num3 == num2))
		{
			method_2256(true, rect);
			return true;
		}
		uint processId = (uint)Environment.ProcessId;
		nint num4 = Class937.smethod_4353();
		if (num3 != processId || num == num4)
		{
			method_2256(false, rect);
			return false;
		}
		bool overlayModeEnabled = GuiOverlayManager.Instance.OverlayModeEnabled;
		bool overlayShown = GuiOverlayManager.Instance.OverlayShown;
		bool flag = (overlayModeEnabled && overlayShown && GuiOverlayManager.Instance.IsMinecraftUnderneath()) || HudEditor.IsOpen;
		method_2256(flag, rect);
		return flag;
	}

	private void method_2256(bool P_0, (int Left, int Top, int Width, int Height)? rect)
	{
		lock (object_0)
		{
			method_2239(P_0);
			property_438 = rect;
		}
	}

	private void method_2257(bool P_0)
	{
		Action<bool> action;
		lock (object_1)
		{
			action = action_1;
		}
		try
		{
			action?.Invoke(P_0);
		}
		catch (Exception)
		{
		}
	}

	private static nint smethod_4194()
	{
		try
		{
			Process process = Class937.smethod_4407();
			if (process == null || process.HasExited)
			{
				return IntPtr.Zero;
			}
			int @int = process.Id;
			nint nint = IntPtr.Zero;
			Class937.smethod_4316(delegate(nint P_0, nint P_1)
			{
				Class937.smethod_4300(P_0, out var num);
				if (num == @int && Class937.smethod_4304(P_0))
				{
					(int, int, int, int)? tuple = smethod_4195(P_0);
					if (tuple.HasValue && tuple.Value.Item3 > 100 && tuple.Value.Item4 > 100)
					{
						nint = P_0;
						return false;
					}
				}
				return true;
			}, IntPtr.Zero);
			if (nint != IntPtr.Zero)
			{
				return nint;
			}
			nint mainWindowHandle = process.MainWindowHandle;
			if (mainWindowHandle != IntPtr.Zero && Class937.smethod_4304(mainWindowHandle))
			{
				return mainWindowHandle;
			}
		}
		catch
		{
		}
		return IntPtr.Zero;
	}

	private static (int Left, int Top, int Width, int Height)? smethod_4195(nint P_0)
	{
		if (!Class937.smethod_4306(P_0, out var @struct))
		{
			return null;
		}
		int num = @struct.int_1 - @struct.@int;
		int num2 = @struct.int_2 - @struct.int_0;
		if (num <= 0 || num2 <= 0)
		{
			return null;
		}
		Class937.Struct392 struct2 = new Class937.Struct392
		{
			@int = 0,
			int_0 = 0
		};
		if (!Class937.smethod_4307(P_0, ref struct2))
		{
			return null;
		}
		return (struct2.@int, struct2.int_0, num, num2);
	}

	public void Dispose()
	{
		if (!@bool)
		{
			method_2243();
			@bool = true;
		}
	}

	[CompilerGenerated]
	private Task? method_2258()
	{
		return method_2253(cancellationTokenSource.Token);
	}
}
