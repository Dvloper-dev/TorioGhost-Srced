using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Media;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Resources;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;

namespace ns3;

internal static class Class946
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class947
	{
		public static readonly Class947 class947 = new Class947();

		public static Func<Class945, string> func_2;

		public static Action action;

		public static Action action_0;

		internal SoundPlayer? method_2342()
		{
			return smethod_4525(new Uri(StringDecryptor.Decode_3843(), UriKind.Absolute), Path.Combine(AppDomain.CurrentDomain.BaseDirectory, StringDecryptor.Decode_3117(), StringDecryptor.Decode_3118(), StringDecryptor.Decode_3844()));
		}

		internal string method_2343(Class945 P_0)
		{
			return P_0.property_440;
		}

		internal void method_2344()
		{
			try
			{
				lazy_1.Value?.Play();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3139(), 187, StringDecryptor.Decode_3845());
			}
		}

		internal void method_2345()
		{
			try
			{
				soundPlayer_1?.Play();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3139(), 199, StringDecryptor.Decode_3846());
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class948
	{
		public string @string;

		internal bool method_2346(Class945 P_0)
		{
			return P_0.property_440.Equals(@string, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	internal sealed class Class949
	{
		public SoundPlayer soundPlayer;

		internal void method_2347()
		{
			try
			{
				soundPlayer?.Play();
			}
			catch (Exception)
			{
			}
		}
	}

	internal static SoundPlayer? soundPlayer;

	internal static SoundPlayer? soundPlayer_0;

	internal static SoundPlayer? soundPlayer_1;

	internal static readonly Dictionary<string, Class945> dictionary_2;

	internal static Class945? class945;

	[CompilerGenerated]
	internal static bool @bool;

	[CompilerGenerated]
	internal static bool bool_0;

	internal static readonly Lazy<SoundPlayer?> lazy_1;

	internal static long @long;

	internal static bool bool_1;

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_4512()
	{
		return @bool;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4513(bool P_0)
	{
		@bool = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static bool smethod_4514()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_4515(bool P_0)
	{
		bool_0 = P_0;
	}

	[SpecialName]
	public static string smethod_4516()
	{
		return class945?.property_440 ?? StringDecryptor.Decode_3115();
	}

	static Class946()
	{
		dictionary_2 = new Dictionary<string, Class945>(StringComparer.OrdinalIgnoreCase);
		@bool = false;
		bool_0 = false;
		lazy_1 = new Lazy<SoundPlayer>(() => smethod_4525(new Uri(StringDecryptor.Decode_3843(), UriKind.Absolute), Path.Combine(AppDomain.CurrentDomain.BaseDirectory, StringDecryptor.Decode_3117(), StringDecryptor.Decode_3118(), StringDecryptor.Decode_3844())));
		@long = 0L;
		bool_1 = false;
		smethod_4518();
		smethod_4523(StringDecryptor.Decode_3115());
		smethod_4517();
	}

	internal static void smethod_4517()
	{
		try
		{
			StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(StringDecryptor.Decode_3116(), UriKind.Absolute));
			if (resourceStream != null)
			{
				soundPlayer_1 = new SoundPlayer(resourceStream.Stream);
				return;
			}
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, StringDecryptor.Decode_3117(), StringDecryptor.Decode_3118(), StringDecryptor.Decode_3119());
			if (File.Exists(text))
			{
				soundPlayer_1 = new SoundPlayer(text);
			}
		}
		catch
		{
			string text2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, StringDecryptor.Decode_3117(), StringDecryptor.Decode_3118(), StringDecryptor.Decode_3119());
			if (File.Exists(text2))
			{
				soundPlayer_1 = new SoundPlayer(text2);
			}
		}
	}

	public static void smethod_4518()
	{
		dictionary_2.Clear();
		smethod_4519(StringDecryptor.Decode_1473(), StringDecryptor.Decode_3115(), StringDecryptor.Decode_3120(), StringDecryptor.Decode_3121());
		smethod_4519(StringDecryptor.Decode_3122(), StringDecryptor.Decode_3123(), StringDecryptor.Decode_3124(), StringDecryptor.Decode_3125());
		smethod_4519(StringDecryptor.Decode_3126(), StringDecryptor.Decode_3127(), StringDecryptor.Decode_3128(), StringDecryptor.Decode_3129());
		smethod_4519(StringDecryptor.Decode_299(), StringDecryptor.Decode_3130(), StringDecryptor.Decode_3131(), StringDecryptor.Decode_3132());
		smethod_4519(StringDecryptor.Decode_3133(), StringDecryptor.Decode_3134(), StringDecryptor.Decode_3135(), StringDecryptor.Decode_3136());
	}

	internal static void smethod_4519(string P_0, string P_1, string P_2, string P_3)
	{
		Uri uri = new Uri(StringDecryptor.Decode_3137() + P_2, UriKind.Absolute);
		Uri uri2 = new Uri(StringDecryptor.Decode_3137() + P_3, UriKind.Absolute);
		dictionary_2[P_0] = new Class945(P_0, P_1, null, null, uri, uri2);
	}

	public static IReadOnlyList<Class945> smethod_4520()
	{
		return dictionary_2.Values.ToList();
	}

	public static string[] smethod_4521()
	{
		return dictionary_2.Values.Select((Class945 P_0) => P_0.property_440).ToArray();
	}

	public static int smethod_4522(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return 0;
		}
		IReadOnlyList<Class945> readOnlyList = smethod_4520();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList[i].property_440.Equals(P_0, StringComparison.OrdinalIgnoreCase) || readOnlyList[i].property_439.Equals(P_0, StringComparison.OrdinalIgnoreCase))
			{
				return i;
			}
		}
		return 0;
	}

	public static void smethod_4523(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0) || P_0.Equals(StringDecryptor.Decode_3138(), StringComparison.OrdinalIgnoreCase))
		{
			P_0 = StringDecryptor.Decode_3115();
		}
		if (!dictionary_2.TryGetValue(P_0.ToLowerInvariant(), out Class945 value))
		{
			value = dictionary_2.Values.FirstOrDefault((Class945 @class) => @class.property_440.Equals(P_0, StringComparison.OrdinalIgnoreCase));
		}
		if (value == null)
		{
			value = (dictionary_2.TryGetValue(StringDecryptor.Decode_1473(), out Class945 value2) ? value2 : dictionary_2.Values.FirstOrDefault());
		}
		class945 = value;
		if (value != null)
		{
			smethod_4524(value);
		}
	}

	internal static void smethod_4524(Class945 P_0)
	{
		try
		{
			soundPlayer = smethod_4525(P_0.method_2338(), P_0.method_2334());
			soundPlayer_0 = smethod_4525(P_0.method_2340(), P_0.method_2336());
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3139(), 149, StringDecryptor.Decode_3140());
		}
	}

	internal static SoundPlayer? smethod_4525(Uri? P_0, string? P_1)
	{
		try
		{
			if (!string.IsNullOrEmpty(P_1) && File.Exists(P_1))
			{
				SoundPlayer obj = new SoundPlayer(P_1);
				obj.Load();
				return obj;
			}
			if (P_0 != null)
			{
				StreamResourceInfo resourceStream = Application.GetResourceStream(P_0);
				if (resourceStream != null)
				{
					SoundPlayer obj2 = new SoundPlayer(resourceStream.Stream);
					obj2.Load();
					return obj2;
				}
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3139(), 174, StringDecryptor.Decode_3141());
		}
		return null;
	}

	public static void smethod_4526()
	{
		Task.Run(delegate
		{
			try
			{
				lazy_1.Value?.Play();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3139(), 187, StringDecryptor.Decode_3845());
			}
		});
	}

	public static void smethod_4527()
	{
		Task.Run(delegate
		{
			try
			{
				soundPlayer_1?.Play();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3139(), 199, StringDecryptor.Decode_3846());
			}
		});
	}

	internal static void smethod_4528(SoundPlayer? player, bool P_1, string P_2)
	{
		if (Class283.smethod_1536())
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		if (tickCount - @long < 60 && bool_1 == P_1)
		{
			return;
		}
		@long = tickCount;
		bool_1 = P_1;
		Task.Run(delegate
		{
			try
			{
				player?.Play();
			}
			catch (Exception)
			{
			}
		});
	}

	public static void smethod_4529()
	{
		smethod_4528(soundPlayer, true, StringDecryptor.Decode_3142());
	}

	public static void smethod_4530()
	{
		smethod_4528(soundPlayer_0, false, StringDecryptor.Decode_275());
	}

	public static void smethod_4531(bool P_0)
	{
		if (!Class283.smethod_1536() && smethod_4512())
		{
			if (P_0)
			{
				_ = soundPlayer;
			}
			else
				_ = soundPlayer_0;
			if (P_0)
			{
				smethod_4529();
			}
			else
			{
				smethod_4530();
			}
		}
	}

	public static void smethod_4532(bool P_0)
	{
		if (smethod_4514())
		{
			if (P_0)
			{
				smethod_4529();
			}
			else
			{
				smethod_4530();
			}
		}
	}
}
