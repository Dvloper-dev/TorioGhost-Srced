using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.ClickGui;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using ns0;
using ns1;
using ns2;
using ns3;
using ns4;

namespace TorioClient.GUI;

public sealed class GuiOverlayManager
{
	internal delegate nint WndProcDelegate(nint hWnd, uint msg, nint wParam, nint lParam);

	internal sealed class NativeBlurBackdrop
	{
		internal const string BlurClassName = "TorioAcrylicBackdropClass";

		internal const string DimClassName = "TorioDimBackdropClass";

		internal static ushort _blurClassAtom;

		internal static ushort _dimClassAtom;

		internal static WndProcDelegate? _wndProcKeepAlive;

		internal nint _hwnd;

		internal WndProcDelegate _wndProcInstance;

		internal string _className;

		internal int _lastX = int.MinValue;

		internal int _lastY;

		internal int _lastW;

		internal int _lastH;

		internal double _appliedRadius = -1.0;

		internal int _regionW;

		internal int _regionH;

		internal double _appliedDpiX = 1.0;

		internal double _appliedDpiY = 1.0;

		public nint Handle => _hwnd;

		public NativeBlurBackdrop(bool solidBlack = false)
		{
			_wndProcInstance = WndProc;
			_className = (solidBlack ? StringDecryptor.Decode_3760() : StringDecryptor.Decode_3759());
			EnsureClassRegistered(solidBlack);
		}

		internal static void EnsureClassRegistered(bool solidBlack)
		{
			if ((solidBlack ? _dimClassAtom : _blurClassAtom) == 0)
			{
				if (_wndProcKeepAlive == null)
				{
					_wndProcKeepAlive = StaticWndProc;
				}
				ProcessManager.Struct397 @struct = new ProcessManager.Struct397
				{
					@uint = 0u,
					nint = Marshal.GetFunctionPointerForDelegate(_wndProcKeepAlive),
					nint_0 = ProcessManager.smethod_4351(null),
					nint_3 = (solidBlack ? ProcessManager.smethod_4403(4) : IntPtr.Zero),
					CardId = (solidBlack ? StringDecryptor.Decode_3760() : StringDecryptor.Decode_3759())
				};
				ushort num = ProcessManager.smethod_4320(ref @struct);
				if (solidBlack)
				{
					_dimClassAtom = default!;
				}
				else
				{
					_blurClassAtom = default!;
				}
			}
		}

		internal static nint StaticWndProc(nint hWnd, uint msg, nint wParam, nint lParam)
		{
			if (msg == 2)
			{
				return 0;
			}
			return ProcessManager.smethod_4322(hWnd, msg, wParam, lParam);
		}

		internal nint WndProc(nint hWnd, uint msg, nint wParam, nint lParam)
		{
			return StaticWndProc(hWnd, msg, wParam, lParam);
		}

		public void CreateOrShow(int x, int y, int width, int height, nint ownerHwnd)
		{
			if (_hwnd == IntPtr.Zero)
			{
				uint num = 134742176u;
				uint num2 = 2147483648u;
				_hwnd = ProcessManager.smethod_4321(num, _className, StringDecryptor.Decode_0(), num2, x, y, width, height, IntPtr.Zero, IntPtr.Zero, ProcessManager.smethod_4351(null), IntPtr.Zero);
			}
			if (_hwnd != IntPtr.Zero)
			{
				int num3 = 2;
				ProcessManager.smethod_4319(_hwnd, 33u, ref num3, 4u);
				int num4 = -2;
				ProcessManager.smethod_4319(_hwnd, 34u, ref num4, 4u);
				_lastX = x;
				_lastY = y;
				_lastW = width;
				_lastH = height;
				ProcessManager.smethod_4289(_hwnd, ownerHwnd, x, y, width, height, 16u);
				ProcessManager.smethod_4290(_hwnd, 4);
			}
		}

		public void ApplyCornerRadius(double radius, double dpiX, double dpiY)
		{
			if (_hwnd != IntPtr.Zero && _lastW > 0 && _lastH > 0 && (radius != _appliedRadius || dpiX != _appliedDpiX || dpiY != _appliedDpiY || _regionW != _lastW || _regionH != _lastH))
			{
				_regionW = _lastW;
				_regionH = _lastH;
				_appliedRadius = radius;
				_appliedDpiX = dpiX;
				_appliedDpiY = dpiY;
				int num = (int)Math.Round(radius * 2.0 * dpiX);
				int num2 = (int)Math.Round(radius * 2.0 * dpiY);
				nint num3 = ProcessManager.smethod_4402(0, 0, _lastW, _lastH, num, num2);
				if (num3 != IntPtr.Zero && ProcessManager.smethod_4404(_hwnd, num3, true) == 0)
				{
					ProcessManager.smethod_4383(num3);
				}
			}
		}

		public void ClearCornerRadius()
		{
			if (_hwnd != IntPtr.Zero && !(_appliedRadius < 0.0))
			{
				_appliedRadius = -1.0;
				ProcessManager.smethod_4404(_hwnd, IntPtr.Zero, true);
			}
		}

		public bool Move(int x, int y, int width, int height, nint insertAfter)
		{
			if (_hwnd == IntPtr.Zero)
			{
				return false;
			}
			bool flag = width != _lastW || height != _lastH;
			if (x == _lastX && y == _lastY && !flag)
			{
				return false;
			}
			_lastX = x;
			_lastY = y;
			_lastW = width;
			_lastH = height;
			ProcessManager.smethod_4289(_hwnd, insertAfter, x, y, width, height, 16u);
			if (flag && _appliedRadius > 0.0)
			{
				ApplyCornerRadius(_appliedRadius, _appliedDpiX, _appliedDpiY);
			}
			return true;
		}

		public void InvalidatePosition()
		{
			_lastX = int.MinValue;
		}

		public void Show()
		{
			if (_hwnd != IntPtr.Zero)
			{
				ProcessManager.smethod_4290(_hwnd, 4);
			}
		}

		public void Hide()
		{
			if (_hwnd != IntPtr.Zero)
			{
				ProcessManager.smethod_4290(_hwnd, 0);
			}
		}

		public void Destroy()
		{
			if (_hwnd != IntPtr.Zero)
			{
				ProcessManager.smethod_4315(_hwnd);
				_hwnd = IntPtr.Zero;
			}
		}
	}

	public enum OverlayBackground
	{
		Blur,
		Dark,
		None
	}

	internal const byte BlurBackdropAlpha = byte.MaxValue;

	internal const byte DimBackdropAlpha = 89;

	internal NativeBlurBackdrop? _blurBackdrop;

	internal NativeBlurBackdrop? _dimBackdrop;

	internal volatile NativeBlurBackdrop[] _panelBackdrops = Array.Empty<NativeBlurBackdrop>();

	internal bool _backdropInGame;

	internal CapturedBackdrop? _captured;

	internal long _capturedRetryAt;

	internal const int CapturedRetryMs = 30000;

	internal static readonly Lazy<GuiOverlayManager> LazyInstance = new Lazy<GuiOverlayManager>(() => new GuiOverlayManager());

	internal const long WS_EX_LAYERED = 524288L;

	internal const long WS_EX_TRANSPARENT = 32L;

	internal const long WS_POPUP = 2147483648L;

	internal MainWindow? _window;

	internal nint _mainWindowHwnd = IntPtr.Zero;

	internal DispatcherTimer? _timer;

	internal bool _overlayModeEnabled;

	internal bool _overlayShown;

	internal DateTime _overlayRestoreGraceUntil = DateTime.MinValue;

	internal volatile bool _requireKeyRelease;

	internal bool _isMainScreen;

	internal double _scale = 1.0;

	internal string _hotkey = StringDecryptor.Decode_2058();

	internal byte _blurOpacity = byte.MaxValue;

	internal OverlayBackground _background;

	internal bool _blockGameInput = true;

	internal long _lastMcUnderneathCheckTick;

	internal bool _cachedIsMinecraftUnderneath;

	internal bool _toolWindowStyleEnforced;

	internal bool _prewarming;

	internal (int W, int H) _prewarmedSize;

	internal nint _cloakedHwnd;

	internal DispatcherTimer? _uncloakTimer;

	internal double _lastAppliedScale = -1.0;

	public static GuiOverlayManager Instance => LazyInstance.Value;

	public bool HideUntilReady { get; set; }

	internal bool _blurEnabled => _background == OverlayBackground.Blur;

	public bool BlurEnabled => _blurEnabled;

	public OverlayBackground Background => _background;

	public string Hotkey => _hotkey;

	public bool RequireKeyRelease => _requireKeyRelease;

	public bool OverlayModeEnabled => _overlayModeEnabled;

	public bool OverlayShown => _overlayShown;

	public bool IsMainScreenActive => _isMainScreen;

	public bool BlockGameInput => _blockGameInput;

	internal static bool InWorld => DisposableResource.sproperty_14.method_2281() == 1;

	public event Action<bool>? MainScreenStateChanged;

	public static OverlayBackground ReadBackground()
	{
		ClientSettings instance = ClientSettings.Instance;
		if (Enum.TryParse<OverlayBackground>(instance.OverlayBackground, ignoreCase: true, out var result))
		{
			return result;
		}
		if (!instance.OverlayBlurEnabled)
		{
			return OverlayBackground.None;
		}
		return OverlayBackground.Blur;
	}

	public void ApplyStreamProtectToBlur(bool enabled)
	{
		Dispatcher dispatcher = _window?.Dispatcher;
		if (dispatcher != null)
		{
			if (dispatcher.CheckAccess())
			{
				DestroyCaptured();
			}
			else
			{
				dispatcher.BeginInvoke(new Action(DestroyCaptured));
			}
		}
		if (_blurBackdrop != null && _blurBackdrop.Handle != IntPtr.Zero)
		{
			ProcessManager.smethod_4288(_blurBackdrop.Handle, enabled ? 17u : 0u);
		}
		if (_dimBackdrop != null && _dimBackdrop.Handle != IntPtr.Zero)
		{
			ProcessManager.smethod_4288(_dimBackdrop.Handle, enabled ? 17u : 0u);
		}
		NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
		foreach (NativeBlurBackdrop nativeBlurBackdrop in panelBackdrops)
		{
			if (nativeBlurBackdrop.Handle != IntPtr.Zero)
			{
				ProcessManager.smethod_4288(nativeBlurBackdrop.Handle, enabled ? 17u : 0u);
			}
		}
	}

