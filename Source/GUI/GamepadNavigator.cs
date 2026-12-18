using System;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Hud;
using ns0;
using ns3;

namespace TorioClient.GUI;

internal static class GamepadNavigator
{
	internal const int TickMs = 8;

	internal const int IdleMs = 50;

	internal const double CursorSpeed = 1.4;

	internal const double WheelPerSecond = 1400.0;

	internal const int WheelStep = 40;

	internal const float StickPush = 0.5f;

	internal const long RepeatDelayMs = 320L;

	internal const long RepeatMs = 110L;

	internal const float AdjustDeadzone = 0.2f;

	internal const double AdjustPerSecond = 0.9;

	internal static Thread? _thread;

	public static void Start()
	{
		if (_thread == null)
		{
			_thread = new Thread(Loop)
			{
				IsBackground = true,
				Name = StringDecryptor.Decode_2041()
			};
			_thread.Start();
		}
	}

	internal static bool GuiOpen()
	{
		if (GuiOverlayManager.Instance.OverlayModeEnabled && GuiOverlayManager.Instance.OverlayShown)
		{
			return WindowManager.sproperty_12.method_2244();
		}
		return false;
	}

	internal static void Loop()
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool focusOn = false;
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = false;
		bool flag10 = false;
		bool flag11 = false;
		bool flag12 = false;
		GamepadFocus.Dir? dir = null;
		long num4 = 0L;
		long num5 = 0L;
		long num6 = Environment.TickCount64;
		while (true)
		{
			try
			{
				if (Class846.smethod_3976())
				{
					Class866.smethod_4064(true);
				}
				bool isOpen = HudEditor.IsOpen;
				bool flag13 = !isOpen && GuiOpen();
				if (!isOpen && !flag13)
				{
					if (Class846.bool_0)
					{
						if (flag)
						{
							MemoryPool.smethod_4015(4);
						}
						if (flag2)
						{
							MemoryPool.smethod_4015(16);
						}
						flag = (flag2 = false);
						Class846.bool_0 = false;
						flag5 = true;
					}
					if (flag5 && !Class846.smethod_3975())
					{
						flag5 = false;
					}
					ClientCore.smethod_533(StringDecryptor.Decode_2042(), false);
					ClientCore.smethod_534(StringDecryptor.Decode_2043(), flag5);
					if (focusOn)
					{
						Ui(GamepadFocus.End);
						focusOn = false;
					}
					if (OnScreenKeyboard.IsOpen)
					{
						Ui(delegate
						{
							OnScreenKeyboard.Close();
						});
					}
					num = (num2 = (num3 = 0.0));
					dir = null;
					Thread.Sleep(50);
					num6 = Environment.TickCount64;
					continue;
				}
				if (!Class846.bool_0)
				{
					Class846.bool_0 = true;
					flag4 = Class846.smethod_3974(StringDecryptor.Decode_2044());
					(float LX, float LY, float RX, float RY) tuple = Class846.smethod_3970();
					float item = tuple.LX;
					float item2 = tuple.LY;
					dir = Direction(item, item2);
					num4 = (num5 = 4611686018427387903L);
				}
				ClientCore.smethod_533(StringDecryptor.Decode_2042(), true);
				if (isOpen && focusOn)
				{
					Ui(GamepadFocus.End);
					focusOn = false;
				}
				long tickCount = Environment.TickCount64;
				double num7 = Math.Clamp((double)(tickCount - num6) / 1000.0, 0.001, 0.05);
				num6 = tickCount;
				(float LX, float LY, float RX, float RY) tuple2 = Class846.smethod_3970();
				float item3 = tuple2.LX;
				float item4 = tuple2.LY;
				float item5 = tuple2.RY;
				bool isListening = KeybindListeningState.IsListening;
				if (isOpen)
				{
					double num8 = Math.Sqrt(item3 * item3 + item4 * item4);
					if (num8 > 0.0 && ProcessManager.smethod_4326(out var @struct))
					{
						double num9 = SystemParameters.PrimaryScreenHeight * ((double)WindowManager.sproperty_12.method_2252().DpiY / 96.0);
						double num10 = 1.4 * num9 * num8 * num8;
						num += (double)item3 / num8 * num10 * num7;
						num2 -= (double)item4 / num8 * num10 * num7;
						int num11 = (int)num;
						int num12 = (int)num2;
						num -= (double)num11;
						num2 -= (double)num12;
						if (num11 != 0 || num12 != 0)
						{
							ProcessManager.smethod_4314(@struct.@int + num11, @struct.int_0 + num12);
						}
					}
				}
				else if (!isListening)
				{
					if (focusOn && GamepadFocus.UserMovedMouse())
					{
						Ui(GamepadFocus.End);
						focusOn = false;
						dir = null;
					}
					bool adjusting = GamepadFocus.Adjusting;
					GamepadFocus.Dir? dir2 = (adjusting ? Direction(0f, 0f) : Direction(item3, item4));
					if (dir2.HasValue && !focusOn)
					{
						Ui(GamepadFocus.Begin);
						focusOn = true;
					}
					if (dir2 != dir)
					{
						dir = dir2;
						num4 = (num5 = tickCount);
						if (dir2.HasValue)
						{
							GamepadFocus.Dir d = dir2.GetValueOrDefault();
							Ui(delegate
							{
								GamepadFocus.Move(d);
							});
						}
					}
					else if (dir2.HasValue)
					{
						GamepadFocus.Dir d2 = dir2.GetValueOrDefault();
						if (tickCount - num4 >= 320 && tickCount - num5 >= 110)
						{
							num5 = tickCount;
							Ui(delegate
							{
								GamepadFocus.Move(d2);
							});
						}
					}
					if (adjusting && Math.Max(Math.Abs(item3), Math.Abs(item4)) >= 0.2f)
					{
						double ax = ((Math.Abs(item3) < 0.2f) ? 0.0 : ((double)(item3 * Math.Abs(item3)) * 0.9 * num7));
						double ay = ((Math.Abs(item4) < 0.2f) ? 0.0 : ((double)(item4 * Math.Abs(item4)) * 0.9 * num7));
						Ui(delegate
						{
							GamepadFocus.Adjust(ax, ay);
						});
					}
				}
				if (item5 != 0f)
				{
					num3 += (double)(item5 * Math.Abs(item5)) * 1400.0 * num7;
					while (Math.Abs(num3) >= 40.0)
					{
						int num13 = Math.Sign(num3) * 40;
						MemoryPool.smethod_4016(num13);
						num3 -= (double)num13;
					}
				}
				else
				{
					num3 = 0.0;
				}
				bool flag14 = !isListening && Class846.smethod_3974(StringDecryptor.Decode_2045());
				bool flag15 = !isListening && Class846.smethod_3974(StringDecryptor.Decode_2046());
				bool flag16 = !isListening && Class846.smethod_3974(StringDecryptor.Decode_2047());
				bool flag17 = !isListening && Class846.smethod_3974(StringDecryptor.Decode_2048());
				bool flag18 = Class846.smethod_3974(StringDecryptor.Decode_1711());
				bool flag19 = Class846.smethod_3974(StringDecryptor.Decode_1709());
				bool flag20 = Class846.smethod_3974(StringDecryptor.Decode_2049());
				bool flag21 = Class846.smethod_3974(StringDecryptor.Decode_2050());
				bool flag22 = flag13 && OnScreenKeyboard.IsOpen;
				if (flag22)
				{
					if (flag15 && !flag6)
					{
						Ui(OnScreenKeyboard.Backspace);
					}
					if (flag16 && !flag7)
					{
						Ui(OnScreenKeyboard.Space);
					}
					if (flag18 && !flag9)
					{
						Ui(OnScreenKeyboard.CaretLeft);
					}
					if (flag19 && !flag10)
					{
						Ui(OnScreenKeyboard.CaretRight);
					}
					if (flag20 && !flag11)
					{
						Ui(OnScreenKeyboard.ToggleSymbols);
					}
					if (flag21 && !flag12)
					{
						Ui(OnScreenKeyboard.ToggleShift);
					}
					if (flag17 && !flag8)
					{
						Ui(OnScreenKeyboard.Enter);
					}
					else if (Class846.smethod_3974(StringDecryptor.Decode_2044()) && !flag4)
					{
						Ui(delegate
						{
							OnScreenKeyboard.Close();
						});
					}
					flag4 = Class846.smethod_3974(StringDecryptor.Decode_2044());
					flag15 = false;
				}
				flag6 = !isListening && Class846.smethod_3974(StringDecryptor.Decode_2046());
				flag7 = flag16;
				flag8 = flag17;
				flag9 = flag18;
				flag10 = flag19;
				flag11 = flag20;
				flag12 = flag21;
				if (flag14 && !flag3)
				{
					bool press = true;
					if (flag13)
					{
						if (!focusOn)
						{
							Ui(GamepadFocus.Begin);
							focusOn = true;
						}
						Ui(delegate
						{
							press = !GamepadFocus.PressSlider() && GamepadFocus.CursorToCurrent();
						});
						if (press)
						{
							Ui(delegate
							{
							});
						}
					}
					if (press)
					{
						MemoryPool.smethod_4015(2);
						flag = true;
					}
				}
				else if (!flag14 && flag)
				{
					MemoryPool.smethod_4015(4);
					flag = false;
				}
				flag3 = flag14;
				if (flag15 != flag2)
				{
					if (flag15 && flag13 && focusOn)
					{
						Ui(delegate
						{
							GamepadFocus.CursorToCurrent();
						});
					}
					MemoryPool.smethod_4015(flag15 ? 8 : 16);
					flag2 = flag15;
				}
				bool flag23 = !isListening && !flag22 && Class846.smethod_3974(StringDecryptor.Decode_2044());
				if (flag23 && !flag4)
				{
					bool ended = false;
					if (flag13)
					{
						Ui(delegate
						{
							ended = (focusOn && GamepadFocus.EndEdit()) || GamepadFocus.Back();
						});
					}
					if (!ended)
					{
						Close();
					}
				}
				if (!flag22)
				{
					flag4 = flag23;
				}
				Thread.Sleep(8);
			}
			catch (Exception)
			{
				Thread.Sleep(50);
			}
		}
	}

	internal static GamepadFocus.Dir? Direction(float lx, float ly)
	{
		if (Class846.smethod_3974(StringDecryptor.Decode_2051()))
		{
			return GamepadFocus.Dir.Up;
		}
		if (Class846.smethod_3974(StringDecryptor.Decode_2052()))
		{
			return GamepadFocus.Dir.Down;
		}
		if (Class846.smethod_3974(StringDecryptor.Decode_1712()))
		{
			return GamepadFocus.Dir.Left;
		}
		if (Class846.smethod_3974(StringDecryptor.Decode_1710()))
		{
			return GamepadFocus.Dir.Right;
		}
		if (Math.Max(Math.Abs(lx), Math.Abs(ly)) < 0.5f)
		{
			return null;
		}
		if (Math.Abs(lx) > Math.Abs(ly))
		{
			return (lx > 0f) ? GamepadFocus.Dir.Right : GamepadFocus.Dir.Left;
		}
		return (!(ly > 0f)) ? GamepadFocus.Dir.Down : GamepadFocus.Dir.Up;
	}

	internal static void Ui(Action a)
	{
		Dispatcher dispatcher = Application.Current?.Dispatcher;
		if (dispatcher == null)
		{
			return;
		}
		try
		{
			dispatcher.Invoke(a);
		}
		catch (Exception)
		{
		}
	}

	internal static void Close()
	{
		string guiKey = Class7.smethod_1()?.method_30(StringDecryptor.Decode_2053(), StringDecryptor.Decode_55()) ?? StringDecryptor.Decode_0();
		Application.Current?.Dispatcher.BeginInvoke((Action)delegate
		{
			if (HudEditor.IsOpen)
			{
				HudEditor.Close();
			}
			else if (GuiOverlayManager.Instance.OverlayShown && !string.Equals(Class864.smethod_4057(guiKey), StringDecryptor.Decode_2044(), StringComparison.OrdinalIgnoreCase))
			{
				GuiOverlayManager.Instance.ToggleOverlayVisibility();
			}
		});
	}
}
