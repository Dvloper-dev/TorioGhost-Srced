using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Overlay.Direct2D;
using ns0;
using ns1;
using ns3;
using ns4;

namespace TorioClient;

public class App : Application
{
	[CompilerGenerated]
	internal static class Class5
	{
		public static Action action;

		public static Action action_0;

		public static Action action_1;

		public static Action action_2;

		public static Action action_3;

		public static Action action_4;

		public static Action action_5;

		public static Action action_6;

		public static Action action_7;

		public static Action action_8;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class6
	{
		public static readonly Class6 class6 = new Class6();

		public static DispatcherUnhandledExceptionEventHandler dispatcherUnhandledExcep;

		public static UnhandledExceptionEventHandler unhandledExceptionEventH;

		public static EventHandler eventHandler;

		public static Action action;

		internal void method_4(object P_0, DispatcherUnhandledExceptionEventArgs P_1)
		{
			string fullExceptionDetails = GetFullExceptionDetails(P_1.Exception);
			Console.WriteLine(fullExceptionDetails);
			MessageBox.Show(fullExceptionDetails, StringDecryptor.Decode_3335(), MessageBoxButton.OK, MessageBoxImage.Hand);
			RunEmergencyMemoryCleanup(StringDecryptor.Decode_3336());
		}

		internal void method_5(object P_0, UnhandledExceptionEventArgs P_1)
		{
			if (P_1.ExceptionObject is Exception ex)
			{
				string fullExceptionDetails = GetFullExceptionDetails(ex);
				Console.WriteLine(fullExceptionDetails);
				MessageBox.Show(fullExceptionDetails, StringDecryptor.Decode_3335(), MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			RunEmergencyMemoryCleanup(StringDecryptor.Decode_3337());
		}

		internal void method_6(object? _, EventArgs P_1)
		{
			RunEmergencyMemoryCleanup(StringDecryptor.Decode_3338());
		}

		internal void method_7()
		{
			ProcessManager.smethod_4310(IntPtr.Zero);
		}
	}

	[CompilerGenerated]
	internal static bool @bool = false;

	internal static readonly string @string = StringDecryptor.Decode_41();

	internal static int @int;

	internal Mutex? mutex;

	internal bool bool_0;

	public static bool IsDisguised
	{
		[CompilerGenerated]
		get
		{
			return @bool;
		}
		[CompilerGenerated]
		internal set
		{
			@bool = value;
		}
	}

	protected override void OnStartup(StartupEventArgs e)
	{
		bool flag = false;
		string[] args = e.Args;
		for (int i = 0; i < args.Length; i++)
		{
			if (args[i].Equals(StringDecryptor.Decode_6(), StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
				IsDisguised = true;
				break;
			}
		}
		if (new Class7(StringDecryptor.Decode_7()).method_40(StringDecryptor.Decode_8()) && !flag)
		{
			if (IsInstanceAlreadyRunning())
			{
				try
				{
					ActivateExistingInstance();
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_9(), 47, StringDecryptor.Decode_10());
				}
				Shutdown();
				return;
			}
			try
			{
				string text = Process.GetCurrentProcess().MainModule?.FileName ?? StringDecryptor.Decode_0();
				if (!string.IsNullOrEmpty(text))
				{
					string text2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), StringDecryptor.Decode_11(), StringDecryptor.Decode_12());
					Directory.CreateDirectory(text2);
					string text3 = Path.Combine(text2, StringDecryptor.Decode_13());
					File.Copy(text, text3, overwrite: true);
					Process.Start(new ProcessStartInfo
					{
						FileName = text3,
						Arguments = StringDecryptor.Decode_6(),
						UseShellExecute = true,
						WorkingDirectory = Path.GetDirectoryName(text)
					});
					Class965.smethod_4592();
					Environment.Exit(0);
					return;
				}
			}
			catch (Exception)
			{
			}
		}
		bool createdNew = false;
		try
		{
			mutex = new Mutex(initiallyOwned: true, @string, out createdNew);
		}
		catch (AbandonedMutexException)
		{
			createdNew = true;
		}
		catch (Exception)
		{
			createdNew = true;
		}
		if (!createdNew)
		{
			try
			{
				ActivateExistingInstance();
			}
			catch (Exception ex5)
			{
				MemoryManager.smethod_4230(ex5, StringDecryptor.Decode_9(), 104, StringDecryptor.Decode_10());
			}
			Shutdown();
			return;
		}
		Class1020.smethod_4724();
		Class1017.smethod_4704();
		if (!IsDisguised)
		{
			try
			{
				ProcessManager.smethod_4378(StringDecryptor.Decode_14());
			}
			catch (Exception ex6)
			{
				MemoryManager.smethod_4230(ex6, StringDecryptor.Decode_9(), 118, StringDecryptor.Decode_10());
			}
		}
		InGameWindows.Hook();
		base.OnStartup(e);
		Class941.smethod_4507();
		Class985.smethod_4624();
		Class955.smethod_4552();
		base.DispatcherUnhandledException += delegate(object P_0, DispatcherUnhandledExceptionEventArgs P_1)
		{
			string fullExceptionDetails = GetFullExceptionDetails(P_1.Exception);
			Console.WriteLine(fullExceptionDetails);
			MessageBox.Show(fullExceptionDetails, StringDecryptor.Decode_3335(), MessageBoxButton.OK, MessageBoxImage.Hand);
			RunEmergencyMemoryCleanup(StringDecryptor.Decode_3336());
		};
		AppDomain.CurrentDomain.UnhandledException += delegate(object P_0, UnhandledExceptionEventArgs P_1)
		{
			if (P_1.ExceptionObject is Exception ex7)
			{
				string fullExceptionDetails = GetFullExceptionDetails(ex7);
				Console.WriteLine(fullExceptionDetails);
				MessageBox.Show(fullExceptionDetails, StringDecryptor.Decode_3335(), MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			RunEmergencyMemoryCleanup(StringDecryptor.Decode_3337());
		};
		AppDomain.CurrentDomain.ProcessExit += delegate
		{
			RunEmergencyMemoryCleanup(StringDecryptor.Decode_3338());
		};
	}

	internal static string GetFullExceptionDetails(Exception ex)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Exception ex2 = ex;
		int num = 1;
		while (ex2 != null)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(27, 2, stringBuilder2);
			handler.AppendLiteral(StringDecryptor.Decode_15());
			handler.AppendFormatted(num);
			handler.AppendLiteral(StringDecryptor.Decode_16());
			handler.AppendFormatted(ex2.GetType().FullName);
			handler.AppendLiteral(StringDecryptor.Decode_17());
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral(StringDecryptor.Decode_18());
			handler.AppendFormatted(ex2.Message);
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral(StringDecryptor.Decode_19());
			handler.AppendFormatted(ex2.Source);
			stringBuilder5.AppendLine(ref handler);
			if (ex2 is FileNotFoundException ex3)
			{
				if (!string.IsNullOrEmpty(ex3.FileName))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
					handler.AppendLiteral(StringDecryptor.Decode_20());
					handler.AppendFormatted(ex3.FileName);
					stringBuilder6.AppendLine(ref handler);
				}
				if (!string.IsNullOrEmpty(ex3.FusionLog))
				{
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
					handler.AppendLiteral(StringDecryptor.Decode_21());
					handler.AppendFormatted(ex3.FusionLog);
					stringBuilder7.AppendLine(ref handler);
				}
			}
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
			handler.AppendLiteral(StringDecryptor.Decode_22());
			handler.AppendFormatted(ex2.StackTrace);
			stringBuilder8.AppendLine(ref handler);
			stringBuilder.AppendLine();
			ex2 = ex2.InnerException;
			num++;
		}
		return stringBuilder.ToString();
	}

