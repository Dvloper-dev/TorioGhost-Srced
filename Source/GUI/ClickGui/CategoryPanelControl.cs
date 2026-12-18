using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using MahApps.Metro.Controls;
using ns0;
using ns3;

namespace TorioClient.GUI.ClickGui;

public class CategoryPanelControl : UserControl, IComponentConnector
{
	internal class ModuleItemData
	{
		public string ModuleId { get; set; } = StringDecryptor.Decode_0();

		public string DisplayName { get; set; } = StringDecryptor.Decode_0();

		public StackPanel Container { get; set; }

		public Border ItemBorder { get; set; }

		public TextBlock NameText { get; set; }
	}

	internal static readonly Brush ChipIdleBg = (Brush)new SolidColorBrush(Color.FromArgb(40, 37, 37, 53)).GetAsFrozen();

	internal static readonly Brush ChipIdleBorder = (Brush)new SolidColorBrush(Color.FromArgb(53, byte.MaxValue, byte.MaxValue, byte.MaxValue)).GetAsFrozen();

	internal bool _isCollapsed;

	internal bool _isDragging;

	internal Point _dragStartPos;

	internal Dictionary<string, (Border border, Border activeOverlay, TextBlock text, SolidColorBrush activeBrush, SolidColorBrush textBrush)> _moduleViews = new Dictionary<string, (Border, Border, TextBlock, SolidColorBrush, SolidColorBrush)>();

	internal List<ModuleItemData> _moduleItems = new List<ModuleItemData>();

	internal bool _wasCollapsedBeforeSearch;

	internal List<Border> _actionBorders = new List<Border>();

	internal HashSet<string> _activeModuleIds = new HashSet<string>();

	internal Dictionary<string, Action<object>> _settingUpdaters = new Dictionary<string, Action<object>>(StringComparer.OrdinalIgnoreCase);

	internal List<Action> _themeUpdaters = new List<Action>();

	internal Brush? _gradientFill;

	internal Border RootBorder;

	internal ScaleTransform PanelScale;

	internal TranslateTransform PanelTranslate;

	internal Border HeaderBorder;

	internal Grid CategoryIconContainer;

	internal Rectangle CategoryIcon;

	internal ImageBrush CategoryIconBrush;

	internal TextBlock CategoryTitleText;

	internal Border CollapseBtn;

	internal Path CollapseArrow;

	internal Border HeaderSeparator;

	internal ScrollViewer ContentScrollViewer;

	internal StackPanel ModulesContainer;

	internal bool _contentLoaded;

	public Func<string, string, string?>? KeyConflictFinder { get; set; }

	public Func<double, double, double>? MinTop { get; set; }

	public bool IsCollapsed
	{
		get
		{
			return _isCollapsed;
		}
		set
		{
			SetCollapsed(value);
		}
	}

	public string CategoryName
	{
		get
		{
			return CategoryTitleText.Text;
		}
		set
		{
			CategoryTitleText.Text = value;
		}
	}

