using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.Mathematics;

namespace ns2;

internal static class Class676
{
	private struct Struct311
	{
		public Vector4 vector4;

		public ulong @ulong;

		public Vector2 vector2;

		public float @float;
	}

	private readonly struct Struct312
	{
		public readonly int @int;

		public readonly int int_0;

		public readonly Class691? class691;

		public readonly bool @bool;

		public Struct312(int P_0, int P_1, Class691? P_2, bool P_3)
		{
			@int = P_0;
			int_0 = P_1;
			class691 = P_2;
			@bool = P_3;
		}
	}

	private sealed class Class677 : IDisposable
	{
		public readonly ID3D11Device iD3D11Device;

		public readonly ID2D1DeviceContext iD2D1DeviceContext;

		public readonly int @int;

		private readonly ID3D11DeviceContext1 iD3D11DeviceContext1;

		private readonly ID3DDeviceContextState iD3DDeviceContextState;

		private readonly ID3D11VertexShader iD3D11VertexShader;

		private readonly ID3D11PixelShader iD3D11PixelShader;

		private readonly ID3D11InputLayout iD3D11InputLayout;

		private readonly ID3D11BlendState iD3D11BlendState;

		private readonly ID3D11BlendState iD3D11BlendState_0;

		private readonly ID3D11DepthStencilState iD3D11DepthStencilState;

		private readonly ID3D11DepthStencilState iD3D11DepthStencilState_0;

		private readonly ID3D11RasterizerState iD3D11RasterizerState;

		private readonly ID3D11SamplerState iD3D11SamplerState;

		private ID3D11Buffer? iD3D11Buffer;

		private int int_0;

		private Struct311[] array = new Struct311[4096];

		private int int_1;

		private readonly List<Struct312> list_1 = new List<Struct312>(16);

		private const int int_2 = 1024;

		private const int int_3 = 704;

		private int int_4;

		private int int_5;

		private int int_6;

		private int int_7;

		private int int_8;

		private int int_9;

		private ulong @ulong;

		private float @float;

		private float float_0;

		private ID3D11Texture2D? iD3D11Texture2D;

		private ID3D11Texture2D? iD3D11Texture2D_0;

		private ID3D11Texture2D? iD3D11Texture2D_1;

		private ID3D11RenderTargetView? iD3D11RenderTargetView;

		private ID3D11DepthStencilView? iD3D11DepthStencilView;

		private ID2D1Bitmap1? iD2D1Bitmap1;

		private readonly Dictionary<Class691, (ID3D11Texture2D Tex, ID3D11ShaderResourceView Srv, long Used)> dictionary_2 = new Dictionary<Class691, (ID3D11Texture2D, ID3D11ShaderResourceView, long)>();

		private long @long;

		private long long_0;

		private const long long_1 = 30000L;

		private readonly List<int> list_1_0 = new List<int>(2048);

		private readonly List<int> list_1_1 = new List<int>(1024);

		private readonly Dictionary<Class691, List<int>> dictionary_2_0 = new Dictionary<Class691, List<int>>();

		private readonly List<Class691> list_1_2 = new List<Class691>();

