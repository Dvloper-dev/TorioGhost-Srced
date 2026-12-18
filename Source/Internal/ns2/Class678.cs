using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Overlay.Direct2D;
using Vortice.Mathematics;
using ns0;
using ns3;

namespace ns2;

internal static class Class678
{
	internal sealed class Class679
	{
		public List<string> list_1 = new List<string>();

		public List<string> list_1_0 = new List<string>();

		public void method_1776(string P_0, double P_1)
		{
			list_1.Add(P_0);
			list_1_0.Add(double.IsFinite(P_1) ? Math.Round(P_1, 4).ToString(CultureInfo.InvariantCulture) : StringDecryptor.Decode_0());
		}

		public void method_1777(string P_0, Vector3 P_1)
		{
			method_1776(P_0 + StringDecryptor.Decode_3711(), P_1.X);
			method_1776(P_0 + StringDecryptor.Decode_3712(), P_1.Y);
			method_1776(P_0 + StringDecryptor.Decode_3713(), P_1.Z);
		}

		public void method_1778(string P_0, float[]? m)
		{
			for (int i = 0; i < 16; i++)
			{
				if (i % 4 != 3)
				{
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
					defaultInterpolatedStringHandler.AppendFormatted(P_0);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3());
					defaultInterpolatedStringHandler.AppendFormatted(i);
					method_1776(defaultInterpolatedStringHandler.ToStringAndClear(), (m != null && m.Length > i) ? ((double)m[i]) : double.NaN);
				}
			}
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class680
	{
		public static readonly Class680 class680 = new Class680();

		public static Func<(double T, string Row), string> func_2;

		internal string method_1779((double T, string Row) r)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendFormatted(int_0);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3714());
			defaultInterpolatedStringHandler.AppendFormatted(r.Row);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	[CompilerGenerated]
	internal sealed class Class681
	{
		public bool @bool;

		public List<string> list_1;

		internal void method_1780(Task P_0)
		{
			try
			{
				if (long_0 > 83886080)
				{
					return;
				}
				string path = Path.Combine(AppContext.BaseDirectory, StringDecryptor.Decode_3715());
				if (@bool)
				{
					File.WriteAllLines(path, list_1);
				}
				else
				{
					File.AppendAllLines(path, list_1);
				}
				foreach (string item in list_1)
				{
					long_0 += item.Length + 2;
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3716(), 126, StringDecryptor.Decode_3311());
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct313
	{
		public byte[] array;
	}

	internal const string @string = "cosmetics_debug.txt";

	internal const string CardId = "cosmetics_log.csv";

	internal const int @int = 120;

	internal const double @double = 5.0;

	internal const double double_0 = 2.0;

	internal const double double_1 = 0.5;

	internal const double double_2 = 2.0;

	internal const long @long = 83886080L;

	public static readonly bool @bool = File.Exists(Path.Combine(AppContext.BaseDirectory, StringDecryptor.Decode_1644()));

	public static float @float = float.NaN;

	public static float float_0 = float.NaN;

	public static float float_1 = float.NaN;

	public static float float_2 = float.NaN;

	public static bool bool_0;

	public static Vector3 vector3;

	public static Vector3 vector3_0;

	public static Vector3 vector3_1;

	internal static readonly Stopwatch stopwatch = Stopwatch.StartNew();

	internal static readonly Queue<(double T, string Row)> queue_1 = new Queue<(double, string)>();

	internal static readonly object @object = new object();

	internal static Task task = Task.CompletedTask;

	internal static bool bool_1;

	internal static bool bool_2;

	internal static int int_0;

	internal static double double_3 = -1.0;

	internal static double double_4 = -1.0;

	internal static double double_5;

	internal static double double_6;

	internal static long long_0;

	public static void smethod_3230()
	{
		@float = (float_0 = (float_1 = (float_2 = float.NaN)));
	}

	public static void smethod_3231(Action<Class679> P_0)
	{
		smethod_3232(P_0, (ProcessManager.smethod_4325(120) & 0x8000) != 0);
	}

	internal static void smethod_3232(Action<Class679> P_0, bool P_1)
	{
		double totalSeconds = stopwatch.Elapsed.TotalSeconds;
		bool num = P_1 && !bool_2;
		bool_2 = P_1;
		Class679 @class = new Class679();
		@class.method_1776(StringDecryptor.Decode_506(), totalSeconds);
		@class.method_1776(StringDecryptor.Decode_1638(), (totalSeconds - double_6) * 1000.0);
		double_6 = totalSeconds;
		P_0(@class);
		string text = string.Join(StringDecryptor.Decode_504(), @class.list_1_0);
		if (!bool_1)
		{
			bool_1 = true;
			string item = StringDecryptor.Decode_1639() + string.Join(StringDecryptor.Decode_504(), @class.list_1);
			smethod_3234(new List<string> { item }, true);
		}
		if (num && totalSeconds > double_3)
		{
			int_0++;
			double_4 = totalSeconds;
			double_3 = totalSeconds + 2.0;
			smethod_3234(queue_1.Select<(double, string), string>(delegate((double T, string Row) r)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(2, 2);
				defaultInterpolatedStringHandler2.AppendFormatted(int_0);
				defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_3714());
				defaultInterpolatedStringHandler2.AppendFormatted(r.Row);
				return defaultInterpolatedStringHandler2.ToStringAndClear();
			}).ToList());
			queue_1.Clear();
		}
		if (totalSeconds <= double_3)
		{
			List<string> list = new List<string>();
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 2);
			defaultInterpolatedStringHandler.AppendFormatted(int_0);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1640());
			defaultInterpolatedStringHandler.AppendFormatted(text);
			list.Add(defaultInterpolatedStringHandler.ToStringAndClear());
			smethod_3234(list);
			return;
		}
		queue_1.Enqueue((totalSeconds, text));
		while (queue_1.Count > 0 && totalSeconds - queue_1.Peek().T > 5.0)
		{
			queue_1.Dequeue();
		}
		if (totalSeconds >= double_5)
		{
			double_5 = totalSeconds + 0.5;
			smethod_3234(new List<string> { StringDecryptor.Decode_1641() + text });
		}
	}

