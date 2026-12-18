using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using SharpGen.Runtime;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DirectComposition;
using Vortice.DirectWrite;
using Vortice.Mathematics;
using ns3;

namespace TorioClient.GUI.Overlay.Direct2D;

internal sealed class DirectOverlayHost
{
	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	internal delegate nint WndProcDelegate(nint hWnd, uint msg, nint wParam, nint lParam);

	internal string WindowClassName;

	internal string _threadName;

	internal string _windowTitle;

	internal Func<bool> _shouldRender;

	internal bool _alwaysOnTop;

	internal Func<bool>? _keepAlive;

	internal long _stopWhenIdleMs;

	internal int _inGameLayer;

	internal const int HTTRANSPARENT = -1;

	internal const uint WM_CLOSE = 16u;

	internal const uint WM_DESTROY = 2u;

	internal const uint WM_QUIT = 18u;

	internal const uint WM_PAINT = 15u;

	internal const uint WM_ERASEBKGND = 20u;

	internal const uint WM_NCHITTEST = 132u;

	internal const uint PM_REMOVE = 1u;

	internal nint _hwnd;

	internal WndProcDelegate? _wndProcDelegate;

	internal ID3D11Device? _d3dDevice;

	internal ID3D11DeviceContext? _d3dContext;

	internal IDXGISwapChain1? _swapChain;

	internal IDCompositionDevice? _dcompDevice;

	internal IDCompositionTarget? _dcompTarget;

	internal IDCompositionVisual? _dcompVisual;

	internal ID2D1Factory1? _d2dFactory;

	internal ID2D1Device? _d2dDevice;

	internal ID2D1DeviceContext? _d2dContext;

	internal ID2D1Bitmap1? _targetBitmap;

	internal InGameFrames? _inGame;

	internal GameFrameWait _gameFrames = new GameFrameWait();

	internal GpuTrimmer _trimmer = new GpuTrimmer();

	internal bool _swapChainSmall;

	internal const int SmallSize = 16;

	internal IDWriteFactory? _dwriteFactory;

	internal DirectRenderContext? _renderContext;

	internal Thread? _renderThread;

	internal volatile bool _running;

	internal bool _startPending;

	internal object _initLock = new object();

	internal int _currentWidth = 800;

	internal int _currentHeight = 600;

	internal int _currentLeft;

	internal int _currentTop;

	internal int _lastTopmostCheckTick;

	internal int _lastDpiCheckTick;

	internal Matrix3x2 _dpiScale = Matrix3x2.Identity;

	internal bool _streamProtectEnabled;

	internal bool _isWindowVisible = true;

	internal const uint SWP_NOACTIVATE = 16u;

	internal const uint SWP_NOMOVE = 2u;

	internal const uint SWP_NOSIZE = 1u;

	public Action<DirectRenderContext>? RenderFrame;

	internal long _lastRecoveryTick;

	public nint WindowHandle => _hwnd;

	public bool IsRunning => _running;

	public DirectOverlayHost(string windowClassName, string threadName, string windowTitle, Func<bool> shouldRender, bool alwaysOnTop = false, Func<bool>? keepAlive = null, long stopWhenIdleMs = 0L, int inGameLayer = -1)
	{
		_inGameLayer = inGameLayer;
		_alwaysOnTop = alwaysOnTop;
		_keepAlive = keepAlive;
		_stopWhenIdleMs = stopWhenIdleMs;
		WindowClassName = windowClassName;
		_threadName = threadName;
		_windowTitle = windowTitle;
		_shouldRender = shouldRender;
	}

	public void Start()
	{
		lock (_initLock)
		{
			if (!_running)
			{
				if (_renderThread != null)
				{
					_startPending = true;
				}
				else
				{
					SpawnRenderThread();
				}
			}
		}
	}

	internal void SpawnRenderThread()
	{
		_running = true;
		_isWindowVisible = true;
		_renderThread = new Thread(RenderLoop)
		{
			Name = _threadName,
			IsBackground = true,
			Priority = ThreadPriority.AboveNormal
		};
		_renderThread.Start();
	}

