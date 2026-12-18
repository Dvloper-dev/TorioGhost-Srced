using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace TorioClient.GUI.Overlay.Direct2D;

internal static class ShaderCompiler
{
	internal static readonly ConcurrentDictionary<(string Name, string Entry, string Target), Lazy<byte[]>> Cache = new ConcurrentDictionary<(string, string, string), Lazy<byte[]>>();

	internal const uint OptimizationLevel3 = 32768u;

	public static byte[] Compile(string source, string entry, string target, string name)
	{
		return Cache.GetOrAdd((name, entry, target), ((string Name, string Entry, string Target) _) => new Lazy<byte[]>(() => CompileNow(source, entry, target, name))).Value;
	}

	public static void Precompile(string source, string name, params (string Entry, string Target)[] shaders)
	{
		for (int i = 0; i < shaders.Length; i++)
		{
			var (text, text2) = shaders[i];
			try
			{
				Compile(source, text, text2, name);
			}
			catch (Exception)
			{
				Cache.TryRemove((name, text, text2), out Lazy<byte[]> _);
			}
		}
	}

	[DllImport("d3dcompiler_47.dll", CharSet = CharSet.Ansi, ExactSpelling = true)]
	internal static extern int D3DCompile(byte[] srcData, nuint srcDataSize, string? sourceName, nint defines, nint include, string entryPoint, string target, uint flags1, uint flags2, out nint code, out nint errorMsgs);

	internal static byte[] CompileNow(string source, string entry, string target, string name)
	{
		byte[] bytes = Encoding.ASCII.GetBytes(source);
		nint code;
		nint errorMsgs;
		int num = D3DCompile(bytes, (nuint)bytes.Length, name, 0, 0, entry, target, 32768u, 0u, out code, out errorMsgs);
		try
		{
			if (num < 0 || code == 0)
			{
				string text;
				if (errorMsgs == 0)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2532());
					defaultInterpolatedStringHandler.AppendFormatted(num, StringDecryptor.Decode_2533());
					text = defaultInterpolatedStringHandler.ToStringAndClear();
				}
				else
				{
					text = Encoding.ASCII.GetString(BlobBytes(errorMsgs));
				}
				string text2 = default!;
				throw new InvalidOperationException(StringDecryptor.Decode_2555() + entry + StringDecryptor.Decode_2556() + text2);
			}
			return BlobBytes(code);
		}
		finally
		{
			Release(code);
			Release(errorMsgs);
		}
	}

	internal unsafe static byte[] BlobBytes(nint blob)
	{
		nint num = *(nint*)blob;
		delegate* unmanaged[Stdcall]<nint, nint> delegate_002A = (delegate* unmanaged[Stdcall]<nint, nint>)(*(IntPtr*)(num + (nint)3 * (nint)sizeof(nint)));
		delegate* unmanaged[Stdcall]<nint, nuint> delegate_002A2 = (delegate* unmanaged[Stdcall]<nint, nuint>)(*(IntPtr*)(num + (nint)4 * (nint)sizeof(nint)));
		nint source = delegate_002A(blob);
		int num2 = (int)delegate_002A2(blob);
		byte[] array = new byte[num2];
		Marshal.Copy(source, array, 0, num2);
		return array;
	}

	internal unsafe static void Release(nint com)
	{
		if (com != 0)
		{
			((delegate* unmanaged[Stdcall]<nint, uint>)(*(IntPtr*)((nint)(*(IntPtr*)com) + (nint)2 * (nint)sizeof(nint))))(com);
		}
	}
}
