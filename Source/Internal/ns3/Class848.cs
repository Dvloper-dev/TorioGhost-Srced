using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;

namespace ns3;

public static class UtilityHelper
{
	[CompilerGenerated]
	internal static class Class849
	{
		public static Class868.Delegate2 delegate2;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class850
	{
		public static readonly Class850 class850 = new Class850();

		public static Func<Task?> func_1;

		internal Task? method_2098()
		{
			return smethod_4010(cancellationTokenSource.Token);
		}
	}

	[CompilerGenerated]
	internal sealed class Class851
	{
		public Class847 class847;

		internal bool method_2099(Class847 P_0)
		{
			return P_0.method_2094() == class847.method_2094();
		}
	}

	[CompilerGenerated]
	internal sealed class Class852
	{
		public string @string;

		internal bool method_2100(Class847 P_0)
		{
			return P_0.method_2094() == @string;
		}
	}

	[CompilerGenerated]
	internal sealed class Class853
	{
		public string @string;

		internal bool method_2101(Class847 P_0)
		{
			return P_0.method_2094() == @string;
		}
	}

	internal static readonly List<Class847> list_1 = new List<Class847>();

	internal static readonly Dictionary<string, bool> dictionary_2 = new Dictionary<string, bool>();

	internal static Action<float>? action_1;

	internal static IDisposable? iDisposable;

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static bool @bool;

	[CompilerGenerated]
	internal static bool bool_0 = false;

	internal static readonly ConcurrentDictionary<uint, byte> concurrentDictionary_2 = new ConcurrentDictionary<uint, byte>();

	internal static readonly object @object = new object();

	internal static int @int = -1;

	internal static int int_0 = Process.GetCurrentProcess().Id;

	internal static DateTime dateTime = DateTime.MinValue;

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_3984()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_3985(bool P_0)
	{
		bool_0 = P_0;
	}

	public static void smethod_3986(uint P_0)
	{
		concurrentDictionary_2[P_0] = 1;
	}

	public static void smethod_3987(uint P_0)
	{
		concurrentDictionary_2.TryRemove(P_0, out var _);
	}

	public static void smethod_3988()
	{
		concurrentDictionary_2.Clear();
	}

	internal static bool smethod_3989(string P_0)
	{
		short num = smethod_4012(P_0);
		if (num == 0)
		{
			return false;
		}
		if ((ProcessManager.smethod_4325(num) & 0x8000) != 0)
		{
			return true;
		}
		return concurrentDictionary_2.ContainsKey((ushort)num);
	}

	public static void smethod_3990(Class847 P_0)
	{
		lock (list_1)
		{
			list_1.RemoveAll((Class847 @class) => @class.method_2094() == P_0.method_2094());
			list_1.Add(P_0);
			dictionary_2[P_0.method_2094()] = smethod_4000(P_0.method_2095());
		}
	}

	public static void smethod_3991(string P_0, string P_1)
	{
		lock (list_1)
		{
			Class847 @class = list_1.Find((Class847 class2) => class2.method_2094() == P_0);
			if (@class != null)
			{
				@class.method_2096(P_1);
				dictionary_2[P_0] = smethod_4000(P_1);
			}
		}
	}

