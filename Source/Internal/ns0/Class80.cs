using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns4;

namespace ns0;

public static class Class80
{
	public static bool smethod_65(string P_0)
	{
		try
		{
			string text = Process.GetCurrentProcess().MainModule?.FileName;
			if (string.IsNullOrEmpty(text))
			{
				MessageBox.Show(StringDecryptor.Decode_404(), StringDecryptor.Decode_405(), MessageBoxButton.OK, MessageBoxImage.Hand);
				return false;
			}
			if (!File.Exists(P_0))
			{
				MessageBox.Show(StringDecryptor.Decode_406(), StringDecryptor.Decode_405(), MessageBoxButton.OK, MessageBoxImage.Hand);
				return false;
			}
			int id = Process.GetCurrentProcess().Id;
			string text2 = text + StringDecryptor.Decode_407();
			string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), StringDecryptor.Decode_408(), StringDecryptor.Decode_409(), StringDecryptor.Decode_337());
			bool num = File.Exists(text3);
			string text4 = Class965.smethod_4591();
			if (num)
			{
				string[] array = new string[7];
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(436, 8);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_410());
				defaultInterpolatedStringHandler.AppendFormatted(id);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_411());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_412());
				defaultInterpolatedStringHandler.AppendFormatted(id);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_413());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_414());
				defaultInterpolatedStringHandler.AppendFormatted(text2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_415());
				defaultInterpolatedStringHandler.AppendFormatted(text2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_416());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_417());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_418());
				defaultInterpolatedStringHandler.AppendFormatted(text2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_419());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_417());
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_418());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_419());
				array[0] = defaultInterpolatedStringHandler.ToStringAndClear();
				array[1] = ((text4 == null) ? StringDecryptor.Decode_0() : (StringDecryptor.Decode_420() + text4.Replace(StringDecryptor.Decode_421(), StringDecryptor.Decode_422()) + StringDecryptor.Decode_423()));
				array[2] = StringDecryptor.Decode_424();
				array[3] = default!;
				array[4] = StringDecryptor.Decode_425();
				array[5] = text2;
				array[6] = StringDecryptor.Decode_426();
				string text5 = string.Concat(array);
				Process.Start(new ProcessStartInfo
				{
					FileName = text3,
					Arguments = StringDecryptor.Decode_427() + text5 + StringDecryptor.Decode_339(),
					CreateNoWindow = true,
					UseShellExecute = false,
					WindowStyle = ProcessWindowStyle.Hidden
				});
			}
			else
			{
				string[] obj = new string[12]
				{
					StringDecryptor.Decode_428(),
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(28, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_429());
				defaultInterpolatedStringHandler.AppendFormatted(id);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_430());
				obj[1] = defaultInterpolatedStringHandler.ToStringAndClear();
				obj[2] = StringDecryptor.Decode_431();
				obj[3] = (File.Exists(text2) ? (StringDecryptor.Decode_432() + text2 + StringDecryptor.Decode_433()) : StringDecryptor.Decode_0());
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 4);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_434());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_435());
				defaultInterpolatedStringHandler.AppendFormatted(text2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_436());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_435());
				defaultInterpolatedStringHandler.AppendFormatted(text2);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_437());
				obj[4] = defaultInterpolatedStringHandler.ToStringAndClear();
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(64, 4);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_434());
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_435());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_436());
				defaultInterpolatedStringHandler.AppendFormatted(P_0);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_435());
				defaultInterpolatedStringHandler.AppendFormatted(text);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_437());
				obj[5] = defaultInterpolatedStringHandler.ToStringAndClear();
				obj[6] = ((text4 == null) ? StringDecryptor.Decode_0() : (StringDecryptor.Decode_438() + text4 + StringDecryptor.Decode_439()));
				obj[7] = StringDecryptor.Decode_440();
				obj[8] = default!;
				obj[9] = StringDecryptor.Decode_441();
				obj[10] = text2;
				obj[11] = StringDecryptor.Decode_442();
				string arguments = string.Concat(obj);
				Process.Start(new ProcessStartInfo
				{
					FileName = StringDecryptor.Decode_443(),
					Arguments = arguments,
					CreateNoWindow = true,
					UseShellExecute = false,
					WindowStyle = ProcessWindowStyle.Hidden
				});
			}
			return true;
		}
		catch (Exception ex)
		{
			MessageBox.Show(StringDecryptor.Decode_444() + ex.Message, StringDecryptor.Decode_445(), MessageBoxButton.OK, MessageBoxImage.Hand);
			return false;
		}
	}
}