	internal void SetAcrylicBlur(nint targetHwnd, bool enable, uint abgrTintColor = 16777216u, bool useClassicBlurNoTint = false)
	{
		if (targetHwnd == IntPtr.Zero)
		{
			return;
		}
		int num = (enable ? ((!useClassicBlurNoTint) ? 4 : 3) : 0);
		ProcessManager.Struct398 structure = new ProcessManager.Struct398
		{
			@int = num,
			int_0 = 0,
			int_1 = (int)abgrTintColor,
			int_2 = 0
		};
		int num2 = Marshal.SizeOf(structure);
		nint num3 = Marshal.AllocHGlobal(num2);
		try
		{
			Marshal.StructureToPtr(structure, num3, fDeleteOld: false);
			ProcessManager.Struct399 @struct = new ProcessManager.Struct399
			{
				@int = 19,
				int_0 = num2,
				nint = num3
			};
			ProcessManager.smethod_4317(targetHwnd, ref @struct);
		}
		finally
		{
			Marshal.FreeHGlobal(num3);
		}
	}

	internal bool SyncBackdropInGame(bool glass)
	{
		if (InGameOverlay.Use(3))
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			if (tuple.HasValue)
			{
				(int, int, int, int) valueOrDefault = tuple.GetValueOrDefault();
				List<(int, int, int, int, int)> list = new List<(int, int, int, int, int)>();
				if (glass && !_blurEnabled)
				{
					foreach (CapturedBackdrop.Panel item in GlassPanels(valueOrDefault))
					{
						list.Add((item.X, item.Y, item.Width, item.Height, item.Radius));
					}
				}
				if (!ClientCore.smethod_869(_blurEnabled ? 1 : ((_background == OverlayBackground.Dark) ? 2 : 0), 89, list))
				{
					return false;
				}
				_backdropInGame = true;
				return true;
			}
		}
		return false;
	}

	internal List<CapturedBackdrop.Panel> GlassPanels((int Left, int Top, int Width, int Height) game)
	{
		List<CapturedBackdrop.Panel> list = new List<CapturedBackdrop.Panel>();
		(uint, uint) tuple = WindowManager.sproperty_12.method_2252();
		double num = ((tuple.Item1 != 0) ? ((double)tuple.Item1 / 96.0) : 1.0);
		DropdownClickGui dropdownClickGui = _window.dropdownClickGui;
		if (dropdownClickGui != null && dropdownClickGui.Visibility == Visibility.Visible)
		{
			double? num2 = dropdownClickGui.SyncGlassCorners(num);
			double num3;
			if (num2.HasValue)
			{
				double valueOrDefault = num2.GetValueOrDefault();
				num3 = Math.Max(0.0, valueOrDefault - 1.0);
			}
			else
			{
				num3 = 12.0 * num;
			}
			double a = num3;
			foreach (var (num4, num5, num6, num7) in dropdownClickGui.GetGlassBackdropRects())
			{
				list.Add(new CapturedBackdrop.Panel(num4 + 1 - game.Left, num5 + 1 - game.Top, num6 - 2, num7 - 2, (int)Math.Round(a)));
			}
		}
		else
		{
			var (num8, num9, width, height) = GetMainClientAreaScreenRect();
			list.Add(new CapturedBackdrop.Panel(num8 - game.Left, num9 - game.Top, width, height, (int)Math.Round(16.0 * num)));
		}
		return list;
	}

	internal bool SyncCapturedBackdrop(bool glass, nint ownerHwnd)
	{
		if (glass || _blurEnabled)
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			if (tuple.HasValue)
			{
				(int, int, int, int) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item3 > 100 && valueOrDefault.Item4 > 100)
				{
					CapturedBackdrop captured = _captured;
					if (captured != null && captured.Failed)
					{
						DestroyCaptured();
						_capturedRetryAt = Environment.TickCount64 + 30000;
					}
					if (_captured == null)
					{
						if (Environment.TickCount64 < _capturedRetryAt)
						{
							return false;
						}
						_captured = new CapturedBackdrop(Class283.smethod_1536());
					}
					List<CapturedBackdrop.Panel> panels = (_blurEnabled ? new List<CapturedBackdrop.Panel>
					{
						new CapturedBackdrop.Panel(0, 0, valueOrDefault.Item3, valueOrDefault.Item4, 0)
					} : GlassPanels(valueOrDefault));
					return _captured.Show(_blurEnabled ? AboveBackground(ownerHwnd) : ownerHwnd, valueOrDefault, (!_blurEnabled && _background == OverlayBackground.Dark) ? 89 : 0, panels);
				}
			}
		}
		return false;
	}

	internal void DestroyCaptured()
	{
		CapturedBackdrop? captured = _captured;
		_captured = null;
		captured?.Destroy();
	}

	internal void ClearBackdropInGame()
	{
		if (_backdropInGame)
		{
			_backdropInGame = false;
			ClientCore.smethod_870();
		}
	}

	internal void HideBackdropWindows()
	{
		HideWindowsBlur();
		_dimBackdrop?.Hide();
		_captured?.Hide();
	}

	internal void HideWindowsBlur()
	{
		_blurBackdrop?.Hide();
		NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
		for (int i = 0; i < panelBackdrops.Length; i++)
		{
			panelBackdrops[i].Hide();
		}
	}

	internal void EnableBlurBehind(bool enable)
	{
		if (_window == null)
		{
			return;
		}
		_window.Dispatcher.Invoke(delegate
		{
			if (new WindowInteropHelper(_window).Handle != IntPtr.Zero)
			{
				if (enable)
				{
					SyncBlurBackdropPosition();
					RefreshZOrder();
				}
				else
				{
					HideBackdropWindows();
					ClearBackdropInGame();
					_window.Background = Brushes.Transparent;
				}
			}
		});
	}

	internal (int x, int y, int width, int height) GetBlurBackdropRect()
	{
		if (_overlayModeEnabled && _isMainScreen && _blurEnabled)
		{
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			if (tuple.HasValue && tuple.Value.Item3 > 100 && tuple.Value.Item4 > 100)
			{
				return (x: tuple.Value.Item1, y: tuple.Value.Item2, width: tuple.Value.Item3, height: tuple.Value.Item4);
			}
		}
		return GetMainClientAreaScreenRect();
	}

	internal (int x, int y, int width, int height) GetMainClientAreaScreenRect()
	{
		if (_window == null)
		{
			return (x: 0, y: 0, width: 760, height: 600);
		}
		if (_window.border_0 != null && _window.border_0.IsVisible && _window.border_0.ActualWidth > 0.0 && _window.border_0.ActualHeight > 0.0)
		{
			try
			{
				Point point = _window.border_0.PointToScreen(new Point(0.0, 0.0));
				Point point2 = _window.border_0.PointToScreen(new Point(_window.border_0.ActualWidth, _window.border_0.ActualHeight));
				int num = (int)Math.Round(point.X);
				int num2 = (int)Math.Round(point.Y);
				int num3 = (int)Math.Round(point2.X - point.X);
				return new ValueTuple<int, int, int, int>(item4: Math.Max(0, (int)Math.Round(point2.Y - point.Y) - 2), item1: num + 1, item2: num2 + 1, item3: Math.Max(0, num3 - 2));
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2055(), 429, StringDecryptor.Decode_2056());
			}
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		int num4 = tuple?.Item1 ?? ((int)Math.Round(_window.Left));
		int num5 = tuple?.Item2 ?? ((int)Math.Round(_window.Top));
		int num6 = tuple?.Item3 ?? ((int)Math.Round((_window.ActualWidth > 0.0) ? _window.ActualWidth : _window.Width));
		int num7 = tuple?.Item4 ?? ((int)Math.Round((_window.ActualHeight > 0.0) ? _window.ActualHeight : _window.Height));
		(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
		double num8 = ((tuple2.Item1 != 0) ? ((double)tuple2.Item1 / 96.0) : 1.0);
		double num9 = ((tuple2.Item2 != 0) ? ((double)tuple2.Item2 / 96.0) : 1.0);
		double num10 = ((_lastAppliedScale > 0.0) ? _lastAppliedScale : 1.0);
		double num11 = 760.0 * num10 * num8;
		double num12 = 600.0 * num10 * num9;
		int num13 = (int)Math.Round((double)num4 + ((double)num6 - num11) / 2.0);
		int num14 = (int)Math.Round((double)num5 + ((double)num7 - num12) / 2.0);
		int num15 = (int)Math.Round(num11);
		return new ValueTuple<int, int, int, int>(item4: Math.Max(0, (int)Math.Round(num12) - 2), item1: num13 + 1, item2: num14 + 1, item3: Math.Max(0, num15 - 2));
	}

	public void SyncBlurBackdropPosition()
	{
		if (_window == null)
		{
			return;
		}
		nint handle = new WindowInteropHelper(_window).Handle;
		if (handle == IntPtr.Zero)
		{
			return;
		}
		bool isGlassModeEnabled = _window.IsGlassModeEnabled;
		bool flag = _window.Visibility == Visibility.Visible && _overlayModeEnabled && _overlayShown;
		_window.Background = Brushes.Transparent;
		if (flag && SyncBackdropInGame(isGlassModeEnabled))
		{
			HideBackdropWindows();
			SyncGuiBoundsForInputBlocker();
			return;
		}
		ClearBackdropInGame();
		SyncDimBackdrop(flag && _background == OverlayBackground.Dark, handle);
		if (flag && SyncCapturedBackdrop(isGlassModeEnabled, handle))
		{
			HideWindowsBlur();
			KeepDimBelowBackdrops(handle);
			SyncGuiBoundsForInputBlocker();
			return;
		}
		if (!flag || (!isGlassModeEnabled && !_blurEnabled))
		{
			_captured?.Hide();
		}
		if (!flag || (!isGlassModeEnabled && !_blurEnabled))
		{
			_blurBackdrop?.Hide();
			NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
			for (int i = 0; i < panelBackdrops.Length; i++)
			{
				panelBackdrops[i].Hide();
			}
			if (flag)
			{
				SyncGuiBoundsForInputBlocker();
			}
			return;
		}
		bool flag2 = _window.dropdownClickGui != null && _window.dropdownClickGui.Visibility == Visibility.Visible;
		(uint, uint) tuple = WindowManager.sproperty_12.method_2252();
		double num = ((tuple.Item1 != 0) ? ((double)tuple.Item1 / 96.0) : 1.0);
		double dpiY = ((tuple.Item2 != 0) ? ((double)tuple.Item2 / 96.0) : 1.0);
		if (_blurEnabled)
		{
			NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
			for (int i = 0; i < panelBackdrops.Length; i++)
			{
				panelBackdrops[i].Hide();
			}
			if (_blurBackdrop == null)
			{
				_blurBackdrop = new NativeBlurBackdrop();
			}
			(int x, int y, int width, int height) blurBackdropRect = GetBlurBackdropRect();
			int item = blurBackdropRect.x;
			int item2 = blurBackdropRect.y;
			int item3 = blurBackdropRect.width;
			int item4 = blurBackdropRect.height;
			nint num2 = AboveBackground(handle);
			if (_blurBackdrop.Handle == IntPtr.Zero)
			{
				_blurBackdrop.CreateOrShow(item, item2, item3, item4, num2);
				SetAcrylicBlur(_blurBackdrop.Handle, enable: true, 0u, useClassicBlurNoTint: true);
				ProcessManager.smethod_4318(_blurBackdrop.Handle, 0u, byte.MaxValue, 2u);
				ProcessManager.smethod_4288(_blurBackdrop.Handle, Class283.smethod_1536() ? 17u : 0u);
			}
			else
			{
				_blurBackdrop.Show();
				_blurBackdrop.Move(item, item2, item3, item4, num2);
			}
			_blurBackdrop.ClearCornerRadius();
		}
		else if (flag2)
		{
			_blurBackdrop?.Hide();
			List<(int, int, int, int)> list = _window.dropdownClickGui?.GetGlassBackdropRects() ?? new List<(int, int, int, int)>();
			double? num3 = _window.dropdownClickGui?.SyncGlassCorners(num);
			if (_panelBackdrops.Length < list.Count)
			{
				List<NativeBlurBackdrop> list2 = new List<NativeBlurBackdrop>(_panelBackdrops);
				while (list2.Count < list.Count)
				{
					list2.Add(new NativeBlurBackdrop());
				}
				_panelBackdrops = list2.ToArray();
			}
			NativeBlurBackdrop[] panelBackdrops2 = _panelBackdrops;
			for (int j = 0; j < list.Count; j++)
			{
				(int, int, int, int) tuple2 = list[j];
				int item5 = tuple2.Item1;
				int item6 = tuple2.Item2;
				int item7 = tuple2.Item3;
				int item8 = tuple2.Item4;
				int x = item5 + 1;
				int y = item6 + 1;
				int width = Math.Max(0, item7 - 2);
				int height = Math.Max(0, item8 - 2);
				NativeBlurBackdrop nativeBlurBackdrop = panelBackdrops2[j];
				if (nativeBlurBackdrop.Handle == IntPtr.Zero)
				{
					nativeBlurBackdrop.CreateOrShow(x, y, width, height, handle);
					SetAcrylicBlur(nativeBlurBackdrop.Handle, enable: true, 0u, useClassicBlurNoTint: true);
					ProcessManager.smethod_4318(nativeBlurBackdrop.Handle, 0u, byte.MaxValue, 2u);
					ProcessManager.smethod_4288(nativeBlurBackdrop.Handle, Class283.smethod_1536() ? 17u : 0u);
				}
				else
				{
					nativeBlurBackdrop.Show();
					nativeBlurBackdrop.Move(x, y, width, height, handle);
				}
				if (num3.HasValue)
				{
					double valueOrDefault = num3.GetValueOrDefault();
					nativeBlurBackdrop.ApplyCornerRadius(Math.Max(0.0, valueOrDefault - 1.0), 1.0, 1.0);
				}
				else
				{
					nativeBlurBackdrop.ApplyCornerRadius(12.0, num, dpiY);
				}
			}
			for (int k = list.Count; k < panelBackdrops2.Length; k++)
			{
				panelBackdrops2[k].Hide();
			}
		}
		else
		{
			NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
			for (int i = 0; i < panelBackdrops.Length; i++)
			{
				panelBackdrops[i].Hide();
			}
			if (_blurBackdrop == null)
			{
				_blurBackdrop = new NativeBlurBackdrop();
			}
			var (x2, y2, width2, height2) = GetMainClientAreaScreenRect();
			if (_blurBackdrop.Handle == IntPtr.Zero)
			{
				_blurBackdrop.CreateOrShow(x2, y2, width2, height2, handle);
				SetAcrylicBlur(_blurBackdrop.Handle, enable: true, 0u, useClassicBlurNoTint: true);
				ProcessManager.smethod_4318(_blurBackdrop.Handle, 0u, byte.MaxValue, 2u);
				ProcessManager.smethod_4288(_blurBackdrop.Handle, Class283.smethod_1536() ? 17u : 0u);
			}
			else
			{
				_blurBackdrop.Show();
				_blurBackdrop.Move(x2, y2, width2, height2, handle);
			}
			_blurBackdrop.ApplyCornerRadius(16.0, num, dpiY);
		}
		KeepDimBelowBackdrops(handle);
		if (_overlayShown)
		{
			SyncGuiBoundsForInputBlocker();
		}
	}

	internal void SyncDimBackdrop(bool visible, nint ownerHwnd)
	{
		(int, int, int, int)? tuple = (visible ? WindowManager.sproperty_12.method_2245() : (((int, int, int, int)?)null));
		if (!tuple.HasValue || tuple.Value.Item3 <= 100 || tuple.Value.Item4 <= 100)
		{
			_dimBackdrop?.Hide();
			return;
		}
		int item = tuple.Value.Item1;
		int item2 = tuple.Value.Item2;
		int item3 = tuple.Value.Item3;
		int item4 = tuple.Value.Item4;
		int width = item3;
		int y = item2;
		int x = item;
		if (_dimBackdrop == null)
		{
			_dimBackdrop = new NativeBlurBackdrop(solidBlack: true);
		}
		if (_dimBackdrop.Handle == IntPtr.Zero)
		{
			_dimBackdrop.CreateOrShow(x, y, width, item4, ownerHwnd);
			ProcessManager.smethod_4318(_dimBackdrop.Handle, 0u, 89, 2u);
			ProcessManager.smethod_4288(_dimBackdrop.Handle, Class283.smethod_1536() ? 17u : 0u);
		}
		else
		{
			if (!ProcessManager.smethod_4304(_dimBackdrop.Handle))
			{
				_dimBackdrop.Show();
			}
			_dimBackdrop.Move(x, y, width, item4, ownerHwnd);
		}
		KeepDimBelowBackdrops(ownerHwnd);
	}

	internal static nint AboveBackground(nint ownerHwnd)
	{
		nint num = Class549.smethod_2462();
		if (ownerHwnd == IntPtr.Zero || num == IntPtr.Zero || !ProcessManager.smethod_4304(num))
		{
			return ownerHwnd;
		}
		if (ProcessManager.smethod_4294(ownerHwnd, 2u) != num)
		{
			PlaceBehindMainWindow(num, ownerHwnd);
		}
		return num;
	}

	internal void KeepDimBelowBackdrops(nint ownerHwnd)
	{
		if (_dimBackdrop == null || _dimBackdrop.Handle == IntPtr.Zero || ownerHwnd == IntPtr.Zero)
		{
			return;
		}
		nint handle = _dimBackdrop.Handle;
		if (!ProcessManager.smethod_4304(handle))
		{
			return;
		}
		nint num = ownerHwnd;
		nint num2 = ownerHwnd;
		for (int i = 0; i < 64; i++)
		{
			num2 = ProcessManager.smethod_4294(num2, 2u);
			if (num2 == IntPtr.Zero || (!IsBlurBackdropHwnd(num2) && num2 != Class549.smethod_2462()))
			{
				break;
			}
			num = num2;
		}
		if (ProcessManager.smethod_4294(num, 2u) != handle)
		{
			ProcessManager.smethod_4289(handle, num, 0, 0, 0, 0, 19u);
		}
	}

	internal bool IsBlurBackdropHwnd(nint hwnd)
	{
		if (_blurBackdrop != null && _blurBackdrop.Handle == hwnd)
		{
			return true;
		}
		if (_captured != null && _captured.Handle == hwnd)
		{
			return true;
		}
		NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
		for (int i = 0; i < panelBackdrops.Length; i++)
		{
			if (panelBackdrops[i].Handle == hwnd)
			{
				return true;
			}
		}
		return false;
	}

	internal void DestroyBackdrops()
	{
		Dispatcher dispatcher = _window?.Dispatcher ?? Application.Current?.Dispatcher;
		if (dispatcher != null && !dispatcher.CheckAccess())
		{
			dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(DestroyBackdrops));
			return;
		}
		ClearBackdropInGame();
		try
		{
			DestroyCaptured();
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2055(), 694, StringDecryptor.Decode_2057());
		}
		NativeBlurBackdrop blurBackdrop = _blurBackdrop;
		NativeBlurBackdrop? dimBackdrop = _dimBackdrop;
		NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
		_blurBackdrop = null;
		_dimBackdrop = null;
		_panelBackdrops = Array.Empty<NativeBlurBackdrop>();
		Drop(blurBackdrop);
		Drop(dimBackdrop);
		NativeBlurBackdrop[] array = panelBackdrops;
		for (int i = 0; i < array.Length; i++)
		{
			Drop(array[i]);
		}
		static void Drop(NativeBlurBackdrop? backdrop)
		{
			if (backdrop == null)
			{
				return;
			}
			try
			{
				backdrop.Hide();
				backdrop.Destroy();
			}
			catch (Exception ex2)
			{
				MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_2055(), 705, StringDecryptor.Decode_2057());
			}
		}
	}

	public bool IsOverlayBackgroundHwnd(nint hwnd)
	{
		if (hwnd == IntPtr.Zero)
		{
			return false;
		}
		if (_mainWindowHwnd == IntPtr.Zero && _window != null && _window.Dispatcher.CheckAccess())
		{
			_mainWindowHwnd = new WindowInteropHelper(_window).Handle;
		}
		if (_mainWindowHwnd != IntPtr.Zero && _mainWindowHwnd == hwnd)
		{
			return true;
		}
		if (_blurBackdrop != null && _blurBackdrop.Handle == hwnd)
		{
			return true;
		}
		if (_dimBackdrop != null && _dimBackdrop.Handle == hwnd)
		{
			return true;
		}
		if (_captured != null && _captured.Handle == hwnd)
		{
			return true;
		}
		NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
		for (int i = 0; i < panelBackdrops.Length; i++)
		{
			if (panelBackdrops[i].Handle == hwnd)
			{
				return true;
			}
		}
		return false;
	}

	public void NotifyHotkeyReleased()
	{
		_requireKeyRelease = false;
	}

	internal GuiOverlayManager()
	{
	}

	internal void EnforceToolWindowStyle()
	{
		if (_window == null)
		{
			return;
		}
		nint handle = new WindowInteropHelper(_window).Handle;
		if (handle != IntPtr.Zero)
		{
			long num = ((IntPtr)ProcessManager.smethod_4286(handle, -20)).ToInt64();
			bool num2 = (num & 0x80) != 0;
			bool flag = (num & 0x40000) != 0;
			bool flag2 = (num & 0x8000000) != 0;
			if (!num2 || flag || !flag2)
			{
				num &= 0xFFFBFFFFu;
				num |= 0x80;
				num |= 0x8000000;
				ProcessManager.smethod_4287(handle, -20, new IntPtr(num));
				ProcessManager.smethod_4289(handle, IntPtr.Zero, 0, 0, 0, 0, 55u);
			}
		}
	}

	internal void RestoreNormalWindowStyles(nint hwnd)
	{
		if (hwnd == IntPtr.Zero)
		{
			return;
		}
		long num = ((IntPtr)ProcessManager.smethod_4286(hwnd, -20)).ToInt64();
		if (App.IsDisguised)
		{
			if (Class283.smethod_1536())
			{
				num |= 0x80;
				num &= 0xFFFBFFFFu;
				num &= 0xF7FFFFFFu;
				ProcessManager.smethod_4287(hwnd, -20, new IntPtr(num));
				ProcessManager.smethod_4289(hwnd, IntPtr.Zero, 0, 0, 0, 0, 55u);
				ProcessManager.smethod_4401(hwnd);
				return;
			}
			num &= 0xFFFFFF7Fu;
			num &= 0xF7FFFFFFu;
			num |= 0x40000;
			ProcessManager.smethod_4287(hwnd, -20, new IntPtr(num));
			ProcessManager.smethod_4289(hwnd, IntPtr.Zero, 0, 0, 0, 0, 55u);
			if (_window != null)
			{
				_window.UpdateTaskbarVisibility();
			}
			else
			{
				ProcessManager.smethod_4401(hwnd);
			}
		}
		else
		{
			if ((num & 0x40000) == 0L || (num & 0x80) != 0L || (num & 0x8000000) != 0L)
			{
				num &= 0xFFFFFF7Fu;
				num &= 0xF7FFFFFFu;
				num |= 0x40000;
				ProcessManager.smethod_4287(hwnd, -20, new IntPtr(num));
				ProcessManager.smethod_4289(hwnd, IntPtr.Zero, 0, 0, 0, 0, 55u);
			}
			if (_window != null)
			{
				_window.UpdateTaskbarVisibility();
			}
			else
			{
				ProcessManager.smethod_4400(hwnd);
			}
		}
	}

	public void SetBlockGameInput(bool block)
	{
		_blockGameInput = block;
		Class1024.smethod_4753().method_2548(block);
	}

	public void Initialize(MainWindow window, bool enabled, double scale, string hotkey, OverlayBackground background = OverlayBackground.Blur, bool blockGameInput = true)
	{
		_window = window;
		_mainWindowHwnd = new WindowInteropHelper(window).Handle;
		if (_mainWindowHwnd == IntPtr.Zero)
		{
			window.SourceInitialized += delegate
			{
				_mainWindowHwnd = new WindowInteropHelper(window).Handle;
			};
		}
		_overlayModeEnabled = enabled;
		_scale = scale;
		_hotkey = hotkey;
		_background = background;
		_blurOpacity = byte.MaxValue;
		_blockGameInput = blockGameInput;
		Class1024.smethod_4753().method_2548(blockGameInput);
		_timer = new DispatcherTimer(DispatcherPriority.Render)
		{
			Interval = TimeSpan.FromMilliseconds(16L, 0L)
		};
		_timer.Tick += Timer_Tick;
		WindowManager.sproperty_12.method_2240(OnMinecraftActiveChanged);
		ThreadWorker.sproperty_11.method_2214(OnMenuChanged);
		UpdateOverlayState();
		PrepareOverlayScalingAndBounds();
	}

	public void PrepareOverlayScalingAndBounds()
	{
		if (_window != null)
		{
			if (_window.Dispatcher.CheckAccess())
			{
				Action();
			}
			else
			{
				_window.Dispatcher.Invoke(Action);
			}
		}
		void Action()
		{
			if (WindowManager.sproperty_12.method_2250() == IntPtr.Zero)
			{
				WindowManager.sproperty_12.method_2247();
			}
			InvalidateScaleCache();
			if (_overlayModeEnabled && _isMainScreen)
			{
				UpdateWindowPosition();
				ApplyWindowScaling(force: true);
			}
		}
	}

	public bool IsMinecraftUnderneath()
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - _lastMcUnderneathCheckTick < 100)
		{
			return _cachedIsMinecraftUnderneath;
		}
		bool result = (_cachedIsMinecraftUnderneath = CheckIsMinecraftUnderneathInternal());
		_lastMcUnderneathCheckTick = tickCount;
		return result;
	}

	internal bool CheckIsMinecraftUnderneathInternal()
	{
		nint num = WindowManager.sproperty_12.method_2250();
		if (num == IntPtr.Zero || !ProcessManager.smethod_4305(num))
		{
			WindowManager.sproperty_12.method_2247();
			num = WindowManager.sproperty_12.method_2250();
			if (num == IntPtr.Zero || !ProcessManager.smethod_4305(num))
			{
				return false;
			}
		}
		if (ProcessManager.smethod_4291(num) || !ProcessManager.smethod_4304(num))
		{
			return false;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 <= 100 || tuple.Value.Item4 <= 100)
		{
			return false;
		}
		nint num2 = ProcessManager.smethod_4298();
		ProcessManager.smethod_4300(num, out var num3);
		ProcessManager.smethod_4300(num2, out var num4);
		if (num2 == num || (num3 != 0 && num4 == num3))
		{
			return true;
		}
		if (_window == null)
		{
			return false;
		}
		nint mainWindowHwnd = _mainWindowHwnd;
		if (mainWindowHwnd == IntPtr.Zero)
		{
			return false;
		}
		uint processId = (uint)Environment.ProcessId;
		nint num5 = mainWindowHwnd;
		for (int i = 0; i < 50; i++)
		{
			num5 = ProcessManager.smethod_4294(num5, 2u);
			if (num5 == IntPtr.Zero)
			{
				break;
			}
			if (!ProcessManager.smethod_4304(num5) || ProcessManager.smethod_4291(num5))
			{
				continue;
			}
			ProcessManager.smethod_4300(num5, out var num6);
			if (num6 != processId)
			{
				if (num5 != num && (num3 == 0 || num6 != num3))
				{
					break;
				}
				return true;
			}
		}
		return false;
	}

	public void SetOverlayModeEnabled(bool enabled, bool preserveOpenStateIfVisible = true)
	{
		bool flag = _overlayModeEnabled != enabled;
		if (!flag && !enabled)
		{
			return;
		}
		_overlayModeEnabled = enabled;
		if (!enabled)
		{
			_overlayShown = false;
			_requireKeyRelease = false;
			UtilityHelper.smethod_3985(false);
			Class1024.smethod_4753().method_2544();
			UtilityHelper.smethod_4004();
			ProcessManager.smethod_4310(IntPtr.Zero);
			ClientCore.smethod_1000(false);
			ClientCore.smethod_469(false);
			ClientCore.smethod_637(Class835.smethod_3905());
			EnableBlurBehind(enable: false);
			if (_window != null)
			{
				if (_window.Dispatcher.CheckAccess())
				{
					Action();
				}
				else
				{
					_window.Dispatcher.Invoke(Action);
				}
			}
		}
		else
		{
			if (WindowManager.sproperty_12.method_2250() == IntPtr.Zero)
			{
				WindowManager.sproperty_12.method_2247();
			}
			bool flag2 = _window != null && (_window.Dispatcher.CheckAccess() ? (_window.Visibility == Visibility.Visible) : _window.Dispatcher.Invoke(() => _window.Visibility == Visibility.Visible));
			bool hasValue = WindowManager.sproperty_12.method_2245().HasValue;
			bool flag3 = IsMinecraftUnderneath();
			WindowManager.sproperty_12.method_2238();
			if (preserveOpenStateIfVisible && flag2 && hasValue && _isMainScreen)
			{
				_overlayShown = true;
				UtilityHelper.smethod_3985(flag3);
			}
			else
			{
				_overlayShown = false;
				UtilityHelper.smethod_3985(false);
			}
		}
		UpdateOverlayState();
		bool isMcActive;
		if (_overlayModeEnabled && _overlayShown && _window != null)
		{
			bool num = IsMinecraftUnderneath();
			isMcActive = WindowManager.sproperty_12.method_2238();
			if (num)
			{
				if (_window.Dispatcher.CheckAccess())
				{
					ShowAction();
				}
				else
				{
					_window.Dispatcher.Invoke(ShowAction);
				}
			}
			else if (_window.Dispatcher.CheckAccess())
			{
				HideAction();
			}
			else
			{
				_window.Dispatcher.Invoke(HideAction);
			}
		}
		if (_window != null)
		{
			if (_window.Dispatcher.CheckAccess())
			{
				Action2();
			}
			else
			{
				_window.Dispatcher.Invoke(Action2);
			}
		}
		if (flag && DirectOverlayEngine.IsRunning)
		{
			DirectOverlayEngine.Restart();
		}
		void Action()
		{
			_window.DismissOverlayConfirmModal();
			_window.ResetMainClientAreaAnimation();
			_window.ResetGuiToModernWindow();
		}
		void Action2()
		{
			_window.ApplyGlassMode(_window.IsGlassModeEnabled);
		}
		void HideAction()
		{
			_overlayShown = false;
			_window.DismissOverlayConfirmModal();
			_window.ApplyOverlayGuiVisibility();
			InvalidateScaleCache();
			EnforceToolWindowStyle();
			_toolWindowStyleEnforced = true;
			EnableBlurBehind(enable: false);
			_window.Visibility = Visibility.Collapsed;
		}
		void ShowAction()
		{
			_window.DismissOverlayConfirmModal();
			_window.ApplyOverlayGuiVisibility();
			ShowOverlayWindowPrepared();
			EnableBlurBehind(enable: true);
			if (isMcActive)
			{
				RefreshZOrder();
			}
		}
	}

	public void SyncConfigSettings(bool overlayEnabled, double scale, string hotkey, OverlayBackground background, bool isDropdownMode, bool blockGameInput = true)
	{
		bool num = !string.Equals(_hotkey, hotkey, StringComparison.OrdinalIgnoreCase);
		_scale = scale;
		_hotkey = hotkey;
		_background = background;
		_blockGameInput = blockGameInput;
		Class1024.smethod_4753().method_2548(blockGameInput);
		InvalidateScaleCache();
		if (num)
		{
			RegisterHotkey();
		}
		SetOverlayModeEnabled(overlayEnabled);
	}

	public void ConfigureHotkey(string key)
	{
		_hotkey = key;
		RegisterHotkey();
	}

	internal void RegisterHotkey()
	{
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_2059(), _hotkey, delegate
		{
			if (!_requireKeyRelease)
			{
				if (!_overlayModeEnabled || !_isMainScreen || _overlayShown)
				{
					MainWindow window = _window;
					if (window != null && window.IsAnyInputActive())
					{
						window.ShowInputError();
						return;
					}
				}
				if (_overlayModeEnabled && _isMainScreen)
				{
					if (!WindowManager.sproperty_12.method_2244())
					{
						WindowManager.sproperty_12.method_2247();
						if (!WindowManager.sproperty_12.method_2244())
						{
							return;
						}
					}
					ToggleOverlayVisibility();
				}
				else
				{
					Class283.smethod_1521();
				}
			}
		}));
	}

	public void SetScale(double scale)
	{
		_scale = scale;
		InvalidateScaleCache();
		if (_overlayModeEnabled && _isMainScreen && _window != null)
		{
			ApplyWindowScaling();
			UpdateWindowPosition();
		}
	}

	public void SetBackground(OverlayBackground background)
	{
		_background = background;
		InvalidateScaleCache();
		if (_window != null && _overlayShown && _isMainScreen)
		{
			SyncBlurBackdropPosition();
		}
	}

	public void SetBlurOpacity(byte opacity)
	{
		_blurOpacity = opacity;
		SetBackground((opacity <= 0) ? OverlayBackground.None : OverlayBackground.Blur);
	}

	public void SetIsMainScreen(bool isMainScreen)
	{
		if (_isMainScreen != isMainScreen)
		{
			_isMainScreen = isMainScreen;
			UpdateOverlayState();
			this.MainScreenStateChanged?.Invoke(_isMainScreen);
		}
	}

	public void Cleanup()
	{
		try
		{
			if (_timer != null)
			{
				_timer.Stop();
				_timer = null;
			}
			WindowManager.sproperty_12.method_2241(OnMinecraftActiveChanged);
			ThreadWorker.sproperty_11.method_2215(OnMenuChanged);
			_overlayShown = false;
			Class1024.smethod_4753().method_2544();
			UtilityHelper.smethod_4004();
			ClientCore.smethod_1000(false);
			ClientCore.smethod_469(false);
			ClientCore.smethod_637(false);
			DestroyBackdrops();
			ProcessManager.smethod_4310(IntPtr.Zero);
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2060(), 545, StringDecryptor.Decode_2061());
		}
	}

	public void ResetForGameDisconnect()
	{
		if (_window == null)
		{
			return;
		}
		try
		{
			if (_timer != null && _timer.IsEnabled)
			{
				_timer.Stop();
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2060(), 560, StringDecryptor.Decode_2062());
		}
		_overlayShown = false;
		_toolWindowStyleEnforced = false;
		Class1024.smethod_4753().method_2544();
		UtilityHelper.smethod_4004();
		UtilityHelper.smethod_3985(false);
		ClientCore.smethod_1000(false);
		ClientCore.smethod_469(false);
		ClientCore.smethod_637(false);
		ProcessManager.smethod_4310(IntPtr.Zero);
		InvalidateScaleCache();
		DestroyBackdrops();
		if (_window.Dispatcher.CheckAccess())
		{
			ResetWindowUi();
		}
		else
		{
			_window.Dispatcher.Invoke(ResetWindowUi);
		}
		void ResetWindowUi()
		{
			if (_window != null)
			{
				_window.DismissOverlayConfirmModal();
				_window.ResetMainClientAreaAnimation();
				_window.ResetGuiToModernWindow();
				if (_window.scaleTransform_1 != null)
				{
					_window.scaleTransform_1.ScaleX = 1.0;
					_window.scaleTransform_1.ScaleY = 1.0;
				}
				if (_window.scaleTransform_0 != null)
				{
					_window.scaleTransform_0.ScaleX = 1.0;
					_window.scaleTransform_0.ScaleY = 1.0;
				}
				if (_window.scaleTransform_2 != null)
				{
					_window.scaleTransform_2.ScaleX = 1.0;
					_window.scaleTransform_2.ScaleY = 1.0;
				}
				_prewarmedSize = default((int, int));
				_window.Topmost = false;
				_window.Width = 760.0;
				_window.Height = 600.0;
				double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
				double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
				_window.Left = Math.Max(0.0, (primaryScreenWidth - 760.0) / 2.0);
				_window.Top = Math.Max(0.0, (primaryScreenHeight - 600.0) / 2.0);
				nint handle = new WindowInteropHelper(_window).Handle;
				RestoreNormalWindowStyles(handle);
				EnableBlurBehind(enable: false);
				InvalidateScaleCache();
				_window.UpdateLayout();
			}
		}
	}

	public void ReinitializeForConnectedGame(bool overlayEnabled, double scale, string hotkey, OverlayBackground background = OverlayBackground.Blur, bool blockGameInput = true)
	{
		HideUntilReady = false;
		_overlayModeEnabled = overlayEnabled;
		_scale = scale;
		_hotkey = hotkey;
		_background = background;
		_blurOpacity = byte.MaxValue;
		_blockGameInput = blockGameInput;
		Class1024.smethod_4753().method_2548(blockGameInput);
		bool num = !_isMainScreen;
		_isMainScreen = true;
		_overlayShown = false;
		_requireKeyRelease = false;
		_toolWindowStyleEnforced = false;
		Class1024.smethod_4753().method_2544();
		UtilityHelper.smethod_4004();
		UtilityHelper.smethod_3985(false);
		ClientCore.smethod_1000(false);
		ClientCore.smethod_469(false);
		ClientCore.smethod_637(Class835.smethod_3905());
		ProcessManager.smethod_4310(IntPtr.Zero);
		InvalidateScaleCache();
		DestroyBackdrops();
		RegisterHotkey();
		if (_window != null)
		{
			if (_window.Dispatcher.CheckAccess())
			{
				SetupWindowUi();
			}
			else
			{
				_window.Dispatcher.Invoke(SetupWindowUi);
			}
		}
		Class699.smethod_3379();
		if (num)
		{
			this.MainScreenStateChanged?.Invoke(obj: true);
		}
		void SetupWindowUi()
		{
			_window.DismissOverlayConfirmModal();
			_window.ResetMainClientAreaAnimation();
			if (_overlayModeEnabled)
			{
				_window.Visibility = Visibility.Collapsed;
				if (_window.border_0 != null)
				{
					_window.border_0.Visibility = Visibility.Collapsed;
				}
				InvalidateScaleCache();
				WindowManager.sproperty_12.method_2247();
				UpdateWindowPosition();
				ApplyWindowScaling(force: true);
				EnforceToolWindowStyle();
				_toolWindowStyleEnforced = true;
				_window.Topmost = true;
				if (_window.button_2 != null)
				{
					_window.button_2.Visibility = Visibility.Collapsed;
				}
				if (_timer != null && !_timer.IsEnabled)
				{
					_timer.Start();
				}
			}
			else
			{
				if (_timer != null && _timer.IsEnabled)
				{
					_timer.Stop();
				}
				nint handle = new WindowInteropHelper(_window).Handle;
				if (!Class283.smethod_1536())
				{
					RestoreNormalWindowStyles(handle);
				}
				_window.Topmost = false;
				_window.Width = 760.0;
				_window.Height = 600.0;
				double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
				double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
				_window.Left = Math.Max(0.0, (primaryScreenWidth - 760.0) / 2.0);
				_window.Top = Math.Max(0.0, (primaryScreenHeight - 600.0) / 2.0);
				if (_window.button_2 != null)
				{
					_window.button_2.Visibility = Visibility.Visible;
				}
				if (_window.scaleTransform_1 != null)
				{
					_window.scaleTransform_1.ScaleX = 1.0;
					_window.scaleTransform_1.ScaleY = 1.0;
				}
				if (_window.scaleTransform_0 != null)
				{
					_window.scaleTransform_0.ScaleX = 1.0;
					_window.scaleTransform_0.ScaleY = 1.0;
				}
				if (_window.scaleTransform_2 != null)
				{
					_window.scaleTransform_2.ScaleX = 1.0;
					_window.scaleTransform_2.ScaleY = 1.0;
				}
				_window.Visibility = Visibility.Visible;
				_window.ResetGuiToModernWindow();
				EnableBlurBehind(enable: false);
			}
		}
	}

	public void ToggleOverlayVisibility()
	{
		ToggleOverlayVisibility(playSound: true);
	}

	public void SetOverlayShown(bool shown, bool centerCursor = true, bool keepCursorFree = false)
	{
		if (_overlayShown != shown)
		{
			ToggleOverlayVisibility(playSound: false, centerCursor, keepCursorFree);
		}
	}

	internal void ToggleOverlayVisibility(bool playSound, bool centerCursor = true, bool keepCursorFree = false)
	{
		if (!_overlayModeEnabled || !_isMainScreen || (HudEditor.IsOpen && !_overlayShown))
		{
			return;
		}
		_requireKeyRelease = true;
		bool flag = _overlayShown;
		if (_window != null)
		{
			flag = ((!_window.Dispatcher.CheckAccess()) ? _window.Dispatcher.Invoke(() => _overlayShown && _window.WindowState != WindowState.Minimized) : (_overlayShown && _window.WindowState != WindowState.Minimized));
		}
		_overlayShown = !flag;
		if (!_overlayShown && _window != null)
		{
			if (_window.Dispatcher.CheckAccess())
			{
				_window.CancelAllInput();
			}
			else
			{
				_window.Dispatcher.Invoke(_window.CancelAllInput);
			}
		}
		UtilityHelper.smethod_3985(_overlayShown);
		if (_overlayShown && ClientCore.smethod_468())
		{
			centerCursor = false;
		}
		ClientCore.smethod_469(_overlayShown || keepCursorFree);
		ClientCore.smethod_637(_overlayShown || Class835.smethod_3905());
		Class699.smethod_3379();
		if (playSound)
		{
			Class946.smethod_4531(_overlayShown);
		}
		if (_overlayShown)
		{
			Class560.smethod_2515();
			OverlayViewLock.Start();
		}
		if (_overlayShown)
		{
			if (_window == null)
			{
				return;
			}
			_window.Dispatcher.Invoke(delegate
			{
				_window.DismissOverlayConfirmModal();
				_window.ApplyOverlayGuiVisibility();
				if (WindowManager.sproperty_12.method_2250() == IntPtr.Zero)
				{
					WindowManager.sproperty_12.method_2247();
				}
				ShowOverlayWindowPrepared();
				EnableBlurBehind(enable: true);
				_window.UpdateGlassWindowRegion(enabled: false);
				_window.EnsureGlassModeApplied();
				_window.CacheMaskedElements();
				RefreshZOrder();
				if (!_window.IsOverlayDropdownMode)
				{
					UpdateWindowPosition();
					_window.UpdateLayout();
					_window.PlayOverlayShowAnimation();
				}
				ProcessManager.smethod_4310(IntPtr.Zero);
				SyncGuiBoundsForInputBlocker();
				_requireKeyRelease = true;
				Class1024.smethod_4753().method_2543();
				if (_blockGameInput)
				{
					UtilityHelper.smethod_4004();
				}
			});
			Task.Run(async delegate
			{
				await Task.Delay(100);
				if (_window != null)
				{
					_window.Dispatcher.Invoke(delegate
					{
						ProcessManager.smethod_4310(IntPtr.Zero);
						(int, int, int, int)? tuple = (centerCursor ? WindowManager.sproperty_12.method_2245() : (((int, int, int, int)?)null));
						if (tuple.HasValue)
						{
							int num = tuple.Value.Item1 + tuple.Value.Item3 / 2;
							int num2 = tuple.Value.Item2 + tuple.Value.Item4 / 2;
							ProcessManager.smethod_4314(num, num2);
						}
						SyncGuiBoundsForInputBlocker();
					});
				}
			});
			return;
		}
		_requireKeyRelease = true;
		Class1024.smethod_4753().method_2544();
		if (!Class1024.smethod_4755())
		{
			_requireKeyRelease = false;
		}
		if (_blockGameInput)
		{
			UtilityHelper.smethod_4004();
		}
		EnableBlurBehind(enable: false);
		if (_window != null)
		{
			_window.Dispatcher.BeginInvoke((Action)delegate
			{
				_toolWindowStyleEnforced = false;
				_window.DismissOverlayConfirmModal();
				_window.Visibility = Visibility.Collapsed;
			});
		}
	}

	internal void OnMinecraftActiveChanged(bool mcActive)
	{
		if (!_overlayModeEnabled || !_isMainScreen || _window == null)
		{
			return;
		}
		_window.Dispatcher.BeginInvoke((Action)delegate
		{
			if (mcActive)
			{
				if (_overlayShown)
				{
					ShowOverlayWindowPrepared();
					RefreshZOrder();
					ProcessManager.smethod_4310(IntPtr.Zero);
					SyncGuiBoundsForInputBlocker();
					Class1024.smethod_4753().method_2543();
					if (_blockGameInput)
					{
						UtilityHelper.smethod_4004();
					}
				}
			}
			else
			{
				Class1024.smethod_4753().method_2544();
				_toolWindowStyleEnforced = false;
				_window.Visibility = Visibility.Collapsed;
			}
		});
	}

	internal void OnMenuChanged(bool isMenuOpen)
	{
		if (!_overlayModeEnabled || !_isMainScreen || _window == null || isMenuOpen || !_overlayShown)
		{
			return;
		}
		_window.Dispatcher.BeginInvoke((Action)delegate
		{
			if (_overlayShown && _window != null)
			{
				ProcessManager.smethod_4310(IntPtr.Zero);
				RefreshZOrder();
			}
		});
	}

	internal void UpdateOverlayState()
	{
		if (_window == null)
		{
			return;
		}
		if (!_window.Dispatcher.CheckAccess())
		{
			_window.Dispatcher.Invoke(UpdateOverlayState);
			return;
		}
		if (_overlayModeEnabled && _isMainScreen)
		{
			if (!_overlayShown)
			{
				_overlayRestoreGraceUntil = DateTime.UtcNow.AddMilliseconds(750.0);
				_window.Visibility = Visibility.Collapsed;
				Class1024.smethod_4753().method_2544();
				if (_blockGameInput)
				{
					UtilityHelper.smethod_4004();
				}
				ProcessManager.smethod_4310(IntPtr.Zero);
			}
			EnforceToolWindowStyle();
			_toolWindowStyleEnforced = true;
			_window.Topmost = true;
			if (_window.button_2 != null)
			{
				_window.button_2.Visibility = Visibility.Collapsed;
			}
			UpdateWindowPosition();
			ApplyWindowScaling();
			_window.Dispatcher.Invoke(delegate
			{
				_window.SetDwmGlassFrame(isExternalWindow: false);
				_window.ApplyGlassMode(_window.IsGlassModeEnabled);
			});
			if (_overlayShown)
			{
				if (WindowManager.sproperty_12.method_2238())
				{
					ShowOverlayWindowPrepared();
					RefreshZOrder();
				}
				else
				{
					_window.Visibility = Visibility.Collapsed;
				}
			}
			RegisterHotkey();
			if (_timer != null && !_timer.IsEnabled)
			{
				_toolWindowStyleEnforced = false;
				_timer.Start();
			}
			return;
		}
		if (_timer != null && _timer.IsEnabled)
		{
			_timer.Stop();
		}
		RegisterHotkey();
		Class1024.smethod_4753().method_2544();
		UtilityHelper.smethod_4004();
		ProcessManager.smethod_4310(IntPtr.Zero);
		bool flag = Class283.smethod_1536() && _isMainScreen;
		nint handle = new WindowInteropHelper(_window).Handle;
		if (!flag)
		{
			RestoreNormalWindowStyles(handle);
		}
		_window.DismissOverlayConfirmModal();
		_window.ResetMainClientAreaAnimation();
		_window.ResetGuiToModernWindow();
		_prewarmedSize = default((int, int));
		_window.Topmost = false;
		_window.Width = 760.0;
		_window.Height = 600.0;
		double primaryScreenWidth = SystemParameters.PrimaryScreenWidth;
		double primaryScreenHeight = SystemParameters.PrimaryScreenHeight;
		_window.Left = Math.Max(0.0, (primaryScreenWidth - 760.0) / 2.0);
		_window.Top = Math.Max(0.0, (primaryScreenHeight - 600.0) / 2.0);
		if (_window.button_2 != null)
		{
			_window.button_2.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		}
		if (_window.scaleTransform_1 != null)
		{
			_window.scaleTransform_1.ScaleX = 1.0;
			_window.scaleTransform_1.ScaleY = 1.0;
		}
		if (_window.scaleTransform_0 != null)
		{
			_window.scaleTransform_0.ScaleX = 1.0;
			_window.scaleTransform_0.ScaleY = 1.0;
		}
		if (_window.scaleTransform_2 != null)
		{
			_window.scaleTransform_2.ScaleX = 1.0;
			_window.scaleTransform_2.ScaleY = 1.0;
		}
		InvalidateScaleCache();
		if (!flag && !HideUntilReady)
		{
			_window.Visibility = Visibility.Visible;
		}
		Class699.smethod_3379();
		EnableBlurBehind(enable: false);
		_window.Dispatcher.Invoke(delegate
		{
			_window.SetDwmGlassFrame(isExternalWindow: true);
			_window.ApplyGlassMode(_window.IsGlassModeEnabled);
		});
	}

	internal void ShowOverlayWindowPrepared()
	{
		if (_window == null)
		{
			return;
		}
		if (_window.Visibility != Visibility.Visible || !_toolWindowStyleEnforced)
		{
			_window.Visibility = Visibility.Collapsed;
		}
		InvalidateScaleCache();
		UpdateWindowPosition();
		ApplyWindowScaling(force: true);
		EnforceToolWindowStyle();
		_toolWindowStyleEnforced = true;
		if (_window.WindowState == WindowState.Minimized)
		{
			_window.WindowState = WindowState.Normal;
		}
		_window.Topmost = true;
		_window.UpdateWindowRegion();
		Uncloak();
		_window.Visibility = Visibility.Visible;
		nint handle = new WindowInteropHelper(_window).Handle;
		if (handle != IntPtr.Zero && ProcessManager.smethod_4291(handle))
		{
			if (!RestoreOntoGame(handle))
			{
				ProcessManager.smethod_4290(handle, 4);
			}
			UpdateWindowPosition();
		}
		Class283.smethod_1515();
		SyncLayoutToHwnd();
		_window.UpdateLayout();
	}

	internal static bool RestoreOntoGame(nint hwnd)
	{
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 <= 100 || tuple.Value.Item4 <= 100)
		{
			return false;
		}
		ProcessManager.Struct413 @struct = new ProcessManager.Struct413
		{
			@int = Marshal.SizeOf<ProcessManager.Struct413>()
		};
		if (!ProcessManager.smethod_4292(hwnd, ref @struct))
		{
			return false;
		}
		(int, int, int, int) value = tuple.Value;
		@struct.int_0 = 0;
		@struct.int_1 = 4;
		@struct.struct393 = new ProcessManager.Struct393
		{
			@int = value.Item1,
			int_0 = value.Item2,
			int_1 = value.Item1 + value.Item3,
			int_2 = value.Item2 + value.Item4
		};
		return ProcessManager.smethod_4293(hwnd, ref @struct);
	}

	internal void Uncloak()
	{
		_uncloakTimer?.Stop();
		_uncloakTimer = null;
		if (_cloakedHwnd != IntPtr.Zero)
		{
			Class951.smethod_4534(_cloakedHwnd, false);
			_cloakedHwnd = IntPtr.Zero;
		}
	}

	internal void UncloakOnceHidden()
	{
		if (_window == null || _cloakedHwnd == IntPtr.Zero)
		{
			return;
		}
		if (!ProcessManager.smethod_4304(_cloakedHwnd))
		{
			Uncloak();
			return;
		}
		_uncloakTimer?.Stop();
		_uncloakTimer = new DispatcherTimer(DispatcherPriority.Normal, _window.Dispatcher)
		{
			Interval = TimeSpan.FromMilliseconds(16L, 0L)
		};
		_uncloakTimer.Tick += delegate
		{
			if (_cloakedHwnd != IntPtr.Zero && !_prewarming)
			{
				if (ProcessManager.smethod_4304(_cloakedHwnd))
				{
					MainWindow? window = _window;
					if (window == null || window.Visibility != Visibility.Visible)
					{
						return;
					}
				}
				Uncloak();
			}
		};
		_uncloakTimer.Start();
	}

	internal void PrewarmOverlayWindow()
	{
		if (_window == null || _prewarming || _overlayShown || !_overlayModeEnabled || !_isMainScreen || _window.Visibility == Visibility.Visible)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 <= 100 || tuple.Value.Item4 <= 100)
		{
			return;
		}
		(int, int) prewarmedSize = _prewarmedSize;
		int item = tuple.Value.Item3;
		int item2 = tuple.Value.Item4;
		if (prewarmedSize.Item1 == item && prewarmedSize.Item2 == item2)
		{
			return;
		}
		nint handle = new WindowInteropHelper(_window).Handle;
		if (handle == IntPtr.Zero)
		{
			return;
		}
		_prewarming = true;
		_prewarmedSize = (W: tuple.Value.Item3, H: tuple.Value.Item4);
		_uncloakTimer?.Stop();
		Class951.smethod_4534(handle, true);
		_cloakedHwnd = handle;
		try
		{
			_window.ApplyOverlayGuiVisibility();
			InvalidateScaleCache();
			UpdateWindowPosition();
			ApplyWindowScaling(force: true);
			EnforceToolWindowStyle();
			if (_window.WindowState == WindowState.Minimized)
			{
				_window.WindowState = WindowState.Normal;
			}
			_window.UpdateWindowRegion();
			_window.Visibility = Visibility.Visible;
			if (ProcessManager.smethod_4291(handle) && !RestoreOntoGame(handle))
			{
				ProcessManager.smethod_4290(handle, 4);
			}
			UpdateWindowPosition();
			SyncLayoutToHwnd();
			_window.UpdateLayout();
			_window.CacheMaskedElements();
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2060(), 1201, StringDecryptor.Decode_2063());
		}
		int frames = 0;
		EventHandler onFrame = null;
		DispatcherTimer fallback = new DispatcherTimer(DispatcherPriority.Normal, _window.Dispatcher)
		{
			Interval = TimeSpan.FromMilliseconds(500L, 0L)
		};
		onFrame = delegate
		{
			if (++frames >= 4)
			{
				Finish();
			}
		};
		CompositionTarget.Rendering += onFrame;
		fallback.Tick += delegate
		{
			Finish();
		};
		fallback.Start();
		void Finish()
		{
			CompositionTarget.Rendering -= onFrame;
			fallback.Stop();
			if (_prewarming)
			{
				_prewarming = false;
				if (_window != null && !_overlayShown)
				{
					_toolWindowStyleEnforced = false;
					_window.Visibility = Visibility.Collapsed;
					UncloakOnceHidden();
				}
			}
		}
	}

	internal void Timer_Tick(object? sender, EventArgs e)
	{
		if (!_overlayModeEnabled || !_isMainScreen || _window == null)
		{
			return;
		}
		if (!_overlayShown)
		{
			PrewarmOverlayWindow();
		}
		if (_overlayShown && WindowManager.sproperty_12.method_2238())
		{
			UpdateWindowPosition();
			ProcessManager.smethod_4310(IntPtr.Zero);
			if (_window.Visibility != Visibility.Visible)
			{
				ShowOverlayWindowPrepared();
				RefreshZOrder();
			}
			else if (!_toolWindowStyleEnforced)
			{
				EnforceToolWindowStyle();
				_toolWindowStyleEnforced = true;
			}
		}
		else if (_window.Visibility == Visibility.Visible && !_prewarming)
		{
			Grid grid_ = _window.grid_4;
			if (grid_ == null || grid_.Visibility != Visibility.Visible)
			{
				_toolWindowStyleEnforced = false;
				_window.Visibility = Visibility.Collapsed;
			}
		}
		if (_window.Visibility == Visibility.Visible)
		{
			SyncBlurBackdropPosition();
			return;
		}
		HideBackdropWindows();
		ClearBackdropInGame();
	}

	public void HandleEscape()
	{
		if (!_overlayShown || _window == null)
		{
			return;
		}
		_window.Dispatcher.Invoke(delegate
		{
			if (KeybindListeningState.IsListening || KeybindListeningState.WasEscapeConsumedRecently())
			{
				KeybindListeningState.CancelOrUnbindActive();
			}
			else if (OverlayTextBoxHelper.IsListening)
			{
				OverlayTextBoxHelper.StopListening();
			}
			else if (_window.grid_4 != null && _window.grid_4.Visibility == Visibility.Visible)
			{
				_window.DismissOverlayConfirmModal();
			}
			else if (_window.dropdownClickGui == null || _window.dropdownClickGui.Visibility != Visibility.Visible || !_window.dropdownClickGui.CloseAnyOpenFlyouts())
			{
				ToggleOverlayVisibility();
			}
		});
	}

	public void SyncGuiBoundsForInputBlocker()
	{
		if (!_overlayModeEnabled || !_overlayShown || _window == null)
		{
			Class1024.smethod_4753().method_2550();
			return;
		}
		_window.Dispatcher.Invoke(delegate
		{
			List<ProcessManager.Struct393> list = new List<ProcessManager.Struct393>();
			if (_window.grid_4 != null && _window.grid_4.Visibility == Visibility.Visible)
			{
				(int, int, int, int)? tuple = _window.dropdownClickGui?.GetElementScreenRect(_window.grid_4);
				if (tuple.HasValue)
				{
					list.Add(new ProcessManager.Struct393
					{
						@int = tuple.Value.Item1,
						int_0 = tuple.Value.Item2,
						int_1 = tuple.Value.Item1 + tuple.Value.Item3,
						int_2 = tuple.Value.Item2 + tuple.Value.Item4
					});
				}
			}
			if (_window.dropdownClickGui != null && _window.dropdownClickGui.Visibility == Visibility.Visible)
			{
				foreach (var (num, num2, num3, num4) in _window.dropdownClickGui.GetInteractiveScreenRects())
				{
					list.Add(new ProcessManager.Struct393
					{
						@int = num,
						int_0 = num2,
						int_1 = num + num3,
						int_2 = num2 + num4
					});
				}
			}
			else
			{
				var (num5, num6, num7, num8) = GetMainClientAreaScreenRect();
				list.Add(new ProcessManager.Struct393
				{
					@int = num5,
					int_0 = num6,
					int_1 = num5 + num7,
					int_2 = num6 + num8
				});
			}
			Class1024.smethod_4753().method_2549(list);
		});
	}

	public void InvalidateScaleCache()
	{
		_lastAppliedScale = -1.0;
		_blurBackdrop?.InvalidatePosition();
		NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
		for (int i = 0; i < panelBackdrops.Length; i++)
		{
			panelBackdrops[i].InvalidatePosition();
		}
	}

	public void ApplyWindowScaling(bool force = false)
	{
		if (_window == null)
		{
			return;
		}
		if (!_overlayModeEnabled || !_isMainScreen)
		{
			if (force || !(Math.Abs(1.0 - _lastAppliedScale) < 0.0001))
			{
				_lastAppliedScale = 1.0;
				if (_window.scaleTransform_1 != null)
				{
					_window.scaleTransform_1.ScaleX = 1.0;
					_window.scaleTransform_1.ScaleY = 1.0;
				}
				if (_window.scaleTransform_0 != null)
				{
					_window.scaleTransform_0.ScaleX = 1.0;
					_window.scaleTransform_0.ScaleY = 1.0;
				}
				if (_window.scaleTransform_2 != null)
				{
					_window.scaleTransform_2.ScaleX = 1.0;
					_window.scaleTransform_2.ScaleY = 1.0;
				}
			}
			return;
		}
		double num = _scale * 1.35;
		double num2 = _scale * 0.985764;
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (tuple.HasValue && tuple.Value.Item3 > 100 && tuple.Value.Item4 > 100)
		{
			double num3 = Math.Min((double)tuple.Value.Item3 / 1920.0, (double)tuple.Value.Item4 / 1080.0);
			if (num3 > 0.0 && !double.IsNaN(num3) && !double.IsInfinity(num3))
			{
				num = _scale * 1.35 * num3;
				num2 = _scale * 0.985764 * num3;
			}
		}
		if (force || !(Math.Abs(num - _lastAppliedScale) < 0.0001))
		{
			_lastAppliedScale = default!;
			if (_window.scaleTransform_1 != null)
			{
				_window.scaleTransform_1.ScaleX = default!;
				_window.scaleTransform_1.ScaleY = default!;
			}
			if (_window.scaleTransform_0 != null)
			{
				_window.scaleTransform_0.ScaleX = num2;
				_window.scaleTransform_0.ScaleY = num2;
			}
			if (_window.scaleTransform_2 != null)
			{
				_window.scaleTransform_2.ScaleX = default!;
				_window.scaleTransform_2.ScaleY = default!;
			}
		}
	}

	internal void UpdateWindowPosition()
	{
		if (_window == null)
		{
			return;
		}
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue || tuple.Value.Item3 <= 100 || tuple.Value.Item4 <= 100)
		{
			return;
		}
		(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
		double num = ((tuple2.Item1 != 0) ? ((double)tuple2.Item1 / 96.0) : 1.0);
		double num2 = ((tuple2.Item2 != 0) ? ((double)tuple2.Item2 / 96.0) : 1.0);
		double num3 = (double)tuple.Value.Item1 / num;
		double num4 = (double)tuple.Value.Item2 / num2;
		double num5 = (double)tuple.Value.Item3 / num;
		double num6 = (double)tuple.Value.Item4 / num2;
		if (!(num5 < 200.0) && !(num6 < 200.0))
		{
			ApplyWindowScaling();
			if (Math.Abs(_window.Width - num5) > 0.5 || Math.Abs(_window.Height - num6) > 0.5)
			{
				_window.Width = num5;
				_window.Height = num6;
			}
			if (Math.Abs(_window.Left - num3) > 0.5 || Math.Abs(_window.Top - num4) > 0.5)
			{
				_window.Left = num3;
				_window.Top = num4;
			}
			SnapHwndToGame(tuple.Value);
			SyncBlurBackdropPosition();
		}
	}

	internal void SyncLayoutToHwnd()
	{
		if (_window == null || _window.Visibility != Visibility.Visible)
		{
			return;
		}
		nint handle = new WindowInteropHelper(_window).Handle;
		if (handle != IntPtr.Zero && !ProcessManager.smethod_4291(handle) && ProcessManager.smethod_4306(handle, out var @struct) && @struct.method_2316() > 0 && @struct.method_2317() > 0)
		{
			_window.UpdateLayout();
			DpiScale dpi = VisualTreeHelper.GetDpi(_window);
			if (!(Math.Abs(_window.ActualWidth * dpi.DpiScaleX - (double)@struct.method_2316()) <= 1.0) || !(Math.Abs(_window.ActualHeight * dpi.DpiScaleY - (double)@struct.method_2317()) <= 1.0))
			{
				ProcessManager.smethod_4397(handle, 5u, 0, (@struct.method_2317() << 16) | (@struct.method_2316() & 0xFFFF));
				_window.UpdateLayout();
			}
		}
	}

	internal void SnapHwndToGame((int Left, int Top, int Width, int Height) mc)
	{
		nint handle = new WindowInteropHelper(_window).Handle;
		if (handle != IntPtr.Zero && !ProcessManager.smethod_4291(handle) && ProcessManager.smethod_4306(handle, out var @struct))
		{
			ProcessManager.Struct392 struct2 = new ProcessManager.Struct392
			{
				@int = 0,
				int_0 = 0
			};
			if (ProcessManager.smethod_4307(handle, ref struct2) && (Math.Abs(struct2.@int - mc.Left) > 1 || Math.Abs(struct2.int_0 - mc.Top) > 1 || Math.Abs(@struct.method_2316() - mc.Width) > 1 || Math.Abs(@struct.method_2317() - mc.Height) > 1))
			{
				ProcessManager.smethod_4289(handle, IntPtr.Zero, mc.Left, mc.Top, mc.Width, mc.Height, 20u);
			}
		}
	}

	public void RefreshZOrder()
	{
		if (!_overlayModeEnabled || !_overlayShown || _window == null || !WindowManager.sproperty_12.method_2238())
		{
			return;
		}
		_window.Dispatcher.Invoke(delegate
		{
			nint handle = new WindowInteropHelper(_window).Handle;
			if (handle != IntPtr.Zero)
			{
				_window.Topmost = false;
				_window.Topmost = true;
				ProcessManager.smethod_4289(handle, ProcessManager.nint, 0, 0, 0, 0, 19u);
				nint num = (_blurEnabled ? AboveBackground(handle) : handle);
				if (_blurBackdrop != null && _blurBackdrop.Handle != IntPtr.Zero)
				{
					ProcessManager.smethod_4289(_blurBackdrop.Handle, num, 0, 0, 0, 0, 19u);
				}
				if (_captured != null && _captured.Handle != IntPtr.Zero)
				{
					ProcessManager.smethod_4289(_captured.Handle, num, 0, 0, 0, 0, 19u);
				}
				NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
				foreach (NativeBlurBackdrop nativeBlurBackdrop in panelBackdrops)
				{
					if (nativeBlurBackdrop.Handle != IntPtr.Zero)
					{
						ProcessManager.smethod_4289(nativeBlurBackdrop.Handle, handle, 0, 0, 0, 0, 19u);
					}
				}
				KeepDimBelowBackdrops(handle);
				nint mainWindowHwnd = LowestGuiLayer(handle);
				PlaceBehindMainWindow(HashHelper.smethod_2377(), mainWindowHwnd);
				PlaceBehindMainWindow(Class694.smethod_3320(), mainWindowHwnd);
				PlaceBehindMainWindow(Class549.smethod_2462(), PanelLayerBottom(handle));
				PlaceBehindMainWindow(Class699.smethod_3352(), mainWindowHwnd);
				ProcessManager.smethod_4289(handle, ProcessManager.nint, 0, 0, 0, 0, 19u);
			}
			Class294.smethod_1577();
		});
	}

	internal nint LowestGuiLayer(nint mainWindowHwnd)
	{
		if (_dimBackdrop == null || _dimBackdrop.Handle == IntPtr.Zero || _background != OverlayBackground.Dark)
		{
			CapturedBackdrop captured = _captured;
			if (captured == null || !captured.Visible || !_blurEnabled)
			{
				if (_blurBackdrop == null || _blurBackdrop.Handle == IntPtr.Zero || !_blurEnabled)
				{
					return mainWindowHwnd;
				}
				return _blurBackdrop.Handle;
			}
			return _captured.Handle;
		}
		return _dimBackdrop.Handle;
	}

	internal nint PanelLayerBottom(nint mainWindowHwnd)
	{
		HashSet<nint> hashSet = new HashSet<nint>();
		NativeBlurBackdrop[] panelBackdrops = _panelBackdrops;
		foreach (NativeBlurBackdrop nativeBlurBackdrop in panelBackdrops)
		{
			if (nativeBlurBackdrop.Handle != IntPtr.Zero)
			{
				hashSet.Add(nativeBlurBackdrop.Handle);
			}
		}
		CapturedBackdrop captured = _captured;
		if (captured != null && captured.Visible && !_blurEnabled)
		{
			hashSet.Add(_captured.Handle);
		}
		nint num = mainWindowHwnd;
		for (int j = 0; j < 64; j++)
		{
			if (hashSet.Count <= 0)
			{
				break;
			}
			nint num2 = ProcessManager.smethod_4294(num, 2u);
			if (num2 == IntPtr.Zero || !hashSet.Contains(num2))
			{
				break;
			}
			num = num2;
		}
		return num;
	}

	public void PlaceHudWindow(nint hwnd, bool overBackdrop = false)
	{
		if (hwnd == IntPtr.Zero)
		{
			return;
		}
		nint num = IntPtr.Zero;
		if (_overlayModeEnabled && _overlayShown && _window != null)
		{
			nint handle = new WindowInteropHelper(_window).Handle;
			if (handle != IntPtr.Zero)
			{
				num = (overBackdrop ? PanelLayerBottom(handle) : LowestGuiLayer(handle));
			}
		}
		if (num == IntPtr.Zero)
		{
			num = HudEditor.WindowHandle;
		}
		if (num != IntPtr.Zero)
		{
			ProcessManager.smethod_4289(hwnd, num, 0, 0, 0, 0, 19u);
		}
	}

	internal static void PlaceBehindMainWindow(nint overlayHwnd, nint mainWindowHwnd)
	{
		if (overlayHwnd != IntPtr.Zero && mainWindowHwnd != IntPtr.Zero && (!DirectOverlayEngine.IsRunning || overlayHwnd != DirectOverlayEngine.WindowHandle))
		{
			ProcessManager.smethod_4289(overlayHwnd, mainWindowHwnd, 0, 0, 0, 0, 19u);
		}
	}
}
