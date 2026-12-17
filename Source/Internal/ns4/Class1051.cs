using System;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using ns0;
using ns3;

namespace ns4;

internal static class Class1051
{
	public static (string[] Options, bool StoreText) smethod_4775(string P_0)
	{
		if (!(P_0 == StringDecryptor.Decode_3316()))
		{
			if (!(P_0 == StringDecryptor.Decode_3317()))
			{
				if (!(P_0 == StringDecryptor.Decode_3318()))
				{
					if (P_0 == StringDecryptor.Decode_3319())
					{
						return (Options: Class263.array, StoreText: true);
					}
					throw new ArgumentException(StringDecryptor.Decode_3320() + P_0);
				}
				return (Options: Class946.smethod_4521(), StoreText: true);
			}
			return (Options: Class203.array_0, StoreText: false);
		}
		return (Options: BundledFonts.DisplayNames, StoreText: true);
	}
}
