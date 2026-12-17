using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.Mathematics;

namespace TorioClient.GUI.Overlay.Direct2D;

internal static class OverlayGpu
{
	public struct Camera
	{
		public Vector3 Origin;

		public Vector3 AxisX;

		public Vector3 AxisY;

		public Vector3 AxisZ;

		public float HalfW;

		public float HalfH;

		public float ScaleX;

		public float ScaleY;

		public static Camera FromView(Func<double, double, double, (double X, double Y, double Z)> toView, float halfW, float halfH, float scaleX, float scaleY)
		{
			Vector3 vector = V(toView(0.0, 0.0, 0.0));
			return new Camera
			{
				Origin = vector,
				AxisX = V(toView(1.0, 0.0, 0.0)) - vector,
				AxisY = V(toView(0.0, 1.0, 0.0)) - vector,
				AxisZ = V(toView(0.0, 0.0, 1.0)) - vector,
				HalfW = halfW,
				HalfH = halfH,
				ScaleX = scaleX,
				ScaleY = scaleY
			};
			static Vector3 V((double X, double Y, double Z) v)
			{
				return new Vector3((float)v.X, (float)v.Y, (float)v.Z);
			}
		}

		public static Camera FromBasis(Vector3 left, Vector3 up, Vector3 fwd, float halfW, float halfH, float scaleX, float scaleY)
		{
			return new Camera
			{
				Origin = Vector3.Zero,
				AxisX = new Vector3(left.X, up.X, fwd.X),
				AxisY = new Vector3(left.Y, up.Y, fwd.Y),
				AxisZ = new Vector3(left.Z, up.Z, fwd.Z),
				HalfW = halfW,
				HalfH = halfH,
				ScaleX = scaleX,
				ScaleY = scaleY
			};
		}
	}

	public struct Line
	{
		public Vector3 A;

		public Vector3 B;

		public Vector4 Color;

		public float Width;

		public float Glow;

		public Line(Vector3 a, Vector3 b, Vector4 color, float width, float glow = 0f)
		{
			A = a;
			B = b;
			Color = color;
			Width = width;
			Glow = glow;
		}
	}

	internal struct FillVertex
	{
		public Vector3 Pos;

		public Vector4 Color;
	}

	public sealed class Batch
	{
		public Camera Cam;

		public readonly List<Line> Lines = new List<Line>(1024);

		private readonly List<FillVertex> _fill = new List<FillVertex>(1024);

		private readonly List<FillVertex> _sil = new List<FillVertex>(1024);

		public Vector4 SilColor;

		public float SilFill;

		public float SilWidth;

		public float SilGlow;

		public int SilStyle;

		public float SilTime;

		public float GlowGain = 1f;

		internal List<FillVertex> Fill => _fill;

		internal List<FillVertex> Sil => _sil;

		public bool IsEmpty
		{
			get
			{
				if (Lines.Count == 0 && _fill.Count == 0)
				{
					return _sil.Count == 0;
				}
				return false;
			}
		}

		public void Clear()
		{
			Lines.Clear();
			_fill.Clear();
			_sil.Clear();
		}

		public void AddQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector4 color)
		{
			Quad(p: new Vector4(color.X * color.W, color.Y * color.W, color.Z * color.W, color.W), list: _fill, a: a, b: b, c: c, d: d);
		}

		public void AddSilhouetteQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
		{
			Quad(_sil, a, b, c, d, Vector4.One);
		}

