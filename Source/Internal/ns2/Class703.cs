using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns1;
using ns13;
using ns3;
using ns4;

namespace ns2;

internal static class Class703
{
	[CompilerGenerated]
	internal static class Class704
	{
		public static Class868.Delegate2 delegate2;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class705
	{
		public static readonly Class705 class705 = new Class705();

		public static Action action;

		public static Action action_0;

		internal void method_1818()
		{
			if (!@bool)
			{
				window?.Hide();
			}
		}

		internal void method_1819()
		{
			Class708 @class = new Class708();
			if (window != null)
			{
				window.Show();
				return;
			}
			(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
			if (tuple.HasValue)
			{
				(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
				double num = (double)tuple2.DpiX / 96.0;
				double num2 = (double)tuple2.DpiY / 96.0;
				@class.window = new Window
				{
					WindowStyle = WindowStyle.None,
					AllowsTransparency = true,
					ResizeMode = ResizeMode.NoResize,
					Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(1, 0, 0, 0)),
					Cursor = Cursors.None,
					ShowInTaskbar = false,
					ShowActivated = false,
					Topmost = true,
					WindowStartupLocation = WindowStartupLocation.Manual,
					Left = (double)tuple.Value.Item1 / num,
					Top = (double)tuple.Value.Item2 / num2,
					Width = (double)tuple.Value.Item3 / num,
					Height = (double)tuple.Value.Item4 / num2
				};
				@class.window.SourceInitialized += @class.method_1822;
				@class.window.Show();
				window = @class.window;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class706
	{
		public CancellationTokenSource cancellationTokenSource;

		internal Task? method_1820()
		{
			return smethod_3392(cancellationTokenSource.Token);
		}
	}

	[CompilerGenerated]
	internal sealed class Class707
	{
		public Dispatcher dispatcher;

		internal DispatcherOperation method_1821(Task _)
		{
			return dispatcher.BeginInvoke(new Action(Class705.class705.method_1818));
		}
	}

	[CompilerGenerated]
	internal sealed class Class708
	{
		public Window window;

		internal void method_1822(object? _, EventArgs P_1)
		{
			nint handle = new WindowInteropHelper(window).Handle;
			ProcessManager.smethod_4287(handle, -20, (nint)((ulong)ProcessManager.smethod_4286(handle, -20) | 0x8000000uL | 0x80));
			OverlayHelper.ApplyStreamProtection(handle, Class283.smethod_1536());
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct323
	{
		public float @float;
	}

	internal const string @string = "emote";

	internal const int @int = 8;

	internal const float @float = 230f;

	internal const float float_0 = 0.3f;

	internal const float float_1 = 0.15f;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static readonly object @object = new object();

	internal static volatile bool @bool;

	internal static Vector2 vector2;

	internal static int int_0 = -1;

	internal static volatile Class710? class710;

	internal static volatile int int_1;

	internal const float float_2 = 700f;

	internal static readonly object object_0 = new object();

	internal static Vector2 vector2_0;

	internal static IDisposable? iDisposable;

	internal static DateTime dateTime;

	internal static readonly object object_1 = new object();

	internal static Vector3? nullable_1;

	internal static Vector3? nullable_1_0;

	internal static Vector3 vector3;

	internal static Window? window;

	internal static bool bool_0;

	internal static bool bool_1;

	internal const float float_3 = 0.14f;

	internal static float float_4;

	internal static long @long;

	public static (Class710? Def, float T) sproperty_8
	{
		get
		{
			Class710 @class = class710;
			if (!(@class == null))
			{
				return (Def: @class, T: (float)(DateTime.UtcNow - dateTime).TotalSeconds);
			}
			return (Def: null, T: 0f);
		}
	}

	public static (Vector3 BodyDeg, bool BodyOn, Vector3 HeadDeg, bool HeadOn, Vector3 ShiftPx) sproperty_9
	{
		get
		{
			lock (object_1)
			{
				return (BodyDeg: nullable_1 ?? Vector3.Zero, BodyOn: nullable_1.HasValue, HeadDeg: nullable_1_0 ?? Vector3.Zero, HeadOn: nullable_1_0.HasValue, ShiftPx: vector3);
			}
		}
	}

	[SpecialName]
	public static bool smethod_3388()
	{
		return @bool;
	}

	[SpecialName]
	public static string smethod_3389()
	{
		Class7 @class = Class7.smethod_1();
		string text = @class.method_30(StringDecryptor.Decode_1706(), StringDecryptor.Decode_55());
		if (string.IsNullOrWhiteSpace(text) || text.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			text = @class.method_42(StringDecryptor.Decode_1706(), StringDecryptor.Decode_1707(), StringDecryptor.Decode_509());
		}
		return text;
	}

	internal static void smethod_3390(Vector3? P_0, Vector3? P_1, Vector3 P_2)
	{
		lock (object_1)
		{
			nullable_1 = P_0;
			nullable_1_0 = P_1;
			vector3 = new Vector3(0f - P_2.X, P_2.Y, 0f - P_2.Z);
		}
	}

	public static bool smethod_3391(bool P_0)
	{
		lock (@object)
		{
			Class703.cancellationTokenSource?.Cancel();
			Class703.cancellationTokenSource = null;
			HashHelper.smethod_2389(StringDecryptor.Decode_1313(), P_0);
			if (!P_0)
			{
				if (@bool)
				{
					smethod_3397();
				}
				if (bool_1)
				{
					ClientCore.smethod_534(StringDecryptor.Decode_1708(), false);
					bool_1 = false;
				}
				class710 = null;
				ClientCore.smethod_380(IntPtr.Zero, null);
				smethod_3390(null, null, Vector3.Zero);
				return true;
			}
			CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			Class703.cancellationTokenSource = cancellationTokenSource;
			Task.Run(() => smethod_3392(cancellationTokenSource.Token));
			return true;
		}
	}

	internal static async Task smethod_3392(CancellationToken P_0)
	{
		DateTime dateTime = DateTime.MinValue;
		Vector3? vector = null;
		nint num = IntPtr.Zero;
		Dictionary<string, List<nint>> dictionary = new Dictionary<string, List<nint>>(StringComparer.OrdinalIgnoreCase);
		Dictionary<nint, Vector3> dictionary2 = new Dictionary<nint, Vector3>();
		HashSet<nint> hashSet = new HashSet<nint>();
		HashSet<nint> hashSet2 = new HashSet<nint>();
		long num2 = 0L;
		long num3 = 0L;
		try
		{
			while (!P_0.IsCancellationRequested)
			{
				ClientCore.smethod_371();
				if (bool_1 && !@bool && !Class846.smethod_3975())
				{
					ClientCore.smethod_534(StringDecryptor.Decode_1708(), false);
					bool_1 = false;
				}
				if (smethod_3396(smethod_3389()) && WindowManager.sproperty_12.method_2244() && (@bool || !ThreadWorker.sproperty_11.method_2210()))
				{
					if (!@bool)
					{
						Class703.vector2 = Vector2.Zero;
						vector2_0 = Vector2.Zero;
						smethod_3394(true);
						ClientCore.smethod_469(true);
						if (!ClientCore.smethod_458())
						{
							ClientCore.smethod_1000(true);
						}
						ClientCore.smethod_637(true);
						smethod_3398();
						ClientCore.smethod_533(StringDecryptor.Decode_1706(), true);
						Class846.bool_1 = true;
						bool_0 = true;
						@bool = true;
					}
					Vector2 vector2;
					lock (object_0)
					{
						vector2 = vector2_0;
						vector2_0 = Vector2.Zero;
					}
					Class703.vector2 += vector2 / 700f;
					if (Class703.vector2.Length() > 1f)
					{
						Class703.vector2 = Vector2.Normalize(Class703.vector2);
					}
					smethod_3395();
				}
				else if (@bool)
				{
					smethod_3397();
					Class710[] array = Class712.array_1[int_1];
					if (int_0 < array.Length)
					{
						Class710 @class = ((int_0 < 0) ? null : array[int_0]);
						class710 = ((@class == class710) ? null : @class);
						dateTime = (Class703.dateTime = DateTime.UtcNow);
						vector = null;
					}
				}
				bool flag = ClientCore.smethod_823() == 0;
				if (class710 != null)
				{
					Vector3? vector3 = smethod_3393();
					if (vector3.HasValue)
					{
						Vector3 valueOrDefault = vector3.GetValueOrDefault();
						if (!Class709.smethod_3408().property_316 || !vector.HasValue)
						{
							vector = valueOrDefault;
						}
						else if (new Vector2(valueOrDefault.X - vector.Value.X, valueOrDefault.Z - vector.Value.Z).Length() > 0.15f)
						{
							class710 = null;
						}
					}
				}
				if (class710 != null)
				{
					Class710 class2 = class710;
					float num4 = (float)(DateTime.UtcNow - dateTime).TotalSeconds;
					if (class2.method_1833() > 0f && num4 >= class2.method_1833())
					{
						class710 = null;
					}
					else if (!flag)
					{
						long tickCount = Environment.TickCount64;
						if (num == IntPtr.Zero || num != StringHelper.smethod_3151() || tickCount - num3 > 2000)
						{
							StringHelper.smethod_3175(0f, out var _, out var _);
							if (num != StringHelper.smethod_3151())
							{
								dictionary2.Clear();
								hashSet.Clear();
							}
							num = StringHelper.smethod_3151();
							smethod_3401(num, dictionary);
							num3 = tickCount;
						}
						List<(nint, int, Vector3)> list = new List<(nint, int, Vector3)>();
						Vector3? vector4 = null;
						Vector3? vector5 = null;
						Vector3 vector6 = Vector3.Zero;
						bool flag2 = (class2.method_1839() & Enum32.enum32_0) != 0;
						Struct325[] array2 = class2.method_1835()(num4);
						foreach (Struct325 @struct in array2)
						{
							@struct.method_1830(out var @enum, out var flag3, out var vector7);
							Enum29 enum2 = @enum;
							bool flag4 = flag3;
							Vector3 vector8 = vector7;
							if (enum2 == Enum29.enum29 && !flag4)
							{
								if (!flag2)
								{
									continue;
								}
								vector5 = vector8;
							}
							if (enum2 == Enum29.enum29_0)
							{
								if (flag4)
								{
									vector6 = vector8;
								}
								else
								{
									vector4 = vector8;
								}
							}
							if (!dictionary.TryGetValue(enum2.smethod_3409(), out List<nint> value))
							{
								continue;
							}
							foreach (nint item in value)
							{
								if (!flag4)
								{
									list.Add((item, ClientCore.smethod_374(), vector8));
									continue;
								}
								if (!dictionary2.TryGetValue(item, out var value2))
								{
									byte[] array3 = ClientCore.smethod_160(item + ClientCore.smethod_375(), 12);
									if (array3 == null)
									{
										continue;
									}
									value2 = (dictionary2[item] = new Vector3(BitConverter.ToSingle(array3, 0), BitConverter.ToSingle(array3, 4), BitConverter.ToSingle(array3, 8)));
								}
								list.Add((item, ClientCore.smethod_375(), value2 + vector8));
								hashSet2.Add(item);
							}
						}
						if (!flag2 && vector4.HasValue)
						{
							Vector3 valueOrDefault2 = vector4.GetValueOrDefault();
							if (dictionary.TryGetValue(StringDecryptor.Decode_1390(), out List<nint> value3))
							{
								Vector3 vector10 = new Vector3(RenderHelper.smethod_3255() + valueOrDefault2.X, RenderHelper.float_5 + valueOrDefault2.Y, valueOrDefault2.Z);
								vector5 = vector10;
								foreach (nint item2 in value3)
								{
									list.Add((item2, ClientCore.smethod_374(), vector10));
								}
							}
						}
						foreach (nint item3 in hashSet)
						{
							if (!hashSet2.Contains(item3) && dictionary2.TryGetValue(item3, out var value4))
							{
								list.Add((item3, ClientCore.smethod_375(), value4));
							}
						}
						hashSet.UnionWith(hashSet2);
						hashSet2.Clear();
						ClientCore.smethod_380(num, list);
						smethod_3390(vector4, vector5, vector6);
						num2 = Environment.TickCount64 + 300;
					}
				}
				if (class710 == null || flag)
				{
					if (hashSet.Count > 0 && Environment.TickCount64 < num2)
					{
						List<(nint, int, Vector3)> list2 = new List<(nint, int, Vector3)>();
						foreach (nint item4 in hashSet)
						{
							if (dictionary2.TryGetValue(item4, out var value5))
							{
								list2.Add((item4, ClientCore.smethod_375(), value5));
							}
						}
						ClientCore.smethod_380(num, list2);
					}
					else
					{
						hashSet.Clear();
						ClientCore.smethod_380(IntPtr.Zero, null);
					}
					smethod_3390(null, null, Vector3.Zero);
				}
				await Task.Delay(8, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
		finally
		{
			if (@bool)
			{
				smethod_3397();
			}
			if (bool_1)
			{
				ClientCore.smethod_534(StringDecryptor.Decode_1708(), false);
				bool_1 = false;
			}
			ClientCore.smethod_380(IntPtr.Zero, null);
			smethod_3390(null, null, Vector3.Zero);
		}
	}

	internal static Vector3? smethod_3393()
	{
		(float, float, float, nint)? tuple = ClientCore.smethod_690();
		if (!tuple.HasValue)
		{
			return null;
		}
		return new Vector3(tuple.Value.Item1, tuple.Value.Item2, tuple.Value.Item3);
	}

	internal static void smethod_3394(bool P_0)
	{
		if (!ClientCore.smethod_458())
		{
			return;
		}
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		if (!P_0)
		{
			Task.Delay(150).ContinueWith((Task _) => dispatcher.BeginInvoke(new Action(Class705.class705.method_1818)));
			return;
		}
		dispatcher.Invoke(delegate
		{
			Class708 @class = new Class708();
			if (window != null)
			{
				window.Show();
			}
			else
			{
				(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
				if (tuple.HasValue)
				{
					(uint DpiX, uint DpiY) tuple2 = WindowManager.sproperty_12.method_2252();
					double num = (double)tuple2.DpiX / 96.0;
					double num2 = (double)tuple2.DpiY / 96.0;
					@class.window = new Window
					{
						WindowStyle = WindowStyle.None,
						AllowsTransparency = true,
						ResizeMode = ResizeMode.NoResize,
						Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(1, 0, 0, 0)),
						Cursor = Cursors.None,
						ShowInTaskbar = false,
						ShowActivated = false,
						Topmost = true,
						WindowStartupLocation = WindowStartupLocation.Manual,
						Left = (double)tuple.Value.Item1 / num,
						Top = (double)tuple.Value.Item2 / num2,
						Width = (double)tuple.Value.Item3 / num,
						Height = (double)tuple.Value.Item4 / num2
					};
					@class.window.SourceInitialized += @class.method_1822;
					@class.window.Show();
					window = @class.window;
				}
			}
		});
	}

	internal static void smethod_3395()
	{
		(float LX, float LY, float RX, float RY) tuple = Class846.smethod_3970();
		float item = tuple.LX;
		float item2 = tuple.LY;
		float item3 = tuple.RX;
		float item4 = tuple.RY;
		Vector2 vector = new Vector2(item, 0f - item2);
		Vector2 vector2 = new Vector2(item3, 0f - item4);
		if (vector2.Length() > vector.Length())
		{
			vector = vector2;
		}
		if (vector.Length() > 0.3f)
		{
			Class703.vector2 = ((vector.Length() > 1f) ? Vector2.Normalize(vector) : vector);
		}
		int_0 = ((Class703.vector2.Length() < 0.3f) ? (-1) : smethod_3402(Class703.vector2));
		bool flag = Class846.smethod_3974(StringDecryptor.Decode_1709()) || Class846.smethod_3974(StringDecryptor.Decode_1710());
		bool flag2 = Class846.smethod_3974(StringDecryptor.Decode_1711()) || Class846.smethod_3974(StringDecryptor.Decode_1712());
		if ((flag || flag2) && !bool_0)
		{
			int_1 = (int_1 + (flag ? 1 : (-1)) + Class712.array_0.Length) % Class712.array_0.Length;
		}
		bool_0 = flag || flag2;
	}

	internal static bool smethod_3396(string P_0)
	{
		foreach (string item in Class864.smethod_4055(P_0))
		{
			if (Class846.smethod_3972(item) ? Class846.smethod_3974(item) : UtilityHelper.smethod_4000(item))
			{
				return true;
			}
		}
		return false;
	}

	internal static void smethod_3397()
	{
		@bool = false;
		Class846.bool_1 = false;
		ClientCore.smethod_533(StringDecryptor.Decode_1706(), false);
		ClientCore.smethod_534(StringDecryptor.Decode_1708(), true);
		bool_1 = true;
		smethod_3399();
		ClientCore.smethod_1001(true);
		ClientCore.smethod_469(false);
		smethod_3394(false);
		ClientCore.smethod_637(false);
	}

	internal static void smethod_3398()
	{
		if (iDisposable == null)
		{
			iDisposable = Class868.smethod_4067(StringDecryptor.Decode_1313(), 400, smethod_3400);
		}
	}

	internal static void smethod_3399()
	{
		iDisposable?.Dispose();
		iDisposable = null;
	}

	internal static bool smethod_3400(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0 && P_1 == 512 && ProcessManager.smethod_4326(out var @struct))
		{
			ProcessManager.Struct395 struct2 = Marshal.PtrToStructure<ProcessManager.Struct395>(P_2);
			lock (object_0)
			{
				vector2_0 += new Vector2(struct2.struct392.@int - @struct.@int, struct2.struct392.int_0 - @struct.int_0);
			}
		}
		else if (P_0 >= 0 && P_1 == 522)
		{
			int num = (((short)(Marshal.PtrToStructure<ProcessManager.Struct395>(P_2).@uint >> 16) < 0) ? 1 : (-1));
			int_1 = (int_1 + num + Class712.array_0.Length) % Class712.array_0.Length;
			return true;
		}
		return false;
	}

	internal static void smethod_3401(nint P_0, Dictionary<string, List<nint>> P_1)
	{
		P_1.Clear();
		if (P_0 == IntPtr.Zero)
		{
			return;
		}
		foreach (var (item, key) in Class662.smethod_3140(P_0))
		{
			if (!P_1.TryGetValue(key, out List<nint> value))
			{
				value = (P_1[key] = new List<nint>());
			}
			value.Add(item);
		}
	}

	internal static int smethod_3402(Vector2 P_0)
	{
		float num = MathF.Atan2(P_0.X, 0f - P_0.Y);
		if (num < 0f)
		{
			num += MathF.PI * 2f;
		}
		float num2 = MathF.PI / 3f;
		return (int)((num + num2 / 2f) / num2) % 6;
	}

	[SpecialName]
	public static bool smethod_3403()
	{
		if (!@bool)
		{
			return float_4 > 0f;
		}
		return true;
	}

	public static void smethod_3404(DirectRenderContext P_0)
	{
		long timestamp = Stopwatch.GetTimestamp();
		float num = ((float_4 <= 0f) ? 0f : ((float)(timestamp - @long) / (float)Stopwatch.Frequency));
		if (float_4 <= 0f && @bool)
		{
			num = 0.001f;
		}
		@long = timestamp;
		float_4 = Math.Clamp(float_4 + (@bool ? num : (0f - num)) / 0.14f, 0f, 1f);
		if (float_4 <= 0f)
		{
			return;
		}
		Struct323 @struct = default(Struct323);
		@struct.@float = float_4 * float_4 * (3f - 2f * float_4);
		(int, int, int, int)? tuple = WindowManager.sproperty_12.method_2245();
		if (!tuple.HasValue)
		{
			return;
		}
		(uint, uint) tuple2 = WindowManager.sproperty_12.method_2252();
		float num2 = (float)((double)tuple.Value.Item3 / ((double)tuple2.Item1 / 96.0)) / 2f;
		float num3 = (float)((double)tuple.Value.Item4 / ((double)tuple2.Item2 / 96.0)) / 2f;
		Vector2 vector = new Vector2(num2, num3);
		float num4 = (float)HudLayout.ResScale(num3 * 2f) * (0.96f + 0.04f * @struct.@float);
		float num5 = 230f * num4;
		Class7.smethod_1();
		bool glassMode = ClientSettings.Instance.GlassMode;
		bool flag = Class259.smethod_1419(ClientSettings.Instance.Mode);
		System.Windows.Media.Color color = (Class259.smethod_1403() ? Class259.smethod_1409(0.0) : Class259.smethod_1404());
		Color4 color2 = smethod_3407(new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f, glassMode ? 0.56f : 1f), ref @struct);
		Color4 color3 = smethod_3407(new Color4((float)(int)color.R / 255f, (float)(int)color.G / 255f, (float)(int)color.B / 255f), ref @struct);
		Color4 color4 = smethod_3407(flag ? new Color4(0.97f, 0.97f, 0.99f, glassMode ? 0.25f : 0.95f) : new Color4(0.039f, 0.039f, 0.059f, glassMode ? 0.55f : 0.95f), ref @struct);
		Color4 color5 = smethod_3407(flag ? new Color4(0.91f, 0.91f, 0.94f, glassMode ? 0.25f : 0.95f) : new Color4(0.102f, 0.102f, 0.141f, glassMode ? 0.25f : 0.95f), ref @struct);
		Color4 color6 = smethod_3407(glassMode ? new Color4(1f, 1f, 1f, 0.19f) : (flag ? new Color4(0f, 0f, 0f, 0.12f) : new Color4(0.165f, 0.165f, 0.22f)), ref @struct);
		Color4 color7 = smethod_3407(flag ? new Color4(0.08f, 0.08f, 0.12f) : new Color4(1f, 1f, 1f), ref @struct);
		Color4 color8 = smethod_3407(flag ? new Color4(0.08f, 0.08f, 0.12f, 0.6f) : new Color4(1f, 1f, 1f, 0.6f), ref @struct);
		Color4 color9 = smethod_3407(new Color4(1f, 1f, 1f), ref @struct);
		float num6 = num5 * 0.3f;
		P_0.FillEllipse(vector, num5, num5, color4);
		P_0.DrawEllipse(vector, num5, num5, color6);
		float num7 = MathF.PI / 3f;
		if (int_0 >= 0)
		{
			P_0.FillPolygon(smethod_3405(vector, num6, num5, (float)int_0 * num7 - num7 / 2f, (float)int_0 * num7 + num7 / 2f), color2);
		}
		int num8 = int_1;
		for (int i = 0; i < 6; i++)
		{
			float x = (float)i * num7 + num7 / 2f;
			Vector2 vector2 = new Vector2(MathF.Sin(x), 0f - MathF.Cos(x));
			P_0.DrawLine(vector + vector2 * num6, vector + vector2 * num5, color6);
			Class710[] array = Class712.array_1[num8];
			if (i < array.Length)
			{
				Class710 @class = array[i];
				Vector2 vector3 = vector + new Vector2(MathF.Sin((float)i * num7), 0f - MathF.Cos((float)i * num7)) * (num6 + num5) * 0.5f;
				bool num9 = i == int_0;
				float fontSize = 17f * num4;
				Color4 color10 = (num9 ? color9 : ((@class == class710) ? color3 : color7));
				float item = P_0.MeasureText(@class.method_1831(), fontSize).Height;
				P_0.DrawText(@class.method_1831(), vector3.X, vector3.Y - item / 2f, color10, fontSize, centered: true);
			}
		}
		P_0.FillEllipse(vector, num6, num6, (int_0 < 0) ? color2 : color5);
		P_0.DrawEllipse(vector, num6, num6, color6);
		string text = ((class710 != null) ? StringDecryptor.Decode_569() : StringDecryptor.Decode_1713());
		float item2 = P_0.MeasureText(text, 15f * num4).Height;
		P_0.DrawText(text, num2, num3 - item2 / 2f, (int_0 < 0) ? color9 : color8, 15f * num4, centered: true);
		float num10 = 92f * num4;
		float num11 = 32f * num4;
		float num12 = 8f * num4;
		float num13 = 8f * num4;
		float num14 = (float)Class712.array_0.Length * num10 + (float)(Class712.array_0.Length - 1) * num12;
		float num15 = num2 - num14 / 2f;
		float num16 = num3 - num5 - num11 - 18f * num4;
		for (int j = 0; j < Class712.array_0.Length; j++)
		{
			float num17 = num15 + (float)j * (num10 + num12);
			bool flag2 = j == num8;
			P_0.FillRoundedRectangle(num17, num16, num10, num11, num13, num13, flag2 ? color2 : color4);
			if (!flag2)
			{
				P_0.DrawRoundedRectangle(num17, num16, num10, num11, num13, num13, color6);
			}
			string text2 = Class712.smethod_3410(Class712.array_0[j]);
			float item3 = P_0.MeasureText(text2, 14f * num4).Height;
			P_0.DrawText(text2, num17 + num10 / 2f, num16 + (num11 - item3) / 2f, flag2 ? color9 : color8, 14f * num4, centered: true);
			if (class710 != null && class710.method_1841() == (Enum30)j)
			{
				P_0.FillEllipse(new Vector2(num17 + num10 - 12f * num4, num16 + num11 / 2f), 3f * num4, 3f * num4, flag2 ? color9 : color3);
			}
		}
		string text3 = (Class866.smethod_4061() ? StringDecryptor.Decode_1715() : StringDecryptor.Decode_1714());
		P_0.DrawText(text3, num2, num3 + num5 + 14f * num4, color8, 12f * num4, centered: true);
	}

	internal static Vector2[] smethod_3405(Vector2 P_0, float P_1, float P_2, float P_3, float P_4)
	{
		Vector2[] array = new Vector2[34];
		for (int i = 0; i <= 16; i++)
		{
			float x = P_3 + (P_4 - P_3) * (float)i / 16f;
			Vector2 vector = new Vector2(MathF.Sin(x), 0f - MathF.Cos(x));
			array[i] = P_0 + vector * P_2;
			array[array.Length - 1 - i] = P_0 + vector * P_1;
		}
		return array;
	}

	internal static void smethod_3406()
	{
		smethod_3391(NotificationState.smethod_4609(StringDecryptor.Decode_1706()));
	}

	[CompilerGenerated]
	internal static Color4 smethod_3407(Color4 P_0, ref Struct323 P_1)
	{
		return new Color4(P_0.R, P_0.G, P_0.B, P_0.A * P_1.@float);
	}
}