	protected override void OnExit(ExitEventArgs e)
	{
		RunEmergencyMemoryCleanup(StringDecryptor.Decode_23());
		try
		{
			mutex?.ReleaseMutex();
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_9(), 183, StringDecryptor.Decode_23());
		}
		base.OnExit(e);
	}

	internal static bool IsInstanceAlreadyRunning()
	{
		try
		{
			using (Mutex.OpenExisting(@string))
			{
				return true;
			}
		}
		catch (WaitHandleCannotBeOpenedException)
		{
			return false;
		}
		catch
		{
			return false;
		}
	}

	internal static void ActivateExistingInstance()
	{
		Process currentProcess = Process.GetCurrentProcess();
		Process[] processesByName = Process.GetProcessesByName(currentProcess.ProcessName);
		foreach (Process process in processesByName)
		{
			if (process.Id == currentProcess.Id)
			{
				continue;
			}
			nint mainWindowHandle = process.MainWindowHandle;
			if (mainWindowHandle != IntPtr.Zero)
			{
				if (ProcessManager.smethod_4291(mainWindowHandle))
				{
					ProcessManager.smethod_4290(mainWindowHandle, 9);
				}
				ForceForegroundWindow(mainWindowHandle);
				break;
			}
		}
	}

	internal static void ForceForegroundWindow(nint hWnd)
	{
		uint num = ProcessManager.smethod_4301(ProcessManager.smethod_4298(), IntPtr.Zero);
		uint num2 = ProcessManager.smethod_4301(hWnd, IntPtr.Zero);
		uint num3 = ProcessManager.smethod_4350();
		bool flag = ProcessManager.smethod_4302(num3, num, true);
		bool num4 = ProcessManager.smethod_4302(num3, num2, true);
		ProcessManager.smethod_4303(hWnd);
		ProcessManager.smethod_4295(hWnd);
		if (flag)
		{
			ProcessManager.smethod_4302(num3, num, false);
		}
		if (num4)
		{
			ProcessManager.smethod_4302(num3, num2, false);
		}
	}

	internal static void RunEmergencyMemoryCleanup(string reason)
	{
		if (Interlocked.Exchange(ref @int, 1) == 0)
		{
			ClientCore.smethod_185();
			SafeCleanup(StringDecryptor.Decode_24(), UtilityHelper.smethod_3998);
			SafeCleanup(StringDecryptor.Decode_25(), Class1024.smethod_4753().method_2544);
			SafeCleanup(StringDecryptor.Decode_26(), Class378.smethod_1849);
			SafeCleanup(StringDecryptor.Decode_27(), UtilityHelper.smethod_4004);
			SafeCleanup(StringDecryptor.Decode_28(), Class874.smethod_4087);
			SafeCleanup(StringDecryptor.Decode_29(), delegate
			{
				ProcessManager.smethod_4310(IntPtr.Zero);
			});
			SafeCleanup(StringDecryptor.Decode_30(), GuiOverlayManager.Instance.Cleanup);
			SafeCleanup(StringDecryptor.Decode_31(), Class294.smethod_1559);
			SafeCleanup(StringDecryptor.Decode_32(), Class982.smethod_4622().method_2431);
			SafeCleanup(StringDecryptor.Decode_33(), ConcurrentQueue.smethod_4625().method_2475);
			SafeCleanup(StringDecryptor.Decode_34(), Class955.smethod_4550);
			SafeCleanup(StringDecryptor.Decode_35(), Class283.smethod_1518);
			SafeCleanup(StringDecryptor.Decode_36(), Class289.smethod_1541);
			SafeCleanup(StringDecryptor.Decode_37(), ClientCore.smethod_155);
			SafeCleanup(StringDecryptor.Decode_38(), UtilityHelper.smethod_4005);
			Class965.smethod_4592();
		}
	}

	internal static void SafeCleanup(string name, Action action)
	{
		try
		{
			action();
		}
		catch (Exception)
		{
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	public void InitializeComponent()
	{
		if (!bool_0)
		{
			bool_0 = true;
			base.StartupUri = new Uri(StringDecryptor.Decode_39(), UriKind.Relative);
			Uri resourceLocator = new Uri(StringDecryptor.Decode_40(), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[STAThread]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	public static void Main()
	{
		App app = new App();
		app.InitializeComponent();
		app.Run();
	}
}