		public Class677(ID3D11Device P_0, ID2D1DeviceContext P_1)
		{
			this.iD3D11Device = P_0;
			iD2D1DeviceContext = P_1;
			iD3D11DeviceContext1 = P_0.ImmediateContext.QueryInterface<ID3D11DeviceContext1>();
			using (ID3D11Device1 iD3D11Device = P_0.QueryInterface<ID3D11Device1>())
			{
				Vortice.Direct3D.FeatureLevel[] featureLevels = new Vortice.Direct3D.FeatureLevel[1] { P_0.FeatureLevel };
				iD3DDeviceContextState = iD3D11Device.CreateDeviceContextState<ID3D11Device1>(CreateDeviceContextStateFlags.None, featureLevels, out var _);
			}
			byte[] shaderBytecode = ShaderCompiler.Compile(StringDecryptor.Decode_1632(), StringDecryptor.Decode_1634(), StringDecryptor.Decode_1635(), StringDecryptor.Decode_1633());
			byte[] shaderBytecode2 = ShaderCompiler.Compile(StringDecryptor.Decode_1632(), StringDecryptor.Decode_1636(), StringDecryptor.Decode_1637(), StringDecryptor.Decode_1633());
			iD3D11VertexShader = P_0.CreateVertexShader(shaderBytecode);
			iD3D11PixelShader = P_0.CreatePixelShader(shaderBytecode2);
			iD3D11InputLayout = P_0.CreateInputLayout(new Vortice.Direct3D11.InputElementDescription[4]
			{
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3708(), 0u, Format.R32G32B32A32_Float, 0u, 0u),
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3709(), 0u, Format.R16G16B16A16_UNorm, 16u, 0u),
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3710(), 0u, Format.R32G32_Float, 24u, 0u),
				new Vortice.Direct3D11.InputElementDescription(StringDecryptor.Decode_3710(), 1u, Format.R32_Float, 32u, 0u)
			}, shaderBytecode);
			Vortice.Direct3D11.BlendDescription blendStateDesc = default(Vortice.Direct3D11.BlendDescription);
			blendStateDesc.RenderTarget[0] = new RenderTargetBlendDescription
			{
				BlendEnable = false,
				RenderTargetWriteMask = ColorWriteEnable.All
			};
			iD3D11BlendState = P_0.CreateBlendState(blendStateDesc);
			Vortice.Direct3D11.BlendDescription blendStateDesc2 = default(Vortice.Direct3D11.BlendDescription);
			blendStateDesc2.RenderTarget[0] = new RenderTargetBlendDescription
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
			iD3D11BlendState_0 = P_0.CreateBlendState(blendStateDesc2);
			iD3D11DepthStencilState = P_0.CreateDepthStencilState(new DepthStencilDescription(depthEnable: true, DepthWriteMask.All, ComparisonFunction.Greater));
			iD3D11DepthStencilState_0 = P_0.CreateDepthStencilState(new DepthStencilDescription(depthEnable: true, DepthWriteMask.Zero, ComparisonFunction.Greater));
			@int = ((P_0.CheckMultisampleQualityLevels(Format.B8G8R8A8_UNorm, 4u) == 0) ? 1 : 4);
			iD3D11RasterizerState = P_0.CreateRasterizerState(new RasterizerDescription(CullMode.None, Vortice.Direct3D11.FillMode.Solid)
			{
				DepthClipEnable = false,
				MultisampleEnable = (@int > 1),
				AntialiasedLineEnable = false
			});
			iD3D11SamplerState = P_0.CreateSamplerState(new SamplerDescription(Vortice.Direct3D11.Filter.MinMagMipPoint, TextureAddressMode.Clamp, TextureAddressMode.Clamp, TextureAddressMode.Clamp));
		}

		public bool method_1763(DirectRenderContext P_0, List<Struct294> P_1, float P_2)
		{
			SizeI pixelSize = iD2D1DeviceContext.PixelSize;
			int width = pixelSize.Width;
			int height = pixelSize.Height;
			if (width <= 0 || height <= 0 || P_2 <= 0f)
			{
				return true;
			}
			@long = Environment.TickCount64;
			if (@long - long_0 > 5000)
			{
				method_1774();
			}
			if (!method_1766(P_1, P_2, width, height))
			{
				return true;
			}
			method_1771(width, height);
			method_1765(P_1, P_2);
			method_1770();
			int num = (int_8 + int_4 - 1) / int_4;
			int num2 = (int_9 + int_5 - 1) / int_5;
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < num; j++)
				{
					int num3 = i * num + j;
					if (num3 >= 64 || ((@ulong >> num3) & 1) != 0L)
					{
						method_1764(P_0, P_2, j * int_4, i * int_5);
					}
				}
			}
			return true;
		}

		private void method_1764(DirectRenderContext P_0, float P_1, int P_2, int P_3)
		{
			int num = Math.Min(int_4, int_8 - P_2);
			int num2 = Math.Min(int_5, int_9 - P_3);
			iD2D1DeviceContext.Flush(out var _, out var _);
			ID3DDeviceContextState iD3DDeviceContextState = iD3D11DeviceContext1.SwapDeviceContextState(this.iD3DDeviceContextState);
			try
			{
				((ID3D11DeviceContext)iD3D11DeviceContext1).ClearRenderTargetView(iD3D11RenderTargetView, new Color4(0f, 0f, 0f, 0f));
				iD3D11DeviceContext1.ClearDepthStencilView(iD3D11DepthStencilView, DepthStencilClearFlags.Depth, 0f, 0);
				iD3D11DeviceContext1.OMSetRenderTargets(iD3D11RenderTargetView, iD3D11DepthStencilView);
				iD3D11DeviceContext1.RSSetViewport(new Viewport(-P_2, -P_3, int_8, int_9, 0f, 1f));
				iD3D11DeviceContext1.RSSetState(iD3D11RasterizerState);
				iD3D11DeviceContext1.IASetInputLayout(iD3D11InputLayout);
				iD3D11DeviceContext1.IASetPrimitiveTopology(PrimitiveTopology.TriangleList);
				iD3D11DeviceContext1.IASetVertexBuffer(0u, iD3D11Buffer, (uint)Marshal.SizeOf<Struct311>());
				iD3D11DeviceContext1.VSSetShader(iD3D11VertexShader);
				iD3D11DeviceContext1.PSSetShader(iD3D11PixelShader);
				iD3D11DeviceContext1.PSSetSampler(0u, iD3D11SamplerState);
				foreach (Struct312 item in list_1)
				{
					iD3D11DeviceContext1.OMSetBlendState(item.@bool ? iD3D11BlendState_0 : iD3D11BlendState);
					iD3D11DeviceContext1.OMSetDepthStencilState(item.@bool ? iD3D11DepthStencilState_0 : iD3D11DepthStencilState);
					iD3D11DeviceContext1.PSSetShaderResource(0u, (item.class691 != null) ? method_1772(item.class691) : null);
					iD3D11DeviceContext1.Draw((uint)item.int_0, (uint)item.@int);
				}
				iD3D11DeviceContext1.OMSetRenderTargets((ID3D11RenderTargetView)null, (ID3D11DepthStencilView?)null);
				iD3D11DeviceContext1.PSSetShaderResource(0u, null);
				if (@int > 1)
				{
					iD3D11DeviceContext1.ResolveSubresource(iD3D11Texture2D_1, 0u, iD3D11Texture2D, 0u, Format.B8G8R8A8_UNorm);
				}
			}
			finally
			{
				iD3D11DeviceContext1.SwapDeviceContextState(iD3DDeviceContextState);
				iD3DDeviceContextState?.Dispose();
			}
			P_0.DrawBitmap(iD2D1Bitmap1, new RectangleF((float)(int_6 + P_2) / P_1, (float)(int_7 + P_3) / P_1, (float)num / P_1, (float)num2 / P_1), new RectangleF(0f, 0f, num, num2));
		}

		private void method_1765(List<Struct294> P_0, float P_1)
		{
			int num = (int_8 + int_4 - 1) / int_4;
			int num2 = (int_9 + int_5 - 1) / int_5;
			@ulong = (ulong)((num * num2 == 1) ? 1 : 0);
			if (@ulong != 0L)
			{
				return;
			}
			Span<Struct294> span = CollectionsMarshal.AsSpan(P_0);
			for (int i = 0; i < span.Length; i++)
			{
				ref Struct294 reference = ref span[i];
				if (reference.method_1671().X <= 0f || reference.method_1675())
				{
					continue;
				}
				Vector2 vector = Vector2.Min(reference.vector2, Vector2.Min(reference.vector2_0, reference.vector2_1)) * P_1 - new Vector2(int_6 + 2, int_7 + 2);
				Vector2 vector2 = Vector2.Max(reference.vector2, Vector2.Max(reference.vector2_0, reference.vector2_1)) * P_1 - new Vector2(int_6 - 2, int_7 - 2);
				if (!float.IsFinite(vector.X + vector.Y + vector2.X + vector2.Y) || vector2.X < 0f || vector2.Y < 0f || vector.X >= (float)int_8 || vector.Y >= (float)int_9)
				{
					continue;
				}
				int num3 = Math.Max(0, (int)vector.X) / int_4;
				int num4 = (int)Math.Min(int_8 - 1, vector2.X) / int_4;
				int num5 = Math.Max(0, (int)vector.Y) / int_5;
				int num6 = (int)Math.Min(int_9 - 1, vector2.Y) / int_5;
				for (int j = num5; j <= num6; j++)
				{
					for (int k = num3; k <= num4; k++)
					{
						if (j * num + k < 64)
						{
							@ulong |= (ulong)(1L << j * num + k);
						}
					}
				}
			}
		}

		private bool method_1766(List<Struct294> P_0, float P_1, int P_2, int P_3)
		{
			list_1_0.Clear();
			list_1_1.Clear();
			foreach (List<int> value2 in dictionary_2_0.Values)
			{
				value2.Clear();
			}
			Span<Struct294> span = CollectionsMarshal.AsSpan(P_0);
			for (int i = 0; i < span.Length; i++)
			{
				ref Struct294 reference = ref span[i];
				if (reference.method_1671().X <= 0f)
				{
					continue;
				}
				if (reference.method_1675())
				{
					list_1_0.Add(i);
				}
				else if (reference.method_1677() || (reference.class691 == null && reference.vector4.W < 0.995f))
				{
					list_1_1.Add(i);
				}
				else if (reference.class691 != null)
				{
					if (!dictionary_2_0.TryGetValue(reference.class691, out List<int> value))
					{
						value = (dictionary_2_0[reference.class691] = new List<int>(256));
					}
					value.Add(i);
				}
				else
				{
					list_1_0.Add(i);
				}
			}
			if (!method_1767(P_0, P_1, P_2, P_3))
			{
				return false;
			}
			int_1 = 0;
			list_1.Clear();
			float num = 2f * P_1 / (float)int_8;
			float num2 = 2f * P_1 / (float)int_9;
			method_1768(P_0, list_1_0, null, false, num, num2);
			foreach (var (tex, list3) in dictionary_2_0)
			{
				method_1768(P_0, list3, tex, false, num, num2);
			}
			method_1768(P_0, list_1_1, null, true, num, num2);
			return int_1 > 0;
		}

		private bool method_1767(List<Struct294> P_0, float P_1, int P_2, int P_3)
		{
			Vector2 value = new Vector2(float.MaxValue);
			Vector2 value2 = new Vector2(float.MinValue);
			Span<Struct294> span = CollectionsMarshal.AsSpan(P_0);
			for (int i = 0; i < span.Length; i++)
			{
				ref Struct294 reference = ref span[i];
				if (!(reference.method_1671().X <= 0f) && !reference.method_1675() && float.IsFinite(reference.vector2.X + reference.vector2.Y + reference.vector2_0.X + reference.vector2_0.Y + reference.vector2_1.X + reference.vector2_1.Y))
				{
					value = Vector2.Min(value, Vector2.Min(reference.vector2, Vector2.Min(reference.vector2_0, reference.vector2_1)));
					value2 = Vector2.Max(value2, Vector2.Max(reference.vector2, Vector2.Max(reference.vector2_0, reference.vector2_1)));
				}
			}
			float x = value.X;
			float y = value.Y;
			float x2 = value2.X;
			float y2 = value2.Y;
			if (x > x2)
			{
				return false;
			}
			int num = (int)Math.Clamp(MathF.Floor(x * P_1) - 2f, 0f, P_2);
			int num2 = (int)Math.Clamp(MathF.Floor(y * P_1) - 2f, 0f, P_3);
			int num3 = (int)Math.Clamp(MathF.Ceiling(x2 * P_1) + 2f, 0f, P_2);
			int num4 = (int)Math.Clamp(MathF.Ceiling(y2 * P_1) + 2f, 0f, P_3);
			if (num3 - num < 1 || num4 - num2 < 1)
			{
				return false;
			}
			int_6 = num;
			int_7 = num2;
			int_8 = num3 - num;
			int_9 = num4 - num2;
			@float = (float)num / P_1;
			float_0 = (float)num2 / P_1;
			return true;
		}

		private void method_1768(List<Struct294> P_0, List<int> P_1, Class691? tex, bool P_3, float P_4, float P_5)
		{
			if (P_1.Count == 0)
			{
				return;
			}
			int num = int_1 + P_1.Count * 3;
			if (num > array.Length)
			{
				Array.Resize(ref array, Math.Max(num, array.Length + array.Length / 4));
			}
			int num2 = int_1;
			Span<Struct294> span = CollectionsMarshal.AsSpan(P_0);
			Span<int> span2 = CollectionsMarshal.AsSpan(P_1);
			for (int i = 0; i < span2.Length; i++)
			{
				int index = span2[i];
				ref Struct294 reference = ref span[index];
				Vector4 vector;
				float num3;
				if (reference.method_1675())
				{
					vector = default(Vector4);
					num3 = 3f;
				}
				else if (reference.class691 != null)
				{
					vector = new Vector4(1f - reference.vector4.W, 0f, 0f, 0f);
					num3 = 1f;
				}
				else
				{
					float num4 = Math.Clamp(reference.vector4.W, 0f, 1f);
					vector = new Vector4(Math.Clamp(reference.vector4.X, 0f, 1f) * num4, Math.Clamp(reference.vector4.Y, 0f, 1f) * num4, Math.Clamp(reference.vector4.Z, 0f, 1f) * num4, num4);
					num3 = (reference.method_1677() ? 2f : 0f);
				}
				bool flag = !reference.method_1677() && !reference.method_1675() && reference.method_1673().X > 0f;
				float x = ((reference.class691 != null) ? (1f / (float)reference.class691.method_1796()) : 0f);
				float y = ((reference.class691 != null) ? (1f / (float)reference.class691.method_1797()) : 0f);
				method_1769(reference.vector2, reference.method_1671().X, flag ? smethod_3229(vector, reference.method_1673().X) : vector, reference.vector2_2 * new Vector2(x, y), reference.method_1679().X, num3, P_4, P_5);
				method_1769(reference.vector2_0, reference.method_1671().Y, flag ? smethod_3229(vector, reference.method_1673().Y) : vector, reference.vector2_3 * new Vector2(x, y), reference.method_1679().Y, num3, P_4, P_5);
				method_1769(reference.vector2_1, reference.method_1671().Z, flag ? smethod_3229(vector, reference.method_1673().Z) : vector, reference.vector2_4 * new Vector2(x, y), reference.method_1679().Z, num3, P_4, P_5);
			}
			list_1.Add(new Struct312(num2, int_1 - num2, tex, P_3));
		}

		private static ulong smethod_3228(Vector4 P_0)
		{
			return Vector128.Narrow(Vector128.ConvertToInt32(Vector128.Clamp(P_0.AsVector128() * 32767.5f, Vector128<float>.Zero, Vector128.Create(65535f))).AsUInt32(), Vector128<uint>.Zero).AsUInt64().ToScalar();
		}

		private static Vector4 smethod_3229(Vector4 P_0, float P_1)
		{
			return new Vector4(P_0.X * P_1, P_0.Y * P_1, P_0.Z * P_1, P_0.W);
		}

		private void method_1769(Vector2 P_0, float P_1, Vector4 P_2, Vector2 P_3, float P_4, float P_5, float P_6, float P_7)
		{
			if (!(P_1 > 0.0001f))
			{
				P_1 = 0.0001f;
			}
			float num = (P_0.X - @float) * P_6 - 1f;
			float num2 = 1f - (P_0.Y - float_0) * P_7;
			ref Struct311 reference = ref array[int_1++];
			reference.vector4 = new Vector4(num * P_1, num2 * P_1, 0.01f, P_1);
			reference.@ulong = smethod_3228(P_2);
			reference.vector2 = ((P_5 == 2f) ? new Vector2(P_4, 0f) : P_3);
			reference.@float = P_5;
		}

		private unsafe void method_1770()
		{
			int num = Marshal.SizeOf<Struct311>();
			if (iD3D11Buffer == null || int_0 < int_1)
			{
				iD3D11Buffer?.Dispose();
				int_0 = Math.Max(4096, int_1 + int_1 / 8);
				iD3D11Buffer = iD3D11Device.CreateBuffer(new BufferDescription((uint)(int_0 * num), BindFlags.VertexBuffer, ResourceUsage.Dynamic, CpuAccessFlags.Write));
			}
			MappedSubresource mappedSubresource = iD3D11DeviceContext1.Map(iD3D11Buffer, MapMode.WriteDiscard);
			try
			{
				fixed (Struct311* source = array)
				{
					Buffer.MemoryCopy(source, (void*)mappedSubresource.DataPointer, (long)int_0 * (long)num, (long)int_1 * (long)num);
				}
			}
			finally
			{
				iD3D11DeviceContext1.Unmap(iD3D11Buffer, 0u);
			}
		}

		private void method_1771(int P_0, int P_1)
		{
			int num = Math.Min(1024, P_0);
			int num2 = Math.Min(704, P_1);
			if (iD2D1Bitmap1 != null && num == int_4 && num2 == int_5)
			{
				return;
			}
			method_1775();
			int_4 = num;
			int_5 = num2;
			iD3D11Texture2D_1 = iD3D11Device.CreateTexture2D(new Texture2DDescription(Format.B8G8R8A8_UNorm, (uint)num, (uint)num2, 1u, 1u, BindFlags.ShaderResource | BindFlags.RenderTarget));
			ID3D11Texture2D resource = iD3D11Texture2D_1;
			if (@int > 1)
			{
				iD3D11Texture2D = iD3D11Device.CreateTexture2D(new Texture2DDescription(Format.B8G8R8A8_UNorm, (uint)num, (uint)num2, 1u, 1u, BindFlags.RenderTarget, ResourceUsage.Default, CpuAccessFlags.None, (uint)@int));
				resource = iD3D11Texture2D;
			}
			iD3D11RenderTargetView = iD3D11Device.CreateRenderTargetView(resource);
			iD3D11Texture2D_0 = iD3D11Device.CreateTexture2D(new Texture2DDescription(Format.D32_Float, (uint)num, (uint)num2, 1u, 1u, BindFlags.DepthStencil, ResourceUsage.Default, CpuAccessFlags.None, (uint)@int));
			iD3D11DepthStencilView = iD3D11Device.CreateDepthStencilView(iD3D11Texture2D_0);
			using IDXGISurface surface = iD3D11Texture2D_1.QueryInterface<IDXGISurface>();
			iD2D1Bitmap1 = iD2D1DeviceContext.CreateBitmapFromDxgiSurface(surface, new BitmapProperties1(new PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96f, 96f, BitmapOptions.None));
		}

		private ID3D11ShaderResourceView method_1772(Class691 P_0)
		{
			ref(ID3D11Texture2D, ID3D11ShaderResourceView, long) valueRefOrNullRef = ref CollectionsMarshal.GetValueRefOrNullRef(dictionary_2, P_0);
			if (!Unsafe.IsNullRef(in valueRefOrNullRef))
			{
				valueRefOrNullRef.Item3 = @long;
				return valueRefOrNullRef.Item2;
			}
			if (dictionary_2.Count > 256)
			{
				method_1773();
			}
			GCHandle gCHandle = GCHandle.Alloc(P_0.method_1798(), GCHandleType.Pinned);
			try
			{
				ID3D11Texture2D iD3D11Texture2D = iD3D11Device.CreateTexture2D(new Texture2DDescription(Format.B8G8R8A8_UNorm, (uint)P_0.method_1796(), (uint)P_0.method_1797(), 1u, 1u, BindFlags.ShaderResource, ResourceUsage.Immutable), new SubresourceData[1]
				{
					new SubresourceData(gCHandle.AddrOfPinnedObject(), (uint)(P_0.method_1796() * 4))
				});
				ID3D11ShaderResourceView iD3D11ShaderResourceView = iD3D11Device.CreateShaderResourceView(iD3D11Texture2D);
				dictionary_2[P_0] = (iD3D11Texture2D, iD3D11ShaderResourceView, @long);
				return iD3D11ShaderResourceView;
			}
			finally
			{
				gCHandle.Free();
			}
		}

		private void method_1773()
		{
			foreach (var value in dictionary_2.Values)
			{
				var (iD3D11Texture2D, _, _) = value;
				value.Srv.Dispose();
				iD3D11Texture2D.Dispose();
			}
			dictionary_2.Clear();
		}

		private void method_1774()
		{
			long_0 = @long;
			list_1_2.Clear();
			Class691 key;
			foreach (KeyValuePair<Class691, (ID3D11Texture2D, ID3D11ShaderResourceView, long)> item3 in dictionary_2)
			{
				item3.Deconstruct(out key, out var value);
				Class691 item = key;
				(ID3D11Texture2D, ID3D11ShaderResourceView, long) tuple = value;
				if (@long - tuple.Item3 > 30000)
				{
					list_1_2.Add(item);
				}
			}
			foreach (Class691 item4 in list_1_2)
			{
				(ID3D11Texture2D Tex, ID3D11ShaderResourceView Srv, long Used) tuple2 = dictionary_2[item4];
				tuple2.Srv.Dispose();
				tuple2.Tex.Dispose();
				dictionary_2.Remove(item4);
			}
			list_1_2.Clear();
			foreach (KeyValuePair<Class691, List<int>> item5 in dictionary_2_0)
			{
				item5.Deconstruct(out key, out var value2);
				Class691 item2 = key;
				if (value2.Count == 0)
				{
					list_1_2.Add(item2);
				}
			}
			foreach (Class691 item6 in list_1_2)
			{
				dictionary_2_0.Remove(item6);
			}
			list_1_2.Clear();
		}

		private void method_1775()
		{
			if (iD2D1Bitmap1 != null)
			{
				GpuTrimmer.Released();
			}
			iD2D1Bitmap1?.Dispose();
			iD2D1Bitmap1 = null;
			iD3D11RenderTargetView?.Dispose();
			iD3D11RenderTargetView = null;
			iD3D11DepthStencilView?.Dispose();
			iD3D11DepthStencilView = null;
			iD3D11Texture2D?.Dispose();
			iD3D11Texture2D = null;
			iD3D11Texture2D_0?.Dispose();
			iD3D11Texture2D_0 = null;
			iD3D11Texture2D_1?.Dispose();
			iD3D11Texture2D_1 = null;
			int_4 = (int_5 = 0);
		}

		public void Dispose()
		{
			method_1775();
			method_1773();
			iD3D11Buffer?.Dispose();
			iD3D11SamplerState.Dispose();
			iD3D11RasterizerState.Dispose();
			iD3D11DepthStencilState_0.Dispose();
			iD3D11DepthStencilState.Dispose();
			iD3D11BlendState_0.Dispose();
			iD3D11BlendState.Dispose();
			iD3D11InputLayout.Dispose();
			iD3D11PixelShader.Dispose();
			iD3D11VertexShader.Dispose();
			iD3DDeviceContextState.Dispose();
			iD3D11DeviceContext1.Dispose();
		}
	}

	[CompilerGenerated]
	private static bool @bool = true;

	private static volatile bool bool_0;

	[ThreadStatic]
	private static Class677? class677;

	private const float @float = 0.01f;

	private const string @string = "\r\nTexture2D tex : register(t0);\r\nSamplerState smp : register(s0);\r\nstruct VSIn { float4 pos : POSITION; float4 col : COLOR; float2 uv : TEXCOORD0; float mode : TEXCOORD1; };\r\nstruct PSIn { float4 pos : SV_Position; float4 col : COLOR; float2 uv : TEXCOORD0; nointerpolation float mode : TEXCOORD1; };\r\nPSIn VS(VSIn i) { PSIn o; o.pos = i.pos; o.col = i.col * 2; o.uv = i.uv; o.mode = i.mode; return o; }\r\nfloat4 PS(PSIn i) : SV_Target\r\n{\r\n    if (i.mode > 2.5) return float4(0, 0, 0, 0);\r\n    if (i.mode > 1.5)\r\n    {\r\n        float f = saturate(i.uv.x);\r\n        f = f * f * (3 - 2 * f);\r\n        if (f < 0.004) discard;\r\n        return i.col * f;\r\n    }\r\n    if (i.mode > 0.5) return float4(tex.Sample(smp, i.uv).rgb * i.col.x, 1);\r\n    return saturate(i.col);\r\n}";

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_3224()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3225(bool P_0)
	{
		@bool = P_0;
	}

	public static bool smethod_3226(DirectRenderContext P_0, List<Struct294> P_1, double P_2)
	{
		if (smethod_3224() && !bool_0)
		{
			ID3D11Device d3DDevice = P_0.D3DDevice;
			if ((object)d3DDevice != null)
			{
				try
				{
					if (class677 == null || (object)class677.iD3D11Device != d3DDevice || (object)class677.iD2D1DeviceContext != P_0.DeviceContext)
					{
						class677?.Dispose();
						class677 = null;
						class677 = new Class677(d3DDevice, P_0.DeviceContext);
					}
					return class677.method_1763(P_0, P_1, (float)P_2);
				}
				catch (Exception)
				{
					bool_0 = true;
					try
					{
						class677?.Dispose();
					}
					catch
					{
					}
					class677 = null;
					return false;
				}
			}
		}
		return false;
	}

	internal static void smethod_3227()
	{
		ShaderCompiler.Precompile(StringDecryptor.Decode_1632(), StringDecryptor.Decode_1633(), (StringDecryptor.Decode_1634(), StringDecryptor.Decode_1635()), (StringDecryptor.Decode_1636(), StringDecryptor.Decode_1637()));
	}
}
