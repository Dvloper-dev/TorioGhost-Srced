using System;
using System.Runtime.CompilerServices;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using SharpGen.Runtime;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Direct3D11;
using ns0;
using ns3;

namespace TorioClient.GUI.Overlay.Direct2D;

internal sealed class InGameFrames : IDisposable
{
	private const int WaitGpuMs = 200;

	private readonly int _layer;

	private readonly ID2D1DeviceContext _d2d;

	private readonly ID3D11DeviceContext _context;

	private readonly ID3D11DeviceContext4? _context4;

	private readonly ID3D11Fence? _fence;

	private readonly ID3D11Query? _query;

	private readonly AutoResetEvent _done = new AutoResetEvent(initialState: false);

	private readonly ID3D11Texture2D[] _textures = new ID3D11Texture2D[4];

	private readonly ID2D1Bitmap1[] _bitmaps = new ID2D1Bitmap1[4];

	private readonly nint[] _handles = new nint[4];

	private ulong _frame;

	private int _generation;

	private bool _handlesOpen;

	private bool _shown;

	private int _latest;

	private readonly object _gate;

	public int Width { get; }

	public int Height { get; }

	public InGameFrames(int layer, ID3D11Device device, ID3D11DeviceContext context, ID2D1DeviceContext d2d, int width, int height, object? gate = null)
	{
		_gate = gate ?? new object();
		_layer = layer;
		_d2d = d2d;
		Width = width;
		Height = height;
		_context = context;
		_context4 = context.QueryInterfaceOrNull<ID3D11DeviceContext4>();
		using (ID3D11Device5 iD3D11Device = device.QueryInterfaceOrNull<ID3D11Device5>())
		{
			if (iD3D11Device != null && _context4 != null)
			{
				try
				{
					_fence = iD3D11Device.CreateFence<ID3D11Fence>(0uL);
				}
				catch (SharpGenException)
				{
				}
			}
		}
		if (_fence == null)
		{
			_query = device.CreateQuery(new QueryDescription(QueryType.Event));
		}
		try
		{
			for (int i = 0; i < _textures.Length; i++)
			{
				_textures[i] = device.CreateTexture2D(new Texture2DDescription
				{
					Width = (uint)width,
					Height = (uint)height,
					MipLevels = 1u,
					ArraySize = 1u,
					Format = Format.B8G8R8A8_UNorm,
					SampleDescription = new SampleDescription(1u, 0u),
					Usage = ResourceUsage.Default,
					BindFlags = (BindFlags.ShaderResource | BindFlags.RenderTarget),
					MiscFlags = (ResourceOptionFlags.Shared | ResourceOptionFlags.SharedNTHandle)
				});
				using (IDXGIResource1 iDXGIResource = _textures[i].QueryInterface<IDXGIResource1>())
				{
					_handles[i] = iDXGIResource.CreateSharedHandle(null, Vortice.DXGI.SharedResourceFlags.Read | Vortice.DXGI.SharedResourceFlags.Write, null);
				}
				using IDXGISurface surface = _textures[i].QueryInterface<IDXGISurface>();
				_bitmaps[i] = d2d.CreateBitmapFromDxgiSurface(surface, new BitmapProperties1(new PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96f, 96f, BitmapOptions.Target | BitmapOptions.CannotDraw));
			}
		}
		catch
		{
			Dispose();
			throw;
		}
	}

	public int Begin()
	{
		Class103.Struct41? @struct = Class103.smethod_864();
		if (@struct.HasValue)
		{
			Class103.Struct41 valueOrDefault = @struct.GetValueOrDefault();
			Class103.Struct40 struct2 = valueOrDefault.method_610()[_layer];
			if (_generation == 0 || struct2.method_576() != _generation)
			{
				return Send();
			}
			if (struct2.method_578() == _generation)
			{
				if (_handlesOpen)
				{
					Class103.smethod_866(_layer);
					_handlesOpen = false;
				}
				if (struct2.method_580() != 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 1);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2535());
					defaultInterpolatedStringHandler.AppendFormatted(struct2.method_580(), StringDecryptor.Decode_2533());
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
					InGameOverlay.GiveUp(defaultInterpolatedStringHandler.ToStringAndClear());
					return -1;
				}
			}
			else if (!_handlesOpen)
			{
				return Send();
			}
			for (int i = 0; i < _textures.Length; i++)
			{
				if (i != struct2.method_582() && i != struct2.method_584() && struct2.method_586()[i] <= valueOrDefault.method_606())
				{
					return i;
				}
			}
			return -1;
		}
		return -1;
	}

	private int Send()
	{
		_generation = Class103.smethod_865(_layer, _handles);
		_handlesOpen = _generation != 0;
		return -1;
	}

	public ID2D1Bitmap1 Bitmap(int slot)
	{
		return _bitmaps[slot];
	}

	public bool Show(int slot)
	{
		if (!WaitGpu())
		{
			return false;
		}
		_latest = slot;
		return _shown = Class103.smethod_867(_layer, slot);
	}

	public void Refresh()
	{
		if (_shown)
		{
			Class103.smethod_867(_layer, _latest);
		}
	}

	private bool WaitGpu()
	{
		if (_fence != null)
		{
			_frame++;
			lock (_gate)
			{
				_context4.Signal(_fence, _frame);
				_context.Flush();
			}
			if (_fence.CompletedValue >= _frame)
			{
				return true;
			}
			_fence.SetEventOnCompletion(_frame, _done.SafeWaitHandle.DangerousGetHandle());
			return _done.WaitOne(200);
		}
		lock (_gate)
		{
			_context.End(_query);
			_context.Flush();
		}
		long num = Environment.TickCount64 + 200;
		while (true)
		{
			lock (_gate)
			{
				if (_context.GetData(_query, IntPtr.Zero, 0u, AsyncGetDataFlags.None).Code == 0)
				{
					return true;
				}
			}
			if (Environment.TickCount64 > num)
			{
				break;
			}
			Class941.smethod_4504(0.3);
		}
		return false;
	}

	public void Hide()
	{
		if (_shown)
		{
			_shown = false;
			Class103.smethod_868(_layer);
		}
	}

	public void Dispose()
	{
		Class103.smethod_868(_layer);
		if (_handlesOpen)
		{
			Class103.smethod_866(_layer);
		}
		lock (_gate)
		{
			for (int i = 0; i < _textures.Length; i++)
			{
				_bitmaps[i]?.Dispose();
				if (_handles[i] != IntPtr.Zero)
				{
					Class937.smethod_4365(_handles[i]);
				}
				_textures[i]?.Dispose();
			}
		}
		_fence?.Dispose();
		_query?.Dispose();
		_context4?.Dispose();
		_done.Dispose();
	}
}
