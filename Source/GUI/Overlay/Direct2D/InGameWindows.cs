using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using SharpGen.Runtime;
using Vortice;
using Vortice.DCommon;
using Vortice.DXGI;
using Vortice.Direct2D1;
using Vortice.Direct3D;
using Vortice.Direct3D11;
using Vortice.Mathematics;
using ns3;

namespace TorioClient.GUI.Overlay.Direct2D;

internal static class InGameWindows
{
	private struct UpdateInfo
	{
		public int Size;

		public nint DcDst;

		public unsafe int* PtDst;

		public unsafe int* SizeDst;

		public nint DcSrc;

		public unsafe int* PtSrc;

		public uint Key;

		public unsafe uint* Blend;

		public uint Flags;

		public unsafe int* Dirty;
	}

	private sealed class Layered
	{
		public nint Hwnd;

		public nint Root;

		public int Width;

		public int Height;

		public bool Complete;

		public ID2D1Bitmap1? Bitmap;

		public int Left;

		public int Top;

		public int Right;

		public int Bottom;

		public int Version;

		public readonly object Gate = new object();

		public byte Alpha = byte.MaxValue;

		public volatile bool Masked;

		public nint Mask;

		public nint MaskDc;

		public nint MaskBits;

		public int MaskWidth;

		public int MaskHeight;

		public long AskedAt;

		public void Drop()
		{
			Bitmap?.Dispose();
			Bitmap = null;
			Left = (Top = (Right = (Bottom = 0)));
			Complete = false;
		}

		public void FreeMask()
		{
			if (MaskDc != IntPtr.Zero)
			{
				DeleteDC(MaskDc);
			}
			if (Mask != IntPtr.Zero)
			{
				Class937.smethod_4383(Mask);
			}
			Mask = (MaskDc = (MaskBits = IntPtr.Zero));
		}
	}

	private const byte Hidden = 1;

	private const uint UlwAlpha = 2u;

	private const uint GaRootOwner = 3u;

	private const uint GwHwndNext = 2u;

	private const int GuiFadeMs = 600;

	private const int RefreshMs = 200;

	private const int StuckMs = 1000;

	private const int AskMs = 100;

	private const int ReleaseMs = 3000;

	private const int MaxFailures = 3;

	private static readonly ConcurrentDictionary<nint, Layered> _windows = new ConcurrentDictionary<nint, Layered>();

	private static readonly object _gpu = new object();

	private static ID3D11Device? _d3d;

	private static ID3D11DeviceContext? _d3dContext;

	private static ID2D1Factory1? _factory;

	private static ID2D1Device? _d2dDevice;

	private static ID2D1DeviceContext? _d2d;

	private static readonly AutoResetEvent _changed = new AutoResetEvent(initialState: false);

	private static readonly object _startLock = new object();

	private static Thread? _thread;

	private static volatile bool _active;

	private static volatile nint _mainWindow;

	private static long _guiShownAt = -600L;

	private static bool _hooked;

	private unsafe static delegate* unmanaged<nint, UpdateInfo*, int> _updateIndirect;

	private unsafe static delegate* unmanaged<nint, nint, int*, int*, nint, int*, uint, uint*, uint, int> _update;

	public static bool Drawing => _active;

	public unsafe static void Hook()
	{
		if (_hooked)
		{
			return;
		}
		try
		{
			nint num = Class937.smethod_4351(StringDecryptor.Decode_2536());
			if (num == IntPtr.Zero)
			{
				num = NativeLibrary.Load(StringDecryptor.Decode_2536(), typeof(Visual).Assembly, null);
			}
			nint handle = NativeLibrary.Load(StringDecryptor.Decode_2537());
			_updateIndirect = (delegate* unmanaged<nint, UpdateInfo*, int>)NativeLibrary.GetExport(handle, StringDecryptor.Decode_2538());
			_update = (delegate* unmanaged<nint, nint, int*, int*, nint, int*, uint, uint*, uint, int>)NativeLibrary.GetExport(handle, StringDecryptor.Decode_2539());
			nint num2 = MakeLookup(NativeLibrary.GetExport(NativeLibrary.Load(StringDecryptor.Decode_2540()), StringDecryptor.Decode_2541()), (nint)_updateIndirect, (nint)(delegate*<nint, UpdateInfo*, int>)(&OnUpdateIndirect));
			_hooked = num2 != IntPtr.Zero && (ReplaceImport(num, StringDecryptor.Decode_2541(), num2) & ReplaceImport(num, StringDecryptor.Decode_2539(), (nint)(delegate*<nint, nint, int*, int*, nint, int*, uint, uint*, uint, int>)(&OnUpdate)));
			_ = _hooked;
		}
		catch (Exception)
		{
		}
	}