		public void AddSilhouetteQuad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector4 ma, Vector4 mb, Vector4 mc, Vector4 md)
		{
			_sil.Add(new FillVertex
			{
				Pos = a,
				Color = ma
			});
			_sil.Add(new FillVertex
			{
				Pos = b,
				Color = mb
			});
			_sil.Add(new FillVertex
			{
				Pos = c,
				Color = mc
			});
			_sil.Add(new FillVertex
			{
				Pos = a,
				Color = ma
			});
			_sil.Add(new FillVertex
			{
				Pos = c,
				Color = mc
			});
			_sil.Add(new FillVertex
			{
				Pos = d,
				Color = md
			});
		}

		private static void Quad(List<FillVertex> list, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector4 p)
		{
			list.Add(new FillVertex
			{
				Pos = a,
				Color = p
			});
			list.Add(new FillVertex
			{
				Pos = b,
				Color = p
			});
			list.Add(new FillVertex
			{
				Pos = c,
				Color = p
			});
			list.Add(new FillVertex
			{
				Pos = a,
				Color = p
			});
			list.Add(new FillVertex
			{
				Pos = c,
				Color = p
			});
			list.Add(new FillVertex
			{
				Pos = d,
				Color = p
			});
		}
	}

	private struct FrameConstants
	{
		public Vector4 O;

		public Vector4 Ex;

		public Vector4 Ey;

		public Vector4 Ez;

		public Vector4 Proj;

		public Vector4 Misc;

		public Vector4 Target;

		public Vector4 SilColor;

		public Vector4 SilParams;

		public Vector4 Style;
	}

	private sealed class Renderer : IDisposable
	{
		public readonly ID3D11Device Device;

		public readonly ID2D1DeviceContext D2D;

		private readonly ID3D11DeviceContext1 _ctx;

		private readonly ID3DDeviceContextState _state;

		private readonly ID3D11VertexShader _fillVs;

		private readonly ID3D11VertexShader _lineVs;

		private readonly ID3D11VertexShader _quadVs;

		private readonly ID3D11PixelShader _fillPs;

		private readonly ID3D11PixelShader _linePs;

		private readonly ID3D11PixelShader _maskPs;

		private readonly ID3D11PixelShader _maskStylePs;

		private readonly ID3D11PixelShader _distXPs;

		private readonly ID3D11PixelShader _silPs;

		private readonly ID3D11InputLayout _fillLayout;

		private readonly ID3D11InputLayout _lineLayout;

		private readonly ID3D11BlendState _blend;

		private readonly ID3D11BlendState _blendNone;

		private readonly ID3D11BlendState _blendMax;

		private readonly ID3D11RasterizerState _raster;

		private readonly ID3D11DepthStencilState _noDepth;

		private readonly ID3D11Buffer _cb;

		private ID3D11Buffer? _fillVb;

		private ID3D11Buffer? _lineVb;

		private ID3D11Buffer? _silVb;

		private int _fillCap;

		private int _lineCap;

		private int _silCap;

		private FillVertex[] _fillArr = new FillVertex[1024];

		private FillVertex[] _silArr = new FillVertex[1024];

		private Line[] _lineArr = new Line[1024];

		private int _w;

		private int _h;

		private ID3D11Texture2D? _tex;

		private ID3D11RenderTargetView? _rtv;

		private ID2D1Bitmap1? _bitmap;

		private ID3D11Texture2D? _maskTex;

		private ID3D11Texture2D? _distTex;

		private ID3D11RenderTargetView? _maskRtv;

		private ID3D11RenderTargetView? _distRtv;

		private ID3D11ShaderResourceView? _maskSrv;

		private ID3D11ShaderResourceView? _distSrv;

		private ID3D11Texture2D? _modelTex;

		private long _modelUsed;

		private const long ModelIdleMs = 10000L;

		private ID3D11RenderTargetView? _modelRtv;

		private ID3D11ShaderResourceView? _modelSrv;

		public Renderer(ID3D11Device device, ID2D1DeviceContext d2d)
		{
			Device = device;
			D2D = d2d;
			_ctx = device.ImmediateContext.QueryInterface<ID3D11DeviceContext1>();
			using (ID3D11Device1 iD3D11Device = device.QueryInterface<ID3D11Device1>())
			{
				_state = iD3D11Device.CreateDeviceContextState<ID3D11Device1>(CreateDeviceContextStateFlags.None, new Vortice.Direct3D.FeatureLevel[1] { device.FeatureLevel }, out var _);
			}
			byte[] shaderBytecode = Cs(StringDecryptor.Decode_2546(), StringDecryptor.Decode_1635());
			byte[] shaderBytecode2 = Cs(StringDecryptor.Decode_2547(), StringDecryptor.Decode_1635());
			_fillVs = device.CreateVertexShader(shaderBytecode);
			_lineVs = device.CreateVertexShader(shaderBytecode2);
			_quadVs = device.CreateVertexShader(Cs(StringDecryptor.Decode_2548(), StringDecryptor.Decode_1635()));
			_fillPs = device.CreatePixelShader(Cs(StringDecryptor.Decode_2549(), StringDecryptor.Decode_1637()));
			_linePs = device.CreatePixelShader(Cs(StringDecryptor.Decode_2550(), StringDecryptor.Decode_1637()));
			_maskPs = device.CreatePixelShader(Cs(StringDecryptor.Decode_2551(), StringDecryptor.Decode_1637()));
			_maskStylePs = device.CreatePixelShader(Cs(StringDecryptor.Decode_2552(), StringDecryptor.Decode_1637()));
			_distXPs = device.CreatePixelShader(Cs(StringDecryptor.Decode_2553(), StringDecryptor.Decode_1637()));
			_silPs = device.CreatePixelShader(Cs(StringDecryptor.Decode_2554(), StringDecryptor.Decode_1637()));
			_fillLayout = device.CreateInputLayout(new Vortice.Direct3D11.InputElementDescription[2]
			{
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3708(), 0u, Format.R32G32B32_Float, 0u, 0u),
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3709(), 0u, Format.R32G32B32A32_Float, 12u, 0u)
			}, shaderBytecode);
			_lineLayout = device.CreateInputLayout(new Vortice.Direct3D11.InputElementDescription[5]
			{
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3708(), 0u, Format.R32G32B32_Float, 0u, 0u, InputClassification.PerInstanceData, 1u),
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3708(), 1u, Format.R32G32B32_Float, 12u, 0u, InputClassification.PerInstanceData, 1u),
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3709(), 0u, Format.R32G32B32A32_Float, 24u, 0u, InputClassification.PerInstanceData, 1u),
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3710(), 0u, Format.R32_Float, 40u, 0u, InputClassification.PerInstanceData, 1u),
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3710(), 1u, Format.R32_Float, 44u, 0u, InputClassification.PerInstanceData, 1u)
			}, shaderBytecode2);
			Vortice.Direct3D11.BlendDescription blendStateDesc = default(Vortice.Direct3D11.BlendDescription);
			blendStateDesc.RenderTarget[0] = new RenderTargetBlendDescription
			{
				BlendEnable = true,
				SourceBlend = Vortice.Direct3D11.Blend.One,
				DestinationBlend = Vortice.Direct3D11.Blend.InverseSourceAlpha,
				BlendOperation = Vortice.Direct3D11.BlendOperation.Add,
				SourceBlendAlpha = Vortice.Direct3D11.Blend.One,
				DestinationBlendAlpha = Vortice.Direct3D11.Blend.InverseSourceAlpha,
				BlendOperationAlpha = Vortice.Direct3D11.BlendOperation.Add,
				RenderTargetWriteMask = ColorWriteEnable.All
			};
			_blend = device.CreateBlendState(blendStateDesc);
			Vortice.Direct3D11.BlendDescription blendStateDesc2 = default(Vortice.Direct3D11.BlendDescription);
			blendStateDesc2.RenderTarget[0] = new RenderTargetBlendDescription
			{
				BlendEnable = true,
				SourceBlend = Vortice.Direct3D11.Blend.One,
				DestinationBlend = Vortice.Direct3D11.Blend.One,
				BlendOperation = Vortice.Direct3D11.BlendOperation.Max,
				SourceBlendAlpha = Vortice.Direct3D11.Blend.One,
				DestinationBlendAlpha = Vortice.Direct3D11.Blend.One,
				BlendOperationAlpha = Vortice.Direct3D11.BlendOperation.Max,
				RenderTargetWriteMask = ColorWriteEnable.All
			};
			_blendMax = device.CreateBlendState(blendStateDesc2);
			Vortice.Direct3D11.BlendDescription blendStateDesc3 = default(Vortice.Direct3D11.BlendDescription);
			blendStateDesc3.RenderTarget[0] = new RenderTargetBlendDescription
			{
				BlendEnable = false,
				RenderTargetWriteMask = ColorWriteEnable.All
			};
			_blendNone = device.CreateBlendState(blendStateDesc3);
			_raster = device.CreateRasterizerState(new RasterizerDescription(CullMode.None, Vortice.Direct3D11.FillMode.Solid)
			{
				DepthClipEnable = true
			});
			_noDepth = device.CreateDepthStencilState(new DepthStencilDescription(depthEnable: false, DepthWriteMask.Zero, ComparisonFunction.Always));
			_cb = device.CreateBuffer(new BufferDescription((uint)Marshal.SizeOf<FrameConstants>(), BindFlags.ConstantBuffer, ResourceUsage.Dynamic, CpuAccessFlags.Write));
			static byte[] Cs(string entry, string target)
			{
				return ShaderCompiler.Compile(StringDecryptor.Decode_2544(), entry, target, StringDecryptor.Decode_2545());
			}
		}

		public void Draw(DirectRenderContext rc, Batch batch)
		{
			SizeI pixelSize = D2D.PixelSize;
			int width = pixelSize.Width;
			int height = pixelSize.Height;
			if (width <= 0 || height <= 0)
			{
				return;
			}
			float num = ((D2D.Transform.M11 > 0f) ? D2D.Transform.M11 : 1f);
			EnsureTargets(width, height);
			int count = batch.Fill.Count;
			int count2 = batch.Lines.Count;
			int count3 = batch.Sil.Count;
			bool flag = false;
			foreach (Line line in batch.Lines)
			{
				if (line.Glow > 0f)
				{
					flag = true;
					break;
				}
			}
			if (count > 0)
			{
				Upload(ref _fillVb, ref _fillCap, ref _fillArr, batch.Fill);
			}
			if (count2 > 0)
			{
				Upload(ref _lineVb, ref _lineCap, ref _lineArr, batch.Lines);
			}
			if (count3 > 0)
			{
				Upload(ref _silVb, ref _silCap, ref _silArr, batch.Sil);
			}
			Camera cam = batch.Cam;
			float num2 = batch.SilWidth * num;
			float num3 = batch.SilGlow * num;
			bool flag2 = count3 > 0 && batch.SilStyle != 0;
			long tickCount = Environment.TickCount64;
			if (flag2)
			{
				EnsureModelTarget();
				_modelUsed = tickCount;
			}
			else if (_modelTex != null && tickCount - _modelUsed > 10000)
			{
				ReleaseModelTarget();
			}
			float num4 = batch.SilStyle switch
			{
				1 => 7f, 
				2 => 24f, 
				3 => 1f, 
				_ => 0f, 
			} * num;
			FrameConstants k = new FrameConstants
			{
				O = new Vector4(cam.Origin, 0f),
				Ex = new Vector4(cam.AxisX, 0f),
				Ey = new Vector4(cam.AxisY, 0f),
				Ez = new Vector4(cam.AxisZ, 0f),
				Proj = new Vector4(cam.HalfW, cam.HalfH, cam.ScaleX, cam.ScaleY),
				Misc = new Vector4(num, 0.05f, 0f, batch.GlowGain),
				Target = new Vector4(width, height, 0f, 0f),
				SilColor = batch.SilColor,
				SilParams = new Vector4(batch.SilFill, num2, num3, Math.Min(32f, MathF.Ceiling(Math.Max(num2 + num3, num2 + num4) + 1f))),
				Style = new Vector4(flag2 ? batch.SilStyle : 0, batch.SilTime, 0f, 0f)
			};
			D2D.Flush(out var _, out var _);
			ID3DDeviceContextState iD3DDeviceContextState = _ctx.SwapDeviceContextState(_state);
			try
			{
				_ctx.OMSetDepthStencilState(_noDepth);
				_ctx.RSSetViewport(new Viewport(0f, 0f, width, height, 0f, 1f));
				_ctx.RSSetState(_raster);
				_ctx.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
				_ctx.VSSetConstantBuffer(0u, _cb);
				_ctx.PSSetConstantBuffer(0u, _cb);
				SetConstants(in k);
				if (count3 > 0)
				{
					_ctx.OMSetBlendState(_blendNone);
					((ID3D11DeviceContext)_ctx).ClearRenderTargetView(_maskRtv, new Color4(0f, 0f, 0f, 0f));
					if (flag2)
					{
						((ID3D11DeviceContext)_ctx).ClearRenderTargetView(_modelRtv, new Color4(0f, 0f, 0f, 0f));
						_ctx.OMSetRenderTargets(new ID3D11RenderTargetView[2] { _maskRtv, _modelRtv });
					}
					else
					{
						_ctx.OMSetRenderTargets(_maskRtv);
					}
					_ctx.IASetInputLayout(_fillLayout);
					_ctx.IASetVertexBuffer(0u, _silVb, (uint)Marshal.SizeOf<FillVertex>());
					_ctx.VSSetShader(_fillVs);
					_ctx.PSSetShader(flag2 ? _maskStylePs : _maskPs);
					_ctx.Draw((uint)count3, 0u);
					_ctx.OMSetRenderTargets(_distRtv);
					_ctx.PSSetShaderResource(0u, _maskSrv);
					_ctx.IASetInputLayout(null);
					_ctx.VSSetShader(_quadVs);
					_ctx.PSSetShader(_distXPs);
					_ctx.Draw(3u, 0u);
					_ctx.PSSetShaderResource(0u, null);
				}
				((ID3D11DeviceContext)_ctx).ClearRenderTargetView(_rtv, new Color4(0f, 0f, 0f, 0f));
				_ctx.OMSetRenderTargets(_rtv);
				if (count2 > 0 && flag)
				{
					_ctx.OMSetBlendState(_blendMax);
					_ctx.IASetInputLayout(_lineLayout);
					_ctx.IASetVertexBuffer(0u, _lineVb, (uint)Marshal.SizeOf<Line>());
					_ctx.VSSetShader(_lineVs);
					_ctx.PSSetShader(_linePs);
					k.Misc.Z = 0f;
					SetConstants(in k);
					_ctx.DrawInstanced(6u, (uint)count2, 0u, 0u);
				}
				_ctx.OMSetBlendState(_blend);
				if (count3 > 0)
				{
					_ctx.PSSetShaderResource(0u, _maskSrv);
					_ctx.PSSetShaderResource(1u, _distSrv);
					if (flag2)
					{
						_ctx.PSSetShaderResource(2u, _modelSrv);
					}
					_ctx.IASetInputLayout(null);
					_ctx.VSSetShader(_quadVs);
					_ctx.PSSetShader(_silPs);
					_ctx.Draw(3u, 0u);
					_ctx.PSSetShaderResource(0u, null);
					_ctx.PSSetShaderResource(1u, null);
					if (flag2)
					{
						_ctx.PSSetShaderResource(2u, null);
					}
				}
				if (count > 0)
				{
					_ctx.IASetInputLayout(_fillLayout);
					_ctx.IASetVertexBuffer(0u, _fillVb, (uint)Marshal.SizeOf<FillVertex>());
					_ctx.VSSetShader(_fillVs);
					_ctx.PSSetShader(_fillPs);
					_ctx.Draw((uint)count, 0u);
				}
				if (count2 > 0)
				{
					_ctx.IASetInputLayout(_lineLayout);
					_ctx.IASetVertexBuffer(0u, _lineVb, (uint)Marshal.SizeOf<Line>());
					_ctx.VSSetShader(_lineVs);
					_ctx.PSSetShader(_linePs);
					k.Misc.Z = 1f;
					SetConstants(in k);
					_ctx.DrawInstanced(6u, (uint)count2, 0u, 0u);
				}
				_ctx.OMSetRenderTargets((ID3D11RenderTargetView)null, (ID3D11DepthStencilView?)null);
			}
			finally
			{
				_ctx.SwapDeviceContextState(iD3DDeviceContextState);
				iD3DDeviceContextState?.Dispose();
			}
			rc.DrawBitmap(_bitmap, new RectangleF(0f, 0f, (float)width / num, (float)height / num));
		}

		private unsafe void SetConstants(in FrameConstants k)
		{
			MappedSubresource mappedSubresource = _ctx.Map(_cb, MapMode.WriteDiscard);
			try
			{
				*(FrameConstants*)mappedSubresource.DataPointer = k;
			}
			finally
			{
				_ctx.Unmap(_cb, 0u);
			}
		}

		private unsafe void Upload<T>(ref ID3D11Buffer? buffer, ref int capacity, ref T[] scratch, List<T> items) where T : unmanaged
		{
			int count = items.Count;
			int num = sizeof(T);
			if (buffer == null || capacity < count)
			{
				buffer?.Dispose();
				capacity = Math.Max(count, Math.Max(1024, capacity * 2));
				buffer = Device.CreateBuffer(new BufferDescription((uint)(capacity * num), BindFlags.VertexBuffer, ResourceUsage.Dynamic, CpuAccessFlags.Write));
			}
			if (scratch.Length < count)
			{
				scratch = new T[Math.Max(count, scratch.Length * 2)];
			}
			items.CopyTo(scratch);
			MappedSubresource mappedSubresource = _ctx.Map(buffer, MapMode.WriteDiscard);
			try
			{
				fixed (T* source = scratch)
				{
					Buffer.MemoryCopy(source, (void*)mappedSubresource.DataPointer, (long)capacity * (long)num, (long)count * (long)num);
				}
			}
			finally
			{
				_ctx.Unmap(buffer, 0u);
			}
		}

		private void EnsureTargets(int w, int h)
		{
			if (w != _w || h != _h || !(_bitmap != null))
			{
				ReleaseTargets();
				_w = w;
				_h = h;
				_tex = Device.CreateTexture2D(new Texture2DDescription(Format.B8G8R8A8_UNorm, (uint)w, (uint)h, 1u, 1u, BindFlags.ShaderResource | BindFlags.RenderTarget));
				_rtv = Device.CreateRenderTargetView(_tex);
				using (IDXGISurface surface = _tex.QueryInterface<IDXGISurface>())
				{
					_bitmap = D2D.CreateBitmapFromDxgiSurface(surface, new BitmapProperties1(new PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96f, 96f, BitmapOptions.None));
				}
				_maskTex = Device.CreateTexture2D(new Texture2DDescription(Format.R8_UNorm, (uint)w, (uint)h, 1u, 1u, BindFlags.ShaderResource | BindFlags.RenderTarget));
				_maskRtv = Device.CreateRenderTargetView(_maskTex);
				_maskSrv = Device.CreateShaderResourceView(_maskTex);
				_distTex = Device.CreateTexture2D(new Texture2DDescription(Format.R16_Float, (uint)w, (uint)h, 1u, 1u, BindFlags.ShaderResource | BindFlags.RenderTarget));
				_distRtv = Device.CreateRenderTargetView(_distTex);
				_distSrv = Device.CreateShaderResourceView(_distTex);
			}
		}

		private void EnsureModelTarget()
		{
			if (!(_modelTex != null))
			{
				_modelTex = Device.CreateTexture2D(new Texture2DDescription(Format.R16G16B16A16_Float, (uint)_w, (uint)_h, 1u, 1u, BindFlags.ShaderResource | BindFlags.RenderTarget));
				_modelRtv = Device.CreateRenderTargetView(_modelTex);
				_modelSrv = Device.CreateShaderResourceView(_modelTex);
			}
		}

		private void ReleaseModelTarget()
		{
			if (_modelTex != null)
			{
				GpuTrimmer.Released();
			}
			_modelSrv?.Dispose();
			_modelSrv = null;
			_modelRtv?.Dispose();
			_modelRtv = null;
			_modelTex?.Dispose();
			_modelTex = null;
		}

		private void ReleaseTargets()
		{
			if (_bitmap != null)
			{
				GpuTrimmer.Released();
			}
			ReleaseModelTarget();
			_bitmap?.Dispose();
			_bitmap = null;
			_rtv?.Dispose();
			_rtv = null;
			_tex?.Dispose();
			_tex = null;
			_maskSrv?.Dispose();
			_maskSrv = null;
			_maskRtv?.Dispose();
			_maskRtv = null;
			_maskTex?.Dispose();
			_maskTex = null;
			_distSrv?.Dispose();
			_distSrv = null;
			_distRtv?.Dispose();
			_distRtv = null;
			_distTex?.Dispose();
			_distTex = null;
			_w = (_h = 0);
		}

		public void Dispose()
		{
			ReleaseTargets();
			_fillVb?.Dispose();
			_lineVb?.Dispose();
			_silVb?.Dispose();
			_cb.Dispose();
			_noDepth.Dispose();
			_raster.Dispose();
			_blendNone.Dispose();
			_blend.Dispose();
			_blendMax.Dispose();
			_lineLayout.Dispose();
			_fillLayout.Dispose();
			_silPs.Dispose();
			_distXPs.Dispose();
			_maskPs.Dispose();
			_maskStylePs.Dispose();
			_linePs.Dispose();
			_fillPs.Dispose();
			_quadVs.Dispose();
			_lineVs.Dispose();
			_fillVs.Dispose();
			_state.Dispose();
			_ctx.Dispose();
		}
	}

	public const int SilStylePlain = 0;

	public const int SilStyleInk = 1;

	public const int SilStyleEmber = 2;

	public const int SilStyleVoid = 3;

	private static volatile bool _failed;

	[ThreadStatic]
	private static Renderer? _renderer;

	public static readonly (int A, int B, int C, int D)[] BoxFaces = new(int, int, int, int)[6]
	{
		(0, 2, 6, 4),
		(1, 3, 7, 5),
		(0, 1, 5, 4),
		(2, 3, 7, 6),
		(0, 1, 3, 2),
		(4, 5, 7, 6)
	};

	public static readonly (int A, int B, int F1, int F2)[] BoxEdges = new(int, int, int, int)[12]
	{
		(0, 1, 2, 4),
		(2, 3, 3, 4),
		(4, 5, 2, 5),
		(6, 7, 3, 5),
		(0, 2, 0, 4),
		(1, 3, 1, 4),
		(4, 6, 0, 5),
		(5, 7, 1, 5),
		(0, 4, 0, 2),
		(1, 5, 1, 2),
		(2, 6, 0, 3),
		(3, 7, 1, 3)
	};

	private const float NearZ = 0.05f;

	private const int MaxSilRadius = 32;

	private const string Hlsl = "\ncbuffer Frame : register(b0)\n{\n    float4 O; float4 Ex; float4 Ey; float4 Ez;\n    float4 Proj;    // halfW, halfH, scaleX, scaleY (DIPs)\n    float4 Misc;    // dip->pixel, near plane, pass (0 glow, 1 line), glow gain (Batch.GlowGain)\n    float4 Target;  // pixel width, height\n    float4 SilColor;\n    float4 SilParams;   // fill alpha, outline width (px), glow radius (px), search radius (px)\n    float4 Style;       // SilStyle, time (s)\n};\nTexture2D<float> Mask : register(t0);\nTexture2D<float> DistX : register(t1);\nTexture2D<float4> Model : register(t2);\n\nfloat3 ToView(float3 d) { return O.xyz + d.x * Ex.xyz + d.y * Ey.xyz + d.z * Ez.xyz; }\nfloat2 ToPix(float3 v) { return float2(Proj.x - v.x / v.z * Proj.z, Proj.y - v.y / v.z * Proj.w) * Misc.x; }\n\n// ---- fills: hardware clip does the near plane (z = vz - near, w = vz)\nstruct FIn { float3 pos : POSITION; float4 col : COLOR; };\nstruct FOut { float4 pos : SV_Position; float4 col : COLOR; };\nFOut FillVS(FIn i)\n{\n    FOut o;\n    float3 v = ToView(i.pos);\n    float ax = Misc.x * 2 / Target.x, ay = Misc.x * 2 / Target.y;\n    o.pos = float4((Proj.x * ax - 1) * v.z - v.x * Proj.z * ax,\n                   (1 - Proj.y * ay) * v.z + v.y * Proj.w * ay,\n                   v.z - Misc.y, v.z);\n    o.col = i.col;\n    return o;\n}\nfloat4 FillPS(FOut i) : SV_Target { return i.col; }\nfloat4 MaskPS(FOut i) : SV_Target { return float4(1, 1, 1, 1); }\n// A styled silhouette's mask also keeps where on the body each pixel is (the vertex colour carries it).\nstruct MOut { float4 mask : SV_Target0; float4 model : SV_Target1; };\nMOut MaskStylePS(FOut i) { MOut o; o.mask = float4(1, 1, 1, 1); o.model = i.col; return o; }\n\n// ---- lines: one instance per segment, 6 vertices = a screen-space rectangle around it (plus glow and caps)\nstruct LIn { float3 a : POSITION0; float3 b : POSITION1; float4 col : COLOR; float width : TEXCOORD0; float glow : TEXCOORD1; uint vid : SV_VertexID; };\nstruct LOut { float4 pos : SV_Position; float2 uv : TEXCOORD0; nointerpolation float4 col : COLOR; nointerpolation float3 shape : TEXCOORD1; };\nLOut LineVS(LIn i)\n{\n    LOut o;\n    o.col = i.col;\n    float3 a = ToView(i.a), b = ToView(i.b);\n    float n = Misc.y;\n    if (a.z < n && b.z < n) { o.pos = float4(2, 2, 0, 1); o.uv = 0; o.shape = 0; return o; }\n    if (a.z < n) a = lerp(a, b, (n - a.z) / (b.z - a.z));\n    else if (b.z < n) b = lerp(b, a, (n - b.z) / (a.z - b.z));\n    float2 pa = ToPix(a), pb = ToPix(b);\n    float2 d = pb - pa;\n    float len = length(d);\n    float2 dir = len > 1e-4 ? d / len : float2(1, 0);\n    float2 nrm = float2(-dir.y, dir.x);\n    float hw = max(i.width * 0.5 * Misc.x, 0.5);\n    float glow = Misc.z < 0.5 ? i.glow * Misc.x : 0;\n    float ext = hw + glow + 1;\n    uint c = i.vid % 6;\n    // corners: (0,0) (1,0) (1,1) / (0,0) (1,1) (0,1)\n    float s = (c == 1 || c == 2 || c == 4) ? 1 : 0;\n    float t = (c == 2 || c == 4 || c == 5) ? 1 : -1;\n    float u = s > 0.5 ? len + ext : -ext;\n    float v = t * ext;\n    float2 p = pa + dir * u + nrm * v;\n    o.pos = float4(p.x / Target.x * 2 - 1, 1 - p.y / Target.y * 2, 0, 1);\n    o.uv = float2(u, v);\n    o.shape = float3(len, hw, glow);\n    return o;\n}\nfloat4 LinePS(LOut i) : SV_Target\n{\n    // distance to the segment (round caps), in pixels\n    float dx = max(max(-i.uv.x, i.uv.x - i.shape.x), 0);\n    float d = length(float2(dx, i.uv.y));\n    float a;\n    if (Misc.z < 0.5)\n    {\n        if (i.shape.z <= 0) discard;\n        float g = saturate(1 - (d - i.shape.y) / i.shape.z);\n        a = saturate(g * g * 0.55 * Misc.w);\n    }\n    else a = saturate(i.shape.y + 0.5 - d);\n    a *= i.col.a;\n    if (a < 0.003) discard;\n    return float4(i.col.rgb * a, a);\n}\n\n// ---- silhouettes: distance to the mask, horizontal then vertical (exact within the search radius)\nstruct QOut { float4 pos : SV_Position; };\nQOut QuadVS(uint id : SV_VertexID)\n{\n    QOut o;\n    float2 uv = float2((id << 1) & 2, id & 2);\n    o.pos = float4(uv * float2(2, -2) + float2(-1, 1), 0, 1);\n    return o;\n}\nfloat DistXPS(QOut i) : SV_Target\n{\n    int2 p = int2(i.pos.xy);\n    int r = (int)SilParams.w, w = (int)Target.x;\n    float best = r + 1;\n    [loop] for (int o = -r; o <= r; o++)\n    {\n        int x = p.x + o;\n        if (x >= 0 && x < w && Mask.Load(int3(x, p.y, 0)) > 0.5) best = min(best, abs(o));\n    }\n    return best;\n}\n// Pixels from p to the nearest mask pixel (search radius + 1 when none is in reach).\nfloat SilDistance(int2 p)\n{\n    int r = (int)SilParams.w, h = (int)Target.y;\n    float best2 = (r + 1) * (r + 1);\n    [loop] for (int o = -r; o <= r; o++)\n    {\n        int y = p.y + o;\n        if (y >= 0 && y < h)\n        {\n            float dx = DistX.Load(int3(p.x, y, 0));\n            best2 = min(best2, dx * dx + o * o);\n        }\n    }\n    return sqrt(best2);\n}\n\n// ---- styled silhouettes (Batch.SilStyle; Chams Ink / Ember / Void). Inside the body the colour comes from where the\n// pixel is on the body (Model: model-space position in blocks, written with the mask), so the texture stays on the\n// parts; outside it, from the distance to the body and screen-space noise, animated by Style.y (seconds).\nfloat Hash13(float3 p) { p = frac(p * 0.1031); p += dot(p, p.zyx + 31.32); return frac((p.x + p.y) * p.z); }\nfloat Hash12(float2 p) { float3 q = frac(float3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return frac((q.x + q.y) * q.z); }\nfloat Noise3(float3 p)\n{\n    float3 i = floor(p), f = frac(p);\n    f = f * f * (3 - 2 * f);\n    float a = Hash13(i), b = Hash13(i + float3(1, 0, 0)), c = Hash13(i + float3(0, 1, 0)), d = Hash13(i + float3(1, 1, 0));\n    float e = Hash13(i + float3(0, 0, 1)), g = Hash13(i + float3(1, 0, 1)), h = Hash13(i + float3(0, 1, 1)), k = Hash13(i + float3(1, 1, 1));\n    return lerp(lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y), lerp(lerp(e, g, f.x), lerp(h, k, f.x), f.y), f.z);\n}\nfloat Fbm3(float3 p)\n{\n    float v = 0, a = 0.5;\n    [unroll] for (int k = 0; k < 4; k++) { v += a * Noise3(p); p = p * 2.03 + 17.1; a *= 0.5; }\n    return v;\n}\n// One star per cell where the cell's hash passes the density, twinkling.\nfloat Stars(float2 q, float cell, float density, float t, float seed)\n{\n    float2 c = floor(q / cell);\n    float2 f = q / cell - c;\n    float h = Hash12(c + seed * 17.3);\n    if (h < density) return 0;\n    float2 at = float2(Hash12(c + seed + 7.1), Hash12(c + seed + 3.7)) * 0.7 + 0.15;\n    float r = length((f - at) * cell);\n    float tw = 0.55 + 0.45 * sin(t * (1.5 + h * 3) + h * 40);\n    return saturate(1.3 - r) * tw * (0.5 + (h - density) / (1 - density));\n}\n// Sparks drifting up the screen, two layers.\nfloat Sparks(float2 sp, float t)\n{\n    float s = 0;\n    [unroll] for (int L = 0; L < 2; L++)\n    {\n        float cell = 9 + L * 5;\n        float2 q = sp + float2(sin(sp.y * 0.05 + t + L) * 3, t * (26 + L * 14));\n        float2 c = floor(q / cell);\n        float2 f = q / cell - c;\n        float h = Hash12(c + L * 19.3);\n        if (h > 0.86)\n        {\n            float2 at = float2(Hash12(c + 4.2), Hash12(c + 9.7)) * 0.6 + 0.2;\n            float r = length((f - at) * cell);\n            float life = frac(h * 13 + t * 0.7);\n            s = max(s, saturate(1.4 - r) * (0.4 + 0.6 * (1 - life)));\n        }\n    }\n    return s;\n}\nfloat4 StyledSil(int2 p, bool inside)\n{\n    int st = (int)(Style.x + 0.5);\n    float t = Style.y;\n    float dip = Misc.x;\n    float2 sp = float2(p) / dip;\n    float3 acc = SilColor.rgb;\n    float3 col;\n    float a;\n    if (inside)\n    {\n        float3 m = Model.Load(int3(p, 0)).xyz;\n        float op = SilParams.x;\n        if (st == 1)        // ink: uneven sumi with faint vertical brush streaks\n        {\n            float n = Fbm3(m * 2.2 + float3(0, t * 0.04, 0));\n            float streak = Noise3(float3(m.x * 1.2, m.y * 9.0, m.z * 1.2));\n            col = lerp(float3(0.015, 0.015, 0.02), float3(0.16, 0.15, 0.15), smoothstep(0.3, 0.8, n * 0.8 + streak * 0.35));\n            a = op * (0.82 + 0.18 * n);\n        }\n        else if (st == 2)   // ember: charcoal, thin cracks glowing and pulsing\n        {\n            float n1 = Noise3(m * 3.0 + float3(0, -t * 0.08, 0));\n            float n2 = Noise3(m * 6.5 + 11.3);\n            float crack = pow(saturate(1 - abs(n1 * 2 - 1)), 10) + 0.6 * pow(saturate(1 - abs(n2 * 2 - 1)), 16);\n            float pulse = 0.6 + 0.4 * sin(t * 2.3 + Fbm3(m * 1.3) * 6.283);\n            float heat = saturate(crack * pulse * 1.4);\n            float3 coal = float3(0.075, 0.055, 0.05) * (0.6 + 0.8 * Fbm3(m * 4.0));\n            float3 fire = lerp(float3(0.9, 0.18, 0.02), float3(1.0, 0.78, 0.3), heat);\n            col = coal + fire * heat * 1.5;\n            a = max(op, heat);\n        }\n        else                // void: space seen through the body, nebula in the ESP colour, drifting stars\n        {\n            float2 drift = float2(t * 4, t * 1.5);\n            float neb = Fbm3(float3(sp * 0.006, t * 0.025));\n            float neb2 = Fbm3(float3(sp * 0.012 + 5.2, t * 0.018 + 3));\n            col = float3(0.008, 0.006, 0.03)\n                + acc * pow(saturate(neb), 2.6) * 1.1\n                + float3(0.28, 0.12, 0.5) * pow(saturate(neb2), 3.2) * 0.9;\n            float s = Stars(sp + drift * 0.3, 7, 0.9, t, 1) * 0.6 + Stars(sp + drift * 0.7, 12, 0.93, t, 2)\n                    + Stars(sp + drift * 1.4, 21, 0.95, t, 3) * 1.3;\n            col += float3(0.9, 0.92, 1.0) * s;\n            a = max(op, saturate(s));\n        }\n        a = saturate(a);\n        if (a < 0.003) discard;\n        return float4(saturate(col) * a, a);\n    }\n\n    float w = SilParams.y / dip;      // edge width, DIPs\n    float glowR = SilParams.z / dip;\n    float reach = st == 1 ? w + 7 : st == 2 ? 24 : w + 1;\n    float d = SilDistance(p) / dip;   // DIPs from the body\n    if (d > max(reach, w + glowR)) discard;\n    if (st == 1)        // ink: a brush-bled edge, black at the body, the ESP colour at its fringe\n    {\n        float wob = Fbm3(float3(sp * 0.09, t * 0.35)) * 2 - 1;\n        float edge = w + 1.5 + wob * 3.5 + Noise3(float3(sp * 0.4, t * 0.8)) * 1.2;\n        col = lerp(float3(0.02, 0.02, 0.025), acc, smoothstep(edge * 0.35, edge, d));\n        a = saturate(edge - d + 0.5);\n    }\n    else if (st == 2)   // ember: heat at the edge, sparks rising off it\n    {\n        float flick = 0.75 + 0.25 * Noise3(float3(sp * 0.15, t * 3));\n        float heat = exp(-d / (2.0 + w)) * flick;\n        float spark = Sparks(sp, t) * saturate(1 - d / 22);\n        col = lerp(float3(1.0, 0.3, 0.04), float3(1.0, 0.85, 0.45), spark);\n        a = saturate(max(heat * 0.9, spark));\n    }\n    else                // void: a crisp bright rim\n    {\n        float core = saturate(w + 0.5 - d);\n        col = lerp(acc, float3(1, 1, 1), 0.35 * core);\n        a = core;\n    }\n    if (glowR > 0)\n    {\n        float g = saturate(1 - (d - w) / glowR);\n        g = saturate(g * g * 0.55 * Misc.w);\n        float3 gc = st == 2 ? float3(1.0, 0.35, 0.05) : acc;\n        float ga = g * (1 - a);   // under the edge\n        col = (col * a + gc * ga) / max(a + ga, 1e-4);\n        a += ga;\n    }\n    if (a < 0.003) discard;\n    return float4(saturate(col) * a, a);\n}\n\nfloat4 SilPS(QOut i) : SV_Target\n{\n    int2 p = int2(i.pos.xy);\n    bool inside = Mask.Load(int3(p, 0)) > 0.5;\n    if (Style.x > 0.5) return StyledSil(p, inside);\n    if (inside)\n    {\n        float f = SilParams.x;\n        if (f < 0.003) discard;\n        return float4(SilColor.rgb * f, f);\n    }\n    float d = SilDistance(p);\n    float core = saturate(SilParams.y + 0.5 - d);\n    float g = SilParams.z > 0 ? saturate(1 - (d - SilParams.y) / SilParams.z) : 0;\n    g = saturate(g * g * 0.55 * Misc.w);\n    float a = core + g * (1 - core);\n    if (a < 0.003) discard;\n    return float4(SilColor.rgb * a, a);\n}";

	public static bool Enabled { get; set; } = true;

	public static bool Available
	{
		get
		{
			if (Enabled)
			{
				return !_failed;
			}
			return false;
		}
	}

	public static void FacingFaces(ReadOnlySpan<Vector3> c, Span<bool> facing)
	{
		Vector3 zero = Vector3.Zero;
		for (int i = 0; i < 8; i++)
		{
			zero += c[i];
		}
		zero /= 8f;
		for (int j = 0; j < 6; j++)
		{
			(int A, int B, int C, int D) tuple = BoxFaces[j];
			int item = tuple.A;
			int item2 = tuple.B;
			int item3 = tuple.C;
			int item4 = tuple.D;
			Vector3 vector = (c[item] + c[item2] + c[item3] + c[item4]) * 0.25f;
			facing[j] = Vector3.Dot(vector - zero, vector) < 0f;
		}
	}

	public static bool TryDraw(DirectRenderContext rc, Batch batch)
	{
		if (Available)
		{
			ID3D11Device d3DDevice = rc.D3DDevice;
			if ((object)d3DDevice != null)
			{
				if (batch.IsEmpty)
				{
					return true;
				}
				try
				{
					if (_renderer == null || (object)_renderer.Device != d3DDevice || (object)_renderer.D2D != rc.DeviceContext)
					{
						_renderer?.Dispose();
						_renderer = null;
						_renderer = new Renderer(d3DDevice, rc.DeviceContext);
					}
					_renderer.Draw(rc, batch);
					return true;
				}
				catch (Exception)
				{
					_failed = true;
					try
					{
						_renderer?.Dispose();
					}
					catch
					{
					}
					_renderer = null;
					return false;
				}
			}
		}
		return false;
	}

	internal static void PrecompileShaders()
	{
		ShaderCompiler.Precompile(StringDecryptor.Decode_2544(), StringDecryptor.Decode_2545(), (StringDecryptor.Decode_2546(), StringDecryptor.Decode_1635()), (StringDecryptor.Decode_2547(), StringDecryptor.Decode_1635()), (StringDecryptor.Decode_2548(), StringDecryptor.Decode_1635()), (StringDecryptor.Decode_2549(), StringDecryptor.Decode_1637()), (StringDecryptor.Decode_2550(), StringDecryptor.Decode_1637()), (StringDecryptor.Decode_2551(), StringDecryptor.Decode_1637()), (StringDecryptor.Decode_2552(), StringDecryptor.Decode_1637()), (StringDecryptor.Decode_2553(), StringDecryptor.Decode_1637()), (StringDecryptor.Decode_2554(), StringDecryptor.Decode_1637()));
	}
}
