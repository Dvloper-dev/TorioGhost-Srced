using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using DiscordRPC;
using ns3;
using ns4;

namespace ns0;

internal static class Class247
{
	[CompilerGenerated]
	internal static class Class248
	{
		public static Action action;

		public static Action action_0;

		public static Action<string> action_1;

		public static Action<bool> action_1_0;
	}

	internal const string @string = "1468074806770667597";

	internal const string CardId = "torioicon";

	internal const string string_1 = "minecraft";

	internal static readonly Dictionary<string, string> dictionary_2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		[StringDecryptor.Decode_811()] = StringDecryptor.Decode_812(),
		[StringDecryptor.Decode_813()] = StringDecryptor.Decode_812(),
		[StringDecryptor.Decode_814()] = StringDecryptor.Decode_812(),
		[StringDecryptor.Decode_815()] = StringDecryptor.Decode_812(),
		[StringDecryptor.Decode_816()] = StringDecryptor.Decode_812(),
		[StringDecryptor.Decode_817()] = StringDecryptor.Decode_818(),
		[StringDecryptor.Decode_819()] = StringDecryptor.Decode_820(),
		[StringDecryptor.Decode_821()] = StringDecryptor.Decode_822(),
		[StringDecryptor.Decode_823()] = StringDecryptor.Decode_799(),
		[StringDecryptor.Decode_824()] = StringDecryptor.Decode_799(),
		[StringDecryptor.Decode_825()] = StringDecryptor.Decode_826(),
		[StringDecryptor.Decode_827()] = StringDecryptor.Decode_828()
	};

	internal static readonly Dictionary<string, string> dictionary_2_0 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
	{
		[StringDecryptor.Decode_811()] = StringDecryptor.Decode_829(),
		[StringDecryptor.Decode_813()] = StringDecryptor.Decode_829(),
		[StringDecryptor.Decode_814()] = StringDecryptor.Decode_829(),
		[StringDecryptor.Decode_815()] = StringDecryptor.Decode_829(),
		[StringDecryptor.Decode_816()] = StringDecryptor.Decode_829(),
		[StringDecryptor.Decode_817()] = StringDecryptor.Decode_830(),
		[StringDecryptor.Decode_819()] = StringDecryptor.Decode_831(),
		[StringDecryptor.Decode_821()] = StringDecryptor.Decode_832(),
		[StringDecryptor.Decode_823()] = StringDecryptor.Decode_833(),
		[StringDecryptor.Decode_824()] = StringDecryptor.Decode_834(),
		[StringDecryptor.Decode_825()] = StringDecryptor.Decode_835(),
		[StringDecryptor.Decode_827()] = StringDecryptor.Decode_836()
	};

	internal static DiscordRpcClient? discordRpcClient;

	internal static bool @bool;

	internal static readonly object @object = new object();

	internal static bool bool_0 = false;

	internal static bool bool_1 = false;

	internal static string string_2 = string.Empty;

	internal static string string_3 = string.Empty;

	internal static string? string_4;

	internal static string? string_5;

	internal static string? string_6;

	internal static string? string_7;

	public static void smethod_1373(string P_0 = "")
	{
		lock (@object)
		{
			if (!string.IsNullOrEmpty(P_0))
			{
				string_3 = P_0;
			}
			if (@bool)
			{
				return;
			}
			@bool = true;
			if (discordRpcClient == null)
			{
				discordRpcClient = new DiscordRpcClient(StringDecryptor.Decode_796());
				discordRpcClient.Initialize();
			}
			string_4 = null;
			string_5 = null;
			string_6 = null;
			string_7 = null;
		}
		DisposableResource.sproperty_14.method_2283(smethod_1376);
		DisposableResource.sproperty_14.method_2285(smethod_1377);
		Class1007.smethod_4670(smethod_1379);
		ThreadWorker.sproperty_11.method_2214(smethod_1378);
		bool_0 = DisposableResource.sproperty_14.method_2281() == 1;
		string_2 = Class1007.smethod_4672();
		bool_1 = bool_0 && !ThreadWorker.sproperty_11.method_2212();
		if (bool_0)
		{
			Class238.smethod_1360();
		}
		smethod_1380();
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_797(), true);
	}

	public static void smethod_1374()
	{
		lock (@object)
		{
			if (!@bool)
			{
				return;
			}
			@bool = false;
			DisposableResource.sproperty_14.method_2284(smethod_1376);
			DisposableResource.sproperty_14.method_2286(smethod_1377);
			Class1007.smethod_4671(smethod_1379);
			ThreadWorker.sproperty_11.method_2215(smethod_1378);
			if (discordRpcClient != null)
			{
				discordRpcClient.ClearPresence();
				discordRpcClient.Dispose();
				discordRpcClient = null;
			}
		}
		ConcurrentQueue.smethod_4625().method_2471(StringDecryptor.Decode_797(), false);
	}

	public static void smethod_1375()
	{
		smethod_1381(StringDecryptor.Decode_371(), StringDecryptor.Decode_798(), StringDecryptor.Decode_799(), StringDecryptor.Decode_371(), null, null);
	}

	internal static void smethod_1376()
	{
		lock (@object)
		{
			bool_0 = true;
			string_2 = Class1007.smethod_4672();
			if (!ThreadWorker.sproperty_11.method_2212())
			{
				bool_1 = true;
			}
		}
		smethod_1380();
	}

	internal static void smethod_1377()
	{
		lock (@object)
		{
			bool_0 = false;
			bool_1 = false;
			string_2 = string.Empty;
		}
		smethod_1380();
	}

	internal static void smethod_1378(bool P_0)
	{
		lock (@object)
		{
			if (bool_0 && !P_0)
			{
				bool_1 = true;
			}
		}
		smethod_1380();
	}

	internal static void smethod_1379(string P_0)
	{
		lock (@object)
		{
			string_2 = P_0;
		}
		smethod_1380();
	}

	internal static void smethod_1380()
	{
		bool flag;
		bool flag2;
		string text;
		string text2;
		lock (@object)
		{
			flag = bool_0;
			flag2 = bool_1;
			text = string_2;
			text2 = string_3;
		}
		string text3 = (string.IsNullOrEmpty(text2) ? StringDecryptor.Decode_801() : (StringDecryptor.Decode_800() + text2));
		if (!flag || !flag2)
		{
			smethod_1381(text3, StringDecryptor.Decode_802(), StringDecryptor.Decode_799(), StringDecryptor.Decode_371(), null, null);
		}
		else if (!string.IsNullOrEmpty(text))
		{
			if (dictionary_2_0.TryGetValue(text, out string value))
			{
				string value2;
				string text4 = (dictionary_2.TryGetValue(text, out value2) ? value2 : StringDecryptor.Decode_799());
				smethod_1381(text3, value, text4, value, StringDecryptor.Decode_799(), StringDecryptor.Decode_803());
			}
			else
			{
				smethod_1381(text3, StringDecryptor.Decode_804(), StringDecryptor.Decode_799(), StringDecryptor.Decode_803(), StringDecryptor.Decode_805(), StringDecryptor.Decode_806());
			}
		}
		else
		{
			smethod_1381(text3, StringDecryptor.Decode_804(), StringDecryptor.Decode_799(), StringDecryptor.Decode_803(), StringDecryptor.Decode_805(), StringDecryptor.Decode_806());
		}
	}

	internal static void smethod_1381(string P_0, string? state, string P_2, string P_3, string? smallKey, string? smallText)
	{
		lock (@object)
		{
			if (@bool && discordRpcClient != null && (!(string_4 == P_0) || !(string_5 == state) || !(string_6 == P_2) || !(string_7 == smallKey)))
			{
				string_4 = P_0;
				string_5 = state;
				string_6 = P_2;
				string_7 = smallKey;
				RichPresence richPresence = new RichPresence();
				richPresence.Details = P_0;
				richPresence.State = state;
				richPresence.Timestamps = Timestamps.Now;
				richPresence.Assets = new Assets
				{
					LargeImageKey = P_2,
					LargeImageText = P_3,
					SmallImageKey = (smallKey ?? string.Empty),
					SmallImageText = (smallText ?? string.Empty)
				};
				richPresence.Buttons = new Button[2]
				{
					new Button
					{
						Label = StringDecryptor.Decode_807(),
						Url = StringDecryptor.Decode_808()
					},
					new Button
					{
						Label = StringDecryptor.Decode_809(),
						Url = StringDecryptor.Decode_810()
					}
				};
				RichPresence presence = richPresence;
				discordRpcClient.SetPresence(presence);
			}
		}
	}
}
