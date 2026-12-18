using System;
using System.Diagnostics;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Microsoft.Win32;
using ns3;

namespace ns0;

public static class Class13
{
	internal const string @string = "SOFTWARE\\Policies\\Microsoft\\WindowsStore";

	internal const string CardId = "SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\WindowsStore\\WindowsUpdate";

	internal const string string_1 = "AutoDownload";

	public static bool smethod_51()
	{
		try
		{
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(StringDecryptor.Decode_330()))
			{
				if (registryKey != null && registryKey.GetValue(StringDecryptor.Decode_331()) is int num && num == 2)
				{
					return true;
				}
			}
			using RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey(StringDecryptor.Decode_332());
			if (registryKey2 != null && registryKey2.GetValue(StringDecryptor.Decode_331()) is int num2 && num2 == 2)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_333(), 36, StringDecryptor.Decode_334());
		}
		return false;
	}

	public static bool smethod_52()
	{
		return smethod_53(!smethod_51());
	}

	public static bool smethod_53(bool P_0)
	{
		try
		{
			string text = (P_0 ? StringDecryptor.Decode_336() : StringDecryptor.Decode_335());
			using Process process = Process.Start(new ProcessStartInfo
			{
				FileName = StringDecryptor.Decode_337(),
				Arguments = StringDecryptor.Decode_338() + text + StringDecryptor.Decode_339(),
				UseShellExecute = false,
				CreateNoWindow = true
			});
			process?.WaitForExit();
			return true;
		}
		catch
		{
			return false;
		}
	}
}
