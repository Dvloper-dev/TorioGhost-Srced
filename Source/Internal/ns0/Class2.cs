using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace ns0;

public class Class2
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class3
	{
		public static readonly Class3 class3 = new Class3();

		public static Func<Class0, string> func_2;

		public static Func<Class1, bool> func_2_0;

		internal string method_2(Class0 P_0)
		{
			return P_0.property_0;
		}

		internal bool method_3(Class1 P_0)
		{
			return P_0.property_2.EndsWith(StringDecryptor.Decode_3330(), StringComparison.OrdinalIgnoreCase);
		}
	}

	internal static readonly HttpClient httpClient = new HttpClient
	{
		DefaultRequestHeaders = { 
		{
			StringDecryptor.Decode_1(),
			StringDecryptor.Decode_2()
		} }
	};

	internal static readonly TimeSpan timeSpan = TimeSpan.FromSeconds(4L);

	internal const string @string = "Offline";

	public async Task<(bool HasUpdate, string? DownloadUrl, string? LatestVersion, string? Skipped)> method_0()
	{
		if (!NetworkInterface.GetIsNetworkAvailable())
		{
			return (HasUpdate: false, DownloadUrl: null, LatestVersion: null, Skipped: StringDecryptor.Decode_3331());
		}
		try
		{
			using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(timeSpan);
			List<Class0> list = await httpClient.GetFromJsonAsync<List<Class0>>(StringDecryptor.Decode_3332(), cancellationTokenSource.Token);
			if (list == null || list.Count == 0)
			{
				return (HasUpdate: false, DownloadUrl: null, LatestVersion: null, Skipped: null);
			}
			string text = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? StringDecryptor.Decode_3333();
			Class0 @class = list.OrderByDescending((Class0 P_0) => P_0.property_0, Class4.class4).FirstOrDefault();
			if (@class == null)
			{
				return (HasUpdate: false, DownloadUrl: null, LatestVersion: null, Skipped: null);
			}
			string property_ = @class.property_0;
			bool item = Class4.class4.Compare(property_, text) > 0;
			return (HasUpdate: item, DownloadUrl: @class.property_1.FirstOrDefault((Class1 P_0) => P_0.property_2.EndsWith(StringDecryptor.Decode_3330(), StringComparison.OrdinalIgnoreCase))?.property_3, LatestVersion: @class.property_0, Skipped: null);
		}
		catch (Exception ex) when (((ex is OperationCanceledException || ex is HttpRequestException) ? 1 : 0) != 0)
		{
			return (HasUpdate: false, DownloadUrl: null, LatestVersion: null, Skipped: (ex is HttpRequestException { StatusCode: not null }) ? StringDecryptor.Decode_3334() : StringDecryptor.Decode_3331());
		}
		catch (Exception)
		{
			return (HasUpdate: false, DownloadUrl: null, LatestVersion: null, Skipped: null);
		}
	}

	public async Task<bool> method_1(string P_0, string P_1)
	{
		_ = 1;
		try
		{
			await File.WriteAllBytesAsync(P_1, await httpClient.GetByteArrayAsync(P_0));
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
