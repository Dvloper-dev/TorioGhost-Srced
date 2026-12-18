using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using ns0;
using ns2;
using ns3;

namespace ns1;

internal static class HashHelper
{
	internal sealed class Class533
	{
		public string @string;

		public Func<bool> func_1;

		public Action? action;

		public Action<DirectRenderContext>? action_1;

		public bool @bool;

		internal string? CardId;

		internal string? string_1;

		[SpecialName]
		public string method_1389()
		{
			return CardId ?? (CardId = @string + StringDecryptor.Decode_3651());
		}

		[SpecialName]
		public string method_1390()
		{
			return string_1 ?? (string_1 = @string + StringDecryptor.Decode_3652());
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class534
	{
		public static readonly Class534 class534 = new Class534();

		public static Action action;

		internal bool method_1391()
		{
			return Class828.smethod_3871();
		}

		internal bool method_1392()
		{
			return Class572.smethod_2624();
		}

		internal bool method_1393()
		{
			return Class720.smethod_3467();
		}

		internal bool method_1394()
		{
			return Class799.smethod_3770();
		}

		internal bool method_1395()
		{
			return Class750.smethod_3599();
		}

		internal bool method_1396()
		{
			return Class718.smethod_3448();
		}

		internal bool method_1397()
		{
			return Class831.smethod_3886();
		}

		internal bool method_1398()
		{
			return Class565.smethod_2543();
		}

		internal bool method_1399()
		{
			if (!smethod_2379())
			{
				if (!Class608.smethod_2825() && !Class637.smethod_3003())
				{
					return Class616.smethod_2877();
				}
				return true;
			}
			return false;
		}

		internal bool method_1400()
		{
			return Class747.smethod_3576();
		}

		internal bool method_1401()
		{
			return Class758.smethod_3617();
		}

		internal bool method_1402()
		{
			return Class817.smethod_3836();
		}

		internal bool method_1403()
		{
			return Class810.smethod_3808();
		}

		internal bool method_1404()
		{
			return Class537.smethod_2396();
		}

		internal bool method_1405()
		{
			return Class723.smethod_3506();
		}

		internal bool method_1406()
		{
			return Class539.smethod_2410();
		}

		internal bool method_1407()
		{
			return Class742.smethod_3559();
		}

		internal bool method_1408()
		{
			return Class786.smethod_3722();
		}

		internal bool method_1409()
		{
			return Class432.smethod_2065();
		}

		internal bool method_1410()
		{
			return Class774.smethod_3665();
		}

		internal bool method_1411()
		{
			return Class777.smethod_3683();
		}

		internal bool method_1412()
		{
			return Class820.smethod_3851();
		}

		internal bool method_1413()
		{
			return Class805.smethod_3795();
		}

		internal bool method_1414()
		{
			return Class546.smethod_2433();
		}

		internal bool method_1415()
		{
			return Class813.smethod_3827();
		}

		internal bool method_1416()
		{
			return Class768.smethod_3639();
		}

		internal bool method_1417()
		{
			return Class763.smethod_3629();
		}

		internal bool method_1418()
		{
			return Class703.smethod_3403();
		}

		internal void method_1419()
		{
			DirectOverlayEngine.Cosmetics.Stop();
			lock (hashSet_1)
			{
				hashSet_1.Clear();
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class535
	{
		public bool @bool;

		internal void method_1420()
		{
			if (@bool)
			{
				DirectOverlayEngine.Start();
			}
			smethod_2381();
		}
	}

	internal static readonly HashSet<string> hashSet_1;

	internal static int @int;

	internal static volatile bool @bool;

	internal static readonly HashSet<string> hashSet_1_0;

	internal static readonly Class533[] array;

	[SpecialName]
	public static bool smethod_2376()
	{
		lock (hashSet_1)
		{
			return hashSet_1.Count > 0;
		}
	}

	[SpecialName]
	public static nint smethod_2377()
	{
		return DirectOverlayEngine.WindowHandle;
	}

	static HashHelper()
	{
		hashSet_1 = new HashSet<string>();
		hashSet_1_0 = new HashSet<string>();
		array = new Class533[28]
		{
			new Class533
			{
				@string = StringDecryptor.Decode_1287(),
				func_1 = () => Class828.smethod_3871(),
				action = Class828.smethod_3879,
				action_1 = Class828.smethod_3880
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1288(),
				func_1 = () => Class572.smethod_2624(),
				action_1 = Class572.smethod_2627
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1289(),
				func_1 = () => Class720.smethod_3467(),
				action = Class720.smethod_3490,
				action_1 = Class720.smethod_3491
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1290(),
				func_1 = () => Class799.smethod_3770(),
				action = Class799.smethod_3777,
				action_1 = Class799.smethod_3782
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1291(),
				func_1 = () => Class750.smethod_3599(),
				action = Class750.smethod_3602,
				action_1 = Class750.smethod_3603
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1292(),
				func_1 = () => Class718.smethod_3448(),
				action = Class718.smethod_3460,
				action_1 = Class718.smethod_3461
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1293(),
				func_1 = () => Class831.smethod_3886(),
				action = Class831.smethod_3893,
				action_1 = Class831.smethod_3900
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1294(),
				func_1 = () => Class565.smethod_2543(),
				action = Class565.smethod_2607,
				action_1 = Class565.smethod_2617
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1295(),
				func_1 = () => !smethod_2379() && (Class608.smethod_2825() || Class637.smethod_3003() || Class616.smethod_2877()),
				action_1 = RenderHelper.smethod_3297
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1296(),
				func_1 = () => Class747.smethod_3576(),
				action = Class747.smethod_3585,
				action_1 = Class747.smethod_3590
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1297(),
				func_1 = () => Class758.smethod_3617(),
				action = Class758.smethod_3621,
				action_1 = Class758.smethod_3624
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1298(),
				func_1 = () => Class817.smethod_3836(),
				action = Class817.smethod_3839,
				action_1 = Class817.smethod_3841
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1299(),
				func_1 = () => Class810.smethod_3808(),
				action = Class810.smethod_3817,
				action_1 = Class810.smethod_3820
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1300(),
				func_1 = () => Class537.smethod_2396(),
				action = Class537.smethod_2402,
				action_1 = Class537.smethod_2404
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1301(),
				func_1 = () => Class723.smethod_3506(),
				action = Class723.smethod_3514,
				action_1 = Class723.smethod_3515
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1302(),
				func_1 = () => Class539.smethod_2410(),
				action = Class539.smethod_2417,
				action_1 = Class539.smethod_2418
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1303(),
				func_1 = () => Class742.smethod_3559(),
				action = Class742.smethod_3569,
				action_1 = Class742.smethod_3571
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1304(),
				func_1 = () => Class786.smethod_3722(),
				action = Class786.smethod_3732,
				action_1 = Class786.smethod_3733
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1194(),
				func_1 = () => Class432.smethod_2065(),
				action_1 = Class432.smethod_2091
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1305(),
				func_1 = () => Class774.smethod_3665(),
				action = Class774.smethod_3678,
				action_1 = Class774.smethod_3679
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1306(),
				func_1 = () => Class777.smethod_3683(),
				action = Class777.smethod_3693,
				action_1 = Class777.smethod_3703
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1307(),
				func_1 = () => Class820.smethod_3851(),
				action = Class820.smethod_3860,
				action_1 = Class820.smethod_3863
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1308(),
				func_1 = () => Class805.smethod_3795(),
				action = Class805.smethod_3800,
				action_1 = Class805.smethod_3803
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1309(),
				func_1 = () => Class546.smethod_2433(),
				action = Class546.smethod_2439,
				action_1 = Class546.smethod_2441
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1310(),
				func_1 = () => Class813.smethod_3827(),
				action = Class813.smethod_3830,
				action_1 = Class813.smethod_3832
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1311(),
				func_1 = () => Class768.smethod_3639(),
				action_1 = Class768.smethod_3651
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1312(),
				func_1 = () => Class763.smethod_3629(),
				action_1 = Class763.smethod_3636
			},
			new Class533
			{
				@string = StringDecryptor.Decode_1313(),
				func_1 = () => Class703.smethod_3403(),
				action_1 = Class703.smethod_3404,
				@bool = true
			}
		};
		DirectOverlayEngine.RenderFrame = smethod_2383;
		DirectOverlayEngine.Cosmetics.RenderFrame = smethod_2382;
	}

	[SpecialName]
	public static bool smethod_2378()
	{
		return @bool;
	}

	[SpecialName]
	public static bool smethod_2379()
	{
		if (@bool && Class283.smethod_1536())
		{
			if (!Class608.smethod_2825())
			{
				return Class637.smethod_3003();
			}
			return true;
		}
		return false;
	}

	public static void smethod_2380(bool P_0)
	{
		@bool = P_0;
		smethod_2381();
	}

	public static void smethod_2381()
	{
		DirectOverlayHost cosmetics = DirectOverlayEngine.Cosmetics;
		if (smethod_2379())
		{
			cosmetics.Start();
		}
		else if (cosmetics.IsRunning)
		{
			cosmetics.Stop();
		}
	}

	internal static void smethod_2382(DirectRenderContext P_0)
	{
		if (smethod_2379() && GuiOverlayManager.Instance.IsMainScreenActive && (!ThreadWorker.sproperty_11.method_2210() || Class703.smethod_3403()) && !GuiOverlayManager.Instance.OverlayShown)
		{
			RenderHelper.smethod_3297(P_0);
		}
	}

	internal static void smethod_2383(DirectRenderContext P_0)
	{
		if (!GuiOverlayManager.Instance.IsMainScreenActive || (ThreadWorker.sproperty_11.method_2210() && !Class703.smethod_3403() && !HudEditor.IsOpen) || GuiOverlayManager.Instance.OverlayShown)
		{
			return;
		}
		bool isOpen = HudEditor.IsOpen;
		Class533[] array = HashHelper.array;
		foreach (Class533 @class in array)
		{
			if (@class.action != null && (@class.@bool || !isOpen) && @class.func_1())
			{
				smethod_2384(@class.method_1389(), @class.action);
			}
		}
		array = HashHelper.array;
		foreach (Class533 class2 in array)
		{
			if (class2.action_1 != null && (class2.@bool || !isOpen) && class2.func_1())
			{
				smethod_2385(class2.method_1390(), class2.action_1, P_0);
			}
		}
	}

	internal static void smethod_2384(string P_0, Action P_1)
	{
		long num = Class919.smethod_4231();
		try
		{
			P_1();
		}
		catch (Exception ex)
		{
			string item = P_0 + ex.GetType().Name + ex.Message;
			lock (hashSet_1_0)
			{
				if (hashSet_1_0.Add(item))
				{
				}
			}
		}
		finally
		{
			Class919.smethod_4234(P_0, num);
		}
	}

	internal static void smethod_2385(string P_0, Action<DirectRenderContext> P_1, DirectRenderContext P_2)
	{
		long num = Class919.smethod_4231();
		try
		{
			P_1(P_2);
		}
		catch (Exception ex)
		{
			string item = P_0 + ex.GetType().Name + ex.Message;
			lock (hashSet_1_0)
			{
				if (hashSet_1_0.Add(item))
				{
				}
			}
		}
		finally
		{
			Class919.smethod_4234(P_0, num);
		}
	}

	internal static IEnumerable<Type> smethod_2386()
	{
		Class533[] array = HashHelper.array;
		foreach (Class533 @class in array)
		{
			Delegate?[] array2 = new Delegate[2] { @class.action, @class.action_1 };
			for (int j = 0; j < array2.Length; j++)
			{
				Type type = array2[j]?.Method.DeclaringType;
				if ((object)type != null)
				{
					yield return type;
				}
			}
		}
	}

	public static void smethod_2387()
	{
		lock (hashSet_1)
		{
			@int++;
		}
	}

	public static void smethod_2388()
	{
		lock (hashSet_1)
		{
			if (@int > 0)
			{
				@int--;
			}
			if (@int == 0)
			{
				smethod_2390();
			}
		}
	}

	public static void smethod_2389(string P_0, bool P_1)
	{
		lock (hashSet_1)
		{
			if (P_1)
			{
				hashSet_1.Add(P_0);
			}
			else
			{
				hashSet_1.Remove(P_0);
			}
			if (@int == 0)
			{
				smethod_2390();
			}
		}
	}

	internal static void smethod_2390()
	{
		bool @bool = hashSet_1.Count > 0;
		Application.Current?.Dispatcher.BeginInvoke((Action)delegate
		{
			if (@bool)
			{
				DirectOverlayEngine.Start();
			}
			smethod_2381();
		});
	}

	public static void smethod_2391()
	{
		DirectOverlayEngine.SetStreamProtect(Class283.smethod_1536());
		smethod_2381();
	}

	public static void smethod_2392()
	{
		Application.Current?.Dispatcher.Invoke(delegate
		{
			DirectOverlayEngine.Cosmetics.Stop();
			lock (hashSet_1)
			{
				hashSet_1.Clear();
			}
		});
	}
}
