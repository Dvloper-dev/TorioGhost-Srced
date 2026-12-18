using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns1;
using ns3;
using ns4;

namespace ns0;

internal static class Class279
{
	[CompilerGenerated]
	internal static class Class280
	{
		public static Func<string, bool> func_2;

		public static Func<string, bool> func_2_0;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class281
	{
		public static readonly Class281 class281 = new Class281();

		public static Action action;

		public static Func<Task?> func_1;

		public static Func<string, bool> func_2;

		public static Func<string, bool> func_2_0;

		internal void method_1045()
		{
			try
			{
				foreach (Window window in Application.Current.Windows)
				{
					try
					{
						window.Close();
					}
					catch
					{
					}
				}
				Application.Current.Shutdown();
			}
			catch
			{
				Environment.Exit(0);
			}
		}

		internal async Task? method_1046()
		{
			await Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
			Environment.Exit(0);
		}

		internal bool method_1047(string P_0)
		{
			return !string.IsNullOrWhiteSpace(P_0);
		}

		internal bool method_1048(string P_0)
		{
			return !string.IsNullOrWhiteSpace(P_0);
		}
	}

	internal static bool @bool;

	internal static readonly object @object = new object();

	public static void smethod_1507()
	{
		lock (@object)
		{
			if (@bool)
			{
				return;
			}
			@bool = true;
		}
		try
		{
			Class7.sproperty_0?.method_26();
			ClientCore.smethod_185();
			ConcurrentQueue.smethod_4625().method_2475();
			Class955.smethod_4550();
			BitHelper.smethod_1203();
			ClientCore.smethod_156();
			ClientCore.smethod_187();
			ClientCore.smethod_191();
			try
			{
				UtilityHelper.smethod_3998();
			}
			catch
			{
			}
			UtilityHelper.smethod_3994();
			try
			{
				Class874.smethod_4087();
			}
			catch
			{
			}
			MemoryPool.smethod_4014();
			try
			{
				ProcessManager.smethod_4310(IntPtr.Zero);
			}
			catch
			{
			}
			try
			{
				Class289.smethod_1541();
			}
			catch
			{
			}
			try
			{
				GuiOverlayManager.Instance.Cleanup();
			}
			catch
			{
			}
			try
			{
				HashHelper.smethod_2392();
			}
			catch
			{
			}
			smethod_1508();
			var (list, list2) = smethod_1509();
			smethod_1511(list, list2);
			smethod_1512(list, list2);
			if (Application.Current != null)
			{
				Application.Current.Dispatcher.BeginInvoke((Action)delegate
				{
					try
					{
						foreach (Window window in Application.Current.Windows)
						{
							try
							{
								window.Close();
							}
							catch
							{
							}
						}
						Application.Current.Shutdown();
					}
					catch
					{
						Environment.Exit(0);
					}
				});
			}
			Task.Run(async delegate
			{
				await Task.Delay(1000).ConfigureAwait(continueOnCapturedContext: false);
				Environment.Exit(0);
			});
		}
		catch (Exception)
		{
			try
			{
				var (list3, list4) = smethod_1509();
				smethod_1511(list3, list4);
				smethod_1512(list3, list4);
			}
			catch
			{
			}
			Environment.Exit(0);
		}
	}

	internal static void smethod_1508()
	{
		try
		{
			GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
			GC.WaitForPendingFinalizers();
			GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
			using Process process = Process.GetCurrentProcess();
			ProcessManager.smethod_4375(process.Handle, new IntPtr(-1), new IntPtr(-1));
		}
		catch
		{
		}
	}

