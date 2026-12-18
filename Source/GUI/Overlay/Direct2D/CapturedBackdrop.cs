using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Vortice.DXGI;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.DirectComposition;
using Vortice.Mathematics;
using ns0;
using ns3;

namespace TorioClient.GUI.Overlay.Direct2D;

internal sealed class CapturedBackdrop
{
	public readonly record struct Panel(int X, int Y, int Width, int Height, int Radius)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3781());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append(StringDecryptor.Decode_1109());
			builder.Append(X.ToString());
			builder.Append(StringDecryptor.Decode_1110());
			builder.Append(Y.ToString());
			builder.Append(StringDecryptor.Decode_3782());
			builder.Append(Width.ToString());
			builder.Append(StringDecryptor.Decode_3783());
			builder.Append(Height.ToString());
			builder.Append(StringDecryptor.Decode_3784());
			builder.Append(Radius.ToString());
			return true;
		}
	}

	internal delegate nint WndProc(nint hwnd, uint message, nint w, nint l);

	internal sealed class Gpu : IDisposable
	{
		internal ID3D11Device _device;

		internal ID3D11DeviceContext _context;

		internal IDXGISwapChain1? _chain;

		internal IDCompositionDevice? _composition;

		internal IDCompositionTarget? _target;

		internal IDCompositionVisual? _visual;

		internal ID3D11VertexShader? _vs;

		internal ID3D11PixelShader? _ps;

		internal ID3D11SamplerState? _sampler;

		internal ID3D11BlendState? _blend;

		internal ID3D11RasterizerState? _raster;

		internal ID3D11Buffer? _numbers;

		internal ID3D11Query? _finished;

		internal int _chainWidth;

		internal int _chainHeight;

		internal ID3D11Texture2D?[] _textures = new ID3D11Texture2D[3];

		internal ID3D11ShaderResourceView?[] _views = new ID3D11ShaderResourceView[3];

		internal nint[] _handles = new nint[3];

		internal (int Width, int Height, int Format) _source;

		internal int _generation;

		internal int _reading = -1;

		internal long _readingWritten;

		internal long _before;

		internal bool _paused;

		internal bool _handlesOpen;

		public bool HasFrame => _reading >= 0;

		public Gpu(nint hwnd)
		{
			try
			{
				D3D11.D3D11CreateDevice((IDXGIAdapter?)null, DriverType.Hardware, DeviceCreationFlags.BgraSupport, new FeatureLevel[2]
				{
					FeatureLevel.Level_11_1,
					FeatureLevel.Level_11_0
				}, out _device, out _context).CheckError();
				using IDXGIDevice dxgiDevice = _device.QueryInterface<IDXGIDevice>();
				DComp.DCompositionCreateDevice<IDCompositionDevice>(dxgiDevice, out _composition).CheckError();
				_composition.CreateTargetForHwnd(hwnd, true, out _target).CheckError();
				_composition.CreateVisual(out _visual).CheckError();
				_target.SetRoot(_visual).CheckError();
				_vs = _device.CreateVertexShader(Code(StringDecryptor.Decode_3785(), StringDecryptor.Decode_1635()));
				_ps = _device.CreatePixelShader(Code(StringDecryptor.Decode_3786(), StringDecryptor.Decode_1637()));
				_sampler = _device.CreateSamplerState(new SamplerDescription(Filter.MinMagMipLinear, TextureAddressMode.Clamp, TextureAddressMode.Clamp, TextureAddressMode.Clamp));
				_blend = _device.CreateBlendState(new BlendDescription(Blend.One, Blend.InverseSourceAlpha));
				_raster = _device.CreateRasterizerState(new RasterizerDescription(CullMode.None, FillMode.Solid)
				{
					DepthClipEnable = true,
					ScissorEnable = true
				});
				_numbers = _device.CreateBuffer(new BufferDescription(48u, BindFlags.ConstantBuffer));
				_finished = _device.CreateQuery(new QueryDescription(QueryType.Event));
				static byte[] Code(string entry, string target)
				{
					return ShaderCompiler.Compile(StringDecryptor.Decode_3787(), entry, target, StringDecryptor.Decode_3788());
				}
			}
			catch
			{
				Dispose();
				throw;
			}
		}

		public bool TakeFrame()
		{
			ClientCore.smethod_871(_reading);
			ClientCore.Struct41? @struct = ClientCore.smethod_864();
			if (@struct.HasValue)
			{
				ClientCore.Struct41 valueOrDefault = @struct.GetValueOrDefault();
				if (valueOrDefault.method_596() > 1 && valueOrDefault.method_598() > 1)
				{
					ClientCore.Struct42? struct2 = ClientCore.smethod_872();
					if (struct2.HasValue)
					{
						ClientCore.Struct42 valueOrDefault2 = struct2.GetValueOrDefault();
						(int, int, int) source = _source;
						int num = valueOrDefault.method_596();
						int num2 = valueOrDefault.method_598();
						int num3 = valueOrDefault.method_594();
						if (source.Item1 != num || source.Item2 != num2 || source.Item3 != num3)
						{
							MakeTextures(valueOrDefault.method_596(), valueOrDefault.method_598(), valueOrDefault.method_594());
						}
						if (_generation == 0 || valueOrDefault2.method_614() != _generation || (valueOrDefault2.method_616() != _generation && !_handlesOpen))
						{
							LetGo();
							_before = 0L;
							_paused = false;
							_generation = ClientCore.smethod_873(_handles);
							_handlesOpen = _generation != 0;
							return false;
						}
						if (valueOrDefault2.method_616() != _generation)
						{
							return false;
						}
						if (_handlesOpen)
						{
							ClientCore.smethod_874();
							_handlesOpen = false;
						}
						if (valueOrDefault2.method_618() != 0)
						{
							DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 1);
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2535());
							defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault2.method_618(), StringDecryptor.Decode_2533());
							defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_49());
							throw new InvalidOperationException(defaultInterpolatedStringHandler.ToStringAndClear());
						}
						if (_paused)
						{
							long[] array = valueOrDefault2.method_620();
							foreach (long val in array)
							{
								_before = Math.Max(_before, val);
							}
							_paused = false;
						}
						int num4 = -1;
						for (int i = 0; i < valueOrDefault2.method_620().Length; i++)
						{
							if (valueOrDefault2.method_620()[i] > _before && valueOrDefault2.method_620()[i] <= valueOrDefault.method_606() && (num4 < 0 || valueOrDefault2.method_620()[i] > valueOrDefault2.method_620()[num4]))
							{
								num4 = i;
							}
						}
						if (num4 < 0 || (num4 == _reading && valueOrDefault2.method_620()[num4] == _readingWritten))
						{
							return false;
						}
						WaitGpu();
						ClientCore.smethod_871(num4);
						struct2 = ClientCore.smethod_872();
						if (struct2.HasValue)
						{
							ClientCore.Struct42 valueOrDefault3 = struct2.GetValueOrDefault();
							if (valueOrDefault3.method_614() == _generation && valueOrDefault3.method_620()[num4] == valueOrDefault2.method_620()[num4])
							{
								_reading = num4;
								_readingWritten = valueOrDefault2.method_620()[num4];
								return true;
							}
						}
						_reading = -1;
						return false;
					}
				}
			}
			return false;
		}

		internal void LetGo()
		{
			_reading = -1;
			_readingWritten = 0L;
		}

		public void Pause()
		{
			_paused = true;
			if (_reading >= 0)
			{
				WaitGpu();
				LetGo();
			}
		}

		internal void MakeTextures(int width, int height, int format)
		{
			FreeTextures();
			for (int i = 0; i < _textures.Length; i++)
			{
				_textures[i] = _device.CreateTexture2D(new Texture2DDescription
				{
					Width = (uint)(width >> 1),
					Height = (uint)(height >> 1),
					MipLevels = 1u,
					ArraySize = 1u,
					Format = (Format)format,
					SampleDescription = new SampleDescription(1u, 0u),
					Usage = ResourceUsage.Default,
					BindFlags = (BindFlags.ShaderResource | BindFlags.RenderTarget),
					MiscFlags = (ResourceOptionFlags.Shared | ResourceOptionFlags.SharedNTHandle)
				});
				_views[i] = _device.CreateShaderResourceView(_textures[i]);
				using IDXGIResource1 iDXGIResource = _textures[i].QueryInterface<IDXGIResource1>();
				_handles[i] = iDXGIResource.CreateSharedHandle(null, Vortice.DXGI.SharedResourceFlags.Read | Vortice.DXGI.SharedResourceFlags.Write, null);
			}
			_source = (Width: width, Height: height, Format: format);
		}

		internal void FreeTextures()
		{
			LetGo();
			if (_handlesOpen)
			{
				ClientCore.smethod_874();
				_handlesOpen = false;
			}
			_generation = 0;
			_source = default((int, int, int));
			for (int i = 0; i < _textures.Length; i++)
			{
				_views[i]?.Dispose();
				_views[i] = null;
				_textures[i]?.Dispose();
				_textures[i] = null;
				if (_handles[i] != IntPtr.Zero)
				{
					ProcessManager.smethod_4365(_handles[i]);
				}
				_handles[i] = IntPtr.Zero;
			}
		}

		public unsafe void Draw(int width, int height, int dim, Panel[] panels)
		{
			if (_chain == null || _chainWidth != width || _chainHeight != height)
			{
				MakeChain(width, height);
			}
			using (ID3D11Texture2D resource = _chain.GetBuffer<ID3D11Texture2D>(0u))
			{
				using ID3D11RenderTargetView renderTargetView = _device.CreateRenderTargetView(resource);
				ID3D11DeviceContext context = _context;
				context.ClearRenderTargetView(renderTargetView, new Color4(0f, 0f, 0f, 0f));
				context.OMSetRenderTargets(renderTargetView);
				context.OMSetBlendState(_blend);
				context.RSSetState(_raster);
				context.RSSetViewport(0f, 0f, width, height);
				context.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
				context.VSSetShader(_vs);
				context.PSSetShader(_ps);
				context.PSSetSampler(0u, _sampler);
				context.PSSetConstantBuffer(0u, _numbers);
				context.PSSetShaderResource(0u, _views[_reading]);
				int* ptr = stackalloc int[12];
				for (int i = 0; i < panels.Length; i++)
				{
					Panel panel = panels[i];
					if (panel.Width > 0 && panel.Height > 0)
					{
						ref int reference = ref *ptr;
						ref int reference2 = ref ptr[1];
						ref int reference3 = ref ptr[2];
						int* num = ptr + 3;
						int num2 = width;
						int num3 = height;
						int num4 = width;
						int num5 = height;
						reference = num2;
						reference2 = num3;
						reference3 = num4;
						*num = num5;
						reference3 = ref ptr[4];
						reference2 = ref ptr[5];
						reference = ref ptr[6];
						int* num6 = ptr + 7;
						num5 = panel.X;
						num4 = panel.Y;
						num3 = panel.Width;
						num2 = panel.Height;
						reference3 = num5;
						reference2 = num4;
						reference = num3;
						*num6 = num2;
						reference = ref ptr[8];
						reference2 = ref ptr[9];
						reference3 = ref ptr[10];
						int* num7 = ptr + 11;
						num2 = panel.Radius;
						num3 = dim;
						reference = num2;
						reference2 = num3;
						reference3 = 0;
						*num7 = 0;
						context.UpdateSubresource(_numbers, 0u, null, (nint)ptr, 0u, 0u);
						context.RSSetScissorRect(panel.X, panel.Y, panel.Width, panel.Height);
						context.Draw(3u, 0u);
					}
				}
				context.OMSetRenderTargets((ID3D11RenderTargetView)null, (ID3D11DepthStencilView?)null);
				context.End(_finished);
			}
			_chain.Present(1u, PresentFlags.None).CheckError();
		}

		internal void MakeChain(int width, int height)
		{
			if (_chain != null)
			{
				_chain.ResizeBuffers(2u, (uint)width, (uint)height, Format.B8G8R8A8_UNorm, SwapChainFlags.None).CheckError();
			}
			else
			{
				using IDXGIDevice iDXGIDevice = _device.QueryInterface<IDXGIDevice>();
				using IDXGIAdapter iDXGIAdapter = iDXGIDevice.GetAdapter();
				using IDXGIFactory2 iDXGIFactory = iDXGIAdapter.GetParent<IDXGIFactory2>();
				_chain = iDXGIFactory.CreateSwapChainForComposition(iDXGIDevice, new SwapChainDescription1
				{
					Width = (uint)width,
					Height = (uint)height,
					Format = Format.B8G8R8A8_UNorm,
					SampleDescription = new SampleDescription(1u, 0u),
					BufferUsage = Usage.RenderTargetOutput,
					BufferCount = 2u,
					Scaling = Scaling.Stretch,
					SwapEffect = SwapEffect.FlipSequential,
					AlphaMode = AlphaMode.Premultiplied
				});
				_visual.SetContent(_chain).CheckError();
				_composition.Commit().CheckError();
			}
			_chainWidth = width;
			_chainHeight = height;
		}

		internal void WaitGpu()
		{
			if (_reading >= 0)
			{
				long num = Environment.TickCount64 + 100;
				while (_context.GetData(_finished, IntPtr.Zero, 0u, AsyncGetDataFlags.None).Code != 0 && Environment.TickCount64 <= num)
				{
					Class941.smethod_4504(0.3);
				}
			}
		}

		public void Dispose()
		{
			if (_generation != 0)
			{
				ClientCore.smethod_873(null);
			}
			FreeTextures();
			_finished?.Dispose();
			_numbers?.Dispose();
			_raster?.Dispose();
			_blend?.Dispose();
			_sampler?.Dispose();
			_ps?.Dispose();
			_vs?.Dispose();
			_visual?.Dispose();
			_target?.Dispose();
			_composition?.Dispose();
			_chain?.Dispose();
			_context?.Dispose();
			_device?.Dispose();
		}
	}

	internal const string ClassName = "TorioCapturedBackdrop";

	internal const int WaitMs = 400;

	internal const int IdleFreeMs = 20000;

	internal static WndProc? _wndProc;

	internal static bool _registered;

	internal object _lock = new object();

	internal AutoResetEvent _changed = new AutoResetEvent(initialState: false);

	internal Thread _thread;

	internal nint _hwnd;

	internal (int Left, int Top, int Width, int Height) _placed;

	internal bool _hidden = true;

	internal bool _wanted;

	internal bool _ready;

	internal bool _stop;

	internal long _wantedAt;

	internal int _width;

	internal int _height;

	internal int _dim;

	internal Panel[] _panels = Array.Empty<Panel>();

	internal int _version;

	public volatile bool Failed;

	public nint Handle => _hwnd;

	public bool Visible => !_hidden;

	public CapturedBackdrop(bool streamProtect)
	{
		if (!_registered)
		{
			_wndProc = ProcessManager.smethod_4322;
			ProcessManager.Struct397 @struct = new ProcessManager.Struct397
			{
				nint = Marshal.GetFunctionPointerForDelegate(_wndProc),
				nint_0 = ProcessManager.smethod_4351(null),
				CardId = StringDecryptor.Decode_2501()
			};
			ProcessManager.smethod_4320(ref @struct);
			_registered = true;
		}
		_hwnd = ProcessManager.smethod_4321(136839328u, StringDecryptor.Decode_2501(), StringDecryptor.Decode_0(), 2147483648u, 0, 0, 100, 100, IntPtr.Zero, IntPtr.Zero, ProcessManager.smethod_4351(null), IntPtr.Zero);
		ProcessManager.smethod_4318(_hwnd, 0u, byte.MaxValue, 2u);
		if (streamProtect)
		{
			ProcessManager.smethod_4288(_hwnd, 17u);
		}
		_thread = new Thread(Run)
		{
			IsBackground = true,
			Name = StringDecryptor.Decode_2502()
		};
		_thread.Start();
	}

	public bool Show(nint above, (int Left, int Top, int Width, int Height) game, int dim, List<Panel> panels)
	{
		if (Failed || _hwnd == IntPtr.Zero)
		{
			return false;
		}
		bool ready;
		bool flag;
		lock (_lock)
		{
			long tickCount = Environment.TickCount64;
			if (!_wanted)
			{
				_wanted = true;
				_wantedAt = tickCount;
				_ready = false;
				_version++;
				_changed.Set();
			}
			if (_width != game.Width || _height != game.Height || _dim != dim || !_panels.AsSpan().SequenceEqual(CollectionsMarshal.AsSpan(panels)))
			{
				int item = game.Width;
				int item2 = game.Height;
				_width = item;
				_height = item2;
				_dim = dim;
				_panels = panels.ToArray();
				_version++;
				_changed.Set();
			}
			ready = _ready;
			flag = tickCount - _wantedAt < 400;
		}
		(int, int, int, int) placed = _placed;
		(int, int, int, int) tuple = game;
		if (placed.Item1 != tuple.Item1 || placed.Item2 != tuple.Item2 || placed.Item3 != tuple.Item3 || placed.Item4 != tuple.Item4)
		{
			_placed = game;
			ProcessManager.smethod_4289(_hwnd, above, game.Left, game.Top, game.Width, game.Height, 16u);
		}
		if (ready && _hidden)
		{
			ProcessManager.smethod_4289(_hwnd, above, 0, 0, 0, 0, 19u);
			ProcessManager.smethod_4290(_hwnd, 4);
			_hidden = false;
		}
		return ready || flag;
	}

	public void Hide()
	{
		lock (_lock)
		{
			_wanted = (_ready = false);
		}
		if (!_hidden)
		{
			_hidden = true;
			ProcessManager.smethod_4290(_hwnd, 0);
		}
	}

	public void Destroy()
	{
		Hide();
		lock (_lock)
		{
			_stop = true;
		}
		_changed.Set();
		_thread.Join(1000);
		if (_hwnd != IntPtr.Zero)
		{
			ProcessManager.smethod_4315(_hwnd);
		}
		_hwnd = IntPtr.Zero;
	}

	internal void Run()
	{
		Gpu gpu = null;
		try
		{
			int num = -1;
			long num2 = 0L;
			while (true)
			{
				Panel[] panels;
				int num3;
				int dim2;
				int num4;
				int num5;
				bool flag;
				lock (_lock)
				{
					if (_stop)
					{
						break;
					}
					bool wanted = _wanted;
					int width = _width;
					int height = _height;
					int dim = _dim;
					int version = _version;
					panels = _panels;
					num3 = version;
					dim2 = dim;
					num4 = height;
					num5 = width;
					flag = wanted;
				}
				long tickCount = Environment.TickCount64;
				if (!flag)
				{
					gpu?.Pause();
					if (gpu != null && tickCount - num2 > 20000)
					{
						gpu.Dispose();
						gpu = null;
					}
					_changed.WaitOne((gpu != null) ? 1000 : (-1));
					continue;
				}
				num2 = tickCount;
				if (num5 < 100 || num4 < 100 || !InGameOverlay.UseExport())
				{
					_changed.WaitOne(15);
					continue;
				}
				if (gpu == null)
				{
					gpu = new Gpu(_hwnd);
				}
				bool flag2 = gpu.TakeFrame();
				if (gpu.HasFrame && (flag2 || num3 != num))
				{
					gpu.Draw(num5, num4, dim2, panels);
					num = num3;
					lock (_lock)
					{
						if (_wanted)
						{
							_ready = true;
						}
					}
				}
				else
				{
					Class941.smethod_4504(2.0);
				}
			}
		}
		catch (Exception)
		{
			Failed = true;
		}
		finally
		{
			try
			{
				gpu?.Dispose();
			}
			catch (Exception ex2)
			{
				MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_2503(), 175, StringDecryptor.Decode_2504());
			}
		}
	}
}