	public ImageSource? CategoryIconSource
	{
		get
		{
			return CategoryIconBrush.ImageSource;
		}
		set
		{
			CategoryIconBrush.ImageSource = value;
			CategoryIconContainer.Visibility = ((value == null) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	public event Action<string, bool>? ModuleToggled;

	public event Action<string>? ModuleResetRequested;

	public event Action? DragEnded;

	public event Action<bool>? CollapsedChanged;

	public event Action? PanelBoundsChanged;

	public static string FormatKeybind(string raw)
	{
		raw = Class864.smethod_4059(raw);
		if (string.IsNullOrWhiteSpace(raw) || string.Equals(raw, StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			return StringDecryptor.Decode_2662();
		}
		string text = Class846.smethod_3973(raw);
		if (text != null)
		{
			return text;
		}
		string text2 = raw.ToUpperInvariant();
		if (text2 != null)
		{
			switch (text2.Length)
			{
			case 10:
			{
				char c = text2[0];
				if (c != 'L')
				{
					if (c != 'M')
					{
						if (c != 'R' || !(text2 == StringDecryptor.Decode_2666()))
						{
							break;
						}
						return StringDecryptor.Decode_2666();
					}
					if (!(text2 == StringDecryptor.Decode_2663()) && !(text2 == StringDecryptor.Decode_2664()))
					{
						break;
					}
					goto IL_03ee;
				}
				if (!(text2 == StringDecryptor.Decode_2665()))
				{
					break;
				}
				return StringDecryptor.Decode_2665();
			}
			case 7:
			{
				char c = text2[0];
				if (c != 'L')
				{
					if (c != 'M')
					{
						if (c != 'R' || !(text2 == StringDecryptor.Decode_2668()))
						{
							break;
						}
						goto IL_03f6;
					}
					if (!(text2 == StringDecryptor.Decode_2669()))
					{
						break;
					}
					goto IL_03fe;
				}
				if (!(text2 == StringDecryptor.Decode_2667()))
				{
					break;
				}
				goto IL_03ee;
			}
			case 11:
			{
				char c = text2[0];
				if (c != 'M')
				{
					if (c != 'R' || !(text2 == StringDecryptor.Decode_2672()))
					{
						break;
					}
					return StringDecryptor.Decode_2672();
				}
				if (!(text2 == StringDecryptor.Decode_2670()) && !(text2 == StringDecryptor.Decode_2671()))
				{
					break;
				}
				goto IL_03f6;
			}
			case 12:
			{
				char c = text2[5];
				if (c != ' ')
				{
					if (c != '_' || !(text2 == StringDecryptor.Decode_2673()))
					{
						break;
					}
				}
				else if (!(text2 == StringDecryptor.Decode_2674()))
				{
					break;
				}
				goto IL_03fe;
			}
			case 6:
				switch (text2[5])
				{
				case 'E':
					break;
				case '3':
					goto IL_02c2;
				case '4':
					goto IL_02d7;
				case '5':
					goto IL_02ec;
				default:
					goto end_IL_0049;
				}
				if (!(text2 == StringDecryptor.Decode_2675()))
				{
					break;
				}
				goto IL_03fe;
			case 3:
				switch (text2[2])
				{
				case '3':
					break;
				case '4':
					goto IL_0316;
				case '5':
					goto IL_032b;
				default:
					goto end_IL_0049;
				}
				if (!(text2 == StringDecryptor.Decode_2679()))
				{
					break;
				}
				goto IL_03fe;
			case 8:
			{
				char c = text2[5];
				if ((uint)c <= 65u)
				{
					if (c != ' ')
					{
						if (c != 'A' || !(text2 == StringDecryptor.Decode_2688()))
						{
							break;
						}
						return StringDecryptor.Decode_2688();
					}
					if (text2 == StringDecryptor.Decode_2684())
					{
						goto IL_0406;
					}
					if (!(text2 == StringDecryptor.Decode_2685()))
					{
						break;
					}
				}
				else if (c != 'O')
				{
					if (c != '_')
					{
						break;
					}
					if (text2 == StringDecryptor.Decode_2682())
					{
						goto IL_0406;
					}
					if (!(text2 == StringDecryptor.Decode_2683()))
					{
						break;
					}
				}
				else
				{
					if (text2 == StringDecryptor.Decode_2686())
					{
						goto IL_0406;
					}
					if (!(text2 == StringDecryptor.Decode_2687()))
					{
						break;
					}
				}
				goto IL_040e;
			}
			case 9:
				switch (text2[0])
				{
				case 'L':
					if (!(text2 == StringDecryptor.Decode_2689()))
					{
						break;
					}
					return StringDecryptor.Decode_2689();
				case 'R':
					if (!(text2 == StringDecryptor.Decode_2690()))
					{
						break;
					}
					return StringDecryptor.Decode_2690();
				}
				break;
			case 5:
				{
					if (!(text2 == StringDecryptor.Decode_1027()))
					{
						break;
					}
					return StringDecryptor.Decode_1027();
				}
				IL_040e:
				return StringDecryptor.Decode_2685();
				IL_0406:
				return StringDecryptor.Decode_2684();
				IL_02c2:
				if (!(text2 == StringDecryptor.Decode_2676()))
				{
					break;
				}
				goto IL_03fe;
				IL_02d7:
				if (!(text2 == StringDecryptor.Decode_2677()))
				{
					break;
				}
				goto IL_0406;
				IL_03fe:
				return StringDecryptor.Decode_2675();
				IL_02ec:
				if (!(text2 == StringDecryptor.Decode_2678()))
				{
					break;
				}
				goto IL_040e;
				IL_03f6:
				return StringDecryptor.Decode_2692();
				IL_03ee:
				return StringDecryptor.Decode_2691();
				IL_032b:
				if (!(text2 == StringDecryptor.Decode_2681()))
				{
					break;
				}
				goto IL_040e;
				IL_0316:
				if (!(text2 == StringDecryptor.Decode_2680()))
				{
					break;
				}
				goto IL_0406;
				end_IL_0049:
				break;
			}
		}
		return raw.ToUpperInvariant();
	}

	internal static bool IsGuiToggleKey(string pressed)
	{
		foreach (string item in Class864.smethod_4055(Class7.smethod_1()?.method_30(StringDecryptor.Decode_2053(), StringDecryptor.Decode_55()) ?? StringDecryptor.Decode_2058()))
		{
			if (string.Equals(pressed.Trim(), item, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	public UIElement CreateKeybindSetting(string label, string initialKey, Action<string> onKeyChanged, bool allowMouse = true, string? section = null, string? key = null, bool boxed = false)
	{
		string text = label;
		label = VectorHelper.smethod_4148(label);
		double bleed = (boxed ? 8 : 16);
		Border rowBorder = new Border
		{
			Background = Brushes.Transparent,
			Padding = new Thickness(bleed, 4.0, bleed, 4.0),
			Margin = new Thickness(0.0 - bleed, 0.0, 0.0 - bleed, 0.0),
			Cursor = Cursors.Hand,
			Focusable = true,
			FocusVisualStyle = null
		};
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock lbl = new TextBlock
		{
			Text = label,
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(lbl, 0);
		grid.Children.Add(lbl);
		string currentKey = (string.IsNullOrWhiteSpace(initialKey) ? StringDecryptor.Decode_55() : initialKey);
		Brush idleChipBg = (boxed ? new SolidColorBrush(Color.FromArgb(34, byte.MaxValue, byte.MaxValue, byte.MaxValue)) : Brushes.Transparent);
		Brush idleChipBorder = (boxed ? ((TryFindResource(StringDecryptor.Decode_372()) as Brush) ?? new SolidColorBrush(Color.FromArgb(48, byte.MaxValue, byte.MaxValue, byte.MaxValue))) : Brushes.Transparent);
		Border chip = new Border
		{
			Background = idleChipBg,
			BorderBrush = idleChipBorder,
			BorderThickness = new Thickness(boxed ? 1 : 0),
			CornerRadius = new CornerRadius(boxed ? 7 : 0),
			Padding = new Thickness(0.0),
			Width = (boxed ? 120.0 : double.NaN),
			Height = (boxed ? 30.0 : double.NaN),
			VerticalAlignment = VerticalAlignment.Center
		};
		bool isListening = false;
		CancellationTokenSource listenCts = null;
		TextBlock chipText = new TextBlock
		{
			Text = FormatKeybind(currentKey),
			FontSize = (boxed ? 12.0 : 12.5),
			FontWeight = (boxed ? FontWeights.Normal : FontWeights.SemiBold),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		string idleFgKey = (boxed ? StringDecryptor.Decode_859() : StringDecryptor.Decode_856());
		chipText.SetResourceReference(TextBlock.ForegroundProperty, idleFgKey);
		_themeUpdaters.Add(delegate
		{
			if (!isListening)
			{
				chipText.SetResourceReference(TextBlock.ForegroundProperty, idleFgKey);
			}
		});
		chip.Child = chipText;
		Action onDevice = delegate
		{
			rowBorder.Dispatcher.BeginInvoke((Action)delegate
			{
				if (!isListening)
				{
					chipText.Text = FormatKeybind(currentKey);
				}
			});
		};
		rowBorder.Loaded += delegate
		{
			Class866.smethod_4063(onDevice);
			Class866.smethod_4062(onDevice);
			onDevice();
		};
		rowBorder.Unloaded += delegate
		{
			Class866.smethod_4063(onDevice);
		};
		Action unbindAction = null;
		Window clickWindow = null;
		if (!boxed)
		{
			rowBorder.Loaded += delegate
			{
				if (!(rowBorder.Parent is Panel { Parent: Border parent } panel))
				{
					return;
				}
				double num = ((panel.Children.Count > 0 && panel.Children[0] == rowBorder) ? parent.Padding.Top : 0.0);
				double num2;
				if (panel.Children.Count > 0)
				{
					UIElementCollection children = panel.Children;
					if (children[children.Count - 1] == rowBorder)
					{
						num2 = parent.Padding.Bottom;
						goto IL_00a4;
					}
				}
				num2 = 0.0;
				goto IL_00a4;
				IL_00a4:
				double num3 = num2;
				rowBorder.Margin = new Thickness(0.0 - bleed, 0.0 - num, 0.0 - bleed, 0.0 - num3);
				rowBorder.Padding = new Thickness(bleed, 4.0 + num, bleed, 4.0 + num3);
			};
		}
		rowBorder.MouseEnter += delegate
		{
			lbl.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_859());
		};
		rowBorder.MouseLeave += delegate
		{
			lbl.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
		};
		rowBorder.PreviewMouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			e.Handled = true;
			if (!isListening)
			{
				StartListening();
			}
			else if (allowMouse)
			{
				ApplyKey(StringDecryptor.Decode_965());
			}
		};
		rowBorder.PreviewMouseRightButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			if (isListening && allowMouse)
			{
				e.Handled = true;
				ApplyKey(StringDecryptor.Decode_966());
			}
		};
		rowBorder.PreviewMouseDown += delegate(object s, MouseButtonEventArgs e)
		{
			if (isListening && allowMouse)
			{
				string text2 = e.ChangedButton switch
				{
					MouseButton.Middle => StringDecryptor.Decode_967(), 
					MouseButton.XButton1 => StringDecryptor.Decode_2919(), 
					MouseButton.XButton2 => StringDecryptor.Decode_2920(), 
					_ => null, 
				};
				if (text2 != null)
				{
					e.Handled = true;
					ApplyKey(text2);
				}
			}
		};
		rowBorder.LostFocus += delegate
		{
			if (isListening)
			{
				StopListening();
			}
		};
		rowBorder.IsVisibleChanged += delegate
		{
			if (isListening && !rowBorder.IsVisible)
			{
				StopListening();
			}
		};
		Grid.SetColumn(chip, 1);
		grid.Children.Add(chip);
		rowBorder.Child = grid;
		if (!string.IsNullOrEmpty(section) && !string.IsNullOrEmpty(key))
		{
			RegisterSettingUpdater(section, key, delegate(object v)
			{
				try
				{
					string text2 = v?.ToString() ?? StringDecryptor.Decode_55();
					currentKey = text2;
					chipText.Text = FormatKeybind(currentKey);
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3804(), 379, StringDecryptor.Decode_3805());
				}
			});
		}
		VectorHelper.smethod_4161(rowBorder, text, label);
		return rowBorder;
		async void ApplyKey(string pressed)
		{
			bool flag = string.IsNullOrWhiteSpace(pressed) || pressed.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase);
			bool flag2 = Class864.smethod_4054(pressed);
			if (!flag)
			{
				Class866.smethod_4064(flag2);
				string arg = key ?? label;
				string text2 = KeyConflictFinder?.Invoke(arg, pressed);
				if (text2 != null)
				{
					StopListening();
					DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(24, 2);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_421());
					defaultInterpolatedStringHandler.AppendFormatted(FormatKeybind(pressed));
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3917());
					defaultInterpolatedStringHandler.AppendFormatted(text2);
					defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3918());
					NotificationManager.ShowNotification(defaultInterpolatedStringHandler.ToStringAndClear());
					await FlashConflictAsync();
					return;
				}
			}
			string text3 = (flag ? Class864.smethod_4058(currentKey, null, Class866.smethod_4061()) : Class864.smethod_4058(currentKey, pressed, flag2));
			currentKey = text3;
			StopListening();
			try
			{
				await UtilityHelper.smethod_3992(currentKey);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3804(), 217, StringDecryptor.Decode_3805());
			}
			onKeyChanged(currentKey);
		}
		async Task FlashConflictAsync()
		{
			chipText.Text = VectorHelper.smethod_4148(StringDecryptor.Decode_3919());
			chipText.Foreground = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 85, 85));
			if (boxed)
			{
				chip.BorderBrush = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 51, 51));
			}
			await Task.Delay(600);
			chipText.Text = FormatKeybind(currentKey);
			chipText.SetResourceReference(TextBlock.ForegroundProperty, idleFgKey);
			if (boxed)
			{
				chip.BorderBrush = idleChipBorder;
			}
		}
		void HookWindowClicks(bool on)
		{
			if (on && clickWindow == null)
			{
				clickWindow = Window.GetWindow(rowBorder);
				clickWindow?.AddHandler(UIElement.PreviewMouseDownEvent, new MouseButtonEventHandler(OnWindowMouseDown), handledEventsToo: true);
			}
			else if (!on && clickWindow != null)
			{
				clickWindow.RemoveHandler(UIElement.PreviewMouseDownEvent, new MouseButtonEventHandler(OnWindowMouseDown));
				clickWindow = null;
			}
		}
		void OnWindowMouseDown(object s, MouseButtonEventArgs e)
		{
			if (isListening && e.OriginalSource is DependencyObject dependencyObject)
			{
				for (DependencyObject dependencyObject2 = dependencyObject; dependencyObject2 != null; dependencyObject2 = ((dependencyObject2 is Visual) ? VisualTreeHelper.GetParent(dependencyObject2) : LogicalTreeHelper.GetParent(dependencyObject2)))
				{
					if (dependencyObject2 == rowBorder)
					{
						return;
					}
				}
				StopListening();
			}
		}
		async void StartListening()
		{
			if (isListening)
			{
				return;
			}
			isListening = true;
			listenCts?.Cancel();
			listenCts = new CancellationTokenSource();
			CancellationToken ct = listenCts.Token;
			Color accentColor = GetAccentColor();
			if (!boxed)
			{
				rowBorder.Background = new SolidColorBrush(Color.FromArgb(24, accentColor.R, accentColor.G, accentColor.B));
			}
			chip.BorderBrush = (boxed ? new SolidColorBrush(accentColor) : Brushes.Transparent);
			chip.Background = idleChipBg;
			chipText.Text = ((!boxed) ? StringDecryptor.Decode_1541() : (allowMouse ? StringDecryptor.Decode_3903() : StringDecryptor.Decode_3902()));
			chipText.SetResourceReference(TextBlock.ForegroundProperty, idleFgKey);
			rowBorder.Focus();
			HookWindowClicks(on: true);
			bool prevBlock = UtilityHelper.smethod_3984();
			UtilityHelper.smethod_3985(true);
			unbindAction = delegate
			{
				if (isListening)
				{
					KeybindListeningState.MarkEscapeConsumed();
					ApplyKey(StringDecryptor.Decode_55());
				}
			};
			KeybindListeningState.StartListening(unbindAction);
			try
			{
				await Task.Delay(100, ct);
				while (isListening && !ct.IsCancellationRequested)
				{
					string text2 = UtilityHelper.smethod_4002();
					if (text2 != null && key != StringDecryptor.Decode_2053() && IsGuiToggleKey(text2))
					{
						StopListening();
						break;
					}
					if (text2 != null)
					{
						if (text2 == StringDecryptor.Decode_2843())
						{
							KeybindListeningState.MarkEscapeConsumed();
							ApplyKey(StringDecryptor.Decode_55());
						}
						else
						{
							ApplyKey(text2);
						}
						break;
					}
					await Task.Delay(16, ct);
				}
			}
			catch (TaskCanceledException)
			{
			}
			finally
			{
				if (unbindAction != null)
				{
					KeybindListeningState.StopListening(unbindAction);
					unbindAction = null;
				}
				UtilityHelper.smethod_3985(prevBlock);
				if (isListening && !ct.IsCancellationRequested)
				{
					StopListening();
				}
			}
		}
		void StopListening()
		{
			if (isListening)
			{
				isListening = false;
				HookWindowClicks(on: false);
				if (unbindAction != null)
				{
					KeybindListeningState.StopListening(unbindAction);
					unbindAction = null;
				}
				listenCts?.Cancel();
				listenCts?.Dispose();
				listenCts = null;
				rowBorder.Background = Brushes.Transparent;
				chip.BorderBrush = idleChipBorder;
				chip.Background = idleChipBg;
				chipText.Text = FormatKeybind(currentKey);
				chipText.SetResourceReference(TextBlock.ForegroundProperty, idleFgKey);
			}
		}
	}

	public UIElement CreateResetSettingButton(string moduleId)
	{
		Border btnBorder = new Border
		{
			Height = 26.0,
			Margin = new Thickness(0.0, 8.0, 0.0, 4.0),
			Background = new SolidColorBrush(Color.FromArgb(31, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(46, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(4.0),
			Cursor = Cursors.Hand
		};
		TextBlock text = new TextBlock
		{
			Text = StringDecryptor.Decode_2693(),
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 11.5,
			FontWeight = FontWeights.SemiBold,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		btnBorder.Child = default!;
		btnBorder.MouseEnter += delegate
		{
			btnBorder.Background = new SolidColorBrush(Color.FromArgb(64, byte.MaxValue, 85, 119));
			btnBorder.BorderBrush = new SolidColorBrush(Color.FromArgb(128, byte.MaxValue, 85, 119));
			text.Foreground = Brushes.White;
		};
		btnBorder.MouseLeave += delegate
		{
			btnBorder.Background = new SolidColorBrush(Color.FromArgb(31, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			btnBorder.BorderBrush = new SolidColorBrush(Color.FromArgb(46, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			text.Foreground = (Brush)FindResource(StringDecryptor.Decode_384());
		};
		btnBorder.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			e.Handled = true;
			this.ModuleResetRequested?.Invoke(moduleId);
		};
		return btnBorder;
	}

	public UIElement CreateSliderSetting(string label, double min, double max, double initialValue, string format, Action<double> onValueChanged, string? section = null, string? key = null, Func<double, double>? valueMapper = null, Func<double, string?>? valueText = null)
	{
		string text = label;
		label = VectorHelper.smethod_4148(label);
		StackPanel obj = new StackPanel
		{
			Margin = new Thickness(0.0, 3.0, 0.0, 5.0)
		};
		Grid grid = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 2.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock element = new TextBlock
		{
			Text = label,
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element, 0);
		grid.Children.Add(element);
		TextBlock valText = new TextBlock
		{
			Text = Shown(initialValue),
			FontSize = 12.5,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		};
		valText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		_themeUpdaters.Add(delegate
		{
			valText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		});
		Grid.SetColumn(valText, 1);
		grid.Children.Add(valText);
		obj.Children.Add(grid);
		bool isUpdating = false;
		Slider slider = new Slider
		{
			Style = (Style)FindResource(StringDecryptor.Decode_2694()),
			Minimum = min,
			Maximum = max,
			Value = initialValue
		};
		slider.ValueChanged += delegate(object s, RoutedPropertyChangedEventArgs<double> e)
		{
			valText.Text = Shown(e.NewValue);
			if (!isUpdating)
			{
				onValueChanged(e.NewValue);
			}
		};
		obj.Children.Add(slider);
		if (!string.IsNullOrEmpty(section) && !string.IsNullOrEmpty(key))
		{
			RegisterSettingUpdater(section, key, delegate(object v)
			{
				try
				{
					double num = Convert.ToDouble(v);
					if (valueMapper != null)
					{
						num = valueMapper(num);
					}
					isUpdating = true;
					try
					{
						slider.Value = default!;
						valText.Text = Shown(num);
					}
					finally
					{
						isUpdating = false;
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3796(), 138, StringDecryptor.Decode_3806());
				}
			});
		}
		VectorHelper.smethod_4161(obj, text, label);
		return obj;
		string Shown(double v)
		{
			string text2 = valueText?.Invoke(v);
			if (text2 == null)
			{
				return v.ToString(format);
			}
			return VectorHelper.smethod_4148(text2);
		}
	}

	public UIElement CreateRangeSliderSetting(string label, double min, double max, double lowerValue, double upperValue, string format, Action<double, double> onRangeChanged, string? section = null, string? keyMin = null, string? keyMax = null)
	{
		string text = label;
		label = VectorHelper.smethod_4148(label);
		StackPanel obj = new StackPanel
		{
			Margin = new Thickness(0.0, 2.0, 0.0, 4.0)
		};
		Grid grid = new Grid
		{
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			}
		};
		TextBlock element = new TextBlock
		{
			Text = label,
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element, 0);
		grid.Children.Add(element);
		TextBlock valText = new TextBlock
		{
			Text = lowerValue.ToString(format) + StringDecryptor.Decode_1188() + upperValue.ToString(format),
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Right
		};
		valText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		_themeUpdaters.Add(delegate
		{
			valText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		});
		Grid.SetColumn(valText, 1);
		grid.Children.Add(valText);
		obj.Children.Add(grid);
		double num = Math.Clamp(lowerValue, min, max);
		double upperValue2 = Math.Clamp(upperValue, num, max);
		bool isUpdatingRange = false;
		RangeSlider rangeSlider = new RangeSlider
		{
			Style = (Style)FindResource(StringDecryptor.Decode_2695()),
			Minimum = min,
			Maximum = max,
			LowerValue = num,
			UpperValue = upperValue2,
			SmallChange = 0.01
		};
		rangeSlider.RangeSelectionChanged += delegate(object s, RangeSelectionChangedEventArgs<double> e)
		{
			valText.Text = e.NewLowerValue.ToString(format) + StringDecryptor.Decode_1188() + e.NewUpperValue.ToString(format);
			if (!isUpdatingRange)
			{
				onRangeChanged(e.NewLowerValue, e.NewUpperValue);
			}
		};
		obj.Children.Add(rangeSlider);
		if (!string.IsNullOrEmpty(section))
		{
			if (!string.IsNullOrEmpty(keyMin))
			{
				RegisterSettingUpdater(section, keyMin, delegate(object v)
				{
					try
					{
						double lowerValue2 = Convert.ToDouble(v);
						isUpdatingRange = true;
						try
						{
							rangeSlider.LowerValue = lowerValue2;
							valText.Text = lowerValue2.ToString(format) + StringDecryptor.Decode_1188() + rangeSlider.UpperValue.ToString(format);
						}
						finally
						{
							isUpdatingRange = false;
						}
					}
					catch (Exception ex)
					{
						MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3796(), 236, StringDecryptor.Decode_3807());
					}
				});
			}
			if (!string.IsNullOrEmpty(keyMax))
			{
				RegisterSettingUpdater(section, keyMax, delegate(object v)
				{
					try
					{
						double upperValue3 = Convert.ToDouble(v);
						isUpdatingRange = true;
						try
						{
							rangeSlider.UpperValue = upperValue3;
							valText.Text = rangeSlider.LowerValue.ToString(format) + StringDecryptor.Decode_1188() + upperValue3.ToString(format);
						}
						finally
						{
							isUpdatingRange = false;
						}
					}
					catch (Exception ex)
					{
						MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3796(), 257, StringDecryptor.Decode_3807());
					}
				});
			}
		}
		VectorHelper.smethod_4161(obj, text, label);
		return obj;
	}

	public UIElement CreateToggleSetting(string label, bool initialValue, Action<bool> onToggleChanged, string? section = null, string? key = null, Action<bool>? onExternalUpdate = null)
	{
		string text = label;
		label = VectorHelper.smethod_4148(label);
		Grid obj = new Grid
		{
			Margin = new Thickness(0.0, 3.0, 0.0, 4.0),
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			}
		};
		TextBlock element = new TextBlock
		{
			Text = label,
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element, 0);
		obj.Children.Add(element);
		bool isUpdatingToggle = false;
		CheckBox cb = new CheckBox
		{
			Style = (Style)FindResource(StringDecryptor.Decode_2696()),
			IsChecked = initialValue,
			VerticalAlignment = VerticalAlignment.Center
		};
		cb.Checked += delegate
		{
			if (!isUpdatingToggle)
			{
				onToggleChanged(obj: true);
			}
		};
		cb.Unchecked += delegate
		{
			if (!isUpdatingToggle)
			{
				onToggleChanged(obj: false);
			}
		};
		Grid.SetColumn(cb, 1);
		obj.Children.Add(cb);
		if (!string.IsNullOrEmpty(section) && !string.IsNullOrEmpty(key))
		{
			RegisterSettingUpdater(section, key, delegate(object v)
			{
				try
				{
					isUpdatingToggle = true;
					try
					{
						bool flag = Convert.ToBoolean(v);
						cb.IsChecked = default!;
						onExternalUpdate?.Invoke(flag);
					}
					finally
					{
						isUpdatingToggle = false;
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3796(), 324, StringDecryptor.Decode_3797());
				}
			});
		}
		VectorHelper.smethod_4161(obj, text, label);
		return obj;
	}

	public UIElement CreateTextSetting(string label, string initialValue, Action<string> onCommitted, string? section = null, string? key = null)
	{
		string text = label;
		label = VectorHelper.smethod_4148(label);
		StackPanel obj = new StackPanel
		{
			Margin = new Thickness(0.0, 3.0, 0.0, 4.0),
			Children = { (UIElement)new TextBlock
			{
				Text = label,
				Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
				FontSize = 13.0,
				Margin = new Thickness(0.0, 0.0, 0.0, 4.0)
			} }
		};
		TextBox box = new TextBox
		{
			Text = initialValue,
			Background = Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Foreground = (Brush)FindResource(StringDecryptor.Decode_859()),
			FontSize = 12.0,
			VerticalContentAlignment = VerticalAlignment.Center,
			Padding = new Thickness(6.0, 0.0, 6.0, 0.0)
		};
		box.SetResourceReference(TextBoxBase.CaretBrushProperty, StringDecryptor.Decode_856());
		obj.Children.Add(new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(64, 0, 0, 0)),
			BorderBrush = (Brush)FindResource(StringDecryptor.Decode_2697()),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(4.0),
			Height = 26.0,
			Child = box
		});
		string committed = initialValue;
		OverlayTextBoxHelper.Attach(box, Commit, delegate
		{
			box.Text = committed;
		});
		box.LostFocus += delegate
		{
			Commit();
		};
		if (!string.IsNullOrEmpty(section) && !string.IsNullOrEmpty(key))
		{
			RegisterSettingUpdater(section, key, delegate(object v)
			{
				committed = v?.ToString() ?? string.Empty;
				box.Text = committed;
			});
		}
		VectorHelper.smethod_4161(obj, text, label);
		return obj;
		void Commit()
		{
			if (!(box.Text == committed))
			{
				committed = box.Text;
				onCommitted(committed);
			}
		}
	}

	public UIElement CreateStepperSetting(string label, double min, double max, double step, double initialValue, Func<double, string> format, Action<double> onValueChanged, string? section = null, string? key = null, Func<double, double>? valueMapper = null)
	{
		string text = label;
		label = VectorHelper.smethod_4148(label);
		Grid obj = new Grid
		{
			Margin = new Thickness(0.0, 3.0, 0.0, 4.0),
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			}
		};
		TextBlock element = new TextBlock
		{
			Text = label,
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		obj.Children.Add(element);
		double value = Math.Clamp(initialValue, min, max);
		TextBlock valueText = new TextBlock
		{
			Text = format(value),
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold,
			MinWidth = 40.0,
			TextAlignment = TextAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(6.0, 0.0, 6.0, 0.0)
		};
		valueText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		_themeUpdaters.Add(delegate
		{
			valueText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		});
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(StepButton(StringDecryptor.Decode_2698(), 0.0 - step));
		stackPanel.Children.Add(valueText);
		stackPanel.Children.Add(StepButton(StringDecryptor.Decode_2699(), step));
		Grid.SetColumn(stackPanel, 1);
		obj.Children.Add(stackPanel);
		if (!string.IsNullOrEmpty(section) && !string.IsNullOrEmpty(key))
		{
			RegisterSettingUpdater(section, key, delegate(object v)
			{
				try
				{
					double num = Convert.ToDouble(v);
					if (valueMapper != null)
					{
						num = valueMapper(num);
					}
					value = Math.Clamp(num, min, max);
					valueText.Text = format(value);
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3796(), 475, StringDecryptor.Decode_3798());
				}
			});
		}
		VectorHelper.smethod_4161(obj, text, label);
		return obj;
		Border StepButton(string glyph, double delta)
		{
			Border border = new Border();
			border.Width = 22.0;
			border.Height = 22.0;
			border.CornerRadius = new CornerRadius(4.0);
			border.Background = new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			border.BorderBrush = new SolidColorBrush(Color.FromArgb(53, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			border.BorderThickness = new Thickness(1.0);
			border.Cursor = Cursors.Hand;
			border.Child = new TextBlock
			{
				Text = glyph,
				FontSize = 13.0,
				FontWeight = FontWeights.Bold,
				Foreground = Brushes.White,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			border.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
			{
				e.Handled = true;
				double num = Math.Clamp(Math.Round((value + delta) / step) * step, min, max);
				if (!(Math.Abs(num - value) < 1E-09))
				{
					value = value;
					valueText.Text = format(value);
					onValueChanged(value);
				}
			};
			return border;
		}
	}

	public UIElement CreateComboSetting(string label, string[] options, int initialIndex, Action<int> onSelectionChanged, string? section = null, string? key = null, Func<object, int>? valueToIndex = null)
	{
		string text = label;
		label = VectorHelper.smethod_4148(label);
		Grid obj = new Grid
		{
			Margin = new Thickness(0.0, 3.0, 0.0, 4.0),
			ColumnDefinitions = 
			{
				new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				},
				new ColumnDefinition
				{
					Width = GridLength.Auto
				}
			}
		};
		TextBlock element = new TextBlock
		{
			Text = label,
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element, 0);
		obj.Children.Add(element);
		int currentIndex = Math.Clamp(initialIndex, 0, Math.Max(0, options.Length - 1));
		string text2 = ((options.Length != 0) ? VectorHelper.smethod_4148(options[currentIndex]) : StringDecryptor.Decode_0());
		Border border = new Border
		{
			Background = new SolidColorBrush(Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(53, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(4.0),
			Padding = new Thickness(8.0, 3.0, 8.0, 3.0),
			Cursor = Cursors.Hand,
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock btnText = new TextBlock
		{
			Text = text2,
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold
		};
		if (options.Length != 0)
		{
			VectorHelper.smethod_4153(btnText, options[currentIndex]);
		}
		btnText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		_themeUpdaters.Add(delegate
		{
			btnText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		});
		border.Child = btnText;
		border.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			e.Handled = true;
			if (options.Length != 0)
			{
				currentIndex = (currentIndex + 1) % options.Length;
				VectorHelper.smethod_4162(btnText, options[currentIndex]);
				onSelectionChanged(currentIndex);
			}
		};
		Grid.SetColumn(border, 1);
		obj.Children.Add(border);
		if (!string.IsNullOrEmpty(section) && !string.IsNullOrEmpty(key))
		{
			RegisterSettingUpdater(section, key, delegate(object v)
			{
				try
				{
					int num = -1;
					if (valueToIndex != null)
					{
						num = valueToIndex(v);
					}
					else if (v is int num2)
					{
						num = num2;
					}
					else
					{
						string s = v as string;
						if (s != null)
						{
							num = Array.FindIndex(options, (string opt) => string.Equals(opt, s, StringComparison.OrdinalIgnoreCase));
							if (num < 0 && int.TryParse(s, out var result))
							{
								num = result;
							}
						}
						else
						{
							num = Convert.ToInt32(v);
						}
					}
					if (num >= 0 && num < options.Length)
					{
						currentIndex = default!;
						VectorHelper.smethod_4162(btnText, options[currentIndex]);
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3796(), 572, StringDecryptor.Decode_3799());
				}
			});
		}
		VectorHelper.smethod_4161(obj, text, label);
		return obj;
	}

	public UIElement CreateSingleSlotPickerSetting(string label, int initialSlot, Action<int> onSlotSelected, string? section = null, string? key = null)
	{
		string text = label;
		label = VectorHelper.smethod_4148(label);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 3.0, 0.0, 5.0)
		};
		Grid grid = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 4.0)
		};
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock element = new TextBlock
		{
			Text = label,
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element, 0);
		grid.Children.Add(element);
		int currentSlot = Math.Clamp(initialSlot, 0, 8);
		TextBlock textBlock = new TextBlock();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2700());
		defaultInterpolatedStringHandler.AppendFormatted(currentSlot);
		textBlock.Text = defaultInterpolatedStringHandler.ToStringAndClear();
		textBlock.FontSize = 12.0;
		textBlock.FontWeight = FontWeights.SemiBold;
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		TextBlock valText = textBlock;
		valText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		_themeUpdaters.Add(delegate
		{
			valText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		});
		Grid.SetColumn(valText, 1);
		grid.Children.Add(valText);
		stackPanel.Children.Add(grid);
		UniformGrid uniformGrid = new UniformGrid
		{
			Rows = 1,
			Columns = 9,
			Margin = new Thickness(0.0, 2.0, 0.0, 2.0)
		};
		Border[] slotBorders = new Border[9];
		TextBlock[] slotTexts = new TextBlock[9];
		for (int num = 0; num < 9; num++)
		{
			int slotIdx = default!;
			TextBlock textBlock2 = new TextBlock
			{
				Text = slotIdx.ToString(),
				FontSize = 11.0,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			slotTexts[num] = textBlock2;
			Border border = new Border
			{
				Height = 20.0,
				Margin = new Thickness(1.0, 0.0, 1.0, 0.0),
				CornerRadius = new CornerRadius(4.0),
				BorderThickness = new Thickness(1.0),
				Cursor = Cursors.Hand,
				Child = textBlock2
			};
			slotBorders[num] = border;
			border.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
			{
				e.Handled = true;
				if (currentSlot != slotIdx)
				{
					currentSlot = slotIdx;
					UpdateSlotVisuals(currentSlot);
					onSlotSelected(currentSlot);
				}
			};
			uniformGrid.Children.Add(border);
		}
		UpdateSlotVisuals(currentSlot);
		_themeUpdaters.Add(delegate
		{
			UpdateSlotVisuals(currentSlot);
		});
		stackPanel.Children.Add(uniformGrid);
		if (!string.IsNullOrEmpty(section) && !string.IsNullOrEmpty(key))
		{
			RegisterSettingUpdater(section, key, delegate(object v)
			{
				try
				{
					int value = Convert.ToInt32(v);
					currentSlot = Math.Clamp(value, 0, 8);
					UpdateSlotVisuals(currentSlot);
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3796(), 688, StringDecryptor.Decode_3800());
				}
			});
		}
		VectorHelper.smethod_4161(stackPanel, text, label);
		return stackPanel;
		void UpdateSlotVisuals(int selected)
		{
			for (int i = 0; i < 9; i++)
			{
				SetChipState(slotBorders[i], slotTexts[i], i == selected, 0.0);
			}
			TextBlock textBlock3 = valText;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(5, 1);
			defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_2700());
			defaultInterpolatedStringHandler2.AppendFormatted(selected);
			textBlock3.Text = defaultInterpolatedStringHandler2.ToStringAndClear();
		}
	}

	internal void SetChipState(Border chip, TextBlock text, bool on, double padX)
	{
		double num = (on ? 1 : 0);
		chip.BorderThickness = new Thickness((!on) ? 1 : 0);
		chip.Padding = new Thickness(padX + num, num, padX + num, num);
		chip.Background = (on ? ((Brush)FindResource(StringDecryptor.Decode_856())) : ChipIdleBg);
		chip.BorderBrush = (on ? null : ChipIdleBorder);
		text.Foreground = (on ? Brushes.White : ((Brush)FindResource(StringDecryptor.Decode_384())));
		text.FontWeight = (on ? FontWeights.Bold : FontWeights.Normal);
	}

	public UIElement CreateItemFilterSetting(string label, bool initialCheck, (string Name, string Keyword)[] options, string initialKeywords, Action<bool> onCheckChanged, Action<string> onItemsChanged, string? section = null, string? checkKey = null, string? itemsKey = null, bool alwaysOpen = false)
	{
		string text = label;
		label = VectorHelper.smethod_4148(label);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 3.0, 0.0, 4.0)
		};
		if (alwaysOpen)
		{
			initialCheck = true;
		}
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock element = new TextBlock
		{
			Text = label,
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element, 0);
		grid.Children.Add(element);
		CheckBox cb = new CheckBox
		{
			Style = (Style)FindResource(StringDecryptor.Decode_2696()),
			IsChecked = initialCheck,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(cb, 1);
		grid.Children.Add(cb);
		if (alwaysOpen)
		{
			cb.Visibility = Visibility.Collapsed;
		}
		stackPanel.Children.Add(grid);
		WrapPanel chipsPanel = new WrapPanel
		{
			Margin = new Thickness(0.0, 4.0, 0.0, 2.0),
			Visibility = ((!initialCheck) ? Visibility.Collapsed : Visibility.Visible)
		};
		HashSet<string> selected = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		LoadSelection(initialKeywords);
		List<(Border Chip, TextBlock Text, string Keyword)> chips = new List<(Border, TextBlock, string)>();
		(string, string)[] array = options;
		for (int i = 0; i < array.Length; i++)
		{
			(string, string) tuple = array[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			TextBlock textBlock = new TextBlock
			{
				Text = VectorHelper.smethod_4148(item),
				FontSize = 11.0,
				VerticalAlignment = VerticalAlignment.Center,
				HorizontalAlignment = HorizontalAlignment.Center
			};
			TextBlock textBlock2 = new TextBlock
			{
				Text = VectorHelper.smethod_4148(item),
				FontSize = 11.0,
				FontWeight = FontWeights.Bold,
				Visibility = Visibility.Hidden,
				VerticalAlignment = VerticalAlignment.Center
			};
			VectorHelper.smethod_4153(textBlock, item);
			VectorHelper.smethod_4153(textBlock2, item);
			Grid grid2 = new Grid();
			grid2.Children.Add(textBlock2);
			grid2.Children.Add(textBlock);
			Border border = new Border
			{
				Height = 20.0,
				Margin = new Thickness(0.0, 0.0, 4.0, 4.0),
				CornerRadius = new CornerRadius(4.0),
				Cursor = Cursors.Hand,
				Child = grid2
			};
			string kw = item2;
			border.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
			{
				e.Handled = true;
				if (!selected.Remove(kw))
				{
					selected.Add(kw);
				}
				UpdateChipVisuals();
				onItemsChanged(ToCsv());
			};
			chips.Add((border, textBlock, item2));
			chipsPanel.Children.Add(border);
		}
		UpdateChipVisuals();
		_themeUpdaters.Add(UpdateChipVisuals);
		stackPanel.Children.Add(chipsPanel);
		bool updatingCheck = false;
		cb.Checked += delegate
		{
			chipsPanel.Visibility = Visibility.Visible;
			if (!updatingCheck)
			{
				onCheckChanged(obj: true);
			}
		};
		cb.Unchecked += delegate
		{
			chipsPanel.Visibility = Visibility.Collapsed;
			if (!updatingCheck)
			{
				onCheckChanged(obj: false);
			}
		};
		if (!string.IsNullOrEmpty(section))
		{
			if (!string.IsNullOrEmpty(checkKey))
			{
				RegisterSettingUpdater(section, checkKey, delegate(object v)
				{
					try
					{
						updatingCheck = true;
						cb.IsChecked = Convert.ToBoolean(v);
					}
					catch (Exception ex)
					{
						MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3796(), 833, StringDecryptor.Decode_3801());
					}
					finally
					{
						updatingCheck = false;
					}
				});
			}
			if (!string.IsNullOrEmpty(itemsKey))
			{
				RegisterSettingUpdater(section, itemsKey, delegate(object v)
				{
					LoadSelection(v?.ToString());
					UpdateChipVisuals();
				});
			}
		}
		VectorHelper.smethod_4161(stackPanel, text, label);
		return stackPanel;
		void LoadSelection(string? csv)
		{
			selected.Clear();
			string[] array2 = (csv ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
			foreach (string item3 in array2)
			{
				selected.Add(item3);
			}
		}
		string ToCsv()
		{
			return string.Join(StringDecryptor.Decode_248(), from o in options
				where selected.Contains(o.Keyword)
				select o.Keyword);
		}
		void UpdateChipVisuals()
		{
			foreach (var (chip, text2, item3) in chips)
			{
				SetChipState(chip, text2, selected.Contains(item3), 7.0);
			}
		}
	}

	public UIElement CreateMultiSlotPickerSetting(string label, bool initialCheck, List<bool>? initialSlots, Action<bool, List<bool>> onSlotsChanged, string? section = null, string? checkKey = null, string? slotsKey = null)
	{
		string text = label;
		label = VectorHelper.smethod_4148(label);
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 3.0, 0.0, 4.0)
		};
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		TextBlock element = new TextBlock
		{
			Text = label,
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 13.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(element, 0);
		grid.Children.Add(element);
		CheckBox cb = new CheckBox
		{
			Style = (Style)FindResource(StringDecryptor.Decode_2696()),
			IsChecked = initialCheck,
			VerticalAlignment = VerticalAlignment.Center
		};
		Grid.SetColumn(cb, 1);
		grid.Children.Add(cb);
		stackPanel.Children.Add(grid);
		UniformGrid slotsRow = new UniformGrid
		{
			Rows = 1,
			Columns = 9,
			Margin = new Thickness(0.0, 4.0, 0.0, 2.0),
			Visibility = ((!initialCheck) ? Visibility.Collapsed : Visibility.Visible)
		};
		List<bool> slots = new List<bool>();
		for (int i = 0; i < 9; i++)
		{
			slots.Add(initialSlots != null && i < initialSlots.Count && initialSlots[i]);
		}
		Border[] slotBorders = new Border[9];
		TextBlock[] slotTexts = new TextBlock[9];
		for (int j = 0; j < 9; j++)
		{
			int slotIdx = j;
			TextBlock textBlock = new TextBlock
			{
				Text = slotIdx.ToString(),
				FontSize = 11.0,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};
			slotTexts[j] = textBlock;
			Border border = new Border
			{
				Height = 20.0,
				Margin = new Thickness(1.0, 0.0, 1.0, 0.0),
				CornerRadius = new CornerRadius(4.0),
				BorderThickness = new Thickness(1.0),
				Cursor = Cursors.Hand,
				Child = textBlock
			};
			slotBorders[j] = border;
			border.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
			{
				e.Handled = true;
				slots[slotIdx] = !slots[slotIdx];
				UpdateSlotVisuals();
				onSlotsChanged(cb.IsChecked == true, new List<bool>(slots));
			};
			slotsRow.Children.Add(border);
		}
		UpdateSlotVisuals();
		_themeUpdaters.Add(UpdateSlotVisuals);
		stackPanel.Children.Add(slotsRow);
		cb.Checked += delegate
		{
			slotsRow.Visibility = Visibility.Visible;
			onSlotsChanged(arg1: true, new List<bool>(slots));
		};
		cb.Unchecked += delegate
		{
			slotsRow.Visibility = Visibility.Collapsed;
			onSlotsChanged(arg1: false, new List<bool>(slots));
		};
		if (!string.IsNullOrEmpty(section))
		{
			if (!string.IsNullOrEmpty(checkKey))
			{
				RegisterSettingUpdater(section, checkKey, delegate(object v)
				{
					try
					{
						bool flag = Convert.ToBoolean(v);
						cb.IsChecked = default!;
						slotsRow.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
					}
					catch (Exception ex)
					{
						MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3796(), 974, StringDecryptor.Decode_3802());
					}
				});
			}
			if (!string.IsNullOrEmpty(slotsKey))
			{
				RegisterSettingUpdater(section, slotsKey, delegate(object v)
				{
					try
					{
						if (v is List<bool> list)
						{
							for (int k = 0; k < 9 && k < list.Count; k++)
							{
								slots[k] = list[k];
							}
							UpdateSlotVisuals();
						}
						else if (v is JsonElement { ValueKind: JsonValueKind.Array } jsonElement)
						{
							int num = 0;
							foreach (JsonElement item in jsonElement.EnumerateArray())
							{
								if (num < 9)
								{
									slots[num] = item.GetBoolean();
									num++;
								}
							}
							UpdateSlotVisuals();
						}
						else if (v is IEnumerable enumerable)
						{
							int num2 = 0;
							foreach (object item2 in enumerable)
							{
								if (num2 < 9)
								{
									slots[num2] = Convert.ToBoolean(item2);
									num2++;
								}
							}
							UpdateSlotVisuals();
						}
					}
					catch (Exception ex)
					{
						MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3796(), 1015, StringDecryptor.Decode_3802());
					}
				});
			}
		}
		VectorHelper.smethod_4161(stackPanel, text, label);
		return stackPanel;
		void UpdateSlotVisuals()
		{
			for (int k = 0; k < 9; k++)
			{
				SetChipState(slotBorders[k], slotTexts[k], slots[k], 0.0);
			}
		}
	}

	public void KeepClearOfTopBar()
	{
		if (_isDragging || MinTop == null || base.ActualWidth <= 0.0)
		{
			return;
		}
		double left = Canvas.GetLeft(this);
		double top = Canvas.GetTop(this);
		if (!double.IsNaN(left) && !double.IsNaN(top))
		{
			double num = MinTop(left, base.ActualWidth);
			if (!(top >= num))
			{
				Canvas.SetTop(this, num);
				UpdateMaxScrollHeight();
				this.PanelBoundsChanged?.Invoke();
			}
		}
	}

	public void RegisterSettingUpdater(string section, string key, Action<object> updater)
	{
		_settingUpdaters[section + StringDecryptor.Decode_1930() + key] = updater;
	}

	public void UpdateSettingValue(string section, string key, object value)
	{
		if (base.Dispatcher.CheckAccess())
		{
			Run();
		}
		else
		{
			base.Dispatcher.BeginInvoke(new Action(Run));
		}
		void Run()
		{
			if (_settingUpdaters.TryGetValue(section + StringDecryptor.Decode_1930() + key, out Action<object> value2))
			{
				try
				{
					value2(value);
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2701(), 76, StringDecryptor.Decode_3803());
				}
			}
		}
	}

	public void RefreshAllSettings(Class7 cfg)
	{
		foreach (KeyValuePair<string, Action<object>> settingUpdater in _settingUpdaters)
		{
			int num = settingUpdater.Key.IndexOf(':');
			if (num <= 0)
			{
				continue;
			}
			string text = settingUpdater.Key.Substring(0, num);
			string text2 = settingUpdater.Key.Substring(num + 1);
			object obj = (string.Equals(text, StringDecryptor.Decode_45(), StringComparison.OrdinalIgnoreCase) ? cfg.method_30(text2, StringDecryptor.Decode_55()) : cfg.method_43(text, text2));
			if (obj != null)
			{
				try
				{
					settingUpdater.Value(obj);
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2701(), 104, StringDecryptor.Decode_2702());
				}
			}
		}
	}

	public CategoryPanelControl()
	{
		InitializeComponent();
		base.SizeChanged += delegate
		{
			this.PanelBoundsChanged?.Invoke();
		};
		base.Loaded += delegate
		{
			UpdateMaxScrollHeight();
			if (base.Parent is Canvas canvas)
			{
				canvas.SizeChanged -= OnCanvasSizeChanged;
				canvas.SizeChanged += OnCanvasSizeChanged;
			}
		};
		base.IsVisibleChanged += delegate
		{
			if (base.Visibility == Visibility.Visible)
			{
				UpdateMaxScrollHeight();
			}
		};
	}

	internal void OnCanvasSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateMaxScrollHeight();
	}

	public void ClearModules()
	{
		_moduleViews.Clear();
		_actionBorders.Clear();
		_activeModuleIds.Clear();
		_settingUpdaters.Clear();
		_themeUpdaters.Clear();
		ModulesContainer.Children.Clear();
	}

	public void AddModuleItem(string moduleId, string displayName, bool isActive, Action<StackPanel>? buildSettings = null)
	{
		if (_moduleViews.ContainsKey(moduleId))
		{
			return;
		}
		if (isActive)
		{
			_activeModuleIds.Add(moduleId);
		}
		StackPanel container = new StackPanel();
		Color accentColor = GetAccentColor();
		Color color = (isActive ? Colors.White : GetSecondaryTextColor());
		SolidColorBrush background = new SolidColorBrush(GetOffColor());
		SolidColorBrush solidColorBrush = new SolidColorBrush(accentColor);
		SolidColorBrush solidColorBrush2 = new SolidColorBrush(color);
		Border border = new Border
		{
			Height = 34.0,
			Cursor = Cursors.Hand,
			Background = background,
			BorderThickness = new Thickness(0.0),
			CornerRadius = new CornerRadius(0.0),
			Tag = moduleId
		};
		Grid grid = new Grid();
		Border border2 = new Border
		{
			Background = (_gradientFill ?? solidColorBrush),
			Opacity = (isActive ? 1.0 : 0.0),
			IsHitTestVisible = false,
			CornerRadius = new CornerRadius(0.0)
		};
		Grid contentGrid = new Grid
		{
			Margin = new Thickness(16.0, 0.0, 16.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock nameText = new TextBlock
		{
			Text = displayName,
			Foreground = solidColorBrush2,
			FontWeight = FontWeights.Bold,
			FontSize = 15.0,
			VerticalAlignment = VerticalAlignment.Center,
			HorizontalAlignment = HorizontalAlignment.Left
		};
		VectorHelper.smethod_4159(nameText);
		contentGrid.Children.Add(nameText);
		grid.Children.Add(border2);
		grid.Children.Add(contentGrid);
		border.Child = grid;
		Border settingsPanel = new Border
		{
			Background = (Brush)FindResource(StringDecryptor.Decode_2703()),
			BorderThickness = new Thickness(0.0),
			Padding = new Thickness(16.0, 6.0, 16.0, 7.0),
			CornerRadius = new CornerRadius(0.0),
			ClipToBounds = true,
			MaxHeight = 0.0,
			Opacity = 0.0,
			Visibility = Visibility.Collapsed
		};
		StackPanel settingsStack = new StackPanel();
		settingsPanel.Child = settingsStack;
		buildSettings?.Invoke(settingsStack);
		border.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			e.Handled = true;
			bool flag = !_activeModuleIds.Contains(moduleId);
			UpdateVisualState(moduleId, flag);
			this.ModuleToggled?.Invoke(moduleId, flag);
		};
		bool isExpanded = false;
		TranslateTransform nameShift = new TranslateTransform();
		nameText.RenderTransform = nameShift;
		SizeChangedEventHandler value = delegate
		{
			if (!isExpanded)
			{
				nameShift.BeginAnimation(TranslateTransform.XProperty, null);
				nameShift.X = CenteredNameX();
			}
		};
		contentGrid.SizeChanged += value;
		nameText.SizeChanged += value;
		border.MouseRightButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			e.Handled = true;
			if (settingsStack.Children.Count != 0)
			{
				isExpanded = !isExpanded;
				CubicEase easingFunction = new CubicEase
				{
					EasingMode = (isExpanded ? EasingMode.EaseOut : EasingMode.EaseIn)
				};
				double value2 = (isExpanded ? 180 : 150);
				nameShift.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation
				{
					To = (isExpanded ? 0.0 : CenteredNameX()),
					Duration = TimeSpan.FromMilliseconds(value2),
					EasingFunction = easingFunction
				});
				if (isExpanded)
				{
					double value3 = ((settingsPanel.Visibility == Visibility.Visible) ? settingsPanel.ActualHeight : 0.0);
					settingsPanel.Visibility = Visibility.Visible;
					Thickness padding = settingsPanel.Padding;
					double num = ((container.ActualWidth > 0.0) ? container.ActualWidth : ((base.Width > 0.0) ? base.Width : 220.0));
					settingsStack.Measure(new Size(Math.Max(0.0, num - padding.Left - padding.Right), double.PositiveInfinity));
					double num2 = settingsStack.DesiredSize.Height + padding.Top + padding.Bottom;
					if (num2 <= padding.Top + padding.Bottom)
					{
						num2 = 120.0;
					}
					UpdateBottomCorners();
					DoubleAnimation doubleAnimation = new DoubleAnimation
					{
						From = value3,
						To = num2,
						Duration = TimeSpan.FromMilliseconds(value2),
						EasingFunction = easingFunction
					};
					doubleAnimation.Completed += delegate
					{
						if (isExpanded)
						{
							settingsPanel.BeginAnimation(FrameworkElement.MaxHeightProperty, null);
							settingsPanel.MaxHeight = double.PositiveInfinity;
							UpdateMaxScrollHeight();
						}
					};
					DoubleAnimation animation = new DoubleAnimation
					{
						From = settingsPanel.Opacity,
						To = 1.0,
						Duration = TimeSpan.FromMilliseconds(value2),
						EasingFunction = easingFunction
					};
					settingsPanel.BeginAnimation(FrameworkElement.MaxHeightProperty, doubleAnimation);
					settingsPanel.BeginAnimation(UIElement.OpacityProperty, animation);
				}
				else
				{
					double num3 = settingsPanel.ActualHeight;
					if (num3 <= 0.0)
					{
						num3 = 120.0;
					}
					DoubleAnimation doubleAnimation2 = new DoubleAnimation
					{
						From = num3,
						To = 0.0,
						Duration = TimeSpan.FromMilliseconds(value2),
						EasingFunction = easingFunction
					};
					DoubleAnimation animation2 = new DoubleAnimation
					{
						From = settingsPanel.Opacity,
						To = 0.0,
						Duration = TimeSpan.FromMilliseconds(value2),
						EasingFunction = easingFunction
					};
					doubleAnimation2.Completed += delegate
					{
						if (!isExpanded)
						{
							settingsPanel.BeginAnimation(FrameworkElement.MaxHeightProperty, null);
							settingsPanel.MaxHeight = 0.0;
							settingsPanel.Visibility = Visibility.Collapsed;
							UpdateBottomCorners();
							UpdateMaxScrollHeight();
						}
					};
					settingsPanel.BeginAnimation(FrameworkElement.MaxHeightProperty, doubleAnimation2);
					settingsPanel.BeginAnimation(UIElement.OpacityProperty, animation2);
				}
			}
		};
		container.Children.Add(border);
		container.Children.Add(settingsPanel);
		ModulesContainer.Children.Add(container);
		_moduleViews[moduleId] = (border, border2, nameText, solidColorBrush, solidColorBrush2);
		_moduleItems.Add(new ModuleItemData
		{
			ModuleId = moduleId,
			DisplayName = displayName,
			Container = container,
			ItemBorder = border,
			NameText = nameText
		});
		UpdateBottomCorners();
		double CenteredNameX()
		{
			return Math.Max(0.0, (contentGrid.ActualWidth - nameText.ActualWidth) / 2.0);
		}
	}

	public int FilterModules(string query)
	{
		if (string.IsNullOrWhiteSpace(query))
		{
			foreach (ModuleItemData moduleItem in _moduleItems)
			{
				moduleItem.Container.Visibility = Visibility.Visible;
			}
			base.Visibility = Visibility.Visible;
			if (_wasCollapsedBeforeSearch)
			{
				SetCollapsed(collapsed: true);
				_wasCollapsedBeforeSearch = false;
			}
			UpdateMaxScrollHeight();
			return _moduleItems.Count;
		}
		int num = 0;
		string value = query.Trim();
		foreach (ModuleItemData moduleItem2 in _moduleItems)
		{
			if (moduleItem2.DisplayName.Contains(value, StringComparison.OrdinalIgnoreCase) || moduleItem2.ModuleId.Contains(value, StringComparison.OrdinalIgnoreCase))
			{
				moduleItem2.Container.Visibility = Visibility.Visible;
				num++;
			}
			else
			{
				moduleItem2.Container.Visibility = Visibility.Collapsed;
			}
		}
		if (num > 0)
		{
			base.Visibility = Visibility.Visible;
			if (_isCollapsed)
			{
				_wasCollapsedBeforeSearch = true;
				SetCollapsed(collapsed: false);
			}
		}
		else
		{
			base.Visibility = Visibility.Collapsed;
		}
		UpdateMaxScrollHeight();
		return num;
	}

	public TextBlock AddButtonItem(string text, Action onClick, ImageSource? icon = null, Action<StackPanel>? buildSettings = null)
	{
		StackPanel stackPanel = new StackPanel();
		SolidColorBrush background = new SolidColorBrush(GetOffColor());
		SolidColorBrush solidColorBrush = new SolidColorBrush(GetSecondaryTextColor());
		Border border = new Border
		{
			Height = 34.0,
			Padding = new Thickness(16.0, 0.0, 16.0, 0.0),
			Cursor = Cursors.Hand,
			Background = background,
			BorderThickness = new Thickness(0.0),
			CornerRadius = new CornerRadius(0.0)
		};
		StackPanel contentStack = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Left,
			VerticalAlignment = VerticalAlignment.Center
		};
		if (icon != null)
		{
			Rectangle element = new Rectangle
			{
				Width = 16.0,
				Height = 16.0,
				Margin = new Thickness(0.0, 0.0, 10.0, 0.0),
				Fill = solidColorBrush,
				OpacityMask = new ImageBrush(icon)
				{
					Stretch = Stretch.Uniform
				},
				VerticalAlignment = VerticalAlignment.Center
			};
			contentStack.Children.Add(element);
		}
		TextBlock textBlock = new TextBlock
		{
			Text = VectorHelper.smethod_4148(text),
			Foreground = solidColorBrush,
			FontWeight = FontWeights.Bold,
			FontSize = 15.0,
			VerticalAlignment = VerticalAlignment.Center
		};
		VectorHelper.smethod_4153(textBlock, text);
		contentStack.Children.Add(textBlock);
		Grid contentGrid = new Grid();
		contentGrid.Children.Add(contentStack);
		border.Child = contentGrid;
		bool isExpanded = false;
		TranslateTransform nameShift = new TranslateTransform();
		contentStack.RenderTransform = nameShift;
		SizeChangedEventHandler value = delegate
		{
			if (!isExpanded)
			{
				nameShift.BeginAnimation(TranslateTransform.XProperty, null);
				nameShift.X = CenteredX();
			}
		};
		contentGrid.SizeChanged += value;
		contentStack.SizeChanged += value;
		border.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			e.Handled = true;
			onClick();
		};
		stackPanel.Children.Add(border);
		if (buildSettings != null)
		{
			StackPanel stackPanel2 = new StackPanel();
			buildSettings(stackPanel2);
			Border settingsPanel = new Border
			{
				Background = (Brush)FindResource(StringDecryptor.Decode_2703()),
				Padding = new Thickness(16.0, 6.0, 16.0, 7.0),
				Visibility = Visibility.Collapsed,
				Child = stackPanel2
			};
			border.MouseRightButtonDown += delegate(object s, MouseButtonEventArgs e)
			{
				e.Handled = true;
				isExpanded = !isExpanded;
				nameShift.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation
				{
					To = (isExpanded ? 0.0 : CenteredX()),
					Duration = TimeSpan.FromMilliseconds(isExpanded ? 180 : 150, 0L),
					EasingFunction = new CubicEase
					{
						EasingMode = (isExpanded ? EasingMode.EaseOut : EasingMode.EaseIn)
					}
				});
				settingsPanel.Visibility = ((!isExpanded) ? Visibility.Collapsed : Visibility.Visible);
				UpdateBottomCorners();
				UpdateMaxScrollHeight();
			};
			stackPanel.Children.Add(settingsPanel);
		}
		ModulesContainer.Children.Add(stackPanel);
		_actionBorders.Add(border);
		UpdateBottomCorners();
		return textBlock;
		double CenteredX()
		{
			return Math.Max(0.0, (contentGrid.ActualWidth - contentStack.ActualWidth) / 2.0);
		}
	}

	public void ApplyPalette(Color panel, Color header, Color item, Color itemHover, Color settings)
	{
		SetBrushColor(StringDecryptor.Decode_2704(), panel);
		SetBrushColor(StringDecryptor.Decode_2705(), header);
		SetBrushColor(StringDecryptor.Decode_2706(), item);
		SetBrushColor(StringDecryptor.Decode_2707(), itemHover);
		SetBrushColor(StringDecryptor.Decode_2703(), settings);
		Color offColor = GetOffColor();
		foreach (var value in _moduleViews.Values)
		{
			if (value.border.Background is SolidColorBrush { IsFrozen: false } solidColorBrush && !value.border.IsMouseOver)
			{
				solidColorBrush.Color = offColor;
			}
		}
	}

	internal void SetBrushColor(string key, Color color)
	{
		SolidColorBrush solidColorBrush = base.Resources[key] as SolidColorBrush;
		if (solidColorBrush != null)
		{
			if (solidColorBrush.IsFrozen)
			{
				solidColorBrush = solidColorBrush.Clone();
				base.Resources[key] = solidColorBrush;
			}
			solidColorBrush.Color = color;
		}
	}

	internal Color GetAccentColor()
	{
		if (base.Resources[StringDecryptor.Decode_856()] is SolidColorBrush solidColorBrush)
		{
			return solidColorBrush.Color;
		}
		return Color.FromArgb(204, 233, 30, 99);
	}

	internal Color GetOffColor()
	{
		if (base.Resources[StringDecryptor.Decode_2706()] is SolidColorBrush solidColorBrush)
		{
			return solidColorBrush.Color;
		}
		return Color.FromArgb(32, 14, 14, 24);
	}

	internal Color GetSecondaryTextColor()
	{
		if (base.Resources[StringDecryptor.Decode_384()] is SolidColorBrush solidColorBrush)
		{
			return solidColorBrush.Color;
		}
		return Color.FromArgb(byte.MaxValue, 160, 160, 176);
	}

	public void SetModuleState(string moduleId, bool isActive, bool animate = false)
	{
		if (_activeModuleIds.Contains(moduleId) != isActive)
		{
			UpdateVisualState(moduleId, isActive, animate);
		}
	}

	internal void UpdateVisualState(string moduleId, bool isActive, bool animate = true)
	{
		if (isActive)
		{
			_activeModuleIds.Add(moduleId);
		}
		else
		{
			_activeModuleIds.Remove(moduleId);
		}
		if (_moduleViews.TryGetValue(moduleId, out (Border, Border, TextBlock, SolidColorBrush, SolidColorBrush) value))
		{
			Color color = (isActive ? Colors.White : GetSecondaryTextColor());
			double num = (isActive ? 1.0 : 0.0);
			if (animate)
			{
				CubicEase easingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				};
				TimeSpan timeSpan = TimeSpan.FromMilliseconds(isActive ? 220 : 190, 0L);
				DoubleAnimation animation = new DoubleAnimation
				{
					To = num,
					Duration = timeSpan,
					EasingFunction = easingFunction
				};
				value.Item2.BeginAnimation(UIElement.OpacityProperty, animation);
				ColorAnimation animation2 = new ColorAnimation
				{
					To = color,
					Duration = timeSpan,
					EasingFunction = easingFunction
				};
				value.Item5.BeginAnimation(SolidColorBrush.ColorProperty, animation2);
			}
			else
			{
				value.Item2.BeginAnimation(UIElement.OpacityProperty, null);
				value.Item2.Opacity = default!;
				value.Item5.BeginAnimation(SolidColorBrush.ColorProperty, null);
				value.Item5.Color = color;
			}
			value.Item3.FontWeight = FontWeights.Bold;
			UpdateBottomCorners();
		}
	}

	public void SortModulesAlphabetically()
	{
		List<int> list = new List<int>();
		int i;
		for (i = 0; i < ModulesContainer.Children.Count; i++)
		{
			if (_moduleItems.Exists((ModuleItemData m) => m.Container == ModulesContainer.Children[i]))
			{
				list.Add(i);
			}
		}
		if (list.Count < 2)
		{
			return;
		}
		List<StackPanel> list2 = (from m in _moduleItems.OrderBy<ModuleItemData, string>((ModuleItemData m) => m.DisplayName, StringComparer.OrdinalIgnoreCase)
			select m.Container).ToList();
		foreach (StackPanel item in list2)
		{
			ModulesContainer.Children.Remove(item);
		}
		for (int num = 0; num < list2.Count && num < list.Count; num++)
		{
			ModulesContainer.Children.Insert(list[num], list2[num]);
		}
		UpdateBottomCorners();
	}

	public void UpdateBottomCorners()
	{
		foreach (KeyValuePair<string, (Border, Border, TextBlock, SolidColorBrush, SolidColorBrush)> moduleView in _moduleViews)
		{
			moduleView.Value.Item1.CornerRadius = new CornerRadius(0.0);
			moduleView.Value.Item2.CornerRadius = new CornerRadius(0.0);
		}
		foreach (Border actionBorder in _actionBorders)
		{
			actionBorder.CornerRadius = new CornerRadius(0.0);
		}
		if (ModulesContainer.Children.Count == 0 || !(ModulesContainer.Children[ModulesContainer.Children.Count - 1] is StackPanel stackPanel))
		{
			return;
		}
		Border border = ((stackPanel.Children.Count > 0) ? (stackPanel.Children[0] as Border) : null);
		Border border2 = ((stackPanel.Children.Count > 1) ? (stackPanel.Children[1] as Border) : null);
		if (border2 != null && border2.Visibility == Visibility.Visible)
		{
			if (border != null)
			{
				border.CornerRadius = new CornerRadius(0.0);
				if (border.Tag is string key && _moduleViews.TryGetValue(key, out (Border, Border, TextBlock, SolidColorBrush, SolidColorBrush) value))
				{
					value.Item2.CornerRadius = new CornerRadius(0.0);
				}
			}
			border2.CornerRadius = new CornerRadius(0.0, 0.0, 8.0, 8.0);
		}
		else if (border != null)
		{
			border.CornerRadius = new CornerRadius(0.0, 0.0, 8.0, 8.0);
			if (border.Tag is string key2 && _moduleViews.TryGetValue(key2, out (Border, Border, TextBlock, SolidColorBrush, SolidColorBrush) value2))
			{
				value2.Item2.CornerRadius = new CornerRadius(0.0, 0.0, 8.0, 8.0);
			}
			if (border2 != null)
			{
				border2.CornerRadius = new CornerRadius(0.0);
			}
		}
	}

	internal void RootBorder_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.NewSize.Width > 0.0 && e.NewSize.Height > 0.0)
		{
			Rect rect = new Rect(0.0, 0.0, e.NewSize.Width, e.NewSize.Height);
			if (RootBorder.Clip is RectangleGeometry { IsFrozen: false } rectangleGeometry)
			{
				rectangleGeometry.Rect = rect;
			}
			else
			{
				RootBorder.Clip = new RectangleGeometry(rect, 8.0, 8.0);
			}
		}
	}

	public void ApplyAccentColor(Color accentColor)
	{
		Color color = Color.FromArgb(204, accentColor.R, accentColor.G, accentColor.B);
		SolidColorBrush solidColorBrush = new SolidColorBrush(color);
		base.Resources[StringDecryptor.Decode_856()] = solidColorBrush;
		_gradientFill = (Class259.smethod_1410() ? Class259.smethod_1413(accentColor, 204) : null);
		base.Resources[StringDecryptor.Decode_2708()] = _gradientFill ?? solidColorBrush;
		foreach (KeyValuePair<string, (Border, Border, TextBlock, SolidColorBrush, SolidColorBrush)> moduleView in _moduleViews)
		{
			moduleView.Value.Item4.Color = color;
			moduleView.Value.Item2.Background = _gradientFill ?? moduleView.Value.Item4;
		}
		foreach (Action themeUpdater in _themeUpdaters)
		{
			try
			{
				themeUpdater();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2701(), 742, StringDecryptor.Decode_2709());
			}
		}
	}

	public void PlayOpenAnimation(double delayMs = 0.0)
	{
		RootBorder.CacheMode = new BitmapCache
		{
			SnapsToDevicePixels = true
		};
		RootBorder.Opacity = 0.0;
		PanelTranslate.Y = -12.0;
		PanelScale.ScaleX = 0.96;
		PanelScale.ScaleY = 0.96;
		CubicEase ease = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		TimeSpan duration = TimeSpan.FromMilliseconds(200L, 0L);
		TimeSpan begin = TimeSpan.FromMilliseconds(delayMs);
		DoubleAnimation doubleAnimation = Anim(0.0, 1.0);
		doubleAnimation.Completed += delegate
		{
			RootBorder.CacheMode = null;
		};
		RootBorder.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		PanelTranslate.BeginAnimation(TranslateTransform.YProperty, Anim(-12.0, 0.0));
		PanelScale.BeginAnimation(ScaleTransform.ScaleXProperty, Anim(0.96, 1.0));
		PanelScale.BeginAnimation(ScaleTransform.ScaleYProperty, Anim(0.96, 1.0));
		DoubleAnimation Anim(double from, double to)
		{
			return new DoubleAnimation
			{
				From = from,
				To = to,
				Duration = duration,
				BeginTime = begin,
				EasingFunction = ease
			};
		}
	}

	public void SetCollapsed(bool collapsed)
	{
		_isCollapsed = collapsed;
		if (ContentScrollViewer != null)
		{
			ContentScrollViewer.Visibility = (_isCollapsed ? Visibility.Collapsed : Visibility.Visible);
		}
		if (HeaderSeparator != null)
		{
			HeaderSeparator.Visibility = (_isCollapsed ? Visibility.Collapsed : Visibility.Visible);
		}
		if (HeaderBorder != null)
		{
			HeaderBorder.CornerRadius = (_isCollapsed ? new CornerRadius(8.0) : new CornerRadius(8.0, 8.0, 0.0, 0.0));
		}
		if (CollapseArrow != null)
		{
			CollapseArrow.Data = Geometry.Parse(_isCollapsed ? StringDecryptor.Decode_2711() : StringDecryptor.Decode_2710());
		}
		this.CollapsedChanged?.Invoke(_isCollapsed);
		this.PanelBoundsChanged?.Invoke();
	}

	internal void CollapseBtn_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		SetCollapsed(!_isCollapsed);
	}

	internal void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left && base.Parent is Canvas)
		{
			_isDragging = true;
			HeaderBorder.CaptureMouse();
			PanelTranslate.BeginAnimation(TranslateTransform.YProperty, null);
			PanelTranslate.Y = 0.0;
			PanelScale.BeginAnimation(ScaleTransform.ScaleXProperty, null);
			PanelScale.ScaleX = 1.0;
			PanelScale.BeginAnimation(ScaleTransform.ScaleYProperty, null);
			PanelScale.ScaleY = 1.0;
			_dragStartPos = e.GetPosition(this);
		}
	}

	internal void Header_MouseMove(object sender, MouseEventArgs e)
	{
		if (_isDragging && base.Parent is Canvas canvas)
		{
			Point position = e.GetPosition(canvas);
			double value = position.X - _dragStartPos.X;
			double value2 = position.Y - _dragStartPos.Y;
			double num = ((canvas.ActualWidth > 100.0) ? canvas.ActualWidth : ((canvas.Parent is FrameworkElement { ActualWidth: >100.0 } frameworkElement) ? frameworkElement.ActualWidth : 1280.0));
			double num2 = ((canvas.ActualHeight > 100.0) ? canvas.ActualHeight : ((canvas.Parent is FrameworkElement { ActualHeight: >100.0 } frameworkElement2) ? frameworkElement2.ActualHeight : 720.0));
			double num3 = ((HeaderBorder != null && HeaderBorder.ActualHeight > 0.0) ? HeaderBorder.ActualHeight : 42.0);
			double max = Math.Max(0.0, num - base.ActualWidth);
			double max2 = Math.Max(0.0, num2 - num3 - 10.0);
			value = Math.Clamp(value, 0.0, max);
			value2 = Math.Clamp(value2, 0.0, max2);
			if (MinTop != null)
			{
				value2 = Math.Max(value2, MinTop(value, base.ActualWidth));
			}
			Canvas.SetLeft(this, value);
			Canvas.SetTop(this, value2);
			UpdateMaxScrollHeight();
			this.PanelBoundsChanged?.Invoke();
		}
	}

	internal void Header_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (_isDragging)
		{
			_isDragging = false;
			HeaderBorder.ReleaseMouseCapture();
			UpdateMaxScrollHeight();
			this.DragEnded?.Invoke();
			this.PanelBoundsChanged?.Invoke();
		}
	}

	internal void RootBorder_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (ContentScrollViewer != null && ContentScrollViewer.ScrollableHeight > 0.0)
		{
			SmoothScrollHelper controller = SmoothScrollHelper.GetController(ContentScrollViewer);
			if (controller != null)
			{
				controller.HandleMouseWheel(e);
				return;
			}
			double value = ContentScrollViewer.VerticalOffset - (double)e.Delta / 120.0 * 140.0;
			ContentScrollViewer.ScrollToVerticalOffset(Math.Clamp(value, 0.0, ContentScrollViewer.ScrollableHeight));
			e.Handled = true;
		}
	}

	public void UpdateMaxScrollHeight()
	{
		if (ContentScrollViewer == null)
		{
			return;
		}
		if (base.Parent is Canvas canvas)
		{
			double num = ((canvas.ActualHeight > 100.0) ? canvas.ActualHeight : ((canvas.Parent is FrameworkElement { ActualHeight: >100.0 } frameworkElement) ? frameworkElement.ActualHeight : 720.0));
			double num2 = Canvas.GetTop(this);
			if (double.IsNaN(num2) || num2 < 0.0)
			{
				num2 = 30.0;
			}
			double num3 = ((HeaderBorder != null && HeaderBorder.ActualHeight > 0.0) ? HeaderBorder.ActualHeight : 46.0);
			double val = num - num2 - num3 - 20.0;
			ContentScrollViewer.MaxHeight = Math.Max(120.0, val);
		}
		else
		{
			ContentScrollViewer.MaxHeight = 650.0;
		}
	}

	public void ScrollToTop()
	{
		ContentScrollViewer?.ScrollToTop();
	}

	public (int x, int y, int width, int height)? GetScreenRect()
	{
		if (!base.IsVisible || RootBorder == null || RootBorder.ActualWidth <= 0.0 || RootBorder.ActualHeight <= 0.0)
		{
			return null;
		}
		if (PresentationSource.FromVisual(this) == null)
		{
			return null;
		}
		try
		{
			Point point = RootBorder.PointToScreen(new Point(0.0, 0.0));
			Point point2 = RootBorder.PointToScreen(new Point(RootBorder.ActualWidth, RootBorder.ActualHeight));
			int item = (int)Math.Round(point.X);
			int item2 = (int)Math.Round(point.Y);
			int num = (int)Math.Round(point2.X - point.X);
			int num2 = (int)Math.Round(point2.Y - point.Y);
			if (num <= 0 || num2 <= 0)
			{
				return null;
			}
			return (item, item2, num, num2);
		}
		catch
		{
			return null;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri(StringDecryptor.Decode_2712(), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			RootBorder = (Border)target;
			RootBorder.PreviewMouseWheel += RootBorder_PreviewMouseWheel;
			RootBorder.SizeChanged += RootBorder_SizeChanged;
			break;
		case 2:
			PanelScale = (ScaleTransform)target;
			break;
		case 3:
			PanelTranslate = (TranslateTransform)target;
			break;
		case 4:
			HeaderBorder = (Border)target;
			HeaderBorder.MouseLeftButtonDown += Header_MouseLeftButtonDown;
			HeaderBorder.MouseMove += Header_MouseMove;
			HeaderBorder.MouseLeftButtonUp += Header_MouseLeftButtonUp;
			break;
		case 5:
			CategoryIconContainer = (Grid)target;
			break;
		case 6:
			CategoryIcon = (Rectangle)target;
			break;
		case 7:
			CategoryIconBrush = (ImageBrush)target;
			break;
		case 8:
			CategoryTitleText = (TextBlock)target;
			break;
		case 9:
			CollapseBtn = (Border)target;
			CollapseBtn.MouseLeftButtonDown += CollapseBtn_MouseLeftButtonDown;
			break;
		case 10:
			CollapseArrow = (Path)target;
			break;
		case 11:
			HeaderSeparator = (Border)target;
			break;
		case 12:
			ContentScrollViewer = (ScrollViewer)target;
			break;
		case 13:
			ModulesContainer = (StackPanel)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