	public void Stop()
	{
		Thread renderThread;
		lock (_initLock)
		{
			_startPending = false;
			if (!_running)
			{
				return;
			}
			_running = false;
			if (_hwnd != IntPtr.Zero)
			{
				ProcessManager.smethod_4338(_hwnd, 16u, 0, 0);
			}
			renderThread = _renderThread;
		}
		if (renderThread != null && renderThread.IsAlive && Thread.CurrentThread != renderThread)
		{
			renderThread.Join(500);
		}
	}

	public void Restart()
	{
		try
		{
			Stop();
		}
		catch (Exception)
		{
		}
		try
		{
			Start();
		}
		catch (Exception)
		{
		}
	}

	public void SetStreamProtect(bool enable)
	{
		if (_streamProtectEnabled != enable)
		{
			_streamProtectEnabled = enable;
			if (_running)
			{
				Restart();
			}
		}
	}

	internal void RenderLoop()
	{
		try
		{
			CreateOverlayWindow();
			InitDirectX();
			long frequency = Stopwatch.Frequency;
			long num = frequency / 144;
			long timestamp = Stopwatch.GetTimestamp();
			long idleSince = 0L;
			while (_running)
			{
				ProcessManager.Struct396 @struct;
				while (ProcessManager.smethod_4337(out @struct, _hwnd, 0u, 0u, 1u))
				{
					if (@struct.@uint == 18 || @struct.@uint == 16)
					{
						_running = false;
						break;
					}
					ProcessManager.smethod_4335(ref @struct);
					ProcessManager.smethod_4336(ref @struct);
				}
				if (!_running)
				{
					break;
				}
				if (!ShouldRenderOverlay())
				{
					if (_isWindowVisible && _hwnd != IntPtr.Zero)
					{
						ProcessManager.smethod_4290(_hwnd, 0);
						_isWindowVisible = false;
					}
					_inGame?.Hide();
					_trimmer.Tick(_d3dDevice);
					if (_keepAlive == null || _stopWhenIdleMs <= 0 || !StopIfIdle(ref idleSince))
					{
						Thread.Sleep(50);
						timestamp = Stopwatch.GetTimestamp();
						continue;
					}
					break;
				}
				idleSince = 0L;
				bool flag = _inGameLayer >= 0 && InGameOverlay.Use(_inGameLayer);
				if (flag && _isWindowVisible && _hwnd != IntPtr.Zero)
				{
					ProcessManager.smethod_4290(_hwnd, 0);
					_isWindowVisible = false;
				}
				if (!flag && _inGame != null)
				{
					_inGame.Dispose();
					_inGame = null;
				}
				if (flag != _swapChainSmall && _swapChain != null)
				{
					ResizeBuffers(flag ? 16 : _currentWidth, flag ? 16 : _currentHeight, flag);
				}
				if (!flag && !_isWindowVisible && _hwnd != IntPtr.Zero)
				{
					ProcessManager.smethod_4290(_hwnd, 4);
					_isWindowVisible = true;
				}
				try
				{
					Class919.smethod_4233();
					long num2 = Class919.smethod_4231();
					SyncWindowWithMinecraft();
					Class919.smethod_4234(StringDecryptor.Decode_2519(), num2);
					if ((_d2dContext == null || _swapChain == null || _renderContext == null) && !TryRecoverDirectX())
					{
						Thread.Sleep(200);
						continue;
					}
					if (_d2dContext != null && _swapChain != null && _renderContext != null)
					{
						int tickCount = Environment.TickCount;
						if (tickCount - _lastDpiCheckTick > 500 || _lastDpiCheckTick == 0)
						{
							_lastDpiCheckTick = tickCount;
							(uint, uint) tuple = WindowManager.sproperty_12.method_2252();
							_dpiScale = Matrix3x2.CreateScale((float)((double)tuple.Item1 / 96.0), (float)((double)tuple.Item2 / 96.0));
						}
						int slot = -1;
						if (flag && (slot = BeginInGame()) < 0)
						{
							Thread.Sleep(2);
							continue;
						}
						_d2dContext.Target = (flag ? _inGame.Bitmap(slot) : _targetBitmap);
						_d2dContext.Transform = _dpiScale;
						_d2dContext.BeginDraw();
						_d2dContext.Clear(new Color4(0f, 0f, 0f, 0f));
						try
						{
							_renderContext.BeginFrame();
							RenderFrame?.Invoke(_renderContext);
						}
						catch (Exception)
						{
						}
						num2 = Class919.smethod_4231();
						Result result = _d2dContext.EndDraw();
						Class919.smethod_4234(StringDecryptor.Decode_2520(), num2);
						if (result.Failure)
						{
							TryRecoverDirectX();
							continue;
						}
						num2 = Class919.smethod_4231();
						if (flag)
						{
							_inGame.Show(slot);
						}
						Result result2 = (flag ? Result.Ok : _swapChain.Present(1u, PresentFlags.None));
						Class919.smethod_4235(num2);
						if (result2.Failure)
						{
							TryRecoverDirectX();
							continue;
						}
					}
					Class919.smethod_4236(_threadName);
					_trimmer.Tick(_d3dDevice);
				}
				catch (Exception)
				{
					TryRecoverDirectX();
					Thread.Sleep(100);
					continue;
				}
				if (flag && _inGameLayer == 0)
				{
					_gameFrames.Wait(timestamp);
				}
				else
				{
					long num3 = num - (Stopwatch.GetTimestamp() - timestamp);
					if (num3 > frequency / 2000)
					{
						Class941.smethod_4504((double)num3 * 1000.0 / (double)frequency);
					}
				}
				timestamp = Stopwatch.GetTimestamp();
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			_running = false;
			Class941.smethod_4508();
			try
			{
				CleanupDirectX();
				DestroyOverlayWindow();
			}
			catch (Exception)
			{
			}
			lock (_initLock)
			{
				_renderThread = null;
				if (_startPending)
				{
					_startPending = false;
					SpawnRenderThread();
				}
			}
		}
	}

	internal int BeginInGame()
	{
		if (_inGame != null && (_inGame.Width != _currentWidth || _inGame.Height != _currentHeight))
		{
			_inGame.Dispose();
			_inGame = null;
		}
		try
		{
			if (_inGame == null)
			{
				_inGame = new InGameFrames(_inGameLayer, _d3dDevice, _d3dContext, _d2dContext, _currentWidth, _currentHeight);
			}
		}
		catch (Exception ex)
		{
			InGameOverlay.GiveUp(ex.Message);
			return -1;
		}
		return _inGame.Begin();
	}

	internal bool TryRecoverDirectX()
	{
		long timestamp = Stopwatch.GetTimestamp();
		if (timestamp - _lastRecoveryTick < Stopwatch.Frequency)
		{
			return false;
		}
		_lastRecoveryTick = timestamp;
		try
		{
			CleanupDirectX();
			if (_hwnd == IntPtr.Zero || !ProcessManager.smethod_4305(_hwnd))
			{
				CreateOverlayWindow();
			}
			InitDirectX();
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal bool ShouldRenderOverlay()
	{
		return _shouldRender();
	}

	internal bool StopIfIdle(ref long idleSince)
	{
		if (_keepAlive())
		{
			idleSince = 0L;
			return false;
		}
		long tickCount = Environment.TickCount64;
		if (idleSince == 0L)
		{
			idleSince = tickCount;
			return false;
		}
		if (tickCount - idleSince < _stopWhenIdleMs)
		{
			return false;
		}
		lock (_initLock)
		{
			if (_keepAlive())
			{
				idleSince = 0L;
				return false;
			}
			_running = false;
		}
		return true;
	}

	internal nint GetZOrderInsertAfter()
	{
		if (_alwaysOnTop)
		{
			return ProcessManager.nint;
		}
		nint num = OverlayZOrder.FindLowestVisibleHud(_hwnd);
		if (num == IntPtr.Zero)
		{
			return ProcessManager.nint;
		}
		return num;
	}

	internal void SyncWindowWithMinecraft()
	{
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue)
		{
			return;
		}
		int item = tuple.Value.Item1;
		int item2 = tuple.Value.Item2;
		int num = Math.Max(100, tuple.Value.Item3);
		int num2 = Math.Max(100, tuple.Value.Item4);
		bool flag = num != _currentWidth || num2 != _currentHeight;
		bool flag2 = item != _currentLeft || item2 != _currentTop;
		if (flag || flag2)
		{
			_currentLeft = item;
			_currentTop = item2;
			_currentWidth = default!;
			_currentHeight = num2;
			ProcessManager.smethod_4289(_hwnd, GetZOrderInsertAfter(), item, item2, num, num2, 16u);
			if (flag && _swapChain != null && !_swapChainSmall)
			{
				ResizeBuffers(num, num2, small: false);
			}
		}
		else
		{
			int tickCount = Environment.TickCount;
			if (tickCount - _lastTopmostCheckTick > 500)
			{
				_lastTopmostCheckTick = tickCount;
				ProcessManager.smethod_4289(_hwnd, GetZOrderInsertAfter(), 0, 0, 0, 0, 19u);
			}
		}
	}

	internal void CreateOverlayWindow()
	{
		_wndProcDelegate = OverlayWndProc;
		ProcessManager.Struct397 @struct = new ProcessManager.Struct397
		{
			@uint = 0u,
			nint = Marshal.GetFunctionPointerForDelegate(_wndProcDelegate),
			@int = 0,
			int_0 = 0,
			nint_0 = ProcessManager.smethod_4351(null),
			nint_1 = IntPtr.Zero,
			nint_2 = IntPtr.Zero,
			nint_3 = IntPtr.Zero,
			@string = null,
			CardId = WindowClassName
		};
		ProcessManager.smethod_4320(ref @struct);
		uint num = 136839336u;
		uint num2 = 2147483648u;
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (tuple.HasValue)
		{
			_currentLeft = tuple.Value.Item1;
			_currentTop = tuple.Value.Item2;
			_currentWidth = Math.Max(100, tuple.Value.Item3);
			_currentHeight = Math.Max(100, tuple.Value.Item4);
		}
		_hwnd = ProcessManager.smethod_4321(num, WindowClassName, _windowTitle, num2, _currentLeft, _currentTop, _currentWidth, _currentHeight, IntPtr.Zero, IntPtr.Zero, ProcessManager.smethod_4351(null), IntPtr.Zero);
		ProcessManager.smethod_4318(_hwnd, 0u, byte.MaxValue, 2u);
		if (_streamProtectEnabled)
		{
			ProcessManager.smethod_4288(_hwnd, 17u);
		}
	}

	internal void DestroyOverlayWindow()
	{
		if (_hwnd != IntPtr.Zero)
		{
			ProcessManager.smethod_4315(_hwnd);
			_hwnd = IntPtr.Zero;
		}
		ProcessManager.smethod_4340(WindowClassName, ProcessManager.smethod_4351(null));
	}

	internal nint OverlayWndProc(nint hWnd, uint msg, nint wParam, nint lParam)
	{
		switch (msg)
		{
		case 132u:
			return -1;
		case 20u:
			return 1;
		case 15u:
			ProcessManager.smethod_4339(hWnd, IntPtr.Zero);
			return 0;
		case 2u:
			_running = false;
			return 0;
		default:
			return ProcessManager.smethod_4322(hWnd, msg, wParam, lParam);
		}
	}

	internal void InitDirectX()
	{
		_swapChainSmall = false;
		DeviceCreationFlags flags = DeviceCreationFlags.BgraSupport;
		D3D11.D3D11CreateDevice((IDXGIAdapter?)null, DriverType.Hardware, flags, new Vortice.Direct3D.FeatureLevel[2]
		{
			Vortice.Direct3D.FeatureLevel.Level_11_1,
			Vortice.Direct3D.FeatureLevel.Level_11_0
		}, out _d3dDevice, out _d3dContext).CheckError();
		using IDXGIDevice iDXGIDevice = _d3dDevice.QueryInterface<IDXGIDevice>();
		using IDXGIAdapter iDXGIAdapter = iDXGIDevice.GetAdapter();
		using IDXGIFactory2 iDXGIFactory = iDXGIAdapter.GetParent<IDXGIFactory2>();
		SwapChainDescription1 desc = new SwapChainDescription1
		{
			Width = (uint)_currentWidth,
			Height = (uint)_currentHeight,
			Format = Format.B8G8R8A8_UNorm,
			Stereo = false,
			SampleDescription = new SampleDescription(1u, 0u),
			BufferUsage = Usage.RenderTargetOutput,
			BufferCount = 2u,
			Scaling = Scaling.Stretch,
			SwapEffect = SwapEffect.FlipSequential,
			AlphaMode = Vortice.DXGI.AlphaMode.Premultiplied,
			Flags = SwapChainFlags.None
		};
		_swapChain = iDXGIFactory.CreateSwapChainForComposition(iDXGIDevice, desc);
		DComp.DCompositionCreateDevice<IDCompositionDevice>(iDXGIDevice, out _dcompDevice).CheckError();
		_dcompDevice.CreateTargetForHwnd(_hwnd, true, out _dcompTarget).CheckError();
		_dcompDevice.CreateVisual(out _dcompVisual).CheckError();
		_dcompVisual.SetContent(_swapChain).CheckError();
		_dcompTarget.SetRoot(_dcompVisual).CheckError();
		_dcompDevice.Commit().CheckError();
		D2D1.D2D1CreateFactory<ID2D1Factory1>(Vortice.Direct2D1.FactoryType.SingleThreaded, out _d2dFactory).CheckError();
		_d2dDevice = _d2dFactory.CreateDevice(iDXGIDevice);
		_d2dContext = _d2dDevice.CreateDeviceContext(DeviceContextOptions.None);
		DWrite.DWriteCreateFactory<IDWriteFactory>(Vortice.DirectWrite.FactoryType.Shared, out _dwriteFactory).CheckError();
		CreateTargetBitmap();
		_renderContext = new DirectRenderContext(_d2dContext, _dwriteFactory, _d2dFactory)
		{
			D3DDevice = _d3dDevice
		};
		ProcessManager.smethod_4290(_hwnd, 4);
	}

	internal void CreateTargetBitmap()
	{
		_targetBitmap?.Dispose();
		_targetBitmap = null;
		if (_swapChain == null || _d2dContext == null)
		{
			return;
		}
		using IDXGISurface surface = _swapChain.GetBuffer<IDXGISurface>(0u);
		BitmapProperties1 value = new BitmapProperties1(new PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96f, 96f, BitmapOptions.Target | BitmapOptions.CannotDraw);
		_targetBitmap = _d2dContext.CreateBitmapFromDxgiSurface(surface, value);
		_d2dContext.Target = _targetBitmap;
	}

	internal void ResizeBuffers(int width, int height, bool small)
	{
		if (_swapChain == null || _d2dContext == null)
		{
			return;
		}
		try
		{
			_d2dContext.Target = null;
			_targetBitmap?.Dispose();
			_targetBitmap = null;
			_swapChain.ResizeBuffers(2u, (uint)width, (uint)height, Format.B8G8R8A8_UNorm, SwapChainFlags.None);
			_swapChainSmall = small;
			GpuTrimmer.Released();
			CreateTargetBitmap();
			_dcompVisual?.SetContent(_swapChain);
			_dcompDevice?.Commit();
		}
		catch (Exception)
		{
			TryRecoverDirectX();
		}
	}

	internal void CleanupDirectX()
	{
		_renderContext?.Dispose();
		_renderContext = null;
		if (_d2dContext != null)
		{
			_d2dContext.Target = null;
		}
		_inGame?.Dispose();
		_inGame = null;
		_targetBitmap?.Dispose();
		_targetBitmap = null;
		_dwriteFactory?.Dispose();
		_dwriteFactory = null;
		_d2dContext?.Dispose();
		_d2dContext = null;
		_d2dDevice?.Dispose();
		_d2dDevice = null;
		_d2dFactory?.Dispose();
		_d2dFactory = null;
		_dcompVisual?.Dispose();
		_dcompVisual = null;
		_dcompTarget?.Dispose();
		_dcompTarget = null;
		_dcompDevice?.Dispose();
		_dcompDevice = null;
		_swapChain?.Dispose();
		_swapChain = null;
		_d3dContext?.Dispose();
		_d3dContext = null;
		_d3dDevice?.Dispose();
		_d3dDevice = null;
	}
}
