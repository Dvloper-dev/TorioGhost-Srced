using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using ns0;
using ns3;
using ns4;
using ns9;

namespace ns1;

internal static class Class448
{
	internal struct Struct187 : IEquatable<Struct187>
	{
		[CompilerGenerated]
		internal string @string;

		[CompilerGenerated]
		internal string CardId;

		[CompilerGenerated]
		internal Func<string, bool> func_2;

		[CompilerGenerated]
		internal bool @bool;

		[CompilerGenerated]
		internal bool bool_0;

		public Struct187(string P_0, string P_1, Func<string, bool> P_2, bool P_3, bool P_4)
		{
			@string = P_0;
			CardId = P_1;
			func_2 = P_2;
			@bool = P_3;
			bool_0 = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_1283()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1284(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_1285()
		{
			return CardId;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1286(string P_0)
		{
			CardId = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Func<string, bool> method_1287()
		{
			return func_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1288(Func<string, bool> P_0)
		{
			func_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1289()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1290(bool P_0)
		{
			@bool = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_1291()
		{
			return bool_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1292(bool P_0)
		{
			bool_0 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3621());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (method_1293(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		internal bool method_1293(StringBuilder P_0)
		{
			P_0.Append(StringDecryptor.Decode_3622());
			P_0.Append((object?)method_1283());
			P_0.Append(StringDecryptor.Decode_3623());
			P_0.Append((object?)method_1285());
			P_0.Append(StringDecryptor.Decode_3624());
			P_0.Append(method_1287());
			P_0.Append(StringDecryptor.Decode_3625());
			P_0.Append(method_1289().ToString());
			P_0.Append(StringDecryptor.Decode_3626());
			P_0.Append(method_1291().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Struct187 P_0, Struct187 P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Struct187 P_0, Struct187 P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<string>.Default.GetHashCode(@string) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(CardId)) * -1521134295 + EqualityComparer<Func<string, bool>>.Default.GetHashCode(func_2)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(@bool)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bool_0);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Struct187)
			{
				return Equals((Struct187)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Struct187 P_0)
		{
			if (EqualityComparer<string>.Default.Equals(@string, P_0.@string) && EqualityComparer<string>.Default.Equals(CardId, P_0.CardId) && EqualityComparer<Func<string, bool>>.Default.Equals(func_2, P_0.func_2) && EqualityComparer<bool>.Default.Equals(@bool, P_0.@bool))
			{
				return EqualityComparer<bool>.Default.Equals(bool_0, P_0.bool_0);
			}
			return false;
		}

		[CompilerGenerated]
		public void method_1294(out string P_0, out string P_1, out Func<string, bool> P_2, out bool P_3, out bool P_4)
		{
			P_0 = method_1283();
			P_1 = method_1285();
			P_2 = method_1287();
			P_3 = method_1289();
			P_4 = method_1291();
		}
	}

	internal sealed class Class449
	{
		[CompilerGenerated]
		internal sealed class Class450
		{
			public Class449 class449;

			public CancellationToken cancellationToken;

			internal async Task? method_1297()
			{
				while (!cancellationToken.IsCancellationRequested)
				{
					TimerHelper.smethod_4203(-89.9f, class449.@float);
					try
					{
						await Task.Delay(40, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch
					{
						break;
					}
				}
			}
		}

		internal int @int;

		internal (float Yaw, float Pitch)? nullable_1;

		internal float @float;

		internal CancellationTokenSource? cancellationTokenSource;

		public Class449(int P_0)
		{
			Class449 class449 = this;
			@int = P_0;
			switch (P_0)
			{
			case 2:
				nullable_1 = ClientCore.smethod_411();
				if (nullable_1.HasValue)
				{
					ClientCore.smethod_412(nullable_1.Value.Yaw, 89.9f);
				}
				break;
			case 1:
			{
				@float = ClientCore.smethod_691()?.Yaw ?? 0f;
				if (!TimerHelper.smethod_4203(-89.9f, @float))
				{
					break;
				}
				cancellationTokenSource = new CancellationTokenSource();
				CancellationToken cancellationToken = cancellationTokenSource.Token;
				Task.Run(async delegate
				{
					while (!cancellationToken.IsCancellationRequested)
					{
						TimerHelper.smethod_4203(-89.9f, class449.@float);
						try
						{
							await Task.Delay(40, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						}
						catch
						{
							break;
						}
					}
				});
				break;
			}
			}
		}

		[SpecialName]
		public int method_1295()
		{
			if (@int != 0)
			{
				return 60;
			}
			return 0;
		}

		public void method_1296()
		{
			if (@int == 2 && nullable_1.HasValue)
			{
				ClientCore.smethod_412(nullable_1.Value.Yaw, nullable_1.Value.Pitch);
			}
			else if (@int == 1 && cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
				cancellationTokenSource.Dispose();
				cancellationTokenSource = null;
				TimerHelper.smethod_4208();
			}
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class451
	{
		public static readonly Class451 class451 = new Class451();

		public static Action action;

		public static Func<string, string> func_2;

		public static Func<string, bool> func_2_0;

		public static Func<string, bool> func_2_1;

		public static Func<string, bool> func_2_2;

		public static Func<string, bool> func_2_3;

		public static Func<string, bool> func_2_4;

		public static Func<string, bool> func_2_5;

		public static Func<string, bool> func_2_6;

		public static Func<string, bool> func_2_7;

		public static Func<Task, int> func_2_8;

		internal void method_1298()
		{
			smethod_2144();
		}

		internal string method_1299(string P_0)
		{
			return P_0.Trim().ToLowerInvariant();
		}

		internal bool method_1300(string P_0)
		{
			return P_0.Length > 0;
		}

		internal bool method_1301(string P_0)
		{
			return smethod_2140(P_0, StringDecryptor.Decode_730());
		}

		internal bool method_1302(string P_0)
		{
			return smethod_2140(P_0, StringDecryptor.Decode_733());
		}

		internal bool method_1303(string P_0)
		{
			return smethod_2140(P_0, StringDecryptor.Decode_731());
		}

		internal bool method_1304(string P_0)
		{
			if (!P_0.Equals(StringDecryptor.Decode_732(), StringComparison.OrdinalIgnoreCase) && !P_0.EndsWith(StringDecryptor.Decode_3627(), StringComparison.OrdinalIgnoreCase) && !smethod_2140(P_0, StringDecryptor.Decode_3628()))
			{
				return smethod_2140(P_0, StringDecryptor.Decode_3629());
			}
			return true;
		}

		internal bool method_1305(string P_0)
		{
			if (!smethod_2140(P_0, StringDecryptor.Decode_922()))
			{
				return smethod_2140(P_0, StringDecryptor.Decode_1804());
			}
			return true;
		}

		internal bool method_1306(string P_0)
		{
			return smethod_2140(P_0, StringDecryptor.Decode_766());
		}

		internal bool method_1307(string P_0)
		{
			return smethod_2140(P_0, StringDecryptor.Decode_730());
		}

		internal int method_1308(Task P_0)
		{
			return Interlocked.Exchange(ref int_1, 0);
		}
	}

	internal static readonly object @object = new object();

	internal static bool @bool;

	internal static string @string = StringDecryptor.Decode_554();

	internal static CancellationTokenSource? cancellationTokenSource;

	internal static int @int = 150;

	internal static int int_0 = 150;

	internal static bool bool_0 = true;

	internal static bool bool_1;

	internal static string[] array = Array.Empty<string>();

	internal static int int_1 = 0;

	[CompilerGenerated]
	internal static int int_2;

	internal const float @float = -89.9f;

	public static void smethod_2136(bool P_0, string P_1, int P_2, int P_3, bool P_4 = false, string[]? allowedItems = null, bool P_6 = true)
	{
		lock (@object)
		{
			@bool = P_0;
			@string = (string.IsNullOrWhiteSpace(P_1) ? StringDecryptor.Decode_554() : P_1.Trim().ToLowerInvariant());
			@int = Math.Clamp(P_2, 50, 500);
			int_0 = Math.Clamp(P_3, 50, 500);
			bool_1 = P_4;
			array = allowedItems ?? Array.Empty<string>();
			bool_0 = P_6;
		}
		if (P_0)
		{
			string value = smethod_2141(array).method_1283();
			if (@int < int_0)
			{
				ConcurrentQueue @class = ConcurrentQueue.smethod_4625();
				string text = StringDecryptor.Decode_105();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 3);
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_16());
				defaultInterpolatedStringHandler.AppendFormatted(@int);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_449());
				defaultInterpolatedStringHandler.AppendFormatted(int_0);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1204());
				@class.method_2473(text, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			else
			{
				ConcurrentQueue class2 = ConcurrentQueue.smethod_4625();
				string text2 = StringDecryptor.Decode_105();
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 2);
				defaultInterpolatedStringHandler.AppendFormatted(value);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_16());
				defaultInterpolatedStringHandler.AppendFormatted(@int);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1204());
				class2.method_2473(text2, defaultInterpolatedStringHandler.ToStringAndClear());
			}
			smethod_2137();
		}
		else
		{
			smethod_2138();
		}
	}

	public static void smethod_2137()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_105());
		UtilityHelper.smethod_3990(new Class847(StringDecryptor.Decode_105(), @string, delegate
		{
			smethod_2144();
		}));
	}

	public static void smethod_2138()
	{
		UtilityHelper.smethod_3993(StringDecryptor.Decode_105());
		cancellationTokenSource?.Cancel();
		cancellationTokenSource?.Dispose();
		cancellationTokenSource = null;
		Interlocked.Exchange(ref int_1, 0);
		ClientCore.smethod_630(-1);
	}

	public static void smethod_2139(string P_0)
	{
		lock (@object)
		{
			@string = (string.IsNullOrWhiteSpace(P_0) ? StringDecryptor.Decode_554() : P_0.Trim().ToLowerInvariant());
		}
		if (@bool)
		{
			smethod_2137();
		}
	}

	internal static bool smethod_2140(string P_0, string P_1)
	{
		return P_0.Contains(P_1, StringComparison.OrdinalIgnoreCase);
	}

	internal static Struct187 smethod_2141(string[] P_0)
	{
		string text = P_0.Select((string text2) => text2.Trim().ToLowerInvariant()).FirstOrDefault((string text2) => text2.Length > 0) ?? StringDecryptor.Decode_1205();
		if (text != null)
		{
			switch (text.Length)
			{
			case 6:
				switch (text[0])
				{
				case 'p':
					if (!(text == StringDecryptor.Decode_515()))
					{
						break;
					}
					return new Struct187(StringDecryptor.Decode_1214(), StringDecryptor.Decode_1215(), (string text2) => smethod_2140(text2, StringDecryptor.Decode_922()) || smethod_2140(text2, StringDecryptor.Decode_1804()), false, false);
				case 'b':
					if (!(text == StringDecryptor.Decode_1208()))
					{
						break;
					}
					return new Struct187(StringDecryptor.Decode_1216(), StringDecryptor.Decode_1217(), (string text2) => smethod_2140(text2, StringDecryptor.Decode_766()), false, false);
				}
				break;
			case 10:
				if (!(text == StringDecryptor.Decode_1206()))
				{
					break;
				}
				return new Struct187(StringDecryptor.Decode_1209(), StringDecryptor.Decode_1210(), (string text2) => smethod_2140(text2, StringDecryptor.Decode_730()), true, true);
			case 11:
				if (!(text == StringDecryptor.Decode_733()))
				{
					break;
				}
				goto IL_0174;
			case 4:
				if (!(text == StringDecryptor.Decode_1207()))
				{
					break;
				}
				goto IL_0174;
			case 8:
				if (!(text == StringDecryptor.Decode_731()))
				{
					break;
				}
				return new Struct187(StringDecryptor.Decode_1212(), StringDecryptor.Decode_731(), (string text2) => smethod_2140(text2, StringDecryptor.Decode_731()), false, false);
			case 3:
				{
					if (!(text == StringDecryptor.Decode_732()))
					{
						break;
					}
					return new Struct187(StringDecryptor.Decode_1213(), StringDecryptor.Decode_732(), (string text2) => text2.Equals(StringDecryptor.Decode_732(), StringComparison.OrdinalIgnoreCase) || text2.EndsWith(StringDecryptor.Decode_3627(), StringComparison.OrdinalIgnoreCase) || smethod_2140(text2, StringDecryptor.Decode_3628()) || smethod_2140(text2, StringDecryptor.Decode_3629()), false, false);
				}
				IL_0174:
				return new Struct187(StringDecryptor.Decode_914(), StringDecryptor.Decode_1211(), (string text2) => smethod_2140(text2, StringDecryptor.Decode_733()), false, false);
			}
		}
		return new Struct187(StringDecryptor.Decode_1218(), StringDecryptor.Decode_1210(), (string text2) => smethod_2140(text2, StringDecryptor.Decode_730()), true, false);
	}

	[SpecialName]
	[CompilerGenerated]
	public static int smethod_2142()
	{
		return int_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public static void smethod_2143(int P_0)
	{
		int_2 = P_0;
	}

	internal static async Task smethod_2144()
	{
		if (Interlocked.CompareExchange(ref int_1, 1, 0) != 0)
		{
			return;
		}
		bool flag;
		int num;
		string[] array;
		bool flag2;
		lock (@object)
		{
			flag = @bool;
			num = Random.Shared.Next(@int, Math.Max(@int, int_0) + 1);
			_ = bool_1;
			array = Class448.array;
			flag2 = bool_0;
		}
		Struct187 @struct = smethod_2141(array);
		bool flag3 = @struct.method_1291();
		int num2 = Class881.smethod_4122(@struct.method_1287());
		int num3 = (flag3 ? Class881.smethod_4126() : (-1));
		if (flag && (num2 < 0 || (flag3 && num3 < 0)))
		{
			Class881.smethod_4133(StringDecryptor.Decode_105(), (num2 < 0) ? @struct.method_1285() : StringDecryptor.Decode_1211());
			Interlocked.Exchange(ref int_1, 0);
			return;
		}
		if (!flag || ThreadWorker.sproperty_11.method_2210() || !WindowManager.sproperty_12.method_2244())
		{
			Interlocked.Exchange(ref int_1, 0);
			return;
		}
		CancellationToken cancellationToken = Class913.smethod_4218(ref cancellationTokenSource);
		int num4 = ClientCore.smethod_969();
		bool flag4 = flag3;
		Class449 @class = null;
		try
		{
			_ = 10;
			try
			{
				bool flag5 = flag4;
				if (flag5)
				{
					int num5 = smethod_2142();
					bool flag6 = (uint)(num5 - 1) <= 1u;
					flag5 = flag6;
				}
				if (flag5)
				{
					@class = new Class449(smethod_2142());
					if (@class.method_1295() > 0)
					{
						await Task.Delay(@class.method_1295(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
				ClientCore.smethod_630(num2);
				await MemoryPool.smethod_4018((num2 + 1).ToString(), 12, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				await Task.Delay(30, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (!flag4 && num > 30)
				{
					await Task.Delay(num - 30, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				MemoryPool.smethod_4015(8);
				await Task.Delay(35, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				MemoryPool.smethod_4015(16);
				if (@struct.method_1289())
				{
					Class479.smethod_2228();
				}
				if (flag4 && num3 >= 0 && num3 < 9)
				{
					await Task.Delay(Math.Clamp(num, 50, 500), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					ClientCore.smethod_630(num3);
					await MemoryPool.smethod_4018((num3 + 1).ToString(), 12, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					await Task.Delay(30, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					MemoryPool.smethod_4015(8);
					await Task.Delay(35, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					MemoryPool.smethod_4015(16);
				}
				if (@class != null)
				{
					await Task.Delay(50, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					@class.method_1296();
					@class = null;
				}
				Class946.smethod_4531(true);
				NotificationManager.ShowNotification(StringDecryptor.Decode_3630() + @struct.method_1283() + StringDecryptor.Decode_494(), 1.0);
				await Task.Delay(30, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception)
			{
			}
		}
		finally
		{
			@class?.method_1296();
			try
			{
				if (flag2)
				{
					int num6 = (flag4 ? num3 : num2);
					if (num4 >= 0 && num4 != num6)
					{
						await Task.Delay(30, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
						ClientCore.smethod_630(num4);
						await MemoryPool.smethod_4018((num4 + 1).ToString(), 12, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
						await Task.Delay(20, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
					}
				}
			}
			catch (Exception ex3)
			{
				MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3631(), 323, StringDecryptor.Decode_3632());
			}
			finally
			{
				ClientCore.smethod_630(-1);
				Task.Delay(40).ContinueWith((Task P_0) => Interlocked.Exchange(ref int_1, 0));
			}
		}
	}

	internal static void smethod_2145()
	{
		Class452 @class = Class452.smethod_2146();
		bool flag = @class.property_191 == StringDecryptor.Decode_1206();
		smethod_2143(@class.property_194);
		smethod_2136(NotificationState.smethod_4609(StringDecryptor.Decode_105()), NotificationState.smethod_4610(StringDecryptor.Decode_1219()), flag ? @class.property_193 : ((int)@class.property_192.method_2637()), flag ? @class.property_193 : ((int)@class.property_192.method_2639()), true, new string[1] { @class.property_191 }, @class.property_195);
	}
}