	private unsafe static bool ReplaceImport(nint module, string name, nint to)
	{
		int num = *(int*)(module + 60);
		int num2 = *(int*)(module + num + 24 + 112 + 8);
		if (num2 == 0)
		{
			return false;
		}
		for (byte* ptr = (byte*)(module + num2); ((int*)ptr)[3] != 0; ptr += 20)
		{
			if (*(int*)ptr == 0)
			{
				continue;
			}
			long* ptr2 = (long*)(module + *(int*)ptr);
			long* ptr3 = (long*)(module + ((int*)ptr)[4]);
			for (int i = 0; ptr2[i] != 0L; i++)
			{
				if (ptr2[i] >= 0 && !(Marshal.PtrToStringAnsi(module + (nint)ptr2[i] + 2) != name))
				{
					if (!VirtualProtect((nint)(ptr3 + i), 8u, 4u, out var old))
					{
						return false;
					}
					ptr3[i] = to;
					VirtualProtect((nint)(ptr3 + i), 8u, old, out var _);
					return true;
				}
			}
		}
		return false;
	}

	private static nint MakeLookup(nint getProcAddress, nint theirs, nint ours)
	{
		byte[] array = new byte[46]
		{
			72, 131, 236, 40, 72, 184, 0, 0, 0, 0,
			0, 0, 0, 0, 255, 208, 72, 185, 0, 0,
			0, 0, 0, 0, 0, 0, 72, 57, 200, 117,
			10, 72, 184, 0, 0, 0, 0, 0, 0, 0,
			0, 72, 131, 196, 40, 195
		};
		BitConverter.GetBytes(getProcAddress).CopyTo(array, 6);
		BitConverter.GetBytes(theirs).CopyTo(array, 18);
		BitConverter.GetBytes(ours).CopyTo(array, 33);
		nint num = VirtualAlloc(IntPtr.Zero, (nuint)array.Length, 12288u, 4u);
		if (num == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		Marshal.Copy(array, 0, num, array.Length);
		if (!VirtualProtect(num, (nuint)array.Length, 32u, out var _))
		{
			return IntPtr.Zero;
		}
		return num;
	}

	[UnmanagedCallersOnly]
	private unsafe static int OnUpdateIndirect(nint hwnd, UpdateInfo* info)
	{
		if (info == null || info->Blend == null || (info->Flags & 2) == 0)
		{
			return _updateIndirect(hwnd, info);
		}
		return Give(hwnd, *info);
	}

	[UnmanagedCallersOnly]
	private unsafe static int OnUpdate(nint hwnd, nint dcDst, int* ptDst, int* size, nint dcSrc, int* ptSrc, uint key, uint* blend, uint flags)
	{
		if (blend == null || (flags & 2) == 0)
		{
			return _update(hwnd, dcDst, ptDst, size, dcSrc, ptSrc, key, blend, flags);
		}
		return Give(hwnd, new UpdateInfo
		{
			Size = sizeof(UpdateInfo),
			DcDst = dcDst,
			PtDst = ptDst,
			SizeDst = size,
			DcSrc = dcSrc,
			PtSrc = ptSrc,
			Key = key,
			Blend = blend,
			Flags = flags
		});
	}

	private static uint WithAlpha(uint blend, byte alpha)
	{
		return (blend & 0xFF00FFFFu) | (uint)(alpha << 16);
	}

	private unsafe static int Give(nint hwnd, UpdateInfo info)
	{
		Layered orAdd = _windows.GetOrAdd(hwnd, (nint h) => new Layered
		{
			Hwnd = h,
			Root = GetAncestorOrSelf(h)
		});
		lock (orAdd.Gate)
		{
			bool flag = Take(orAdd, info.DcSrc, info.PtSrc, info.SizeDst, info.Dirty);
			if (flag && TakesMouse(hwnd) && info.DcSrc != IntPtr.Zero)
			{
				bool flag2 = !orAdd.Masked || orAdd.Mask == IntPtr.Zero || orAdd.MaskWidth != orAdd.Width || orAdd.MaskHeight != orAdd.Height;
				int* ptr = stackalloc int[4];
				if (MakeMask(orAdd, info.DcSrc, flag2 ? null : info.Dirty, ptr))
				{
					if (!flag2 && ptr[3] <= ptr[1] && InPlace(hwnd, info.PtDst, info.SizeDst))
					{
						return 1;
					}
					info.DcSrc = orAdd.MaskDc;
					info.Dirty = ((flag2 || ptr[3] <= ptr[1]) ? null : ptr);
					orAdd.Masked = true;
					orAdd.Alpha = byte.MaxValue;
					return _updateIndirect(hwnd, &info);
				}
			}
			if (orAdd.Masked && info.DcSrc != IntPtr.Zero)
			{
				info.Dirty = null;
				orAdd.Masked = false;
				orAdd.FreeMask();
			}
			if (orAdd.Masked)
			{
				return _updateIndirect(hwnd, &info);
			}
			orAdd.Alpha = (byte)(flag ? 1 : byte.MaxValue);
			uint num = ((orAdd.Alpha == byte.MaxValue) ? (*info.Blend) : WithAlpha(*info.Blend, orAdd.Alpha));
			info.Blend = &num;
			return _updateIndirect(hwnd, &info);
		}
	}

	private unsafe static bool InPlace(nint hwnd, int* at, int* size)
	{
		if (Class937.smethod_4297(hwnd, out var @struct) && (at == null || (*at == @struct.@int && at[1] == @struct.int_0)))
		{
			if (size != null)
			{
				if (*size == @struct.int_1 - @struct.@int)
				{
					return size[1] == @struct.int_2 - @struct.int_0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool TakesMouse(nint hwnd)
	{
		return ((ulong)Class937.smethod_4286(hwnd, -20) & 0x20uL) == 0;
	}

	private unsafe static bool Take(Layered w, nint dc, int* from, int* size, int* dirty)
	{
		try
		{
			bool flag = _d2d != null && BelongsInGame(w);
			if (dc != IntPtr.Zero && (flag || w.Complete))
			{
				lock (_gpu)
				{
					if (flag && _d2d != null && (from == null || (*from | from[1]) == 0))
					{
						Store(w, dc, size, dirty);
					}
					else
					{
						w.Drop();
					}
					w.Version++;
				}
			}
			if (flag)
			{
				_changed.Set();
			}
			return _active && flag && w.Complete;
		}
		catch (Exception ex)
		{
			Class918.smethod_4230(ex, StringDecryptor.Decode_2542(), 249, StringDecryptor.Decode_2117());
			lock (_gpu)
			{
				w.Complete = false;
			}
			return false;
		}
	}

	private unsafe static bool Pixels(nint dc, out nint bits, out int width, out int height, out int stride)
	{
		byte* ptr = stackalloc byte[104];
		int num;
		if (GetObjectW(GetCurrentObject(dc, 7u), 104, ptr) == 104 && *(IntPtr*)(ptr + 24) != (IntPtr)IntPtr.Zero)
		{
			num = ((((short*)ptr)[9] == 32) ? 1 : 0);
			if (num != 0)
			{
				nint num2 = *(nint*)(ptr + 24);
				int num3 = ((int*)ptr)[1];
				int num4 = ((int*)ptr)[2];
				int num5 = ((int*)ptr)[3];
				bits = num2;
				width = num3;
				height = num4;
				stride = num5;
				return (byte)num != 0;
			}
		}
		else
		{
			num = 0;
		}
		bits = 0;
		width = 0;
		height = 0;
		stride = 0;
		return (byte)num != 0;
	}

	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	private unsafe static bool MakeMask(Layered w, nint dc, int* dirty, int* changed)
	{
		ref int reference = ref *changed;
		ref int reference2 = ref changed[1];
		ref int reference3 = ref changed[2];
		int* num = changed + 3;
		reference = 0;
		reference2 = 0;
		reference3 = 0;
		*num = 0;
		if (!Pixels(dc, out var bits, out var width, out var height, out var stride) || w.Width > width || w.Height > height)
		{
			return false;
		}
		int width2 = w.Width;
		int num2 = w.Height;
		int num3 = width2;
		int num4 = 0;
		int num5 = 0;
		if (w.Mask == IntPtr.Zero || w.MaskWidth != num3 || w.MaskHeight != num2)
		{
			w.FreeMask();
			int* ptr = stackalloc int[11];
			new Span<int>(ptr, 11).Clear();
			reference3 = ref *ptr;
			reference2 = ref ptr[1];
			reference = ref ptr[2];
			int* num6 = ptr + 3;
			int num7 = num3;
			int num8 = -num2;
			reference3 = 40;
			reference2 = num7;
			reference = num8;
			*num6 = 2097153;
			w.Mask = CreateDIBSection(IntPtr.Zero, ptr, 0u, out w.MaskBits, IntPtr.Zero, 0u);
			w.MaskDc = CreateCompatibleDC(IntPtr.Zero);
			if (w.Mask == IntPtr.Zero || w.MaskDc == IntPtr.Zero || SelectObject(w.MaskDc, w.Mask) == IntPtr.Zero)
			{
				w.FreeMask();
				return false;
			}
			num8 = num3;
			num7 = num2;
			w.MaskWidth = num8;
			w.MaskHeight = num7;
		}
		else if (dirty != null)
		{
			int num9 = Math.Max(0, *dirty);
			int num10 = Math.Max(0, dirty[1]);
			int num11 = Math.Min(num3, dirty[2]);
			num2 = Math.Min(num2, dirty[3]);
			num3 = num11;
			num4 = num10;
			num5 = num9;
		}
		if (num3 <= num5)
		{
			return true;
		}
		Vector<uint> vector = new Vector<uint>(4278190080u);
		Vector<uint> left = new Vector<uint>(16777216u);
		int num12 = -1;
		int num13 = -1;
		int num14 = num3 - num5;
		for (int i = num4; i < num2; i++)
		{
			uint* ptr2 = (uint*)(bits + (nint)i * (nint)stride + (nint)num5 * (nint)4);
			uint* ptr3 = (uint*)(w.MaskBits + (nint)((long)((nint)i * (nint)w.MaskWidth) * 4L) + (nint)num5 * (nint)4);
			Vector<uint> zero = Vector<uint>.Zero;
			uint num15 = 0u;
			int j;
			for (j = 0; j <= num14 - Vector<uint>.Count; j += Vector<uint>.Count)
			{
				Vector<uint> vector2 = Vector.AndNot(left, Vector.Equals(Vector.Load(ptr2 + j) & vector, Vector<uint>.Zero));
				zero |= vector2 ^ Vector.Load(ptr3 + j);
				vector2.Store(ptr3 + j);
			}
			for (; j < num14; j++)
			{
				uint num16 = ((ptr2[j] >> 24 != 0) ? 16777216u : 0u);
				num15 |= num16 ^ ptr3[j];
				ptr3[j] = num16;
			}
			if (num15 != 0 || !(zero == Vector<uint>.Zero))
			{
				if (num12 < 0)
				{
					num12 = i;
				}
				num13 = i;
			}
		}
		if (num12 >= 0)
		{
			reference = ref *changed;
			reference2 = ref changed[1];
			reference3 = ref changed[2];
			int* num17 = changed + 3;
			int num7 = num5;
			int num8 = num12;
			int num18 = num3;
			int num19 = num13 + 1;
			reference = num7;
			reference2 = num8;
			reference3 = num18;
			*num17 = num19;
		}
		return true;
	}

	private unsafe static void Store(Layered w, nint dc, int* size, int* dirty)
	{
		if (!Pixels(dc, out var bits, out var width, out var height, out var stride))
		{
			w.Drop();
			return;
		}
		if (size != null)
		{
			width = Math.Min(width, *size);
			height = Math.Min(height, size[1]);
		}
		int num = 0;
		int num2 = 0;
		int num3 = width;
		int num4 = height;
		if (width != w.Width || height != w.Height)
		{
			w.Drop();
		}
		int width2 = width;
		int height2 = height;
		w.Width = width2;
		w.Height = height2;
		if (w.Complete && dirty != null)
		{
			int num5 = Math.Max(0, *dirty);
			int num6 = Math.Max(0, dirty[1]);
			int num7 = Math.Min(width, dirty[2]);
			num4 = Math.Min(height, dirty[3]);
			num3 = num7;
			num2 = num6;
			num = num5;
			if (num3 <= num || num4 <= num2)
			{
				return;
			}
		}
		if ((num < w.Left || num2 < w.Top || num3 > w.Right || num4 > w.Bottom) && Grow(w, bits, stride, num, num2, num3, num4))
		{
			int left = w.Left;
			int top = w.Top;
			int right = w.Right;
			num4 = w.Bottom;
			num3 = right;
			num2 = top;
			num = left;
		}
		int num8 = Math.Max(num, w.Left);
		int num9 = Math.Max(num2, w.Top);
		int num10 = Math.Min(num3, w.Right);
		num4 = Math.Min(num4, w.Bottom);
		num3 = num10;
		num2 = num9;
		num = num8;
		if (w.Bitmap != null && num3 > num && num4 > num2)
		{
			w.Bitmap.CopyFromMemory(new Rectangle(num - w.Left, num2 - w.Top, num3 - num, num4 - num2), new ReadOnlySpan<byte>((void*)(bits + (nint)num2 * (nint)stride + num * 4), (num4 - num2 - 1) * stride + (num3 - num) * 4), (uint)stride).CheckError();
		}
		w.Complete = true;
	}

	private unsafe static bool Grow(Layered w, nint bits, int stride, int l, int t, int r, int b)
	{
		int num = int.MaxValue;
		int num2 = -1;
		int num3 = 0;
		int num4 = 0;
		for (int i = t; i < b; i++)
		{
			ReadOnlySpan<uint> span = new ReadOnlySpan<uint>((void*)(bits + (nint)i * (nint)stride + l * 4), r - l);
			int num5 = span.IndexOfAnyExcept(0u);
			if (num5 >= 0)
			{
				if (num2 < 0)
				{
					num2 = i;
				}
				num4 = i + 1;
				num = Math.Min(num, l + num5);
				num3 = Math.Max(num3, l + span.LastIndexOfAnyExcept(0u) + 1);
			}
		}
		if (num2 < 0)
		{
			return false;
		}
		if (w.Bitmap != null)
		{
			if (num >= w.Left && num2 >= w.Top && num3 <= w.Right && num4 <= w.Bottom)
			{
				return false;
			}
			int num6 = Math.Min(num, w.Left);
			int num7 = Math.Min(num2, w.Top);
			int num8 = Math.Max(num3, w.Right);
			num4 = Math.Max(num4, w.Bottom);
			num3 = num8;
			num2 = num7;
			num = num6;
		}
		int num9 = num & -128;
		int num10 = num2 & -128;
		int num11 = Math.Min(w.Width, (num3 + 127) & -128);
		num4 = Math.Min(w.Height, (num4 + 127) & -128);
		num3 = num11;
		num2 = num10;
		num = num9;
		w.Bitmap?.Dispose();
		w.Bitmap = null;
		w.Bitmap = _d2d.CreateBitmap(new SizeI(num3 - num, num4 - num2), IntPtr.Zero, 0u, new BitmapProperties1(new Vortice.DCommon.PixelFormat(Format.B8G8R8A8_UNorm, Vortice.DCommon.AlphaMode.Premultiplied), 96f, 96f, BitmapOptions.None));
		int left = num;
		int top = num2;
		int right = num3;
		int bottom = num4;
		w.Left = left;
		w.Top = top;
		w.Right = right;
		w.Bottom = bottom;
		return true;
	}

	private static nint GetAncestorOrSelf(nint hwnd)
	{
		nint num = Class937.smethod_4296(hwnd, 3u);
		if (num == IntPtr.Zero)
		{
			return hwnd;
		}
		return num;
	}

	private static bool BelongsInGame(Layered w)
	{
		if (w.Root != _mainWindow)
		{
			return true;
		}
		GuiOverlayManager instance = GuiOverlayManager.Instance;
		if (instance.OverlayModeEnabled)
		{
			if (!instance.OverlayShown)
			{
				return Environment.TickCount64 - Interlocked.Read(in _guiShownAt) < 600;
			}
			return true;
		}
		return false;
	}

	public static void SetMainWindow(nint hwnd)
	{
		_mainWindow = hwnd;
	}

	public static void Start()
	{
		if (!_hooked || _thread != null)
		{
			return;
		}
		lock (_startLock)
		{
			if (_thread == null)
			{
				_thread = new Thread(Run)
				{
					IsBackground = true,
					Name = StringDecryptor.Decode_2543()
				};
				_thread.Start();
			}
		}
	}

	public static void Wake()
	{
		_changed.Set();
	}

	private static void Run()
	{
		InGameFrames frames = null;
		List<(nint Hwnd, int X, int Y, int Version)> drawn = new List<(nint, int, int, int)>();
		List<(nint, int, int, int)> list = new List<(nint, int, int, int)>();
		List<(Layered, int, int)> list2 = new List<(Layered, int, int)>();
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		int num4 = 0;
		GpuTrimmer gpuTrimmer = new GpuTrimmer();
		while (true)
		{
			int num5 = 50;
			try
			{
				long tickCount = Environment.TickCount64;
				if (GuiOverlayManager.Instance.OverlayShown)
				{
					Interlocked.Exchange(ref _guiShownAt, tickCount);
				}
				RemoveClosed();
				(int, int, int, int)? tuple = (InGameOverlay.Use(1) ? Class900.sproperty_12.method_2245() : (((int, int, int, int)?)null));
				if (!tuple.HasValue)
				{
					goto IL_00a9;
				}
				(int, int, int, int) valueOrDefault = tuple.GetValueOrDefault();
				if (valueOrDefault.Item3 < 100 || valueOrDefault.Item4 < 100)
				{
					goto IL_00a9;
				}
				num = tickCount;
				num5 = 8;
				lock (_gpu)
				{
					if (_d2d == null)
					{
						MakeDevice();
					}
				}
				FindShown(list2, valueOrDefault, tickCount);
				if (list2.Count == 0)
				{
					if (frames != null && drawn.Count > 0)
					{
						frames.Hide();
						drawn.Clear();
						num2 = tickCount;
					}
					if (frames != null && tickCount - num2 > 3000)
					{
						frames.Dispose();
						frames = null;
					}
					num3 = tickCount;
					ApplyAlpha();
					goto IL_03ba;
				}
				if (frames != null && (frames.Width != valueOrDefault.Item3 || frames.Height != valueOrDefault.Item4))
				{
					frames.Dispose();
					frames = null;
					drawn.Clear();
				}
				lock (_gpu)
				{
					if (frames == null)
					{
						frames = new InGameFrames(1, _d3d, _d3dContext, _d2d, valueOrDefault.Item3, valueOrDefault.Item4, _gpu);
					}
				}
				list.Clear();
				foreach (var (layered, item, item2) in list2)
				{
					list.Add((layered.Hwnd, item, item2, layered.Version));
				}
				if (!Same(list, drawn))
				{
					int num6 = frames.Begin();
					if (num6 >= 0)
					{
						Draw(frames.Bitmap(num6), list2);
						if (!frames.Show(num6))
						{
							Class941.smethod_4504(2.0);
							continue;
						}
						List<(nint, int, int, int)> list3 = list;
						list = drawn;
						drawn = list3;
						num2 = (num3 = tickCount);
						_active = true;
						num5 = 2;
						goto IL_03ac;
					}
					num5 = 2;
					if (tickCount - num3 > 1000)
					{
						GiveBack();
					}
					goto IL_03ac;
				}
				num3 = tickCount;
				if (tickCount - num2 > 200)
				{
					frames.Refresh();
					num2 = tickCount;
				}
				goto IL_03ac;
				IL_03ac:
				if (_active)
				{
					ApplyAlpha();
				}
				goto IL_03ba;
				IL_03ba:
				num4 = 0;
				lock (_gpu)
				{
					gpuTrimmer.Tick(_d3d);
				}
				goto IL_0434;
				IL_00a9:
				GiveBack();
				frames?.Hide();
				drawn.Clear();
				if (_d2d != null && tickCount - num > 3000)
				{
					Free();
				}
				if (!InGameOverlay.Chosen && AllGivenBack())
				{
					Free();
					lock (_startLock)
					{
						if (!InGameOverlay.Chosen)
						{
							_thread = null;
							break;
						}
					}
				}
				goto IL_0434;
			}
			catch (Exception ex)
			{
				GiveBack();
				try
				{
					Free();
				}
				catch (Exception ex2)
				{
					Class918.smethod_4230(ex2, StringDecryptor.Decode_2542(), 489, StringDecryptor.Decode_2504());
				}
				if (++num4 >= 3)
				{
					InGameOverlay.GiveUp(ex.Message);
					num4 = 0;
				}
				num5 = 200;
				goto IL_0434;
			}
			IL_0434:
			if (num5 == 2)
			{
				Class941.smethod_4504(2.0);
			}
			else
			{
				_changed.WaitOne(num5);
			}
		}
		void Free()
		{
			frames?.Dispose();
			frames = null;
			drawn.Clear();
			lock (_gpu)
			{
				ReleaseDevice();
			}
		}
	}

	private static bool Same(List<(nint, int, int, int)> a, List<(nint, int, int, int)> b)
	{
		if (a.Count != b.Count)
		{
			return false;
		}
		for (int i = 0; i < a.Count; i++)
		{
			(nint, int, int, int) tuple = a[i];
			(nint, int, int, int) tuple2 = b[i];
			if (tuple.Item1 != tuple2.Item1 || tuple.Item2 != tuple2.Item2 || tuple.Item3 != tuple2.Item3 || tuple.Item4 != tuple2.Item4)
			{
				return false;
			}
		}
		return true;
	}

	private static void FindShown(List<(Layered W, int X, int Y)> shown, (int Left, int Top, int Width, int Height) g, long tick)
	{
		shown.Clear();
		int num = 0;
		foreach (Layered value2 in _windows.Values)
		{
			if (Class937.smethod_4304(value2.Hwnd))
			{
				num++;
			}
		}
		nint num2 = GetTopWindow(IntPtr.Zero);
		while (num2 != IntPtr.Zero && num > 0)
		{
			if (_windows.TryGetValue(num2, out Layered value) && Class937.smethod_4304(num2))
			{
				num--;
				if (BelongsInGame(value) && Class937.smethod_4297(num2, out var @struct))
				{
					if (!value.Complete)
					{
						AskAgain(value);
					}
					else if (@struct.@int < g.Left + g.Width && @struct.int_1 > g.Left && @struct.int_0 < g.Top + g.Height && @struct.int_2 > g.Top)
					{
						shown.Add((value, @struct.@int - g.Left, @struct.int_0 - g.Top));
					}
				}
			}
			num2 = GetWindow(num2, 2u);
		}
		shown.Reverse();
	}

	private static void Draw(ID2D1Bitmap1 target, List<(Layered W, int X, int Y)> shown)
	{
		lock (_gpu)
		{
			ID2D1DeviceContext d2d = _d2d;
			d2d.Target = target;
			d2d.BeginDraw();
			d2d.Clear(new Color4(0f, 0f, 0f, 0f));
			foreach (var (layered, num, num2) in shown)
			{
				if (layered.Bitmap != null)
				{
					d2d.DrawBitmap(layered.Bitmap, new RawRectF(num + layered.Left, num2 + layered.Top, num + layered.Right, num2 + layered.Bottom), 1f, BitmapInterpolationMode.NearestNeighbor, null);
				}
			}
			Result result = d2d.EndDraw();
			d2d.Target = null;
			result.CheckError();
		}
	}

	private static void GiveBack()
	{
		_active = false;
		ApplyAlpha();
	}

	private unsafe static void ApplyAlpha()
	{
		foreach (Layered value in _windows.Values)
		{
			bool flag = _active && value.Complete && BelongsInGame(value);
			if ((flag == value.Masked && (flag || value.Alpha == byte.MaxValue)) || (flag && value.Alpha == 1 && !TakesMouse(value.Hwnd)) || !Monitor.TryEnter(value.Gate))
			{
				continue;
			}
			try
			{
				flag = _active && value.Complete && BelongsInGame(value);
				byte b = (byte)(flag ? 1 : byte.MaxValue);
				if (!value.Masked && value.Alpha != b)
				{
					uint num = WithAlpha(16777216u, b);
					UpdateInfo updateInfo = new UpdateInfo
					{
						Size = sizeof(UpdateInfo),
						Blend = &num,
						Flags = 2u
					};
					_updateIndirect(value.Hwnd, &updateInfo);
					value.Alpha = b;
				}
				bool num2;
				if (!flag)
				{
					num2 = value.Masked;
					goto IL_013b;
				}
				if (!value.Masked)
				{
					num2 = TakesMouse(value.Hwnd);
					goto IL_013b;
				}
				goto end_IL_0085;
				IL_013b:
				if (num2)
				{
					AskAgain(value);
				}
				end_IL_0085:;
			}
			finally
			{
				Monitor.Exit(value.Gate);
			}
		}
	}

	private static void AskAgain(Layered w)
	{
		long tickCount = Environment.TickCount64;
		if (tickCount - w.AskedAt >= 100)
		{
			w.AskedAt = tickCount;
			InvalidateRect(w.Hwnd, IntPtr.Zero, erase: false);
		}
	}

	private static bool AllGivenBack()
	{
		foreach (Layered value in _windows.Values)
		{
			if (value.Masked || value.Alpha != byte.MaxValue)
			{
				return false;
			}
		}
		return true;
	}

	private static void RemoveClosed()
	{
		foreach (KeyValuePair<nint, Layered> window in _windows)
		{
			window.Deconstruct(out var key, out var value);
			nint num = key;
			Layered layered = value;
			if (!Class937.smethod_4305(num))
			{
				if (!_windows.TryRemove(num, out value))
				{
					continue;
				}
				lock (layered.Gate)
				{
					layered.FreeMask();
					lock (_gpu)
					{
						layered.Drop();
					}
				}
			}
			else if (layered.Mask != IntPtr.Zero && !Class937.smethod_4304(num))
			{
				lock (layered.Gate)
				{
					layered.FreeMask();
				}
			}
		}
	}

	private static void MakeDevice()
	{
		D3D11.D3D11CreateDevice((IDXGIAdapter?)null, DriverType.Hardware, DeviceCreationFlags.BgraSupport, new Vortice.Direct3D.FeatureLevel[2]
		{
			Vortice.Direct3D.FeatureLevel.Level_11_1,
			Vortice.Direct3D.FeatureLevel.Level_11_0
		}, out _d3d, out _d3dContext).CheckError();
		using IDXGIDevice dxgiDevice = _d3d.QueryInterface<IDXGIDevice>();
		D2D1.D2D1CreateFactory<ID2D1Factory1>(FactoryType.MultiThreaded, out _factory).CheckError();
		_d2dDevice = _factory.CreateDevice(dxgiDevice);
		_d2d = _d2dDevice.CreateDeviceContext(DeviceContextOptions.None);
	}

	private static void ReleaseDevice()
	{
		foreach (Layered value in _windows.Values)
		{
			value.Drop();
		}
		_d2d?.Dispose();
		_d2d = null;
		_d2dDevice?.Dispose();
		_d2dDevice = null;
		_factory?.Dispose();
		_factory = null;
		_d3dContext?.Dispose();
		_d3dContext = null;
		_d3d?.Dispose();
		_d3d = null;
	}

	[DllImport("kernel32.dll")]
	private static extern nint VirtualAlloc(nint address, nuint size, uint type, uint protect);

	[DllImport("kernel32.dll")]
	private static extern bool VirtualProtect(nint address, nuint size, uint protect, out uint old);

	[DllImport("gdi32.dll")]
	private static extern nint GetCurrentObject(nint dc, uint type);

	[DllImport("gdi32.dll")]
	private unsafe static extern int GetObjectW(nint handle, int size, void* to);

	[DllImport("gdi32.dll")]
	private unsafe static extern nint CreateDIBSection(nint dc, int* info, uint usage, out nint bits, nint section, uint offset);

	[DllImport("gdi32.dll")]
	private static extern nint CreateCompatibleDC(nint dc);

	[DllImport("gdi32.dll")]
	private static extern bool DeleteDC(nint dc);

	[DllImport("gdi32.dll")]
	private static extern nint SelectObject(nint dc, nint handle);

	[DllImport("user32.dll")]
	private static extern nint GetTopWindow(nint parent);

	[DllImport("user32.dll")]
	private static extern nint GetWindow(nint hwnd, uint command);

	[DllImport("user32.dll")]
	private static extern bool InvalidateRect(nint hwnd, nint rect, bool erase);
}
