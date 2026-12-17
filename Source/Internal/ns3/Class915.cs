using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Microsoft.Win32.SafeHandles;
using TorioClient;

namespace ns3;

public static class Class915
{
	private sealed class Class916 : TextWriter
	{
		private const string @string = "[Scanner]";

		private const string string_0 = "\u001b[38;2;255;105;180m[Scanner]\u001b[0m";

		private readonly TextWriter textWriter;

		public Class916(TextWriter P_0)
		{
			textWriter = P_0;
		}

		[SpecialName]
		public Encoding get_Encoding()
		{
			return textWriter.Encoding;
		}

		private static string? smethod_4229(string? P_0)
		{
			if (P_0 == null || !P_0.Contains(StringDecryptor.Decode_3838(), StringComparison.Ordinal))
			{
				return P_0;
			}
			return P_0.Replace(StringDecryptor.Decode_3838(), StringDecryptor.Decode_3839());
		}

		public override void Write(char P_0)
		{
			textWriter.Write(P_0);
		}

		public override void Write(string? P_0)
		{
			textWriter.Write(smethod_4229(P_0));
		}

		public override void WriteLine(string? P_0)
		{
			textWriter.WriteLine(smethod_4229(P_0));
		}

		public override void WriteLine()
		{
			textWriter.WriteLine();
		}

		public override void Flush()
		{
			textWriter.Flush();
		}
	}

	[CompilerGenerated]
	private sealed class Class917
	{
		public Application application;

		internal void method_2295()
		{
			if (application.MainWindow is MainWindow mainWindow)
			{
				mainWindow.SafeExitApplication();
			}
			else
			{
				application.MainWindow?.Close();
			}
		}
	}

	private static bool @bool;

	private static Class937.Delegate7? delegate7;

	private const uint @uint = 1073741824u;

	private const uint uint_0 = 2u;

	private const uint uint_1 = 3u;

	public static readonly bool bool_0;

	public static void smethod_4225()
	{
		if (!bool_0 || @bool)
		{
			return;
		}
		Class937.smethod_4355();
		if (!Class937.smethod_4352())
		{
			return;
		}
		@bool = true;
		Class937.smethod_4356(App.IsDisguised ? StringDecryptor.Decode_3064() : StringDecryptor.Decode_3063());
		smethod_4226();
		if (App.IsDisguised)
		{
			try
			{
				nint num = Class937.smethod_4353();
				if (num != IntPtr.Zero)
				{
					nint num2 = smethod_4227();
					if (num2 != IntPtr.Zero)
					{
						Class937.smethod_4397(num, 128u, 0, num2);
						Class937.smethod_4397(num, 128u, 1, num2);
						Class937.smethod_4396(num, -14, num2);
						Class937.smethod_4396(num, -34, num2);
					}
				}
			}
			catch
			{
			}
		}
		nint num3 = Class937.smethod_4361(StringDecryptor.Decode_3065(), 1073741824u, 2u, IntPtr.Zero, 3u, 0u, IntPtr.Zero);
		FileStream stream = new FileStream(new SafeFileHandle(num3, ownsHandle: true), FileAccess.Write);
		nint num4 = Class937.smethod_4361(StringDecryptor.Decode_3065(), 3221225472u, 3u, IntPtr.Zero, 3u, 0u, IntPtr.Zero);
		uint num6;
		bool num5 = num4 != IntPtr.Zero && num4 != new IntPtr(-1) && Class937.smethod_4359(num4, out num6) && Class937.smethod_4360(num4, num6 | 4);
		if (num4 != IntPtr.Zero && num4 != new IntPtr(-1))
		{
			Class937.smethod_4365(num4);
		}
		TextWriter textWriter = new StreamWriter(stream)
		{
			AutoFlush = true
		};
		if (num5)
		{
			textWriter = new Class916(textWriter);
		}
		Console.SetOut(textWriter);
		Console.SetError(textWriter);
		try
		{
			nint num7 = Class937.smethod_4357(-11);
			if (num7 == IntPtr.Zero || num7 == new IntPtr(-1))
			{
				num7 = num3;
			}
			if (num7 != IntPtr.Zero && num7 != new IntPtr(-1))
			{
				Class937.Struct414 @struct = new Class937.Struct414
				{
					@short = 120,
					short_0 = 5000
				};
				Class937.smethod_4358(num7, @struct);
			}
		}
		catch
		{
		}
		nint num8 = Class937.smethod_4357(-10);
		if (num8 != IntPtr.Zero && Class937.smethod_4359(num8, out var num9))
		{
			num9 &= 0xFFFFFFEFu;
			num9 &= 0xFFFFFFF7u;
			num9 &= 0xFFFFFDFFu;
			num9 &= 0xFFFFFFBFu;
			num9 |= 0x80;
			Class937.smethod_4360(num8, num9);
		}
		delegate7 = smethod_4228;
		Class937.smethod_4354(delegate7, true);
	}

	private static void smethod_4226()
	{
		try
		{
			nint num = Class937.smethod_4353();
			if (num != IntPtr.Zero)
			{
				nint num2 = Class937.smethod_4280(num, false);
				if (num2 != IntPtr.Zero)
				{
					Class937.smethod_4281(num2, 61536u, 0u);
				}
			}
		}
		catch (Exception ex)
		{
			Class918.smethod_4230(ex, StringDecryptor.Decode_3066(), 128, StringDecryptor.Decode_3067());
		}
	}

	public static nint smethod_4227()
	{
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.System);
			string text = Path.Combine(folderPath, StringDecryptor.Decode_3068());
			if (File.Exists(text))
			{
				nint num = Class937.smethod_4398(IntPtr.Zero, text, 0u);
				if (num != IntPtr.Zero && num != new IntPtr(1))
				{
					return num;
				}
			}
			string text2 = Path.Combine(folderPath, StringDecryptor.Decode_3069());
			if (File.Exists(text2))
			{
				nint num2 = Class937.smethod_4398(IntPtr.Zero, text2, 316u);
				if (num2 != IntPtr.Zero && num2 != new IntPtr(1))
				{
					return num2;
				}
			}
		}
		catch
		{
		}
		return IntPtr.Zero;
	}

	private static bool smethod_4228(uint P_0)
	{
		if (P_0 == 0 || P_0 == 2)
		{
			bool flag = false;
			try
			{
				Application application = Application.Current;
				if (application != null && !application.Dispatcher.HasShutdownStarted)
				{
					application.Dispatcher.BeginInvoke((Action)delegate
					{
						if (application.MainWindow is MainWindow mainWindow)
						{
							mainWindow.SafeExitApplication();
						}
						else
						{
							application.MainWindow?.Close();
						}
					});
					flag = true;
				}
			}
			catch
			{
			}
			if (!flag || !MainWindow.manualResetEventSlim.Wait(4500))
			{
				App.RunEmergencyMemoryCleanup(flag ? StringDecryptor.Decode_3071() : StringDecryptor.Decode_3070());
			}
			return true;
		}
		return false;
	}
}