	internal static (List<string> Files, List<string> Dirs) smethod_1509()
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string text = Environment.ProcessPath;
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			text = Process.GetCurrentProcess().MainModule?.FileName;
		}
		if (!string.IsNullOrEmpty(text))
		{
			hashSet.Add(text);
			hashSet.Add(text + StringDecryptor.Decode_407());
		}
		HashSet<string> hashSet3 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (!string.IsNullOrEmpty(text))
		{
			string directoryName = Path.GetDirectoryName(text);
			if (directoryName != null && directoryName.Length > 0)
			{
				hashSet3.Add(directoryName);
			}
		}
		if (!string.IsNullOrEmpty(AppContext.BaseDirectory))
		{
			hashSet3.Add(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory));
		}
		string text2 = Class7.sproperty_0?.method_8();
		if (text2 != null && text2.Length > 0)
		{
			hashSet.Add(text2);
			string directoryName2 = Path.GetDirectoryName(text2);
			if (directoryName2 != null && directoryName2.Length > 0)
			{
				hashSet3.Add(directoryName2);
				smethod_1510(hashSet, directoryName2, Path.GetFileName(text2) + StringDecryptor.Decode_981());
				smethod_1510(hashSet, directoryName2, Path.GetFileName(text2) + StringDecryptor.Decode_982());
			}
		}
		hashSet.Add(ClientCore.smethod_181());
		foreach (string item in hashSet3)
		{
			hashSet.Add(Path.Combine(item, StringDecryptor.Decode_7()));
			hashSet.Add(Path.Combine(item, StringDecryptor.Decode_369()));
			hashSet.Add(Path.Combine(item, StringDecryptor.Decode_983()));
			hashSet.Add(Path.Combine(item, StringDecryptor.Decode_984()));
			smethod_1510(hashSet, item, StringDecryptor.Decode_985());
			smethod_1510(hashSet, item, StringDecryptor.Decode_986());
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
		if (!string.IsNullOrEmpty(folderPath))
		{
			hashSet2.Add(Path.Combine(folderPath, StringDecryptor.Decode_11(), StringDecryptor.Decode_12()));
		}
		string tempPath = Path.GetTempPath();
		if (!string.IsNullOrEmpty(tempPath))
		{
			hashSet2.Add(Path.Combine(tempPath, StringDecryptor.Decode_987()));
			hashSet2.Add(Path.Combine(tempPath, StringDecryptor.Decode_988(), StringDecryptor.Decode_989()));
		}
		string text3 = Class965.smethod_4591();
		if (text3 != null)
		{
			hashSet2.Add(text3);
		}
		return (Files: hashSet.Where((string P_0) => !string.IsNullOrWhiteSpace(P_0)).ToList(), Dirs: hashSet2.Where((string P_0) => !string.IsNullOrWhiteSpace(P_0)).ToList());
	}

	internal static void smethod_1510(HashSet<string> P_0, string P_1, string P_2)
	{
		try
		{
			if (!Directory.Exists(P_1))
			{
				return;
			}
			foreach (string item in Directory.EnumerateFiles(P_1, P_2))
			{
				P_0.Add(item);
			}
		}
		catch
		{
		}
	}

	internal static void smethod_1511(List<string> P_0, List<string> P_1)
	{
		foreach (string item in P_0)
		{
			try
			{
				if (File.Exists(item))
				{
					File.Delete(item);
				}
			}
			catch
			{
			}
		}
		foreach (string item2 in P_1)
		{
			try
			{
				if (Directory.Exists(item2))
				{
					Directory.Delete(item2, recursive: true);
				}
			}
			catch
			{
			}
		}
	}

	internal static void smethod_1512(List<string> P_0, List<string> P_1)
	{
		try
		{
			List<string> list = P_0.Where(File.Exists).ToList();
			List<string> list2 = P_1.Where(Directory.Exists).ToList();
			if (list.Count == 0 && list2.Count == 0)
			{
				return;
			}
			List<string> list3 = new List<string> { StringDecryptor.Decode_990() };
			foreach (string item in list)
			{
				list3.Add(StringDecryptor.Decode_991() + item + StringDecryptor.Decode_992());
			}
			foreach (string item2 in list2)
			{
				list3.Add(StringDecryptor.Decode_993() + item2 + StringDecryptor.Decode_992());
			}
			list3.Add(StringDecryptor.Decode_990());
			foreach (string item3 in list)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(30, 2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_994());
				defaultInterpolatedStringHandler.AppendFormatted(item3);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_995());
				defaultInterpolatedStringHandler.AppendFormatted(item3);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_992());
				list3.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			foreach (string item4 in list2)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(29, 2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_994());
				defaultInterpolatedStringHandler.AppendFormatted(item4);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_996());
				defaultInterpolatedStringHandler.AppendFormatted(item4);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_992());
				list3.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			}
			Process.Start(new ProcessStartInfo
			{
				FileName = StringDecryptor.Decode_443(),
				Arguments = StringDecryptor.Decode_997() + string.Join(StringDecryptor.Decode_998(), list3),
				CreateNoWindow = true,
				UseShellExecute = false,
				WindowStyle = ProcessWindowStyle.Hidden
			});
		}
		catch
		{
		}
	}
}