	public static async Task smethod_3992(string P_0, int P_1 = 1500)
	{
		if (!string.IsNullOrWhiteSpace(P_0) && !P_0.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			DateTime utcNow = DateTime.UtcNow;
			while (smethod_4000(P_0) && !((DateTime.UtcNow - utcNow).TotalMilliseconds > (double)P_1))
			{
				await Task.Delay(16).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	public static void smethod_3993(string P_0)
	{
		lock (list_1)
		{
			list_1.RemoveAll((Class847 @class) => @class.method_2094() == P_0);
			dictionary_2.Remove(P_0);
		}
	}

	public static void smethod_3994()
	{
		lock (list_1)
		{
			list_1.Clear();
			dictionary_2.Clear();
		}
	}

	public static void smethod_3995(Action<float> P_0)
	{
		action_1 = P_0;
		smethod_4006();
	}

	public static void smethod_3996()
	{
		action_1 = null;
		smethod_4007();
	}

	public static void smethod_3997()
	{
		if (!@bool)
		{
			@bool = true;
			cancellationTokenSource = new CancellationTokenSource();
			Task.Run(() => smethod_4010(cancellationTokenSource.Token));
		}
	}

	public static void smethod_3998()
	{
		@bool = false;
		cancellationTokenSource?.Cancel();
		smethod_4007();
	}

	public static void smethod_3999()
	{
		smethod_3985(false);
		lock (list_1)
		{
			dictionary_2.Clear();
		}
	}

	public static bool smethod_4000(string P_0)
	{
		if (P_0 != null && P_0.Contains('|'))
		{
			foreach (string item in Class864.smethod_4055(P_0))
			{
				if (smethod_4000(item))
				{
					return true;
				}
			}
			return false;
		}
		if (Class846.smethod_3972(P_0))
		{
			return Class846.smethod_3968(P_0);
		}
		short num = smethod_4012(P_0);
		if (num == 0)
		{
			return false;
		}
		return (ProcessManager.smethod_4325(num) & 0x8000) != 0;
	}

	public static string? smethod_4001()
	{
		string[] array = new string[81]
		{
			StringDecryptor.Decode_2843(),
			StringDecryptor.Decode_1132(),
			StringDecryptor.Decode_2844(),
			StringDecryptor.Decode_2845(),
			StringDecryptor.Decode_2009(),
			StringDecryptor.Decode_2776(),
			StringDecryptor.Decode_2846(),
			StringDecryptor.Decode_2847(),
			StringDecryptor.Decode_2848(),
			StringDecryptor.Decode_2849(),
			StringDecryptor.Decode_2850(),
			StringDecryptor.Decode_2851(),
			StringDecryptor.Decode_2852(),
			StringDecryptor.Decode_259(),
			StringDecryptor.Decode_260(),
			StringDecryptor.Decode_2853(),
			StringDecryptor.Decode_2854(),
			StringDecryptor.Decode_2855(),
			StringDecryptor.Decode_2856(),
			StringDecryptor.Decode_2857(),
			StringDecryptor.Decode_2858(),
			StringDecryptor.Decode_2859(),
			StringDecryptor.Decode_2860(),
			StringDecryptor.Decode_2861(),
			StringDecryptor.Decode_2862(),
			StringDecryptor.Decode_2863(),
			StringDecryptor.Decode_2864(),
			StringDecryptor.Decode_4(),
			StringDecryptor.Decode_276(),
			StringDecryptor.Decode_279(),
			StringDecryptor.Decode_2865(),
			StringDecryptor.Decode_2866(),
			StringDecryptor.Decode_1183(),
			StringDecryptor.Decode_2867(),
			StringDecryptor.Decode_2868(),
			StringDecryptor.Decode_2869(),
			StringDecryptor.Decode_2870(),
			StringDecryptor.Decode_1070(),
			StringDecryptor.Decode_509(),
			StringDecryptor.Decode_2030(),
			StringDecryptor.Decode_513(),
			StringDecryptor.Decode_2871(),
			StringDecryptor.Decode_512(),
			StringDecryptor.Decode_713(),
			StringDecryptor.Decode_1648(),
			StringDecryptor.Decode_2872(),
			StringDecryptor.Decode_2873(),
			StringDecryptor.Decode_2874(),
			StringDecryptor.Decode_511(),
			StringDecryptor.Decode_1202(),
			StringDecryptor.Decode_2875(),
			StringDecryptor.Decode_2876(),
			StringDecryptor.Decode_1148(),
			StringDecryptor.Decode_2877(),
			StringDecryptor.Decode_2878(),
			StringDecryptor.Decode_510(),
			StringDecryptor.Decode_506(),
			StringDecryptor.Decode_2879(),
			StringDecryptor.Decode_554(),
			StringDecryptor.Decode_1146(),
			StringDecryptor.Decode_503(),
			StringDecryptor.Decode_2880(),
			StringDecryptor.Decode_2881(),
			StringDecryptor.Decode_449(),
			StringDecryptor.Decode_3(),
			StringDecryptor.Decode_2882(),
			StringDecryptor.Decode_2883(),
			StringDecryptor.Decode_2884(),
			StringDecryptor.Decode_2885(),
			StringDecryptor.Decode_2886(),
			StringDecryptor.Decode_2887(),
			StringDecryptor.Decode_2888(),
			StringDecryptor.Decode_2889(),
			StringDecryptor.Decode_2890(),
			StringDecryptor.Decode_2891(),
			StringDecryptor.Decode_2892(),
			StringDecryptor.Decode_2058(),
			StringDecryptor.Decode_2893(),
			StringDecryptor.Decode_2894(),
			StringDecryptor.Decode_2895(),
			StringDecryptor.Decode_2896()
		};
		foreach (string text in array)
		{
			if (smethod_3989(text))
			{
				return text;
			}
		}
		return null;
	}

	public static string? smethod_4002()
	{
		return smethod_4001() ?? Class846.smethod_3977();
	}

	public static void smethod_4003(short P_0, bool P_1)
	{
		if (P_0 != 0)
		{
			MemoryPool.smethod_4017(P_0, !P_1);
		}
	}

	public static void smethod_4004()
	{
		HashSet<short> hashSet = new HashSet<short>(new short[14]
		{
			16, 160, 161, 17, 162, 163, 18, 164, 165, 32,
			87, 65, 83, 68
		});
		(string, short)[] array = new(string, short)[7]
		{
			(StringDecryptor.Decode_1107(), 87),
			(StringDecryptor.Decode_1108(), 83),
			(StringDecryptor.Decode_259(), 65),
			(StringDecryptor.Decode_260(), 68),
			(StringDecryptor.Decode_77(), 32),
			(StringDecryptor.Decode_1142(), 16),
			(StringDecryptor.Decode_1055(), 17)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (text, num) = array[i];
			hashSet.Add(Class845.smethod_3960(text, num));
		}
		foreach (short item in hashSet)
		{
			if ((ProcessManager.smethod_4325(item) & 0x8000) != 0)
			{
				MemoryPool.smethod_4017(item, false);
			}
		}
		MemoryPool.smethod_4017(16, false);
		MemoryPool.smethod_4017(160, false);
		MemoryPool.smethod_4017(161, false);
		MemoryPool.smethod_4017(17, false);
		MemoryPool.smethod_4017(162, false);
		MemoryPool.smethod_4017(163, false);
	}

	public static void smethod_4005()
	{
		smethod_4004();
		short[] array = new short[2] { 91, 92 };
		foreach (short num in array)
		{
			if ((ProcessManager.smethod_4325(num) & 0x8000) != 0)
			{
				MemoryPool.smethod_4017(num, false);
			}
		}
		if ((ProcessManager.smethod_4325(1) & 0x8000) != 0)
		{
			MemoryPool.smethod_4015(4);
		}
		if ((ProcessManager.smethod_4325(2) & 0x8000) != 0)
		{
			MemoryPool.smethod_4015(16);
		}
	}

	internal static void smethod_4006()
	{
		lock (@object)
		{
			if (iDisposable == null)
			{
				iDisposable = Class868.smethod_4067(StringDecryptor.Decode_2897(), 1000, smethod_4008);
			}
		}
	}

	internal static void smethod_4007()
	{
		lock (@object)
		{
			iDisposable?.Dispose();
			iDisposable = null;
		}
	}

	internal static bool smethod_4008(int P_0, nint P_1, nint P_2)
	{
		if (P_0 >= 0 && P_1 == 522 && action_1 != null)
		{
			float obj = (float)(short)(Marshal.PtrToStructure<ProcessManager.Struct395>(P_2).@uint >> 16) / 120f;
			action_1(obj);
		}
		return false;
	}

	internal static bool smethod_4009()
	{
		nint num = ProcessManager.smethod_4298();
		if (num == IntPtr.Zero)
		{
			return false;
		}
		ProcessManager.smethod_4300(num, out var num2);
		if (num2 == int_0)
		{
			return true;
		}
		if (num2 == @int)
		{
			return true;
		}
		if ((DateTime.UtcNow - dateTime).TotalSeconds > 2.0)
		{
			dateTime = DateTime.UtcNow;
			try
			{
				Process process = ProcessManager.smethod_4407();
				if (process != null)
				{
					@int = process.Id;
					if (num2 == @int)
					{
						return true;
					}
				}
			}
			catch
			{
			}
		}
		return false;
	}

	internal static async Task smethod_4010(CancellationToken P_0)
	{
		while (!P_0.IsCancellationRequested)
		{
			List<Class847> list;
			lock (list_1)
			{
				list = new List<Class847>(list_1);
			}
			bool flag = smethod_4009();
			foreach (Class847 item in list)
			{
				if (smethod_3984() && item.method_2094() != StringDecryptor.Decode_2059())
				{
					continue;
				}
				bool flag2 = false;
				if (flag || item.method_2094() == StringDecryptor.Decode_2059())
				{
					flag2 = (!smethod_3984() || !(item.method_2094() != StringDecryptor.Decode_2059())) && ((item.method_2094() == StringDecryptor.Decode_2059()) ? smethod_4011(item.method_2095()) : smethod_4000(item.method_2095()));
				}
				bool value;
				lock (list_1)
				{
					dictionary_2.TryGetValue(item.method_2094(), out value);
				}
				if (item.method_2094() == StringDecryptor.Decode_2059() && !flag2 && value)
				{
					GuiOverlayManager.Instance.NotifyHotkeyReleased();
				}
				if (flag2 && !value)
				{
					if (!(item.method_2094() == StringDecryptor.Decode_2059()) || !GuiOverlayManager.Instance.RequireKeyRelease)
					{
						try
						{
							item.method_2097()();
						}
						catch (Exception)
						{
						}
					}
				}
				else if (flag2 && value)
				{
					try
					{
						item.property_434?.Invoke();
					}
					catch (Exception ex2)
					{
						MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3819(), 355, StringDecryptor.Decode_3820());
					}
				}
				else if (!flag2 && value)
				{
					try
					{
						item.property_435?.Invoke();
					}
					catch (Exception ex3)
					{
						MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3819(), 357, StringDecryptor.Decode_3820());
					}
				}
				lock (list_1)
				{
					dictionary_2[item.method_2094()] = flag2;
				}
			}
			try
			{
				await Task.Delay(1, P_0).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
				break;
			}
		}
	}

	internal static bool smethod_4011(string P_0)
	{
		foreach (string item in Class864.smethod_4055(P_0))
		{
			if (Class846.smethod_3972(item) ? Class846.smethod_3974(item) : smethod_4000(item))
			{
				return true;
			}
		}
		return false;
	}

	public static short smethod_4012(string? P_0)
	{
		if (P_0 != null && P_0.Contains('|'))
		{
			P_0 = Class864.smethod_4056(P_0);
		}
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return 0;
		}
		string text = P_0.Trim().ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 10:
				switch (text[0])
				{
				case 'm':
					break;
				case 'l':
					goto IL_03ad;
				case 'r':
					goto IL_03c2;
				case 'u':
					goto IL_03d7;
				case 'o':
					goto IL_03ec;
				default:
					goto end_IL_003d;
				}
				if (!(text == StringDecryptor.Decode_965()) && !(text == StringDecryptor.Decode_2898()))
				{
					break;
				}
				goto IL_0a30;
			case 7:
				switch (text[6])
				{
				case 'n':
					break;
				case 'l':
					goto IL_0436;
				case 'p':
					if (!(text == StringDecryptor.Decode_2849()))
					{
						goto end_IL_003d;
					}
					return 33;
				case '0':
					if (!(text == StringDecryptor.Decode_2882()))
					{
						goto end_IL_003d;
					}
					return 96;
				case '1':
					if (!(text == StringDecryptor.Decode_2883()))
					{
						goto end_IL_003d;
					}
					return 97;
				case '2':
					if (!(text == StringDecryptor.Decode_2884()))
					{
						goto end_IL_003d;
					}
					return 98;
				case '3':
					if (!(text == StringDecryptor.Decode_2885()))
					{
						goto end_IL_003d;
					}
					return 99;
				case '4':
					if (!(text == StringDecryptor.Decode_2886()))
					{
						goto end_IL_003d;
					}
					return 100;
				case '5':
					if (!(text == StringDecryptor.Decode_2887()))
					{
						goto end_IL_003d;
					}
					return 101;
				case '6':
					if (!(text == StringDecryptor.Decode_2888()))
					{
						goto end_IL_003d;
					}
					return 102;
				case '7':
					if (!(text == StringDecryptor.Decode_2889()))
					{
						goto end_IL_003d;
					}
					return 103;
				case '8':
					if (!(text == StringDecryptor.Decode_2890()))
					{
						goto end_IL_003d;
					}
					return 104;
				case '9':
					if (!(text == StringDecryptor.Decode_2891()))
					{
						goto end_IL_003d;
					}
					return 105;
				default:
					goto end_IL_003d;
				}
				if (text == StringDecryptor.Decode_2901())
				{
					goto IL_0a30;
				}
				if (text == StringDecryptor.Decode_2902())
				{
					goto IL_0a37;
				}
				if (!(text == StringDecryptor.Decode_2903()))
				{
					break;
				}
				goto IL_0a3e;
			case 11:
			{
				char c = text[0];
				if (c != 'm')
				{
					if (c != 'r' || !(text == StringDecryptor.Decode_2058()))
					{
						break;
					}
					goto IL_0a5e;
				}
				if (!(text == StringDecryptor.Decode_966()) && !(text == StringDecryptor.Decode_2905()))
				{
					break;
				}
				goto IL_0a37;
			}
			case 12:
			{
				char c = text[5];
				if (c != ' ')
				{
					if (c != '_')
					{
						if (c != 'c' || !(text == StringDecryptor.Decode_2908()))
						{
							break;
						}
						goto IL_0a71;
					}
					if (!(text == StringDecryptor.Decode_2906()))
					{
						break;
					}
				}
				else if (!(text == StringDecryptor.Decode_2907()))
				{
					break;
				}
				goto IL_0a3e;
			}
			case 6:
				switch (text[0])
				{
				case 'm':
					break;
				case 'l':
					goto IL_05f0;
				case 'r':
					goto IL_0605;
				case 'e':
					if (!(text == StringDecryptor.Decode_2843()))
					{
						goto end_IL_003d;
					}
					return 27;
				case 'p':
					goto IL_062f;
				case 'd':
					if (!(text == StringDecryptor.Decode_2776()))
					{
						goto end_IL_003d;
					}
					return 46;
				case 'i':
					if (!(text == StringDecryptor.Decode_2846()))
					{
						goto end_IL_003d;
					}
					return 45;
				default:
					goto end_IL_003d;
				}
				if (text == StringDecryptor.Decode_967() || text == StringDecryptor.Decode_2909())
				{
					goto IL_0a3e;
				}
				if (text == StringDecryptor.Decode_2910())
				{
					goto IL_0a45;
				}
				if (!(text == StringDecryptor.Decode_2911()))
				{
					break;
				}
				goto IL_0a4c;
			case 3:
				switch (text[2])
				{
				case '3':
					break;
				case '4':
					goto IL_0683;
				case '5':
					goto IL_0698;
				case 't':
					if (!(text == StringDecryptor.Decode_2918()))
					{
						goto end_IL_003d;
					}
					return 18;
				case 'b':
					if (!(text == StringDecryptor.Decode_2009()))
					{
						goto end_IL_003d;
					}
					return 9;
				case 'd':
					if (!(text == StringDecryptor.Decode_2848()))
					{
						goto end_IL_003d;
					}
					return 35;
				case '0':
					if (!(text == StringDecryptor.Decode_2862()))
					{
						goto end_IL_003d;
					}
					return 121;
				case '1':
					if (!(text == StringDecryptor.Decode_2863()))
					{
						goto end_IL_003d;
					}
					return 122;
				case '2':
					if (!(text == StringDecryptor.Decode_2864()))
					{
						goto end_IL_003d;
					}
					return 123;
				default:
					goto end_IL_003d;
				}
				if (!(text == StringDecryptor.Decode_2915()))
				{
					break;
				}
				goto IL_0a3e;
			case 8:
			{
				char c = text[0];
				if ((uint)c <= 109u)
				{
					if (c == 'l')
					{
						if (text == StringDecryptor.Decode_2923())
						{
							goto IL_0a71;
						}
						if (!(text == StringDecryptor.Decode_2895()))
						{
							break;
						}
						goto IL_0a8f;
					}
					if (c != 'm')
					{
						break;
					}
					if (text == StringDecryptor.Decode_2919())
					{
						goto IL_0a45;
					}
					if (!(text == StringDecryptor.Decode_2920()))
					{
						break;
					}
				}
				else
				{
					if (c == 'r')
					{
						if (!(text == StringDecryptor.Decode_2924()))
						{
							break;
						}
						goto IL_0a7c;
					}
					if (c != 'x')
					{
						break;
					}
					if (text == StringDecryptor.Decode_2921())
					{
						goto IL_0a45;
					}
					if (!(text == StringDecryptor.Decode_2922()))
					{
						break;
					}
				}
				goto IL_0a4c;
			}
			case 5:
				switch (text[3])
				{
				case 'f':
					if (!(text == StringDecryptor.Decode_2925()))
					{
						goto end_IL_003d;
					}
					return 16;
				case 'r':
					break;
				case 'c':
					if (!(text == StringDecryptor.Decode_1132()))
					{
						goto end_IL_003d;
					}
					return 32;
				case 'e':
					if (!(text == StringDecryptor.Decode_2844()))
					{
						goto end_IL_003d;
					}
					return 13;
				case 'u':
					goto IL_0813;
				case 'h':
					if (!(text == StringDecryptor.Decode_260()))
					{
						goto end_IL_003d;
					}
					return 39;
				default:
					goto end_IL_003d;
				}
				if (text == StringDecryptor.Decode_2926())
				{
					goto IL_0a71;
				}
				if (!(text == StringDecryptor.Decode_2927()))
				{
					break;
				}
				goto IL_0a7c;
			case 9:
				switch (text[0])
				{
				case 'l':
					break;
				case 'r':
					goto IL_0852;
				case 'b':
					if (!(text == StringDecryptor.Decode_2845()))
					{
						goto end_IL_003d;
					}
					return 8;
				case 'o':
					goto IL_087c;
				case 'c':
					if (!(text == StringDecryptor.Decode_2930()))
					{
						goto end_IL_003d;
					}
					return 20;
				case 'p':
					if (!(text == StringDecryptor.Decode_2850()))
					{
						goto end_IL_003d;
					}
					return 34;
				default:
					goto end_IL_003d;
				}
				if (!(text == StringDecryptor.Decode_2893()))
				{
					break;
				}
				goto IL_0a71;
			case 4:
			{
				char c = text[2];
				if ((uint)c <= 109u)
				{
					if (c != 'f')
					{
						if (c != 'l')
						{
							if (c != 'm' || !(text == StringDecryptor.Decode_2847()))
							{
								break;
							}
							return 36;
						}
						if (text == StringDecryptor.Decode_2933())
						{
							goto IL_0a8f;
						}
						if (!(text == StringDecryptor.Decode_2934()))
						{
							break;
						}
						goto IL_0a9a;
					}
					if (!(text == StringDecryptor.Decode_259()))
					{
						break;
					}
					return 37;
				}
				if (c != 'r')
				{
					if (c != 's')
					{
						if (c != 'w' || !(text == StringDecryptor.Decode_2852()))
						{
							break;
						}
						return 40;
					}
					if (!(text == StringDecryptor.Decode_2935()))
					{
						break;
					}
					goto IL_0ad4;
				}
				if (!(text == StringDecryptor.Decode_2932()))
				{
					break;
				}
				goto IL_0a87;
			}
			case 1:
				switch (text[0])
				{
				case '-':
				case '_':
					break;
				case '.':
					goto IL_0adf;
				case '0':
					return 48;
				case '1':
					return 49;
				case '2':
					return 50;
				case '3':
					return 51;
				case '4':
					return 52;
				case '5':
					return 53;
				case '6':
					return 54;
				case '7':
					return 55;
				case '8':
					return 56;
				case '9':
					return 57;
				default:
					goto end_IL_003d;
				}
				goto IL_0ad4;
			case 2:
				switch (text[1])
				{
				case 'p':
					if (!(text == StringDecryptor.Decode_2851()))
					{
						break;
					}
					return 38;
				case '1':
					if (!(text == StringDecryptor.Decode_2853()))
					{
						break;
					}
					return 112;
				case '2':
					if (!(text == StringDecryptor.Decode_2854()))
					{
						break;
					}
					return 113;
				case '3':
					if (!(text == StringDecryptor.Decode_2855()))
					{
						break;
					}
					return 114;
				case '4':
					if (!(text == StringDecryptor.Decode_2856()))
					{
						break;
					}
					return 115;
				case '5':
					if (!(text == StringDecryptor.Decode_2857()))
					{
						break;
					}
					return 116;
				case '6':
					if (!(text == StringDecryptor.Decode_2858()))
					{
						break;
					}
					return 117;
				case '7':
					if (!(text == StringDecryptor.Decode_2859()))
					{
						break;
					}
					return 118;
				case '8':
					if (!(text == StringDecryptor.Decode_2860()))
					{
						break;
					}
					return 119;
				case '9':
					if (!(text == StringDecryptor.Decode_2861()))
					{
						break;
					}
					return 120;
				}
				break;
			case 13:
				{
					if (!(text == StringDecryptor.Decode_2931()))
					{
						break;
					}
					goto IL_0a7c;
				}
				IL_0683:
				if (!(text == StringDecryptor.Decode_2916()))
				{
					break;
				}
				goto IL_0a45;
				IL_062f:
				if (!(text == StringDecryptor.Decode_2914()))
				{
					break;
				}
				goto IL_0adf;
				IL_0436:
				if (!(text == StringDecryptor.Decode_2904()))
				{
					break;
				}
				goto IL_0a87;
				IL_0605:
				if (!(text == StringDecryptor.Decode_2913()))
				{
					break;
				}
				goto IL_0a5e;
				IL_0698:
				if (!(text == StringDecryptor.Decode_2917()))
				{
					break;
				}
				goto IL_0a4c;
				IL_05f0:
				if (!(text == StringDecryptor.Decode_2912()))
				{
					break;
				}
				goto IL_0a53;
				IL_0ad4:
				return 189;
				IL_0a87:
				return 17;
				IL_0a53:
				return 160;
				IL_0a4c:
				return 6;
				IL_0a45:
				return 5;
				IL_0a30:
				return 1;
				IL_03ad:
				if (!(text == StringDecryptor.Decode_2892()))
				{
					break;
				}
				goto IL_0a53;
				IL_087c:
				if (!(text == StringDecryptor.Decode_2929()))
				{
					break;
				}
				goto IL_0ad4;
				IL_0852:
				if (!(text == StringDecryptor.Decode_2896()))
				{
					break;
				}
				goto IL_0a9a;
				IL_0a9a:
				return 165;
				IL_0813:
				if (!(text == StringDecryptor.Decode_2928()))
				{
					break;
				}
				goto IL_0ad4;
				IL_0a3e:
				return 4;
				IL_0adf:
				return 190;
				IL_03ec:
				if (!(text == StringDecryptor.Decode_2900()))
				{
					break;
				}
				goto IL_0adf;
				IL_03d7:
				if (!(text == StringDecryptor.Decode_2899()))
				{
					break;
				}
				goto IL_0ad4;
				IL_0a37:
				return 2;
				IL_03c2:
				if (!(text == StringDecryptor.Decode_2894()))
				{
					break;
				}
				goto IL_0a7c;
				IL_0a8f:
				return 164;
				IL_0a71:
				return 162;
				IL_0a5e:
				return 161;
				IL_0a7c:
				return 163;
				end_IL_003d:
				break;
			}
		}
		if (text.Length == 1 && char.IsLetter(text[0]))
		{
			return (short)char.ToUpperInvariant(text[0]);
		}
		return 0;
	}
}