	public static void smethod_3233(DirectRenderContext P_0)
	{
		if (double_4 >= 0.0 && stopwatch.Elapsed.TotalSeconds - double_4 < 2.0)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1642());
			defaultInterpolatedStringHandler.AppendFormatted(int_0);
			P_0.DrawTextWithOutline(defaultInterpolatedStringHandler.ToStringAndClear() + (bool_0 ? StringDecryptor.Decode_1643() : StringDecryptor.Decode_0()), 24f, 120f, new Color4(1f, 0.85f, 0.3f), 18f);
		}
	}

	internal static void smethod_3234(List<string> P_0, bool P_1 = false)
	{
		if (P_0.Count == 0)
		{
			return;
		}
		lock (@object)
		{
			task = task.ContinueWith(delegate
			{
				try
				{
					if (long_0 > 83886080)
					{
						return;
					}
					string path = Path.Combine(AppContext.BaseDirectory, StringDecryptor.Decode_3715());
					if (P_1)
					{
						File.WriteAllLines(path, P_0);
					}
					else
					{
						File.AppendAllLines(path, P_0);
					}
					foreach (string item in P_0)
					{
						long_0 += item.Length + 2;
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3716(), 126, StringDecryptor.Decode_3311());
				}
			}, TaskScheduler.Default);
		}
	}

	public static bool smethod_3235(out Vector3 P_0, out Vector3 P_1)
	{
		P_0 = (P_1 = default(Vector3));
		nint num = ClientCore.smethod_502();
		Struct313 @struct = default(Struct313);
		@struct.array = ((num == IntPtr.Zero) ? null : ClientCore.smethod_160(num + 416, 64));
		if (@struct.array == null)
		{
			return false;
		}
		P_0 = -smethod_3236(32, ref @struct);
		P_1 = smethod_3236(48, ref @struct);
		return true;
	}

	[CompilerGenerated]
	internal static Vector3 smethod_3236(int P_0, ref Struct313 P_1)
	{
		return new Vector3(BitConverter.ToSingle(P_1.array, P_0), BitConverter.ToSingle(P_1.array, P_0 + 4), BitConverter.ToSingle(P_1.array, P_0 + 8));
	}
}
