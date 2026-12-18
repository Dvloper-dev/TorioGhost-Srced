using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Resources;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using MahApps.Metro.Controls;
using Microsoft.Win32;
using TorioClient.GUI;
using TorioClient.GUI.ClickGui;
using TorioClient.GUI.Cosmetics;
using TorioClient.GUI.Hud;
using TorioClient.GUI.Overlay.Direct2D;
using TorioClient.GUI.Players;
using TorioClient.GUI.Settings;
using Xceed.Wpf.Toolkit;
using ns0;
using ns1;
using ns10;
using ns16;
using ns2;
using ns3;
using ns4;
using ns7;

namespace TorioClient;

public class MainWindow : Window, ICosmeticsHost, IComponentConnector, IStyleConnector
{
	internal sealed class Class35 : Adorner
	{
		internal TextBox textBox;

		internal bool @bool = true;

		internal DispatcherTimer? dispatcherTimer;

		public Class35(TextBox P_0)
			: base(P_0)
		{
			textBox = P_0;
			base.IsHitTestVisible = false;
			dispatcherTimer = new DispatcherTimer(DispatcherPriority.Render)
			{
				Interval = TimeSpan.FromMilliseconds(500L, 0L)
			};
			dispatcherTimer.Tick += delegate
			{
				@bool = !@bool;
				InvalidateVisual();
			};
			dispatcherTimer.Start();
			textBox.IsVisibleChanged += method_106;
			textBox.Unloaded += method_107;
			textBox.SizeChanged += method_108;
			textBox.TextChanged += method_105;
		}

		internal void method_105(object P_0, TextChangedEventArgs P_1)
		{
			InvalidateVisual();
		}

		internal void method_106(object P_0, DependencyPropertyChangedEventArgs P_1)
		{
			if (!textBox.IsVisible)
			{
				InvalidateVisual();
			}
		}

		internal void method_107(object P_0, RoutedEventArgs P_1)
		{
			method_110();
		}

		internal void method_108(object P_0, SizeChangedEventArgs P_1)
		{
			InvalidateVisual();
		}

		public void method_109()
		{
			@bool = true;
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
				dispatcherTimer.Start();
			}
			InvalidateVisual();
		}

		public void method_110()
		{
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
				dispatcherTimer = null;
			}
			textBox.IsVisibleChanged -= method_106;
			textBox.Unloaded -= method_107;
			textBox.SizeChanged -= method_108;
			textBox.TextChanged -= method_105;
		}

		protected override void OnRender(DrawingContext P_0)
		{
			base.OnRender(P_0);
			if (!@bool || !textBox.IsVisible || !textBox.IsLoaded || textBox.ActualHeight < 6.0 || textBox.ActualWidth < 6.0)
			{
				return;
			}
			int length = textBox.Text.Length;
			int num = Math.Clamp(textBox.CaretIndex, 0, length);
			double num2 = 15.0;
			double y = Math.Max(2.0, (textBox.ActualHeight - num2) / 2.0);
			double num3 = textBox.Padding.Left + 2.0;
			Rect rect = ((length > 0) ? textBox.GetRectFromCharacterIndex(0) : Rect.Empty);
			if (!rect.IsEmpty && rect.Left >= 0.0)
			{
				num3 = rect.Left;
				if (rect.Height > 0.0 && rect.Height <= textBox.ActualHeight)
				{
					num2 = rect.Height;
					y = rect.Top;
				}
			}
			double num4 = num3;
			if (num == 0)
			{
				num4 = num3;
			}
			else
			{
				Rect rectFromCharacterIndex = textBox.GetRectFromCharacterIndex(num);
				if (!rectFromCharacterIndex.IsEmpty && rectFromCharacterIndex.Width >= 0.0 && rectFromCharacterIndex.Left >= num3)
				{
					num4 = rectFromCharacterIndex.Left;
					if (rectFromCharacterIndex.Height > 0.0 && rectFromCharacterIndex.Height <= textBox.ActualHeight)
					{
						num2 = rectFromCharacterIndex.Height;
						y = rectFromCharacterIndex.Top;
					}
				}
				else
				{
					try
					{
						FormattedText formattedText = new FormattedText(textBox.Text.Substring(0, num), typeface: new Typeface(textBox.FontFamily, textBox.FontStyle, textBox.FontWeight, textBox.FontStretch), culture: CultureInfo.CurrentCulture, flowDirection: FlowDirection.LeftToRight, emSize: textBox.FontSize, foreground: System.Windows.Media.Brushes.Black, pixelsPerDip: VisualTreeHelper.GetDpi(textBox).PixelsPerDip);
						num4 = num3 + formattedText.WidthIncludingTrailingWhitespace;
						if (formattedText.Height > 0.0 && formattedText.Height <= textBox.ActualHeight)
						{
							num2 = formattedText.Height;
							y = Math.Max(2.0, (textBox.ActualHeight - num2) / 2.0);
						}
					}
					catch
					{
						num4 = num3;
					}
				}
			}
			P_0.PushClip(new RectangleGeometry(new Rect(0.0, 0.0, textBox.ActualWidth, textBox.ActualHeight)));
			System.Windows.Media.Brush brush = ((System.Windows.Media.Brush)textBox.FindResource(StringDecryptor.Decode_856())) ?? System.Windows.Media.Brushes.White;
			P_0.DrawRectangle(brush, null, new Rect(num4, y, 1.8, num2));
			P_0.Pop();
		}

		[CompilerGenerated]
		internal void method_111(object? s, EventArgs P_1)
		{
			@bool = !@bool;
			InvalidateVisual();
		}
	}

	internal enum Enum1
	{
		enum1,
		enum1_0,
		enum1_1,
		enum1_2
	}

	[CompilerGenerated]
	internal static class Class36
	{
		public static Action action;

		public static Action action_0;

		public static CustomPopupPlacementCallback customPopupPlacementCall;

		public static EventHandler eventHandler;

		public static Action action_1;

		public static EventHandler eventHandler_0;

		public static RoutedEventHandler routedEventHandler;
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class37
	{
		public static readonly Class37 class37 = new Class37();

		public static Action action;

		public static Action action_0;

		public static Action action_1;

		public static Predicate<(string Code, string Name)> predicate_1;

		public static Func<ModuleInfo, bool> func_2;

		public static Func<ModuleInfo, int> func_2_0;

		public static Func<ModuleInfo, string> func_2_1;

		public static Func<ModuleInfo, bool> func_2_2;

		public static Func<ModuleInfo, bool> func_2_3;

		public static Func<JsonNode, bool> func_2_4;

		public static Action<double, double> action_2;

		public static Func<Task?> func_1;

		public static RoutedEventHandler routedEventHandler;

		internal void method_112()
		{
			if (GuiOverlayManager.Instance.OverlayModeEnabled && GuiOverlayManager.Instance.OverlayShown)
			{
				GuiOverlayManager.Instance.SyncBlurBackdropPosition();
			}
		}

		internal void method_113()
		{
			try
			{
				Class608.smethod_2853();
				Class626.smethod_2914(Enum24.enum24_0);
			}
			catch (Exception)
			{
			}
		}

		internal void method_114()
		{
			Class89.smethod_107().method_278();
		}

		internal bool method_115((string Code, string Name) l)
		{
			return l.Code == VectorHelper.smethod_4142();
		}

		internal bool method_116(ModuleInfo P_0)
		{
			return Array.IndexOf(array, P_0.Id) < 0;
		}

		internal int method_117(ModuleInfo P_0)
		{
			int num = Array.IndexOf(array, P_0.Id);
			if (num < 0)
			{
				return int.MaxValue;
			}
			return num;
		}

		internal string method_118(ModuleInfo P_0)
		{
			return P_0.Header ?? P_0.Name;
		}

		internal bool method_119(ModuleInfo P_0)
		{
			return P_0.ApplyFirst;
		}

		internal bool method_120(ModuleInfo P_0)
		{
			return !P_0.ApplyFirst;
		}

		internal bool method_121(JsonNode P_0)
		{
			return P_0.GetValue<bool>();
		}

		internal void method_122(double P_0, double P_1)
		{
		}

		internal async Task? method_123()
		{
			await Task.Delay(30000).ConfigureAwait(continueOnCapturedContext: false);
			Class965.smethod_4592();
			try
			{
				Process.GetCurrentProcess().Kill();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 650, StringDecryptor.Decode_3397());
			}
		}

		internal void method_124(object P_0, RoutedEventArgs P_1)
		{
			if (P_0 is Popup popup)
			{
				popup.Opened -= Popup_Opened;
				popup.Opened += Popup_Opened;
				popup.Closed -= Popup_Closed;
				popup.Closed += Popup_Closed;
				popup.Unloaded -= Popup_Unloaded;
				popup.Unloaded += Popup_Unloaded;
				if (popup.IsOpen)
				{
					PopupRepositionManager.RegisterOpenPopup(popup);
					ApplyPopupAffinity(popup);
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class38
	{
		public MainWindow mainWindow;

		public ModuleCard moduleCard;

		internal bool method_125(ModuleInfo P_0)
		{
			return mainWindow.CardFor(P_0) == moduleCard;
		}
	}

	[CompilerGenerated]
	internal sealed class Class39
	{
		public MainWindow mainWindow;

		public ModuleCard moduleCard;

		internal void method_126()
		{
			Class40 @class = new Class40
			{
				class39 = this
			};
			ModuleInfo moduleInfo = ModuleCatalog.Find(mainWindow.GetModuleIdFromCard(moduleCard));
			if ((object)moduleInfo == null)
			{
				return;
			}
			@class.action_1 = moduleInfo.Apply;
			if (@class.action_1 != null)
			{
				if (moduleInfo.ApplyInBackground)
				{
					Task.Run((Action)@class.method_127);
				}
				else
				{
					@class.action_1(mainWindow);
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class40
	{
		public Action<MainWindow> action_1;

		public Class39 class39;

		internal void method_127()
		{
			action_1(class39.mainWindow);
		}
	}

	[CompilerGenerated]
	internal sealed class Class41
	{
		public string @string;

		internal bool method_128(string P_0)
		{
			return string.Equals(P_0, @string, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	internal sealed class Class42
	{
		public string @string;

		public string CardId;

		public string string_1;

		public string string_2;

		public MainWindow mainWindow;

		internal void method_129(object P_0, RoutedEventArgs P_1)
		{
			P_1.Handled = true;
			ServerProfilesPanel.Toggle(@string);
			mainWindow.RefreshConfigProfilesUi();
		}

		internal void method_130(object P_0, RoutedEventArgs P_1)
		{
			P_1.Handled = true;
			mainWindow.PromptResetProfile(CardId);
		}

		internal void method_131(object P_0, RoutedEventArgs P_1)
		{
			P_1.Handled = true;
			mainWindow.ExecuteExportProfile(string_1);
		}

		internal void method_132(object P_0, MouseButtonEventArgs P_1)
		{
			if (!string.Equals(mainWindow.class7.method_10(), string_2, StringComparison.OrdinalIgnoreCase))
			{
				mainWindow.SwitchAndApplyProfile(string_2);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class43
	{
		public string @string;

		public Class42 class42;

		internal void method_133(object P_0, RoutedEventArgs P_1)
		{
			P_1.Handled = true;
			class42.mainWindow.ExecuteDeleteProfile(@string);
		}
	}

	[CompilerGenerated]
	internal sealed class Class44
	{
		public string @string;

		public string CardId;

		public MainWindow mainWindow;

		internal Task method_134()
		{
			return mainWindow.LoadServerProfileAsync(@string, CardId);
		}
	}

	[CompilerGenerated]
	internal sealed class Class45
	{
		public string @string;

		internal bool method_135(string P_0)
		{
			return string.Equals(P_0, @string, StringComparison.OrdinalIgnoreCase);
		}
	}

	[CompilerGenerated]
	internal sealed class Class46
	{
		public Action<MainWindow> action_1;

		public MainWindow mainWindow;

		internal void method_136()
		{
			try
			{
				action_1(mainWindow);
			}
			catch (Exception)
			{
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class47
	{
		public MainWindow mainWindow;

		public Xceed.Wpf.Toolkit.ColorCanvas colorCanvas;

		public ColorSpectrumSlider colorSpectrumSlider;

		internal void method_137()
		{
			mainWindow.nullable_1_0 = null;
			mainWindow.CommitPendingThemeAccent();
		}

		internal void method_138(double P_0, double P_1)
		{
			(double h, double s, double v) tuple = AccentColorPicker.ToHsv(colorCanvas.SelectedColor ?? Colors.White);
			double item = tuple.s;
			double item2 = tuple.v;
			(double s, double v) obj = mainWindow.nullable_1_0 ?? (item, item2);
			double item3 = obj.s;
			double item4 = obj.v;
			item3 = Math.Clamp(item3 + P_0, 0.0, 1.0);
			item4 = Math.Clamp(item4 + P_1, 0.0, 1.0);
			mainWindow.nullable_1_0 = (item3, item4);
			double value = colorSpectrumSlider.Value;
			double item5 = AccentColorPicker.ToHsv(colorSpectrumSlider.SelectedColor).h;
			colorCanvas.SelectedColor = AccentColorPicker.Hsv(item5, item3, item4);
			if (Math.Abs(colorSpectrumSlider.Value - value) > 0.5)
			{
				colorSpectrumSlider.Value = value;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class48
	{
		public Xceed.Wpf.Toolkit.ColorCanvas colorCanvas;

		public MainWindow mainWindow;

		internal void method_139()
		{
			Class49 @class = new Class49
			{
				border = FindChild<Border>(colorCanvas, StringDecryptor.Decode_3860())
			};
			if (@class.border != null)
			{
				mainWindow.ApplyRoundedClip(@class.border, 8.0);
			}
			@class.frameworkElement = FindChild<FrameworkElement>(colorCanvas, StringDecryptor.Decode_3861());
			@class.canvas = FindChild<Canvas>(colorCanvas, StringDecryptor.Decode_3862());
			if (@class.frameworkElement != null && @class.canvas != null)
			{
				@class.frameworkElement.SizeChanged += @class.method_141;
				@class.method_140();
			}
			FrameworkElement frameworkElement = FindChild<FrameworkElement>(colorCanvas, StringDecryptor.Decode_3863());
			if (frameworkElement != null)
			{
				mainWindow.ApplyRoundedClip(frameworkElement, 8.0);
			}
			FrameworkElement frameworkElement2 = FindChild<FrameworkElement>(colorCanvas, StringDecryptor.Decode_3864());
			if (frameworkElement2 != null)
			{
				mainWindow.ApplyRoundedClip(frameworkElement2, 6.0);
			}
			foreach (Ellipse item in FindChildren<Ellipse>(colorCanvas))
			{
				item.Stroke = System.Windows.Media.Brushes.White;
				item.StrokeThickness = 2.0;
				item.Effect = new DropShadowEffect
				{
					BlurRadius = 4.0,
					ShadowDepth = 1.0,
					Opacity = 0.5,
					Color = Colors.Black
				};
			}
			mainWindow.UpdateColorSpectrumArrows();
			mainWindow.HookThemeCanvasGamepad(colorCanvas, @class.canvas);
		}
	}

	[CompilerGenerated]
	internal sealed class Class49
	{
		public FrameworkElement frameworkElement;

		public Canvas canvas;

		public Border border;

		internal void method_140()
		{
			double actualWidth = frameworkElement.ActualWidth;
			double actualHeight = frameworkElement.ActualHeight;
			if (actualWidth > 0.0 && actualHeight > 0.0)
			{
				canvas.Width = actualWidth;
				canvas.Height = actualHeight;
				if (border != null)
				{
					border.Width = actualWidth;
					border.Height = actualHeight;
				}
			}
		}

		internal void method_141(object P_0, SizeChangedEventArgs P_1)
		{
			method_140();
		}
	}

	[CompilerGenerated]
	internal sealed class Class50
	{
		public FrameworkElement frameworkElement;

		public double @double;

		internal void method_142()
		{
			frameworkElement.Clip = new RectangleGeometry(new Rect(0.0, 0.0, frameworkElement.ActualWidth, frameworkElement.ActualHeight), @double, @double);
		}

		internal void method_143(object P_0, SizeChangedEventArgs P_1)
		{
			method_142();
		}
	}

	[CompilerGenerated]
	internal sealed class Class51
	{
		public string @string;

		public string CardId;

		public object @object;

		public MainWindow mainWindow;

		internal void method_144()
		{
			if (!mainWindow.bool_3)
			{
				mainWindow.dropdownClickGui?.UpdateSettingValue(@string, CardId, @object);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class52
	{
		public string @string;

		public string CardId;

		public MainWindow mainWindow;

		internal void method_145()
		{
			if (!mainWindow.bool_3)
			{
				mainWindow.dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_45(), @string, CardId);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class53
	{
		public string @string;

		public bool @bool;

		public MainWindow mainWindow;

		internal void method_146()
		{
			mainWindow.dropdownClickGui?.SyncModuleState(@string, @bool);
		}
	}

	[CompilerGenerated]
	internal sealed class Class54
	{
		public ComboBox comboBox;

		internal void method_147()
		{
			Popup popup = FindPopup(comboBox);
			if (popup != null)
			{
				AdjustComboBoxPopup(comboBox, popup);
				popup.Opened -= Popup_Opened;
				popup.Opened += Popup_Opened;
				ApplyPopupAffinity(popup);
			}
			if (Class283.smethod_1536())
			{
				Class283.smethod_1533(true);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class55
	{
		public Popup popup;

		internal void method_148()
		{
			if (popup.Child != null && PresentationSource.FromVisual(popup.Child) is HwndSource hwndSource && hwndSource.Handle != IntPtr.Zero)
			{
				Class283.smethod_1532(hwndSource.Handle, true);
			}
			else
			{
				Class283.smethod_1533(true);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class56
	{
		public MainWindow mainWindow;

		public TextBox textBox;

		public Action action;

		internal async Task? method_149()
		{
			await Task.Delay(500);
			mainWindow.Dispatcher.Invoke(delegate
			{
				if (textBox != null)
				{
					if (textBox == mainWindow.textBox_0)
					{
						textBox.BorderBrush = (System.Windows.Media.Brush)mainWindow.FindResource(StringDecryptor.Decode_856());
					}
					else
					{
						mainWindow.ResetKeyBoxVisualState(textBox);
					}
				}
			});
		}

		internal void method_150()
		{
			if (textBox != null)
			{
				if (textBox == mainWindow.textBox_0)
				{
					textBox.BorderBrush = (System.Windows.Media.Brush)mainWindow.FindResource(StringDecryptor.Decode_856());
				}
				else
				{
					mainWindow.ResetKeyBoxVisualState(textBox);
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class57
	{
		public MainWindow mainWindow;

		public Storyboard storyboard;

		internal void method_151(object? _, EventArgs P_1)
		{
			if (mainWindow.storyboard == storyboard)
			{
				mainWindow.storyboard = null;
				mainWindow.border_0.CacheMode = null;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class58
	{
		public MainWindow mainWindow;

		public Storyboard storyboard;

		public Action action;

		internal void method_152(object? s, EventArgs P_1)
		{
			if (mainWindow.storyboard == storyboard)
			{
				mainWindow.storyboard = null;
			}
			action?.Invoke();
		}
	}

	[CompilerGenerated]
	internal sealed class Class59
	{
		public bool @bool;

		public bool bool_0;

		public bool bool_1;

		internal void method_153(Task P_0)
		{
			try
			{
				Class238.smethod_1346(@bool, string.Empty, bool_0, bool_1);
			}
			catch (Exception)
			{
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class60
	{
		public bool @bool;

		public MainWindow mainWindow;

		internal void method_154()
		{
			UtilityHelper.smethod_3985(false);
			if (@bool)
			{
				mainWindow.SuppressNextOverlayShowAnimation = true;
				if (mainWindow.dropdownClickGui != null)
				{
					Class61 @class = new Class61();
					@class.dropdownClickGui = mainWindow.dropdownClickGui;
					@class.dropdownClickGui.SuppressNextOpenAnimation = true;
					@class.dispatcherTimer = new DispatcherTimer
					{
						Interval = TimeSpan.FromSeconds(1.5)
					};
					@class.dispatcherTimer.Tick += @class.method_155;
					@class.dispatcherTimer.Start();
				}
				GuiOverlayManager.Instance.SetOverlayShown(shown: true, centerCursor: false);
				mainWindow.SuppressNextOverlayShowAnimation = false;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class61
	{
		public DispatcherTimer dispatcherTimer;

		public DropdownClickGui dropdownClickGui;

		internal void method_155(object? _, EventArgs P_1)
		{
			dispatcherTimer.Stop();
			dropdownClickGui.SuppressNextOpenAnimation = false;
		}
	}

	[CompilerGenerated]
	internal sealed class Class62
	{
		public bool @bool;

		public MainWindow mainWindow;

		internal void method_156()
		{
			ModuleCard moduleCardById = mainWindow.GetModuleCardById(StringDecryptor.Decode_2349());
			if (moduleCardById != null)
			{
				moduleCardById.HasError = @bool;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class63
	{
		public string @string;

		public bool @bool;

		public MainWindow mainWindow;

		internal void method_157()
		{
			mainWindow.SyncCardStateFromModule(@string, @bool);
		}
	}

	[CompilerGenerated]
	internal sealed class Class64
	{
		public bool @bool;

		public MainWindow mainWindow;

		internal void method_158()
		{
			ModuleCard moduleCardById = mainWindow.GetModuleCardById(StringDecryptor.Decode_1007());
			if (moduleCardById != null)
			{
				moduleCardById.IsChecked = @bool;
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class65
	{
		public MainWindow mainWindow;

		public Action<MainWindow> action_1;

		internal void method_159()
		{
			action_1(mainWindow);
		}
	}

	[CompilerGenerated]
	internal sealed class Class66
	{
		public ModuleInfo moduleInfo;

		public MainWindow mainWindow;

		internal void method_160(string P_0)
		{
			if (moduleInfo.OnSetting != null)
			{
				moduleInfo.OnSetting(mainWindow, P_0);
			}
			else
			{
				moduleInfo.Apply?.Invoke(mainWindow);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class67
	{
		public MainWindow mainWindow;

		public Action<string> action_1;

		internal void method_161(ComboBox P_0)
		{
			P_0.DropDownOpened += mainWindow.OnComboBoxDropDownOpened;
		}

		internal void method_162(string P_0)
		{
			Class68 @class = new Class68
			{
				class67 = this,
				@string = P_0
			};
			if (!mainWindow.bool_11)
			{
				if (mainWindow.Dispatcher.CheckAccess())
				{
					action_1(@class.@string);
				}
				else
				{
					mainWindow.Dispatcher.BeginInvoke(new Action(@class.method_163));
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class68
	{
		public string @string;

		public Class67 class67;

		internal void method_163()
		{
			class67.action_1(@string);
		}
	}

	[CompilerGenerated]
	internal sealed class Class69
	{
		public MainWindow mainWindow;

		public Class971 class971;

		public Func<Task> func_1;

		public Action action;

		public Action action_0;

		internal void method_164()
		{
			lock (mainWindow.@object)
			{
				Class955.smethod_4550();
				ClientCore.smethod_155();
			}
		}

		internal void method_165()
		{
			if (!mainWindow.bool_14)
			{
				mainWindow.bool_11 = false;
				Class247.smethod_1375();
				mainWindow.DismissOverlayConfirmModal();
				mainWindow.ResetMainClientAreaAnimation();
				mainWindow.ShowScreenUnlessSwitchingVersion(Enum1.enum1);
				mainWindow.loadingPage.SetStatus(StringDecryptor.Decode_0());
				mainWindow.loadingPage.SetSubStatus(StringDecryptor.Decode_0());
				mainWindow.loadingPage.ShowRetryButton(show: true);
			}
		}

		internal void method_166()
		{
			if (mainWindow.bool_14)
			{
				return;
			}
			switch (class971.method_2376())
			{
			case Enum49.enum49_0:
				mainWindow.loadingPage.SetRetryButtonEnabled(enabled: false);
				break;
			case Enum49.enum49_1:
			case Enum49.enum49_2:
				mainWindow.bool_11 = false;
				mainWindow.ShowScreenUnlessSwitchingVersion(Enum1.enum1);
				mainWindow.loadingPage.SetStatus(StringDecryptor.Decode_0());
				mainWindow.loadingPage.SetSubStatus(StringDecryptor.Decode_0());
				mainWindow.loadingPage.ShowRetryButton(show: true);
				break;
			case Enum49.enum49_3:
				mainWindow.bool_11 = false;
				mainWindow.ShowScreenUnlessSwitchingVersion(Enum1.enum1_0);
				mainWindow.unsupportedVersionPage.SetVersionInfo(class971.method_2378() ?? StringDecryptor.Decode_0());
				break;
			case Enum49.enum49_4:
				mainWindow.bool_11 = true;
				mainWindow.ShowScreen(Enum1.enum1);
				Class247.smethod_1375();
				mainWindow.loadingPage.ShowProgress();
				GuiOverlayManager.Instance.PrepareOverlayScalingAndBounds();
				break;
			case Enum49.enum49_6:
				mainWindow.bool_11 = false;
				mainWindow.loadingPage.SetStatus(StringDecryptor.Decode_3865(), isError: true);
				mainWindow.loadingPage.SetSubStatus(class971.method_2377() ?? StringDecryptor.Decode_3866());
				mainWindow.loadingPage.ShowRetryButton(show: true);
				break;
			case Enum49.enum49_5:
				mainWindow._scanResults = class971.method_2379();
				mainWindow._detectedVersion = class971.method_2378();
				mainWindow.loadingPage.SetProgress(0.88);
				Class928.smethod_4247();
				Class1013.smethod_4696();
				Task.Run(delegate
				{
					try
					{
						try
						{
							mainWindow.class7.method_29();
						}
						catch (Exception)
						{
						}
						try
						{
							WindowManager.sproperty_12.method_2247();
						}
						catch (Exception ex2)
						{
							MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3867(), 145, StringDecryptor.Decode_3868());
						}
						if (mainWindow._scanResults != null && mainWindow._detectedVersion != null)
						{
							lock (mainWindow.@object)
							{
								try
								{
									ClientCore.smethod_154(mainWindow._detectedVersion, mainWindow._scanResults);
									Class396.smethod_1904(mainWindow._scanResults);
									List<nint> list = mainWindow._scanResults.method_863();
									List<byte> list2 = mainWindow._scanResults.method_864();
									if (list.Count > 0)
									{
										ClientCore.smethod_522(list, list2);
									}
									if (!mainWindow._scanResults.method_862(ClassRegistry.class195_20.method_931()) && !ClientCore.smethod_1075())
									{
										DisposableResource.sproperty_14.method_2287(0);
									}
									Class953.sproperty_16.method_2353(Class973.sproperty_17.method_2390(), mainWindow._scanResults, mainWindow._detectedVersion);
									Class902.sproperty_13.method_2265(mainWindow._scanResults);
								}
								catch (Exception)
								{
								}
							}
							try
							{
								Task.Run((Action)Class37.class37.method_114);
							}
							catch (Exception)
							{
							}
						}
						mainWindow.loadingPage.SetProgress(0.92);
						mainWindow.Dispatcher.Invoke(() => mainWindow.ReinitializeOnReconnectAsync());
					}
					catch (Exception)
					{
						mainWindow.Dispatcher.Invoke(delegate
						{
							mainWindow.bool_11 = false;
							mainWindow.ShowScreen(Enum1.enum1_2);
						});
					}
				});
				break;
			}
		}

		internal void method_167()
		{
			try
			{
				try
				{
					mainWindow.class7.method_29();
				}
				catch (Exception)
				{
				}
				try
				{
					WindowManager.sproperty_12.method_2247();
				}
				catch (Exception ex2)
				{
					MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3867(), 145, StringDecryptor.Decode_3868());
				}
				if (mainWindow._scanResults != null && mainWindow._detectedVersion != null)
				{
					lock (mainWindow.@object)
					{
						try
						{
							ClientCore.smethod_154(mainWindow._detectedVersion, mainWindow._scanResults);
							Class396.smethod_1904(mainWindow._scanResults);
							List<nint> list = mainWindow._scanResults.method_863();
							List<byte> list2 = mainWindow._scanResults.method_864();
							if (list.Count > 0)
							{
								ClientCore.smethod_522(list, list2);
							}
							if (!mainWindow._scanResults.method_862(ClassRegistry.class195_20.method_931()) && !ClientCore.smethod_1075())
							{
								DisposableResource.sproperty_14.method_2287(0);
							}
							Class953.sproperty_16.method_2353(Class973.sproperty_17.method_2390(), mainWindow._scanResults, mainWindow._detectedVersion);
							Class902.sproperty_13.method_2265(mainWindow._scanResults);
						}
						catch (Exception)
						{
						}
					}
					try
					{
						Task.Run((Action)Class37.class37.method_114);
					}
					catch (Exception)
					{
					}
				}
				mainWindow.loadingPage.SetProgress(0.92);
				mainWindow.Dispatcher.Invoke(() => mainWindow.ReinitializeOnReconnectAsync());
			}
			catch (Exception)
			{
				mainWindow.Dispatcher.Invoke(delegate
				{
					mainWindow.bool_11 = false;
					mainWindow.ShowScreen(Enum1.enum1_2);
				});
			}
		}

		internal Task method_168()
		{
			return mainWindow.ReinitializeOnReconnectAsync();
		}

		internal void method_169()
		{
			mainWindow.bool_11 = false;
			mainWindow.ShowScreen(Enum1.enum1_2);
		}
	}

	[CompilerGenerated]
	internal sealed class Class70
	{
		public Stopwatch stopwatch;

		public MainWindow mainWindow;

		internal void method_170(string P_0)
		{
			stopwatch.Restart();
		}

		internal void method_171()
		{
			try
			{
				Class247.smethod_1373(mainWindow._detectedVersion ?? string.Empty);
				mainWindow.bool_15 = true;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3867(), 312, StringDecryptor.Decode_3869());
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class71
	{
		public string @string;

		public MainWindow mainWindow;

		internal void method_172()
		{
			if (!UtilityHelper.smethod_3984())
			{
				ModuleInfo? moduleInfo = ModuleCatalog.Find(@string);
				if ((object)moduleInfo == null || !moduleInfo.KeyNotInMenu || !ThreadWorker.sproperty_11.method_2210())
				{
					mainWindow.ToggleModuleById(@string);
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class72
	{
		public MainWindow mainWindow;

		public string @string;

		internal void method_173()
		{
			mainWindow.ToggleModuleById(@string);
		}
	}

	[CompilerGenerated]
	internal sealed class Class73
	{
		public MainWindow mainWindow;

		public TextBox textBox;

		public bool @bool;

		public string @string;

		internal void method_174(object P_0, MouseButtonEventArgs P_1)
		{
			if ((mainWindow.textBox_0 == textBox) & @bool)
			{
				mainWindow.SetKeybindValue(textBox, @string, StringDecryptor.Decode_965());
				P_1.Handled = true;
			}
			else if (mainWindow.textBox_0 == textBox && !@bool)
			{
				P_1.Handled = true;
			}
			else
			{
				mainWindow.StartListening(textBox, @bool);
				P_1.Handled = true;
			}
		}

		internal void method_175(object P_0, MouseButtonEventArgs P_1)
		{
			if ((mainWindow.textBox_0 == textBox) & @bool)
			{
				mainWindow.SetKeybindValue(textBox, @string, StringDecryptor.Decode_966());
				P_1.Handled = true;
			}
		}

		internal void method_176(object P_0, MouseButtonEventArgs P_1)
		{
			bool flag = mainWindow.bool_12 || @string == StringDecryptor.Decode_290() || @string == StringDecryptor.Decode_222();
			if (mainWindow.textBox_0 == textBox && flag)
			{
				string text = P_1.ChangedButton switch
				{
					MouseButton.Middle => StringDecryptor.Decode_967(), 
					MouseButton.XButton1 => StringDecryptor.Decode_2919(), 
					MouseButton.XButton2 => StringDecryptor.Decode_2920(), 
					_ => null, 
				};
				if (text != null)
				{
					mainWindow.SetKeybindValue(textBox, @string, text);
					P_1.Handled = true;
				}
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class74
	{
		public MainWindow mainWindow;

		public TextBox textBox;

		public string @string;

		internal void method_177()
		{
			if (mainWindow.textBox_0 == textBox)
			{
				KeybindListeningState.MarkEscapeConsumed();
				mainWindow.SetKeybindValue(textBox, @string, StringDecryptor.Decode_55());
			}
		}
	}

	[CompilerGenerated]
	internal sealed class Class75
	{
		public TextBox textBox;

		public MainWindow mainWindow;

		internal void method_178(object P_0, KeyEventArgs P_1)
		{
			if ((ClientSettings.Instance.ExternalOverlayGui && !Class973.sproperty_17.method_2388()) || (Keyboard.Modifiers & ModifierKeys.Control) != ModifierKeys.Control)
			{
				return;
			}
			if (P_1.Key == Key.V)
			{
				try
				{
					if (Clipboard.ContainsText())
					{
						string text = Clipboard.GetText();
						if (!string.IsNullOrEmpty(text))
						{
							InsertTextAtCaret(textBox, text);
							mainWindow.class35?.method_109();
						}
					}
				}
				catch (Exception)
				{
				}
				P_1.Handled = true;
			}
			else if (P_1.Key == Key.C)
			{
				try
				{
					string text2 = ((textBox.SelectionLength > 0) ? textBox.SelectedText : textBox.Text);
					if (!string.IsNullOrEmpty(text2))
					{
						Clipboard.SetText(text2);
					}
				}
				catch (Exception)
				{
				}
				P_1.Handled = true;
			}
			else if (P_1.Key == Key.X)
			{
				try
				{
					string text3 = ((textBox.SelectionLength > 0) ? textBox.SelectedText : textBox.Text);
					if (!string.IsNullOrEmpty(text3))
					{
						Clipboard.SetText(text3);
						if (textBox.SelectionLength > 0)
						{
							int selectionStart = textBox.SelectionStart;
							textBox.Text = textBox.Text.Remove(selectionStart, textBox.SelectionLength);
							textBox.SelectionLength = 0;
							textBox.CaretIndex = selectionStart;
						}
						else
						{
							textBox.Text = string.Empty;
							textBox.CaretIndex = 0;
						}
						mainWindow.class35?.method_109();
					}
				}
				catch (Exception)
				{
				}
				P_1.Handled = true;
			}
			else if (P_1.Key == Key.A)
			{
				textBox.SelectAll();
				P_1.Handled = true;
			}
		}

		internal async void method_179(object P_0, MouseButtonEventArgs P_1)
		{
			if (!ClientSettings.Instance.ExternalOverlayGui)
			{
				return;
			}
			System.Windows.Point position = P_1.GetPosition(textBox);
			int insertionIndexFromPoint = GetInsertionIndexFromPoint(textBox, position);
			textBox.CaretIndex = insertionIndexFromPoint;
			textBox.SelectionLength = 0;
			if (mainWindow.bool_5 && mainWindow.textBox == textBox)
			{
				mainWindow.class35?.method_109();
				P_1.Handled = true;
				return;
			}
			mainWindow.StopTextListening();
			mainWindow.bool_5 = true;
			mainWindow.textBox = textBox;
			mainWindow.brush = textBox.CaretBrush;
			textBox.CaretBrush = System.Windows.Media.Brushes.Transparent;
			textBox.Focus();
			textBox.BorderBrush = (System.Windows.Media.Brush)mainWindow.FindResource(StringDecryptor.Decode_856());
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(textBox);
			if (adornerLayer != null)
			{
				mainWindow.class35 = new Class35(textBox);
				adornerLayer.Add(mainWindow.class35);
			}
			mainWindow.class35?.method_109();
			P_1.Handled = true;
			await Task.Delay(100);
			string text = null;
			DateTime dateTime = DateTime.MinValue;
			while (mainWindow.bool_5 && mainWindow.textBox == textBox)
			{
				if (!Class973.sproperty_17.method_2388() || !textBox.IsVisible || !textBox.IsLoaded)
				{
					mainWindow.StopTextListening();
					break;
				}
				string text2 = UtilityHelper.smethod_4001();
				if (text2 != null)
				{
					bool flag = false;
					if (text2 != text)
					{
						text = text2;
						dateTime = DateTime.Now.AddMilliseconds(350.0);
						flag = true;
					}
					else if (DateTime.Now >= dateTime)
					{
						dateTime = DateTime.Now.AddMilliseconds(35.0);
						flag = true;
					}
					if (flag)
					{
						if (text2 == StringDecryptor.Decode_2843() && textBox == mainWindow.textBox_1)
						{
							mainWindow.StopTextListening();
							Keyboard.ClearFocus();
							break;
						}
						if (text2 == StringDecryptor.Decode_2843() || text2 == StringDecryptor.Decode_2844())
						{
							if (text2 == StringDecryptor.Decode_2844() && textBox == mainWindow.textBox_8)
							{
								mainWindow.ExecuteCreateProfile();
							}
							mainWindow.StopTextListening();
							break;
						}
						bool flag2 = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
						bool flag3 = Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl);
						if (flag3 && text2 == StringDecryptor.Decode_554())
						{
							try
							{
								if (Clipboard.ContainsText())
								{
									string text3 = Clipboard.GetText();
									if (!string.IsNullOrEmpty(text3))
									{
										InsertTextAtCaret(textBox, text3);
										mainWindow.class35?.method_109();
									}
								}
							}
							catch (Exception)
							{
							}
						}
						else if (flag3 && text2 == StringDecryptor.Decode_1070())
						{
							textBox.SelectAll();
						}
						else if (flag3 && text2 == StringDecryptor.Decode_2030())
						{
							try
							{
								string text4 = ((textBox.SelectionLength > 0) ? textBox.SelectedText : textBox.Text);
								if (!string.IsNullOrEmpty(text4))
								{
									Clipboard.SetText(text4);
								}
							}
							catch (Exception ex2)
							{
								MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3920(), 813, StringDecryptor.Decode_3921());
							}
						}
						else if (flag3 && text2 == StringDecryptor.Decode_503())
						{
							try
							{
								string text5 = ((textBox.SelectionLength > 0) ? textBox.SelectedText : textBox.Text);
								if (!string.IsNullOrEmpty(text5))
								{
									Clipboard.SetText(text5);
									if (textBox.SelectionLength > 0)
									{
										int selectionStart = textBox.SelectionStart;
										textBox.SelectedText = string.Empty;
										textBox.CaretIndex = selectionStart;
									}
									else
									{
										textBox.Text = string.Empty;
										textBox.CaretIndex = 0;
									}
									mainWindow.class35?.method_109();
								}
							}
							catch (Exception ex3)
							{
								MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3920(), 837, StringDecryptor.Decode_3921());
							}
						}
						else if (text2 == StringDecryptor.Decode_2845())
						{
							if (textBox.SelectionLength > 0)
							{
								int selectionStart2 = textBox.SelectionStart;
								textBox.SelectedText = string.Empty;
								textBox.CaretIndex = selectionStart2;
							}
							else if (textBox.CaretIndex > 0 && textBox.Text.Length > 0)
							{
								int caretIndex = textBox.CaretIndex;
								textBox.Select(caretIndex - 1, 1);
								textBox.SelectedText = string.Empty;
								textBox.CaretIndex = caretIndex - 1;
							}
							mainWindow.class35?.method_109();
						}
						else if (text2 == StringDecryptor.Decode_2776())
						{
							if (textBox.SelectionLength > 0)
							{
								int selectionStart3 = textBox.SelectionStart;
								textBox.SelectedText = string.Empty;
								textBox.CaretIndex = selectionStart3;
							}
							else if (textBox.CaretIndex < textBox.Text.Length)
							{
								int caretIndex2 = textBox.CaretIndex;
								textBox.Select(caretIndex2, 1);
								textBox.SelectedText = string.Empty;
								textBox.CaretIndex = caretIndex2;
							}
							mainWindow.class35?.method_109();
						}
						else if (text2 == StringDecryptor.Decode_259())
						{
							if (textBox.CaretIndex > 0)
							{
								textBox.CaretIndex--;
								textBox.SelectionLength = 0;
							}
							mainWindow.class35?.method_109();
						}
						else if (text2 == StringDecryptor.Decode_260())
						{
							if (textBox.CaretIndex < textBox.Text.Length)
							{
								textBox.CaretIndex++;
								textBox.SelectionLength = 0;
							}
							mainWindow.class35?.method_109();
						}
						else if (text2 == StringDecryptor.Decode_2847())
						{
							textBox.CaretIndex = 0;
							textBox.SelectionLength = 0;
							mainWindow.class35?.method_109();
						}
						else if (text2 == StringDecryptor.Decode_2848())
						{
							textBox.CaretIndex = textBox.Text.Length;
							textBox.SelectionLength = 0;
							mainWindow.class35?.method_109();
						}
						else if (text2 == StringDecryptor.Decode_1132())
						{
							InsertTextAtCaret(textBox, StringDecryptor.Decode_73());
							mainWindow.class35?.method_109();
						}
						else if (text2 == StringDecryptor.Decode_449() || text2 == StringDecryptor.Decode_2928())
						{
							string textToInsert = (flag2 ? StringDecryptor.Decode_74() : StringDecryptor.Decode_449());
							InsertTextAtCaret(textBox, textToInsert);
							mainWindow.class35?.method_109();
						}
						else if (text2.Length == 1 || (text2.StartsWith(StringDecryptor.Decode_3922()) && text2.Length == 7))
						{
							string text6 = ((text2.Length == 1) ? text2 : text2.Substring(6));
							if (flag2)
							{
								text6 = text6.ToUpper();
							}
							InsertTextAtCaret(textBox, text6);
							mainWindow.class35?.method_109();
						}
					}
				}
				else
				{
					text = null;
				}
				await Task.Delay(10);
			}
		}

		internal void method_180(object P_0, RoutedEventArgs P_1)
		{
			if (mainWindow.textBox == textBox)
			{
				mainWindow.StopTextListening();
			}
		}
	}

	internal bool @bool;

	internal bool bool_0;

	internal bool bool_1;

	internal bool bool_2;

	internal bool bool_3;

	internal CosmeticsView? cosmeticsView;

	internal const double @double = 0.85;

	internal const int @int = 350;

	internal bool bool_4;

	internal int int_0;

	internal bool bool_5;

	internal TextBox? textBox;

	internal Class35? class35;

	internal System.Windows.Media.Brush? brush;

	internal bool bool_6;

	internal Dictionary<string, ModuleCard> dictionary_2 = new Dictionary<string, ModuleCard>(StringComparer.OrdinalIgnoreCase);

	internal Dictionary<string, TextBox> dictionary_2_0 = new Dictionary<string, TextBox>(StringComparer.OrdinalIgnoreCase);

	internal static readonly string[] array = new string[2]
	{
		StringDecryptor.Decode_2333(),
		StringDecryptor.Decode_2337()
	};

	internal bool bool_7;

	internal List<string> list_1 = new List<string>();

	internal string? @string;

	internal HudField? hudField;

	internal (bool glass, bool overlay)? nullable_1;

	internal bool bool_8;

	internal string? CardId;

	internal (double s, double v)? nullable_1_0;

	internal static nint nint = IntPtr.Zero;

	internal static nint nint_0 = IntPtr.Zero;

	internal static readonly ManualResetEventSlim manualResetEventSlim = new ManualResetEventSlim(initialState: false);

	internal const int int_1 = 30000;

	internal bool bool_9;

	internal Action? action;

	internal RadioButton? radioButton;

	internal Storyboard? storyboard;

	[CompilerGenerated]
	internal bool bool_10;

	internal static Task task = Task.CompletedTask;

	public static readonly Version version = Assembly.GetExecutingAssembly().GetName().Version ?? new Version(2, 0, 0);

	internal Class7 class7 = new Class7(StringDecryptor.Decode_7());

	internal bool bool_11 = true;

	internal TextBox? textBox_0;

	internal bool bool_12;

	internal string? string_1;

	internal bool bool_13;

	internal Slider? slider;

	internal bool bool_14;

	internal object @object = new object();

	internal bool bool_15;

	internal Enum1 enum1;

	internal bool bool_16;

	internal Grid grid;

	internal ScaleTransform scaleTransform;

	internal LoadingPage loadingPage;

	internal UnsupportedVersionPage unsupportedVersionPage;

	internal VersionSwitchPage versionSwitchPage;

	internal Grid grid_0;

	internal ScaleTransform scaleTransform_0;

	internal DropdownClickGui dropdownClickGui;

	internal Border border;

	internal Border border_0;

	internal ScaleTransform scaleTransform_1;

	internal Border border_1;

	internal System.Windows.Controls.Image image;

	internal DropShadowEffect dropShadowEffect;

	internal Border border_2;

	internal TextBox textBox_1;

	internal TextBlock textBlock;

	internal Button button;

	internal Button button_0;

	internal Button button_1;

	internal Button button_2;

	internal Button button_3;

	internal Button button_4;

	internal ContentControl contentControl;

	internal Grid grid_1;

	internal Border border_3;

	internal TranslateTransform translateTransform;

	internal RadioButton radioButton_0;

	internal RadioButton radioButton_1;

	internal RadioButton radioButton_2;

	internal RadioButton radioButton_3;

	internal RadioButton radioButton_4;

	internal RadioButton radioButton_5;

	internal RadioButton radioButton_6;

	internal System.Windows.Controls.Image image_0;

	internal System.Windows.Shapes.Rectangle rectangle;

	internal System.Windows.Controls.Image image_1;

	internal ScrollViewer scrollViewer;

	internal StackPanel stackPanel;

	internal StackPanel stackPanel_0;

	internal ModuleCard moduleCard;

	internal TextBox textBox_2;

	internal StackPanel stackPanel_1;

	internal StackPanel stackPanel_2;

	internal ModuleCard moduleCard_0;

	internal TextBox textBox_3;

	internal ModuleCard moduleCard_1;

	internal TextBox textBox_4;

	internal TextBox textBox_5;

	internal StackPanel stackPanel_3;

	internal StackPanel stackPanel_4;

	internal ModuleCard moduleCard_2;

	internal Xceed.Wpf.Toolkit.ColorCanvas colorCanvas;

	internal CheckBox checkBox;

	internal CheckBox checkBox_0;

	internal CheckBox checkBox_1;

	internal TextBox textBox_6;

	internal CheckBox checkBox_2;

	internal ComboBox comboBox;

	internal TextBox textBox_7;

	internal Button button_5;

	internal ModuleCard moduleCard_3;

	internal ComboBox comboBox_0;

	internal StackPanel stackPanel_5;

	internal StackPanel stackPanel_6;

	internal TextBlock textBlock_0;

	internal Slider slider_0;

	internal ComboBox comboBox_1;

	internal CheckBox checkBox_3;

	internal ComboBox comboBox_2;

	internal ModuleCard moduleCard_4;

	internal ComboBox comboBox_3;

	internal Grid grid_2;

	internal ContentControl contentControl_0;

	internal DockPanel dockPanel;

	internal ContentControl contentControl_1;

	internal ContentControl contentControl_2;

	internal ContentControl contentControl_3;

	internal Grid grid_3;

	internal TextBox textBox_8;

	internal Button button_6;

	internal StackPanel stackPanel_7;

	internal Button button_7;

	internal Button button_8;

	internal Button button_9;

	internal Grid grid_4;

	internal ScaleTransform scaleTransform_2;

	internal TextBlock textBlock_1;

	internal TextBlock textBlock_2;

	internal Button button_10;

	internal Button button_11;

	internal Grid grid_5;

	internal TextBlock textBlock_3;

	internal TextBlock textBlock_4;

	internal Button button_12;

	internal Button button_13;

	internal bool bool_17;

	public bool IsOverlayDropdownMode => bool_2;

	Class7 ICosmeticsHost.Config => class7;

	FrameworkElement ICosmeticsHost.StyleSource => this;

	internal (TextBox? Box, string KeyName, bool Mouse)[] ExtraKeyBoxes => new(TextBox, string, bool)[3]
	{
		(textBox_4, StringDecryptor.Decode_1186(), true),
		(textBox_5, StringDecryptor.Decode_1187(), true),
		(textBox_6, StringDecryptor.Decode_2053(), false)
	};

	public bool IsGlassModeEnabled => ClientSettings.Instance.GlassMode;

	public bool ShouldHideTaskbar
	{
		get
		{
			if (!App.IsDisguised && !Class283.smethod_1536())
			{
				if (!App.IsDisguised && enum1 == Enum1.enum1_2)
				{
					return GuiOverlayManager.Instance.OverlayModeEnabled;
				}
				return false;
			}
			return true;
		}
	}

	public bool SuppressNextOverlayShowAnimation
	{
		[CompilerGenerated]
		get
		{
			return bool_10;
		}
		[CompilerGenerated]
		set
		{
			bool_10 = value;
		}
	}

	internal ResourceRegistry? _scanResults
	{
		get
		{
			return NotificationState.smethod_4605();
		}
		set
		{
			NotificationState.smethod_4606(value);
		}
	}

	internal string? _detectedVersion
	{
		get
		{
			return NotificationState.smethod_4607();
		}
		set
		{
			NotificationState.smethod_4608(value);
		}
	}

	public void ApplyGuiModeFromConfig(bool forceApply = false)
	{
		if (@bool)
		{
			return;
		}
		@bool = true;
		try
		{
			bool externalOverlayGui = ClientSettings.Instance.ExternalOverlayGui;
			double overlayScale = ClientSettings.Instance.OverlayScale;
			string text = class7.method_30(StringDecryptor.Decode_2053(), StringDecryptor.Decode_55());
			GuiOverlayManager.OverlayBackground overlayBackground = GuiOverlayManager.ReadBackground();
			bool overlayDropdownClickGui = ClientSettings.Instance.OverlayDropdownClickGui;
			if (moduleCard_3 != null)
			{
				moduleCard_3.IsChecked = externalOverlayGui;
			}
			if (comboBox_0 != null)
			{
				comboBox_0.SelectedIndex = (externalOverlayGui ? 1 : 0);
			}
			if (stackPanel_5 != null)
			{
				stackPanel_5.Visibility = ((!externalOverlayGui) ? Visibility.Collapsed : Visibility.Visible);
			}
			if (stackPanel_6 != null)
			{
				stackPanel_6.Visibility = ((!externalOverlayGui) ? Visibility.Collapsed : Visibility.Visible);
			}
			moduleCard_3?.UpdateSettingsState();
			SyncVisualsTarget();
			if (textBox_6 != null)
			{
				textBox_6.Text = FormatKeybind(text);
			}
			if (slider_0 != null)
			{
				slider_0.Value = overlayScale * 100.0;
			}
			if (textBlock_0 != null)
			{
				TextBlock obj = textBlock_0;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted(Math.Round(overlayScale * 100.0), StringDecryptor.Decode_4());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
				obj.Text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			bool overlayBlockGameInput = ClientSettings.Instance.OverlayBlockGameInput;
			if (comboBox_1 != null)
			{
				comboBox_1.SelectedIndex = (int)overlayBackground;
			}
			if (checkBox_3 != null)
			{
				checkBox_3.IsChecked = overlayBlockGameInput;
			}
			SyncClickGuiModule(StringDecryptor.Decode_2337(), externalOverlayGui);
			bool_2 = overlayDropdownClickGui;
			bool overlayModeEnabled = GuiOverlayManager.Instance.OverlayModeEnabled;
			bool flag = externalOverlayGui != overlayModeEnabled;
			GuiOverlayManager.Instance.SyncConfigSettings(flag ? overlayModeEnabled : externalOverlayGui, overlayScale, text, overlayBackground, overlayDropdownClickGui, overlayBlockGameInput);
			if (flag)
			{
				base.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, (Action)delegate
				{
					bool externalOverlayGui2 = ClientSettings.Instance.ExternalOverlayGui;
					if (externalOverlayGui2 != GuiOverlayManager.Instance.OverlayModeEnabled)
					{
						SwitchGuiMode(externalOverlayGui2);
					}
				});
			}
			else if (externalOverlayGui)
			{
				ApplyOverlayGuiVisibility();
			}
			else
			{
				ResetGuiToModernWindow();
			}
			UpdateOverlayHeaderButtons();
			ApplyStreamProtect();
			UpdateTaskbarVisibility();
		}
		finally
		{
			@bool = false;
		}
	}

	internal void OverlayGuiToggle_Changed(object sender, RoutedEventArgs e)
	{
		if (!bool_11 && !@bool)
		{
			SwitchGuiMode(moduleCard_3.IsChecked == true);
		}
	}

	internal void SwitchGuiMode(bool enabled)
	{
		if (enabled)
		{
			CloseHudField();
		}
		ClientSettings.Instance.method_2569(StringDecryptor.Decode_2732(), enabled);
		SyncClickGuiModule(StringDecryptor.Decode_2337(), enabled);
		if (comboBox_0 != null && comboBox_0.SelectedIndex != (enabled ? 1 : 0))
		{
			comboBox_0.SelectedIndex = (enabled ? 1 : 0);
		}
		if (stackPanel_5 != null)
		{
			stackPanel_5.Visibility = ((!enabled) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (stackPanel_6 != null)
		{
			stackPanel_6.Visibility = ((!enabled) ? Visibility.Collapsed : Visibility.Visible);
		}
		moduleCard_3?.UpdateSettingsState();
		if (!enabled)
		{
			ResetGuiToModernWindow();
		}
		GuiOverlayManager.Instance.SetOverlayModeEnabled(enabled);
		UpdateOverlayHeaderButtons();
		ApplyStreamProtect();
		UpdateTaskbarVisibility();
		if (enabled)
		{
			string text = FormatKeybind(class7.method_30(StringDecryptor.Decode_2053(), StringDecryptor.Decode_55()) ?? StringDecryptor.Decode_2058());
			NotificationManager.ShowNotification(StringDecryptor.Decode_3355() + text + StringDecryptor.Decode_3356(), 4.0, bypassChecks: true, force: true);
		}
	}

	internal void DisplayModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!bool_11 && !@bool && comboBox_0 != null && moduleCard_3 != null)
		{
			bool flag = comboBox_0.SelectedIndex == 1;
			if (moduleCard_3.IsChecked != flag)
			{
				moduleCard_3.IsChecked = default!;
			}
		}
	}

	internal void OverlayBackgroundCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!bool_11 && !@bool && comboBox_1 != null && comboBox_1.SelectedIndex >= 0)
		{
			GuiOverlayManager.OverlayBackground selectedIndex = (GuiOverlayManager.OverlayBackground)comboBox_1.SelectedIndex;
			ClientSettings.Instance.method_2569(StringDecryptor.Decode_2750(), selectedIndex.ToString());
			dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2750(), selectedIndex.ToString());
			GuiOverlayManager.Instance.SetBackground(selectedIndex);
		}
	}

	internal void VisualsTargetCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!bool_11 && !@bool && comboBox_2 != null)
		{
			bool flag = comboBox_2.SelectedIndex == 1;
			if (flag != ClientSettings.Instance.OverlayInGame)
			{
				ClientSettings.Instance.method_2569(StringDecryptor.Decode_2746(), flag);
				dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2746(), flag);
				SyncVisualsTarget();
			}
		}
	}

	internal void SyncVisualsTarget()
	{
		if (comboBox_2 != null)
		{
			comboBox_2.SelectedIndex = (ClientSettings.Instance.OverlayInGame ? 1 : 0);
		}
		InGameOverlay.Sync();
	}

	internal void OverlayBlockMovementCheck_Changed(object sender, RoutedEventArgs e)
	{
		if (!bool_11 && !@bool && checkBox_3 != null)
		{
			bool valueOrDefault = checkBox_3.IsChecked == true;
			ClientSettings.Instance.method_2569(StringDecryptor.Decode_2752(), valueOrDefault);
			dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2752(), valueOrDefault);
			GuiOverlayManager.Instance.SetBlockGameInput(valueOrDefault);
		}
	}

	internal void OverlayScaleSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (!bool_11 && !@bool && textBlock_0 != null)
		{
			TextBlock obj = textBlock_0;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendFormatted(Math.Round(e.NewValue), StringDecryptor.Decode_4());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
			obj.Text = defaultInterpolatedStringHandler.ToStringAndClear();
			if (!bool_0)
			{
				CommitOverlayScale(e.NewValue);
			}
		}
	}

	internal void OverlayScaleSlider_DragStarted(object sender, DragStartedEventArgs e)
	{
		bool_0 = true;
	}

	internal void OverlayScaleSlider_DragCompleted(object sender, DragCompletedEventArgs e)
	{
		bool_0 = false;
		if (slider_0 != null && !bool_11 && !@bool)
		{
			CommitOverlayScale(slider_0.Value);
		}
	}

	internal void HookOverlayScaleSlider()
	{
		if (bool_1 || slider_0 == null)
		{
			return;
		}
		bool_1 = true;
		slider_0.PreviewMouseLeftButtonDown += delegate
		{
			bool_0 = true;
		};
		slider_0.PreviewMouseLeftButtonUp += delegate
		{
			Release();
		};
		slider_0.LostMouseCapture += delegate
		{
			if (Mouse.LeftButton != MouseButtonState.Pressed)
			{
				Release();
			}
		};
		slider_0.MouseLeave += delegate
		{
			if (Mouse.LeftButton != MouseButtonState.Pressed)
			{
				Release();
			}
		};
		void Release()
		{
			if (bool_0)
			{
				bool_0 = false;
				if (!bool_11 && !@bool)
				{
					CommitOverlayScale(slider_0.Value);
				}
			}
		}
	}

	internal void CommitOverlayScale(double percent)
	{
		double num = Math.Round(percent) / 100.0;
		if (!(Math.Abs(num - ClientSettings.Instance.OverlayScale) < 0.0001))
		{
			ClientSettings.Instance.method_2569(StringDecryptor.Decode_2748(), num);
			dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2748(), num);
			GuiOverlayManager.Instance.SetScale(num);
		}
	}

	public void InitializeClickGui()
	{
		if (dropdownClickGui != null)
		{
			dropdownClickGui.InitializeModules(class7);
			string accent = ClientSettings.Instance.Accent;
			dropdownClickGui.ApplyTheme(accent);
			dropdownClickGui.ModuleStateToggled += OnClickGuiModuleToggled;
			dropdownClickGui.ModuleSettingChanged += OnClickGuiModuleSettingChanged;
			dropdownClickGui.ModuleKeybindChanged += OnClickGuiModuleKeybindChanged;
			dropdownClickGui.ModuleResetRequested += OnClickGuiModuleResetRequested;
			dropdownClickGui.SwitchToModernRequested += OnClickGuiSwitchToModernRequested;
			dropdownClickGui.EditHudRequested += OpenHudEditor;
			dropdownClickGui.ProfileSwitched += delegate(string profileName)
			{
				SwitchAndApplyProfile(profileName);
			};
			dropdownClickGui.PanelBoundsChanged += delegate
			{
				if (GuiOverlayManager.Instance.OverlayModeEnabled && GuiOverlayManager.Instance.OverlayShown)
				{
					GuiOverlayManager.Instance.SyncBlurBackdropPosition();
				}
			};
			dropdownClickGui.PowerButtonClicked += ShowExitConfirm;
			dropdownClickGui.SelfDestructRequested += ShowSelfDestructConfirm;
			dropdownClickGui.ProfileActionRequested += OnClickGuiProfileAction;
		}
		bool_2 = ClientSettings.Instance.OverlayDropdownClickGui;
		class7.method_38(delegate(string sec, string key, object val)
		{
			Class51 CS_0024_003C_003E8__locals20 = new Class51();
			CS_0024_003C_003E8__locals20.mainWindow = this;
			CS_0024_003C_003E8__locals20.@string = sec;
			CS_0024_003C_003E8__locals20.CardId = key;
			CS_0024_003C_003E8__locals20.@object = val;
			if (!bool_3)
			{
				if (base.Dispatcher.CheckAccess())
				{
					CS_0024_003C_003E8__locals20.method_144();
				}
				else
				{
					base.Dispatcher.BeginInvoke((Action)delegate
					{
						if (!CS_0024_003C_003E8__locals20.mainWindow.bool_3)
						{
							CS_0024_003C_003E8__locals20.mainWindow.dropdownClickGui?.UpdateSettingValue(CS_0024_003C_003E8__locals20.@string, CS_0024_003C_003E8__locals20.CardId, CS_0024_003C_003E8__locals20.@object);
						}
					});
				}
			}
		});
		class7.method_34(delegate(string keybindName, string val)
		{
			Class52 CS_0024_003C_003E8__locals24 = new Class52();
			CS_0024_003C_003E8__locals24.mainWindow = this;
			CS_0024_003C_003E8__locals24.@string = keybindName;
			CS_0024_003C_003E8__locals24.CardId = val;
			if (!bool_3)
			{
				if (base.Dispatcher.CheckAccess())
				{
					CS_0024_003C_003E8__locals24.method_145();
				}
				else
				{
					base.Dispatcher.BeginInvoke((Action)delegate
					{
						if (!CS_0024_003C_003E8__locals24.mainWindow.bool_3)
						{
							CS_0024_003C_003E8__locals24.mainWindow.dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_45(), CS_0024_003C_003E8__locals24.@string, CS_0024_003C_003E8__locals24.CardId);
						}
					});
				}
			}
		});
		class7.method_36(delegate(string stateKey, bool val)
		{
			Class53 CS_0024_003C_003E8__locals27 = new Class53();
			CS_0024_003C_003E8__locals27.mainWindow = this;
			CS_0024_003C_003E8__locals27.@string = stateKey;
			CS_0024_003C_003E8__locals27.@bool = val;
			if (!bool_3)
			{
				if (base.Dispatcher.CheckAccess())
				{
					CS_0024_003C_003E8__locals27.method_146();
				}
				else
				{
					base.Dispatcher.BeginInvoke((Action)delegate
					{
						CS_0024_003C_003E8__locals27.mainWindow.dropdownClickGui?.SyncModuleState(CS_0024_003C_003E8__locals27.@string, CS_0024_003C_003E8__locals27.@bool);
					});
				}
			}
		});
	}

	internal void OnClickGuiModuleKeybindChanged(string keybindName, string raw)
	{
		bool_3 = true;
		try
		{
			OnKeybindSet(keybindName, raw, fromClickGui: true);
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3357(), 344, StringDecryptor.Decode_3358());
		}
		finally
		{
			bool_3 = false;
		}
	}

	internal void OnClickGuiModuleSettingChanged(string section, string key, object value)
	{
		bool_3 = true;
		try
		{
			SyncModernUiSetting(section, key, value);
			string text = section.ToLowerInvariant();
			if (text == null)
			{
				return;
			}
			switch (text.Length)
			{
			case 10:
				switch (text[0])
				{
				default:
					return;
				case 'n':
					if (!(text == StringDecryptor.Decode_2318()))
					{
						return;
					}
					break;
				case 'b':
					if (!(text == StringDecryptor.Decode_117()))
					{
						return;
					}
					break;
				}
				goto IL_00e1;
			case 6:
				if (!(text == StringDecryptor.Decode_1055()))
				{
					break;
				}
				goto IL_00e1;
			case 9:
				if (!(text == StringDecryptor.Decode_1348()))
				{
					break;
				}
				goto IL_00e1;
			case 8:
				if (text == StringDecryptor.Decode_1456())
				{
					Class637.smethod_3028();
				}
				break;
			case 4:
				if (text == StringDecryptor.Decode_1454())
				{
					Class608.smethod_2842();
				}
				break;
			case 12:
				if (text == StringDecryptor.Decode_2333())
				{
					if (key == StringDecryptor.Decode_207() && value is string accent)
					{
						SetThemeControls(accent, lightMode: false, save: true);
						break;
					}
					ApplyGlassMode(ClientSettings.Instance.GlassMode);
					Class946.smethod_4515(ClientSettings.Instance.GuiSound);
				}
				break;
			case 5:
			case 7:
			case 11:
				break;
				IL_00e1:
				ApplyModule(section.ToLowerInvariant());
				break;
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3357(), 374, StringDecryptor.Decode_3359());
		}
		finally
		{
			bool_3 = false;
		}
	}

	internal void SyncModernUiSetting(string section, string key, object value)
	{
		try
		{
			if (section.ToLowerInvariant() == StringDecryptor.Decode_2333())
			{
				SyncModernUiGuiSettings(section, key, value);
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3357(), 392, StringDecryptor.Decode_3360());
		}
	}

	internal void OverlaySwitchToClickGuiBtn_Click(object sender, RoutedEventArgs e)
	{
		SwitchOverlayGuiStyle(toDropdown: true);
	}

	internal void OnClickGuiSwitchToModernRequested()
	{
		SwitchOverlayGuiStyle(toDropdown: false);
	}

	internal void OverlayEditHudBtn_Click(object sender, RoutedEventArgs e)
	{
		if (GuiOverlayManager.Instance.OverlayModeEnabled)
		{
			OpenHudEditor();
		}
		else
		{
			OpenHudField();
		}
	}

	internal void OpenHudEditor()
	{
		bool @bool = GuiOverlayManager.Instance.OverlayModeEnabled && GuiOverlayManager.Instance.OverlayShown;
		UtilityHelper.smethod_3985(true);
		HudEditor.Open(delegate
		{
			UtilityHelper.smethod_3985(false);
			if (@bool)
			{
				SuppressNextOverlayShowAnimation = true;
				if (dropdownClickGui != null)
				{
					Class61 @class = new Class61();
					@class.dropdownClickGui = dropdownClickGui;
					@class.dropdownClickGui.SuppressNextOpenAnimation = true;
					@class.dispatcherTimer = new DispatcherTimer
					{
						Interval = TimeSpan.FromSeconds(1.5)
					};
					@class.dispatcherTimer.Tick += @class.method_155;
					@class.dispatcherTimer.Start();
				}
				GuiOverlayManager.Instance.SetOverlayShown(shown: true, centerCursor: false);
				SuppressNextOverlayShowAnimation = false;
			}
		});
		if (@bool && HudEditor.IsOpen)
		{
			GuiOverlayManager.Instance.SetOverlayShown(shown: false, centerCursor: true, keepCursorFree: true);
		}
	}

	public void SwitchOverlayGuiStyle(bool toDropdown)
	{
		bool_2 = toDropdown;
		ClientSettings.Instance.method_2569(StringDecryptor.Decode_3361(), toDropdown);
		if (GuiOverlayManager.Instance.OverlayModeEnabled && GuiOverlayManager.Instance.OverlayShown)
		{
			ApplyOverlayGuiVisibility();
		}
	}

	public void ApplyOverlayGuiVisibility()
	{
		if (!GuiOverlayManager.Instance.OverlayModeEnabled)
		{
			ResetGuiToModernWindow();
			return;
		}
		if (enum1 != Enum1.enum1_2)
		{
			if (border != null)
			{
				border.Visibility = Visibility.Collapsed;
			}
			if (border_0 != null)
			{
				border_0.Visibility = Visibility.Collapsed;
			}
			if (grid_0 != null)
			{
				grid_0.Visibility = Visibility.Collapsed;
			}
			if (dropdownClickGui != null)
			{
				dropdownClickGui.Visibility = Visibility.Collapsed;
			}
			return;
		}
		if (bool_2)
		{
			if (border != null)
			{
				border.Visibility = Visibility.Collapsed;
			}
			if (border_0 != null)
			{
				border_0.Visibility = Visibility.Collapsed;
			}
			if (grid_0 != null)
			{
				grid_0.Visibility = Visibility.Visible;
			}
			if (dropdownClickGui != null)
			{
				dropdownClickGui.RefreshAllStates(class7);
				dropdownClickGui.Visibility = Visibility.Visible;
			}
		}
		else
		{
			if (border != null)
			{
				border.Visibility = Visibility.Visible;
			}
			if (grid_0 != null)
			{
				grid_0.Visibility = Visibility.Collapsed;
			}
			if (dropdownClickGui != null)
			{
				dropdownClickGui.Visibility = Visibility.Collapsed;
			}
			if (border_0 != null)
			{
				border_0.Visibility = Visibility.Visible;
			}
			if (button_1 != null)
			{
				button_1.Visibility = Visibility.Visible;
			}
			if (button_0 != null)
			{
				button_0.Visibility = Visibility.Visible;
			}
		}
		GuiOverlayManager.Instance.InvalidateScaleCache();
		GuiOverlayManager.Instance.ApplyWindowScaling(force: true);
		GuiOverlayManager.Instance.SyncBlurBackdropPosition();
		UpdateLayout();
		if (GuiOverlayManager.Instance.OverlayShown && WindowManager.sproperty_12.method_2238())
		{
			GuiOverlayManager.Instance.RefreshZOrder();
		}
	}

	public void ResetGuiToModernWindow()
	{
		if (border != null)
		{
			border.Visibility = Visibility.Collapsed;
		}
		if (grid_0 != null)
		{
			grid_0.Visibility = Visibility.Collapsed;
		}
		if (dropdownClickGui != null)
		{
			dropdownClickGui.Visibility = Visibility.Collapsed;
		}
		if (button_1 != null)
		{
			button_1.Visibility = Visibility.Collapsed;
		}
		if (button_0 != null)
		{
			Button obj = button_0;
			HudField hudField = this.hudField;
			obj.Visibility = ((hudField != null && hudField.IsOpen) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (border_0 != null)
		{
			border_0.Visibility = ((enum1 != Enum1.enum1_2) ? Visibility.Collapsed : Visibility.Visible);
		}
		base.Topmost = false;
		GuiOverlayManager.Instance.InvalidateScaleCache();
		GuiOverlayManager.Instance.ApplyWindowScaling(force: true);
		GuiOverlayManager.Instance.SyncBlurBackdropPosition();
		UpdateLayout();
	}

	internal void OnClickGuiModuleToggled(string moduleId, bool newState)
	{
		ModuleCard moduleCardById = GetModuleCardById(moduleId);
		if (moduleCardById != null)
		{
			if (moduleCardById.IsChecked != newState)
			{
				moduleCardById.IsChecked = newState;
			}
		}
		else
		{
			string text = ModuleCatalog.Normalize(moduleId);
			class7.method_41(ModuleCatalog.StateKeyOf(text), newState);
			ConcurrentQueue.smethod_4625().method_2472(text, newState);
			Class946.smethod_4532(newState);
			ApplyModule(text);
		}
	}

	public void SyncClickGuiModule(string moduleId, bool isActive)
	{
		dropdownClickGui?.SyncModuleState(moduleId, isActive);
	}

	internal void ForceUpdateAllRangeSliders()
	{
		bool flag = bool_11;
		bool_11 = true;
		try
		{
		}
		finally
		{
			bool_11 = default!;
		}
	}

	internal void UpdateRangeSlider(MahApps.Metro.Controls.RangeSlider? slider, Run? minText, Run? maxText)
	{
		if (slider != null)
		{
			slider.UpdateLayout();
			slider.InvalidateVisual();
			double lowerValue = slider.LowerValue;
			double upperValue = slider.UpperValue;
			slider.LowerValue = lowerValue - 0.0001;
			slider.UpperValue = upperValue - 0.0001;
			slider.LowerValue = lowerValue;
			slider.UpperValue = upperValue;
		}
	}

	internal static void SetSlider(Slider slider, double value)
	{
		double value2 = Math.Max(slider.Minimum, Math.Min(slider.Maximum, value));
		slider.Value = value2;
	}

	internal void SetRangeSlider(MahApps.Metro.Controls.RangeSlider rangeSlider, double minValue, double maxValue)
	{
		if (rangeSlider != null)
		{
			rangeSlider.LowerValue = Math.Max(rangeSlider.Minimum, Math.Min(rangeSlider.Maximum, minValue));
			rangeSlider.UpperValue = Math.Max(rangeSlider.Minimum, Math.Min(rangeSlider.Maximum, maxValue));
		}
	}

	internal void UpdateRangeSliderDisplay(Run minText, Run maxText, double minValue, double maxValue, int decimalPlaces)
	{
		if (minText != null)
		{
			if (decimalPlaces == 0)
			{
				minText.Text = $"{(int)minValue}";
			}
			else
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1908());
				defaultInterpolatedStringHandler.AppendFormatted(decimalPlaces);
				minText.Text = minValue.ToString(defaultInterpolatedStringHandler.ToStringAndClear());
			}
		}
		if (maxText != null)
		{
			if (decimalPlaces == 0)
			{
				maxText.Text = $"{(int)maxValue}";
				return;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_1908());
			defaultInterpolatedStringHandler.AppendFormatted(decimalPlaces);
			maxText.Text = maxValue.ToString(defaultInterpolatedStringHandler.ToStringAndClear());
		}
	}

	internal void HandleRangeSliderChange(RangeSelectionChangedEventArgs<double> e, Run? minText, Run? maxText, string section, string minKey, string maxKey, int decimalPlaces, Action applyAction, Action<double, double>? clickGuiUpdater = null)
	{
		if (!bool_11)
		{
			double num = Math.Round(e.NewLowerValue, decimalPlaces);
			double num2 = Math.Round(e.NewUpperValue, decimalPlaces);
			if (minText != null && maxText != null)
			{
				UpdateRangeSliderDisplay(minText, maxText, num, num2, decimalPlaces);
			}
			class7.method_46(section, minKey, num);
			class7.method_46(section, maxKey, num2);
			clickGuiUpdater?.Invoke(num, num2);
			applyAction();
		}
	}

	internal void HandleSliderChange(double raw, int decimals, TextBlock? valueText, Func<double, string> label, string section, string key, Action applyAction, bool asInt = false, double clampMin = double.NegativeInfinity, double clampMax = double.PositiveInfinity, double storeScale = 1.0)
	{
		double num = Math.Clamp(Math.Round(raw, decimals), clampMin, clampMax);
		if (valueText != null)
		{
			valueText.Text = label(num);
		}
		if (!bool_11)
		{
			double num2 = num * storeScale;
			if (asInt)
			{
				class7.method_46(section, key, (int)num2);
			}
			else
			{
				class7.method_46(section, key, num2);
			}
			applyAction();
		}
	}

	internal void HandleToggleChange(ToggleButton? toggle, string section, string key, Action applyAction)
	{
		if (!bool_11)
		{
			if (toggle != null)
			{
				class7.method_46(section, key, toggle.IsChecked == true);
			}
			applyAction();
		}
	}

	internal void CustomSlider_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is Slider { IsEnabled: not false } slider)
		{
			this.slider = slider;
			slider.Focus();
			slider.CaptureMouse();
			SetSliderValueFromPointer(slider, e);
			e.Handled = true;
		}
	}

	internal void CustomSlider_PreviewMouseMove(object sender, MouseEventArgs e)
	{
		Slider slider = this.slider;
		if (slider != null && e.LeftButton == MouseButtonState.Pressed)
		{
			SetSliderValueFromPointer(slider, e);
			e.Handled = true;
		}
	}

	internal void CustomSlider_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		Slider slider = this.slider;
		if (slider != null)
		{
			SetSliderValueFromPointer(slider, e);
			if (slider.IsMouseCaptured)
			{
				slider.ReleaseMouseCapture();
			}
			this.slider = null;
			e.Handled = true;
		}
	}

	internal static void SetSliderValueFromPointer(Slider slider, MouseEventArgs e)
	{
		slider.ApplyTemplate();
		FrameworkElement frameworkElement = (slider.Template.FindName(StringDecryptor.Decode_3362(), slider) as FrameworkElement) ?? slider;
		double actualWidth = frameworkElement.ActualWidth;
		if (!(actualWidth <= 0.0))
		{
			double num = Math.Clamp(e.GetPosition(frameworkElement).X / actualWidth, 0.0, 1.0);
			if (slider.FlowDirection == FlowDirection.RightToLeft)
			{
				num = 1.0 - num;
			}
			double value = slider.Minimum + (slider.Maximum - slider.Minimum) * num;
			if (slider.IsSnapToTickEnabled)
			{
				value = SnapSliderValue(slider, value);
			}
			SetSlider(slider, value);
		}
	}

	internal static double SnapSliderValue(Slider slider, double value)
	{
		double tickFrequency = slider.TickFrequency;
		if (tickFrequency <= 0.0)
		{
			return value;
		}
		double num = Math.Round((value - slider.Minimum) / tickFrequency);
		return slider.Minimum + num * tickFrequency;
	}

	internal static void SelectComboByContent(ComboBox combo, string content)
	{
		foreach (ComboBoxItem item in (IEnumerable)combo.Items)
		{
			if (item.Content?.ToString() == content)
			{
				combo.SelectedItem = item;
				return;
			}
		}
		if (combo.Items.Count > 0)
		{
			combo.SelectedIndex = 0;
		}
	}

	internal static void SetSlotChecks(IReadOnlyList<bool>? values, params CheckBox?[] slots)
	{
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i] != null)
			{
				slots[i].IsChecked = values != null && values.Count > i && values[i];
			}
		}
	}

	internal static ModuleInfo? CosmeticModule(string module)
	{
		ModuleInfo moduleInfo = ModuleCatalog.Find(module);
		if ((object)moduleInfo == null || moduleInfo.Category != ModuleCategory.Cosmetic)
		{
			return null;
		}
		return moduleInfo;
	}

	bool ICosmeticsHost.IsModuleOn(string module)
	{
		if ((module == StringDecryptor.Decode_1456() || module == StringDecryptor.Decode_1454()) ? true : false)
		{
			return class7.method_40(module);
		}
		ModuleInfo moduleInfo = CosmeticModule(module);
		if ((object)moduleInfo != null)
		{
			return class7.method_40(moduleInfo.StateKey);
		}
		return false;
	}

	void ICosmeticsHost.SetModuleOn(string module, bool on)
	{
		if ((module == StringDecryptor.Decode_1456() || module == StringDecryptor.Decode_1454()) ? true : false)
		{
			if (class7.method_40(module) != on)
			{
				class7.method_41(module, on);
				ApplyCosmeticModule(module);
			}
			return;
		}
		ModuleInfo moduleInfo = CosmeticModule(module);
		if ((object)moduleInfo != null && class7.method_40(moduleInfo.StateKey) != on)
		{
			class7.method_41(moduleInfo.StateKey, on);
			ConcurrentQueue.smethod_4625().method_2472(moduleInfo.Id, on);
			ApplyCosmeticModule(module);
		}
	}

	void ICosmeticsHost.ModuleSettingsChanged(string module)
	{
		ApplyCosmeticModule(module);
	}

	internal void ApplyCosmeticModule(string module)
	{
		if (module == StringDecryptor.Decode_1456())
		{
			Class637.smethod_3028();
			return;
		}
		if (module == StringDecryptor.Decode_1454())
		{
			Class608.smethod_2842();
			return;
		}
		ModuleInfo moduleInfo = CosmeticModule(module);
		if ((object)moduleInfo == null)
		{
			return;
		}
		Action<MainWindow> action_1 = moduleInfo.Apply;
		if (action_1 == null)
		{
			return;
		}
		if (moduleInfo.ApplyInBackground)
		{
			Task.Run(delegate
			{
				action_1(this);
			});
		}
		else
		{
			action_1(this);
		}
	}

	internal void EnsureCosmeticsHost()
	{
		if (CosmeticsService.Host == null)
		{
			CosmeticsService.Host = this;
			CosmeticsService.LoadProfileData();
		}
	}

	internal CosmeticsView GetCosmeticsView()
	{
		EnsureCosmeticsHost();
		if (cosmeticsView == null)
		{
			cosmeticsView = new CosmeticsView(compact: false);
			contentControl_0.Content = cosmeticsView;
		}
		return cosmeticsView;
	}

	internal void ShowCosmeticsTab()
	{
		GetCosmeticsView().Start();
	}

	internal void StopCosmeticPreviews()
	{
	}

	internal void PreloadCosmetics()
	{
		EnsureCosmeticsHost();
		Task.Run(delegate
		{
			try
			{
				Class608.smethod_2853();
				Class626.smethod_2914(Enum24.enum24_0);
			}
			catch (Exception)
			{
			}
		});
	}

	internal void PrewarmCosmeticsWhileHidden()
	{
		base.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, (Action)delegate
		{
			if (base.IsVisible)
			{
				return;
			}
			try
			{
				GetCosmeticsView().Prewarm(() => !base.IsVisible);
			}
			catch (Exception)
			{
			}
		});
	}

	internal void BuildExtraSettings()
	{
		Class1034.smethod_4769(class7);
		ModuleInfo[] all = ModuleCatalog.All;
		foreach (ModuleInfo moduleInfo in all)
		{
			SettingBase @class = moduleInfo.Settings?.Invoke();
			if (@class == null)
			{
				continue;
			}
			ModuleInfo moduleInfo2 = moduleInfo;
			Panel panel = moduleInfo.SettingsHost?.Invoke(this) ?? (CardFor(moduleInfo)?.Content as StackPanel);
			BuildGeneratedSettings(panel, @class, delegate(string P_0)
			{
				if (moduleInfo2.OnSetting != null)
				{
					moduleInfo2.OnSetting(this, P_0);
				}
				else
				{
					moduleInfo2.Apply?.Invoke(this);
				}
			});
		}
	}

	internal void BuildGeneratedSettings(Panel? panel, SettingBase settings, Action<string> apply)
	{
		if (panel != null)
		{
			SettingsUi.BuildModern(this, panel, settings, delegate(ComboBox P_0)
			{
				P_0.DropDownOpened += OnComboBoxDropDownOpened;
			});
		}
		Class67 CS_0024_003C_003E8__locals0;
		settings.method_2563(delegate(string P_0)
		{
			Class68 @class = new Class68();
			@class.class67 = default!;
			@class.@string = P_0;
			if (!bool_11)
			{
				if (base.Dispatcher.CheckAccess())
				{
					apply(@class.@string);
				}
				else
				{
					base.Dispatcher.BeginInvoke(new Action(@class.method_163));
				}
			}
		});
	}

	internal void ShowScreenUnlessSwitchingVersion(Enum1 screen)
	{
		if (enum1 != Enum1.enum1_1)
		{
			ShowScreen(screen);
		}
	}

	internal void OnHookStateChanged(object? sender, Class971 e)
	{
		if (e.method_2376() == Enum49.enum49_7)
		{
			if (bool_14)
			{
				return;
			}
			GuiOverlayManager.Instance.HideUntilReady = false;
			UtilityHelper.smethod_3999();
			GuiOverlayManager.Instance.ResetForGameDisconnect();
			WindowManager.sproperty_12.method_2246();
			DisposableResource.sproperty_14.method_2288();
			ThreadWorker.sproperty_11.method_2218();
			Task.Run(delegate
			{
				lock (@object)
				{
					Class955.smethod_4550();
					ClientCore.smethod_155();
				}
			});
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				if (!bool_14)
				{
					bool_11 = false;
					Class247.smethod_1375();
					DismissOverlayConfirmModal();
					ResetMainClientAreaAnimation();
					ShowScreenUnlessSwitchingVersion(Enum1.enum1);
					loadingPage.SetStatus(StringDecryptor.Decode_0());
					loadingPage.SetSubStatus(StringDecryptor.Decode_0());
					loadingPage.ShowRetryButton(show: true);
				}
			});
			return;
		}
		base.Dispatcher.Invoke(delegate
		{
			if (!bool_14)
			{
				switch (e.method_2376())
				{
				case Enum49.enum49_0:
					loadingPage.SetRetryButtonEnabled(enabled: false);
					break;
				case Enum49.enum49_1:
				case Enum49.enum49_2:
					bool_11 = false;
					ShowScreenUnlessSwitchingVersion(Enum1.enum1);
					loadingPage.SetStatus(StringDecryptor.Decode_0());
					loadingPage.SetSubStatus(StringDecryptor.Decode_0());
					loadingPage.ShowRetryButton(show: true);
					break;
				case Enum49.enum49_3:
					bool_11 = false;
					ShowScreenUnlessSwitchingVersion(Enum1.enum1_0);
					unsupportedVersionPage.SetVersionInfo(e.method_2378() ?? StringDecryptor.Decode_0());
					break;
				case Enum49.enum49_4:
					bool_11 = true;
					ShowScreen(Enum1.enum1);
					Class247.smethod_1375();
					loadingPage.ShowProgress();
					GuiOverlayManager.Instance.PrepareOverlayScalingAndBounds();
					break;
				case Enum49.enum49_6:
					bool_11 = false;
					loadingPage.SetStatus(StringDecryptor.Decode_3865(), isError: true);
					loadingPage.SetSubStatus(e.method_2377() ?? StringDecryptor.Decode_3866());
					loadingPage.ShowRetryButton(show: true);
					break;
				case Enum49.enum49_5:
					_scanResults = e.method_2379();
					_detectedVersion = e.method_2378();
					loadingPage.SetProgress(0.88);
					Class928.smethod_4247();
					Class1013.smethod_4696();
					Task.Run(delegate
					{
						try
						{
							try
							{
								class7.method_29();
							}
							catch (Exception)
							{
							}
							try
							{
								WindowManager.sproperty_12.method_2247();
							}
							catch (Exception ex2)
							{
								MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3867(), 145, StringDecryptor.Decode_3868());
							}
							if (_scanResults != null && _detectedVersion != null)
							{
								lock (@object)
								{
									try
									{
										ClientCore.smethod_154(_detectedVersion, _scanResults);
										Class396.smethod_1904(_scanResults);
										List<nint> list = _scanResults.method_863();
										List<byte> list2 = _scanResults.method_864();
										if (list.Count > 0)
										{
											ClientCore.smethod_522(list, list2);
										}
										if (!_scanResults.method_862(ClassRegistry.class195_20.method_931()) && !ClientCore.smethod_1075())
										{
											DisposableResource.sproperty_14.method_2287(0);
										}
										Class953.sproperty_16.method_2353(Class973.sproperty_17.method_2390(), _scanResults, _detectedVersion);
										Class902.sproperty_13.method_2265(_scanResults);
									}
									catch (Exception)
									{
									}
								}
								try
								{
									Task.Run((Action)Class37.class37.method_114);
								}
								catch (Exception)
								{
								}
							}
							loadingPage.SetProgress(0.92);
							base.Dispatcher.Invoke(() => ReinitializeOnReconnectAsync());
						}
						catch (Exception)
						{
							base.Dispatcher.Invoke(delegate
							{
								bool_11 = false;
								ShowScreen(Enum1.enum1_2);
							});
						}
					});
					break;
				}
			}
		});
	}

	internal async Task ReinitializeOnReconnectAsync()
	{
		Class70 CS_0024_003C_003E8__locals10 = new Class70();
		CS_0024_003C_003E8__locals10.mainWindow = this;
		CS_0024_003C_003E8__locals10.stopwatch = Stopwatch.StartNew();
		try
		{
			loadingPage.SetProgress(1.0);
			await Task.Delay(350);
			if (bool_14)
			{
				return;
			}
			GuiOverlayManager.Instance.HideUntilReady = true;
			base.Visibility = Visibility.Collapsed;
			await Dispatcher.Yield(DispatcherPriority.Background);
			CS_0024_003C_003E8__locals10.stopwatch.Restart();
			try
			{
				ApplyGuiThemeFromConfig();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3867(), 238, StringDecryptor.Decode_3869());
			}
			try
			{
				WindowManager.sproperty_12.method_2247();
			}
			catch (Exception ex2)
			{
				MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3867(), 244, StringDecryptor.Decode_3869());
			}
			if (radioButton_0 != null)
			{
				try
				{
					radioButton_0.IsChecked = true;
					Tab_Changed(radioButton_0, new RoutedEventArgs());
				}
				catch (Exception ex3)
				{
					MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3867(), 253, StringDecryptor.Decode_3869());
				}
			}
			try
			{
				SetupKeybindBoxes();
			}
			catch (Exception)
			{
			}
			CS_0024_003C_003E8__locals10.method_170(StringDecryptor.Decode_3899());
			await Dispatcher.Yield(DispatcherPriority.Background);
			if (bool_14)
			{
				return;
			}
			try
			{
				CS_0024_003C_003E8__locals10.stopwatch.Restart();
				if (!(await ApplyAllSettingsStepwiseAsync()))
				{
					return;
				}
			}
			catch (Exception)
			{
			}
			CS_0024_003C_003E8__locals10.method_170(StringDecryptor.Decode_3900());
			await Dispatcher.Yield(DispatcherPriority.Background);
			if (bool_14)
			{
				return;
			}
			try
			{
				Class699.smethod_3355();
			}
			catch (Exception ex6)
			{
				MemoryManager.smethod_4230(ex6, StringDecryptor.Decode_3867(), 283, StringDecryptor.Decode_3869());
			}
			try
			{
				Class720.smethod_3483();
			}
			catch (Exception ex7)
			{
				MemoryManager.smethod_4230(ex7, StringDecryptor.Decode_3867(), 284, StringDecryptor.Decode_3869());
			}
			try
			{
				Class637.smethod_3010();
			}
			catch (Exception ex8)
			{
				MemoryManager.smethod_4230(ex8, StringDecryptor.Decode_3867(), 285, StringDecryptor.Decode_3869());
			}
			try
			{
				Class810.smethod_3812();
			}
			catch (Exception ex9)
			{
				MemoryManager.smethod_4230(ex9, StringDecryptor.Decode_3867(), 286, StringDecryptor.Decode_3869());
			}
			try
			{
				Class747.smethod_3580();
			}
			catch (Exception ex10)
			{
				MemoryManager.smethod_4230(ex10, StringDecryptor.Decode_3867(), 287, StringDecryptor.Decode_3869());
			}
			try
			{
				Class549.smethod_2458();
			}
			catch (Exception ex11)
			{
				MemoryManager.smethod_4230(ex11, StringDecryptor.Decode_3867(), 288, StringDecryptor.Decode_3869());
			}
			try
			{
				Class694.smethod_3325();
			}
			catch (Exception ex12)
			{
				MemoryManager.smethod_4230(ex12, StringDecryptor.Decode_3867(), 289, StringDecryptor.Decode_3869());
			}
			try
			{
				Class537.smethod_2398();
			}
			catch (Exception ex13)
			{
				MemoryManager.smethod_4230(ex13, StringDecryptor.Decode_3867(), 290, StringDecryptor.Decode_3869());
			}
			try
			{
				NotificationManager.Preload();
			}
			catch (Exception ex14)
			{
				MemoryManager.smethod_4230(ex14, StringDecryptor.Decode_3867(), 291, StringDecryptor.Decode_3869());
			}
			try
			{
				await Class928.smethod_4247();
			}
			catch (Exception ex15)
			{
				MemoryManager.smethod_4230(ex15, StringDecryptor.Decode_3867(), 294, StringDecryptor.Decode_3869());
			}
			if (bool_14)
			{
				return;
			}
			double overlayScale = ClientSettings.Instance.OverlayScale;
			bool externalOverlayGui = ClientSettings.Instance.ExternalOverlayGui;
			string hotkey = class7.method_30(StringDecryptor.Decode_2053(), StringDecryptor.Decode_55());
			GuiOverlayManager.OverlayBackground background = GuiOverlayManager.ReadBackground();
			bool overlayBlockGameInput = ClientSettings.Instance.OverlayBlockGameInput;
			if (class7.method_40(StringDecryptor.Decode_2361()))
			{
				Task.Run(delegate
				{
					try
					{
						Class247.smethod_1373(CS_0024_003C_003E8__locals10.mainWindow._detectedVersion ?? string.Empty);
						CS_0024_003C_003E8__locals10.mainWindow.bool_15 = true;
					}
					catch (Exception ex19)
					{
						MemoryManager.smethod_4230(ex19, StringDecryptor.Decode_3867(), 312, StringDecryptor.Decode_3869());
					}
				});
			}
			bool_11 = false;
			DismissOverlayConfirmModal();
			ResetMainClientAreaAnimation();
			loadingPage.Visibility = Visibility.Collapsed;
			CS_0024_003C_003E8__locals10.stopwatch.Restart();
			GuiOverlayManager.Instance.ReinitializeForConnectedGame(externalOverlayGui, overlayScale, hotkey, background, overlayBlockGameInput);
			ShowScreen(Enum1.enum1_2);
			CS_0024_003C_003E8__locals10.method_170(StringDecryptor.Decode_3901());
			if (!externalOverlayGui)
			{
				ResetMainClientAreaAnimation();
				PlayOverlayShowAnimation();
			}
			else
			{
				PrewarmCosmeticsWhileHidden();
			}
			try
			{
				Class699.smethod_3379();
			}
			catch (Exception ex16)
			{
				MemoryManager.smethod_4230(ex16, StringDecryptor.Decode_3867(), 339, StringDecryptor.Decode_3869());
			}
			try
			{
				UpdateOverlayHeaderButtons();
			}
			catch (Exception ex17)
			{
				MemoryManager.smethod_4230(ex17, StringDecryptor.Decode_3867(), 340, StringDecryptor.Decode_3869());
			}
		}
		catch (Exception)
		{
			GuiOverlayManager.Instance.HideUntilReady = false;
			bool_11 = false;
			ShowScreen(Enum1.enum1_2);
		}
	}

	internal void OnScanProgressChanged(object? sender, Class972 e)
	{
		loadingPage.UpdateProgress(e.method_2380() * 0.85, e.method_2381(), e.method_2382(), e.method_2383());
	}

	internal void UpdateModuleToggleBinding(string normId, string raw)
	{
		string text = StringDecryptor.Decode_3363() + normId;
		UtilityHelper.smethod_3993(text);
		if (string.IsNullOrWhiteSpace(raw) || raw.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		UtilityHelper.smethod_3990(new Class847(text, raw, delegate
		{
			if (!UtilityHelper.smethod_3984())
			{
				ModuleInfo? moduleInfo = ModuleCatalog.Find(normId);
				if ((object)moduleInfo == null || !moduleInfo.KeyNotInMenu || !ThreadWorker.sproperty_11.method_2210())
				{
					ToggleModuleById(normId);
				}
			}
		}));
	}

	internal void SyncCardStateFromModule(string moduleName, bool enabled)
	{
		if (bool_14)
		{
			return;
		}
		ModuleInfo moduleInfo = ModuleCatalog.Find(moduleName);
		if (moduleInfo == null || moduleInfo.SelfToggling)
		{
			return;
		}
		ModuleCard moduleCard = CardFor(moduleInfo);
		if (moduleCard == null || moduleCard.IsChecked == enabled)
		{
			return;
		}
		bool_4 = true;
		try
		{
			moduleCard.IsChecked = enabled;
			class7.method_41(moduleInfo.StateKey, enabled);
		}
		finally
		{
			bool_4 = false;
		}
	}

	internal void HandleCardStateChanged(ModuleCard? card, Action applyAction)
	{
		if (!bool_11 && !bool_4 && card != null)
		{
			ModuleInfo moduleInfo = ModuleCatalog.Find(GetModuleIdFromCard(card));
			if ((object)moduleInfo != null)
			{
				bool valueOrDefault = card.IsChecked == true;
				class7.method_41(moduleInfo.StateKey, valueOrDefault);
				ConcurrentQueue.smethod_4625().method_2472(moduleInfo.Id, valueOrDefault);
				Class946.smethod_4532(valueOrDefault);
				applyAction();
			}
		}
	}

	internal void ToggleModuleById(string normId)
	{
		if (!base.Dispatcher.CheckAccess())
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				ToggleModuleById(normId);
			});
			return;
		}
		ModuleInfo moduleInfo = ModuleCatalog.Find(normId);
		if ((object)moduleInfo != null && moduleInfo.Press != null)
		{
			moduleInfo.Press();
			return;
		}
		ModuleCard moduleCardById = GetModuleCardById(normId);
		if (moduleCardById != null && moduleCardById.ShowToggle)
		{
			bool flag = moduleCardById.IsChecked != true;
			moduleCardById.IsChecked = default!;
			if ((object)moduleInfo == null || !moduleInfo.OwnSound)
			{
				Class946.smethod_4531(flag);
			}
		}
	}

	internal void RegisterKeyBox(TextBox box, string keybindName, bool allowMouse)
	{
		box.Cursor = Cursors.Hand;
		box.IsReadOnly = true;
		bool num = box.Tag != null;
		box.Tag = keybindName;
		if (num)
		{
			return;
		}
		box.PreviewMouseLeftButtonDown += delegate(object P_0, MouseButtonEventArgs P_1)
		{
			if (textBox_0 == box && allowMouse)
			{
				SetKeybindValue(box, keybindName, StringDecryptor.Decode_965());
				P_1.Handled = true;
			}
			else if (textBox_0 == box && !allowMouse)
			{
				P_1.Handled = true;
			}
			else
			{
				StartListening(box, allowMouse);
				P_1.Handled = true;
			}
		};
		box.PreviewMouseRightButtonDown += delegate(object P_0, MouseButtonEventArgs P_1)
		{
			if (textBox_0 == box && allowMouse)
			{
				SetKeybindValue(box, keybindName, StringDecryptor.Decode_966());
				P_1.Handled = true;
			}
		};
		box.PreviewMouseDown += delegate(object P_0, MouseButtonEventArgs P_1)
		{
			bool flag = bool_12 || keybindName == StringDecryptor.Decode_290() || keybindName == StringDecryptor.Decode_222();
			if (textBox_0 == box && flag)
			{
				string text = P_1.ChangedButton switch
				{
					MouseButton.Middle => StringDecryptor.Decode_967(), 
					MouseButton.XButton1 => StringDecryptor.Decode_2919(), 
					MouseButton.XButton2 => StringDecryptor.Decode_2920(), 
					_ => null, 
				};
				if (text != null)
				{
					SetKeybindValue(box, keybindName, text);
					P_1.Handled = true;
				}
			}
		};
	}

	internal void MainWindow_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		DependencyObject dependencyObject = e.OriginalSource as DependencyObject;
		if (textBox_0 != null)
		{
			bool flag = false;
			for (DependencyObject dependencyObject2 = dependencyObject; dependencyObject2 != null; dependencyObject2 = VisualTreeHelper.GetParent(dependencyObject2))
			{
				if (dependencyObject2 == textBox_0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				StopListening();
			}
		}
		if (this.textBox != null)
		{
			bool flag2 = false;
			for (DependencyObject dependencyObject3 = dependencyObject; dependencyObject3 != null; dependencyObject3 = VisualTreeHelper.GetParent(dependencyObject3))
			{
				if (dependencyObject3 == this.textBox)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				StopTextListening();
				Keyboard.ClearFocus();
			}
		}
		TextBox textBox = (Keyboard.FocusedElement as TextBox) ?? (FocusManager.GetFocusedElement(this) as TextBox);
		if (textBox == null)
		{
			return;
		}
		TextBox textBox2 = textBox;
		if (this.textBox != null)
		{
			return;
		}
		bool flag3 = false;
		for (DependencyObject dependencyObject4 = dependencyObject; dependencyObject4 != null; dependencyObject4 = VisualTreeHelper.GetParent(dependencyObject4))
		{
			if (dependencyObject4 == textBox2)
			{
				flag3 = true;
				break;
			}
		}
		if (!flag3)
		{
			textBox2.ClearValue(Control.BorderBrushProperty);
			if (OverlayTextBoxHelper.ActiveBox == textBox2)
			{
				OverlayTextBoxHelper.StopListening();
			}
			OverlayTextBoxHelper.ReleaseFocus(textBox2);
		}
	}

	internal async void StartListening(TextBox box, bool allowMouse)
	{
		if (textBox_0 != null && textBox_0 != box)
		{
			StopListening();
		}
		textBox_0 = box;
		bool_12 = allowMouse;
		string_1 = box.Text;
		box.Text = (allowMouse ? StringDecryptor.Decode_3903() : StringDecryptor.Decode_3902());
		box.BorderBrush = (System.Windows.Media.Brush)FindResource(StringDecryptor.Decode_856());
		box.Focus();
		string @string = box.Tag as string;
		if (@string == null)
		{
			return;
		}
		bool flag = UtilityHelper.smethod_3984();
		UtilityHelper.smethod_3985(true);
		Action action = delegate
		{
			if (textBox_0 == box)
			{
				KeybindListeningState.MarkEscapeConsumed();
				SetKeybindValue(box, @string, StringDecryptor.Decode_55());
			}
		};
		KeybindListeningState.StartListening(action);
		await Task.Delay(100);
		try
		{
			while (textBox_0 == box)
			{
				string text = UtilityHelper.smethod_4002();
				if (text != null)
				{
					if (text == StringDecryptor.Decode_2843())
					{
						KeybindListeningState.MarkEscapeConsumed();
						SetKeybindValue(box, @string, StringDecryptor.Decode_55());
					}
					else
					{
						SetKeybindValue(box, @string, text);
					}
					break;
				}
				await Task.Delay(16);
			}
		}
		finally
		{
			KeybindListeningState.StopListening(action);
			UtilityHelper.smethod_3985(flag);
		}
	}

	internal void ResetKeyBoxVisualState(TextBox? box)
	{
		if (box != null)
		{
			Interlocked.Increment(ref int_0);
			box.BorderBrush = (System.Windows.Media.Brush)FindResource(StringDecryptor.Decode_372());
			box.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(34, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			box.RenderTransform = null;
		}
	}

	internal void StopListening()
	{
		KeybindListeningState.StopListening();
		if (textBox_0 != null)
		{
			if (string_1 != null)
			{
				textBox_0.Text = string_1;
			}
			ResetKeyBoxVisualState(textBox_0);
			textBox_0 = null;
			bool_12 = false;
			string_1 = null;
			Keyboard.ClearFocus();
		}
	}

	internal void StopListeningWithoutRestore()
	{
		KeybindListeningState.StopListening();
		if (textBox_0 != null)
		{
			ResetKeyBoxVisualState(textBox_0);
			textBox_0 = null;
			bool_12 = false;
			string_1 = null;
			Keyboard.ClearFocus();
		}
	}

	internal async void SetKeybindValue(TextBox box, string keybindName, string raw)
	{
		bool flag = string.IsNullOrWhiteSpace(raw) || raw.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase);
		bool flag2 = Class864.smethod_4054(raw);
		if (!flag)
		{
			Class866.smethod_4064(flag2);
		}
		string text = raw;
		raw = (flag ? Class864.smethod_4058(class7.method_30(keybindName, StringDecryptor.Decode_55()), null, Class866.smethod_4061()) : Class864.smethod_4058(class7.method_30(keybindName, StringDecryptor.Decode_55()), text, flag2));
		if ((flag ? null : FindKeybindConflict(keybindName, text)) != null)
		{
			box.Text = string_1 ?? box.Text;
			StopListeningWithoutRestore();
			await PlayConflictAnimationAsync(box);
			return;
		}
		box.Text = FormatKeybind(raw);
		ResetKeyBoxVisualState(box);
		await UtilityHelper.smethod_3992(text);
		if (!bool_11)
		{
			class7.method_32(keybindName, raw);
			if (!bool_3)
			{
				dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_45(), keybindName, raw);
			}
			OnKeybindSet(keybindName, raw, fromClickGui: false);
		}
		ResetKeyBoxVisualState(box);
		StopListeningWithoutRestore();
	}

	internal string? FindKeybindConflict(string keybindName, string raw)
	{
		if (keybindName == StringDecryptor.Decode_83() || keybindName == StringDecryptor.Decode_1246())
		{
			return null;
		}
		return DropdownClickGui.FindKeyConflict(class7, keybindName, raw);
	}

	internal async Task PlayConflictAnimationAsync(TextBox box)
	{
		int num = Interlocked.Increment(ref int_0);
		box.BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, 51, 51));
		box.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(85, byte.MaxValue, 51, 51));
		box.RenderTransform = new TranslateTransform();
		box.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
		Storyboard storyboard = (Storyboard)FindResource(StringDecryptor.Decode_3898());
		Storyboard.SetTarget(storyboard, box);
		storyboard.Begin();
		await Task.Delay(500);
		if (int_0 == num)
		{
			storyboard.Stop();
			box.BorderBrush = (System.Windows.Media.Brush)FindResource(StringDecryptor.Decode_372());
			box.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(34, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			box.RenderTransform = null;
		}
	}

	internal static string FormatKeybind(string raw)
	{
		raw = Class864.smethod_4059(raw);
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
				switch (text2[0])
				{
				case 'M':
					if (!(text2 == StringDecryptor.Decode_2663()) && !(text2 == StringDecryptor.Decode_2664()))
					{
						break;
					}
					return StringDecryptor.Decode_2691();
				case 'L':
					if (!(text2 == StringDecryptor.Decode_2665()))
					{
						break;
					}
					return StringDecryptor.Decode_2665();
				case 'R':
					if (!(text2 == StringDecryptor.Decode_2666()))
					{
						break;
					}
					return StringDecryptor.Decode_2666();
				}
				break;
			case 11:
				switch (text2[0])
				{
				case 'M':
					if (!(text2 == StringDecryptor.Decode_2670()) && !(text2 == StringDecryptor.Decode_2671()))
					{
						break;
					}
					return StringDecryptor.Decode_2692();
				case 'R':
					if (!(text2 == StringDecryptor.Decode_2672()))
					{
						break;
					}
					return StringDecryptor.Decode_2672();
				}
				break;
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
						goto IL_023d;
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
						goto IL_023d;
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
						goto IL_023d;
					}
					if (!(text2 == StringDecryptor.Decode_2687()))
					{
						break;
					}
				}
				return StringDecryptor.Decode_2685();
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
				IL_023d:
				return StringDecryptor.Decode_2684();
			}
		}
		return raw.ToUpperInvariant();
	}

	internal static int GetInsertionIndexFromPoint(TextBox box, System.Windows.Point clickPt)
	{
		if (string.IsNullOrEmpty(box.Text))
		{
			return 0;
		}
		int characterIndexFromPoint = box.GetCharacterIndexFromPoint(clickPt, snapToText: true);
		if (characterIndexFromPoint < 0)
		{
			return 0;
		}
		if (characterIndexFromPoint >= box.Text.Length)
		{
			return box.Text.Length;
		}
		Rect rectFromCharacterIndex = box.GetRectFromCharacterIndex(characterIndexFromPoint);
		if (!rectFromCharacterIndex.IsEmpty)
		{
			if (clickPt.X > rectFromCharacterIndex.Left + rectFromCharacterIndex.Width / 2.0)
			{
				return Math.Min(box.Text.Length, characterIndexFromPoint + 1);
			}
			return characterIndexFromPoint;
		}
		return characterIndexFromPoint;
	}

	internal static void InsertTextAtCaret(TextBox box, string textToInsert)
	{
		if (string.IsNullOrEmpty(textToInsert))
		{
			return;
		}
		int maxLength = box.MaxLength;
		int num = box.Text.Length - box.SelectionLength;
		if (maxLength > 0 && num + textToInsert.Length > maxLength)
		{
			int num2 = maxLength - num;
			if (num2 <= 0)
			{
				return;
			}
			textToInsert = textToInsert.Substring(0, num2);
		}
		int caretIndex = ((box.SelectionLength > 0) ? box.SelectionStart : box.CaretIndex) + textToInsert.Length;
		box.SelectedText = textToInsert;
		box.CaretIndex = caretIndex;
		box.SelectionLength = 0;
	}

	internal void StartTextListening(TextBox box)
	{
		box.PreviewKeyDown += delegate(object P_0, KeyEventArgs P_1)
		{
			if ((!ClientSettings.Instance.ExternalOverlayGui || Class973.sproperty_17.method_2388()) && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
			{
				if (P_1.Key == Key.V)
				{
					try
					{
						if (Clipboard.ContainsText())
						{
							string text = Clipboard.GetText();
							if (!string.IsNullOrEmpty(text))
							{
								InsertTextAtCaret(box, text);
								class35?.method_109();
							}
						}
					}
					catch (Exception)
					{
					}
					P_1.Handled = true;
				}
				else if (P_1.Key == Key.C)
				{
					try
					{
						string text2 = ((box.SelectionLength > 0) ? box.SelectedText : box.Text);
						if (!string.IsNullOrEmpty(text2))
						{
							Clipboard.SetText(text2);
						}
					}
					catch (Exception)
					{
					}
					P_1.Handled = true;
				}
				else if (P_1.Key == Key.X)
				{
					try
					{
						string text3 = ((box.SelectionLength > 0) ? box.SelectedText : box.Text);
						if (!string.IsNullOrEmpty(text3))
						{
							Clipboard.SetText(text3);
							if (box.SelectionLength > 0)
							{
								int selectionStart = box.SelectionStart;
								box.Text = box.Text.Remove(selectionStart, box.SelectionLength);
								box.SelectionLength = 0;
								box.CaretIndex = selectionStart;
							}
							else
							{
								box.Text = string.Empty;
								box.CaretIndex = 0;
							}
							class35?.method_109();
						}
					}
					catch (Exception)
					{
					}
					P_1.Handled = true;
				}
				else if (P_1.Key == Key.A)
				{
					box.SelectAll();
					P_1.Handled = true;
				}
			}
		};
		box.PreviewMouseLeftButtonDown += async delegate(object P_0, MouseButtonEventArgs P_1)
		{
			if (ClientSettings.Instance.ExternalOverlayGui)
			{
				System.Windows.Point position = P_1.GetPosition(box);
				int insertionIndexFromPoint = GetInsertionIndexFromPoint(box, position);
				box.CaretIndex = insertionIndexFromPoint;
				box.SelectionLength = 0;
				if (bool_5 && textBox == box)
				{
					class35?.method_109();
					P_1.Handled = true;
				}
				else
				{
					StopTextListening();
					bool_5 = true;
					textBox = box;
					brush = box.CaretBrush;
					box.CaretBrush = System.Windows.Media.Brushes.Transparent;
					box.Focus();
					box.BorderBrush = (System.Windows.Media.Brush)FindResource(StringDecryptor.Decode_856());
					AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(box);
					if (adornerLayer != null)
					{
						class35 = new Class35(box);
						adornerLayer.Add(class35);
					}
					class35?.method_109();
					P_1.Handled = true;
					await Task.Delay(100);
					string text = null;
					DateTime dateTime = DateTime.MinValue;
					while (bool_5 && textBox == box)
					{
						if (!Class973.sproperty_17.method_2388() || !box.IsVisible || !box.IsLoaded)
						{
							StopTextListening();
							break;
						}
						string text2 = UtilityHelper.smethod_4001();
						if (text2 != null)
						{
							bool flag = false;
							if (text2 != text)
							{
								text = text2;
								dateTime = DateTime.Now.AddMilliseconds(350.0);
								flag = true;
							}
							else if (DateTime.Now >= dateTime)
							{
								dateTime = DateTime.Now.AddMilliseconds(35.0);
								flag = true;
							}
							if (flag)
							{
								if (text2 == StringDecryptor.Decode_2843() && box == textBox_1)
								{
									StopTextListening();
									Keyboard.ClearFocus();
									break;
								}
								if (text2 == StringDecryptor.Decode_2843() || text2 == StringDecryptor.Decode_2844())
								{
									if (text2 == StringDecryptor.Decode_2844() && box == textBox_8)
									{
										ExecuteCreateProfile();
									}
									StopTextListening();
									break;
								}
								bool flag2 = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
								bool flag3 = Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl);
								if (flag3 && text2 == StringDecryptor.Decode_554())
								{
									try
									{
										if (Clipboard.ContainsText())
										{
											string text3 = Clipboard.GetText();
											if (!string.IsNullOrEmpty(text3))
											{
												InsertTextAtCaret(box, text3);
												class35?.method_109();
											}
										}
									}
									catch (Exception)
									{
									}
								}
								else if (flag3 && text2 == StringDecryptor.Decode_1070())
								{
									box.SelectAll();
								}
								else if (flag3 && text2 == StringDecryptor.Decode_2030())
								{
									try
									{
										string text4 = ((box.SelectionLength > 0) ? box.SelectedText : box.Text);
										if (!string.IsNullOrEmpty(text4))
										{
											Clipboard.SetText(text4);
										}
									}
									catch (Exception ex2)
									{
										MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3920(), 813, StringDecryptor.Decode_3921());
									}
								}
								else if (flag3 && text2 == StringDecryptor.Decode_503())
								{
									try
									{
										string text5 = ((box.SelectionLength > 0) ? box.SelectedText : box.Text);
										if (!string.IsNullOrEmpty(text5))
										{
											Clipboard.SetText(text5);
											if (box.SelectionLength > 0)
											{
												int selectionStart = box.SelectionStart;
												box.SelectedText = string.Empty;
												box.CaretIndex = selectionStart;
											}
											else
											{
												box.Text = string.Empty;
												box.CaretIndex = 0;
											}
											class35?.method_109();
										}
									}
									catch (Exception ex3)
									{
										MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3920(), 837, StringDecryptor.Decode_3921());
									}
								}
								else if (text2 == StringDecryptor.Decode_2845())
								{
									if (box.SelectionLength > 0)
									{
										int selectionStart2 = box.SelectionStart;
										box.SelectedText = string.Empty;
										box.CaretIndex = selectionStart2;
									}
									else if (box.CaretIndex > 0 && box.Text.Length > 0)
									{
										int caretIndex = box.CaretIndex;
										box.Select(caretIndex - 1, 1);
										box.SelectedText = string.Empty;
										box.CaretIndex = caretIndex - 1;
									}
									class35?.method_109();
								}
								else if (text2 == StringDecryptor.Decode_2776())
								{
									if (box.SelectionLength > 0)
									{
										int selectionStart3 = box.SelectionStart;
										box.SelectedText = string.Empty;
										box.CaretIndex = selectionStart3;
									}
									else if (box.CaretIndex < box.Text.Length)
									{
										int caretIndex2 = box.CaretIndex;
										box.Select(caretIndex2, 1);
										box.SelectedText = string.Empty;
										box.CaretIndex = caretIndex2;
									}
									class35?.method_109();
								}
								else if (text2 == StringDecryptor.Decode_259())
								{
									if (box.CaretIndex > 0)
									{
										box.CaretIndex--;
										box.SelectionLength = 0;
									}
									class35?.method_109();
								}
								else if (text2 == StringDecryptor.Decode_260())
								{
									if (box.CaretIndex < box.Text.Length)
									{
										box.CaretIndex++;
										box.SelectionLength = 0;
									}
									class35?.method_109();
								}
								else if (text2 == StringDecryptor.Decode_2847())
								{
									box.CaretIndex = 0;
									box.SelectionLength = 0;
									class35?.method_109();
								}
								else if (text2 == StringDecryptor.Decode_2848())
								{
									box.CaretIndex = box.Text.Length;
									box.SelectionLength = 0;
									class35?.method_109();
								}
								else if (text2 == StringDecryptor.Decode_1132())
								{
									InsertTextAtCaret(box, StringDecryptor.Decode_73());
									class35?.method_109();
								}
								else if (text2 == StringDecryptor.Decode_449() || text2 == StringDecryptor.Decode_2928())
								{
									string textToInsert = (flag2 ? StringDecryptor.Decode_74() : StringDecryptor.Decode_449());
									InsertTextAtCaret(box, textToInsert);
									class35?.method_109();
								}
								else if (text2.Length == 1 || (text2.StartsWith(StringDecryptor.Decode_3922()) && text2.Length == 7))
								{
									string text6 = ((text2.Length == 1) ? text2 : text2.Substring(6));
									if (flag2)
									{
										text6 = text6.ToUpper();
									}
									InsertTextAtCaret(box, text6);
									class35?.method_109();
								}
							}
						}
						else
						{
							text = null;
						}
						await Task.Delay(10);
					}
				}
			}
		};
		box.LostFocus += delegate
		{
			if (textBox == box)
			{
				StopTextListening();
			}
		};
	}

	internal void StopTextListening()
	{
		bool_5 = false;
		if (class35 != null)
		{
			class35.method_110();
			if (textBox != null)
			{
				AdornerLayer.GetAdornerLayer(textBox)?.Remove(class35);
			}
			class35 = null;
		}
		if (textBox != null)
		{
			if (brush != null)
			{
				textBox.CaretBrush = brush;
				brush = null;
			}
			else
			{
				textBox.ClearValue(TextBoxBase.CaretBrushProperty);
			}
			textBox.ClearValue(Control.BorderBrushProperty);
			TextBox? box = textBox;
			textBox = null;
			OverlayTextBoxHelper.ReleaseFocus(box);
		}
	}

	public void CancelAllInput()
	{
		if (textBox_0 != null)
		{
			StopListening();
		}
		StopTextListening();
		OverlayTextBoxHelper.EndTyping(this);
	}

	internal void InitLanguageCombo()
	{
		if (comboBox != null)
		{
			(string, string)[] array = VectorHelper.array;
			for (int i = 0; i < array.Length; i++)
			{
				string item = array[i].Item2;
				comboBox.Items.Add(item);
			}
			SyncLanguageCombo();
			VectorHelper.smethod_4144(delegate
			{
				base.Dispatcher.BeginInvoke(new Action(SyncLanguageCombo));
			});
		}
	}

	internal void SyncLanguageCombo()
	{
		int num = Array.FindIndex(VectorHelper.array, ((string Code, string Name) l) => l.Code == VectorHelper.smethod_4142());
		if (comboBox.SelectedIndex == num)
		{
			return;
		}
		bool_6 = true;
		try
		{
			comboBox.SelectedIndex = Math.Max(0, num);
		}
		finally
		{
			bool_6 = false;
		}
	}

	internal void LanguageCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!bool_6 && comboBox.SelectedIndex >= 0)
		{
			VectorHelper.smethod_4147(VectorHelper.array[comboBox.SelectedIndex].Code);
		}
	}

	internal ModuleCard? CardFor(ModuleInfo m)
	{
		if (!dictionary_2.TryGetValue(m.Id, out ModuleCard value))
		{
			return m.Card?.Invoke(this);
		}
		return value;
	}

	internal TextBox? KeyBoxOf(ModuleInfo m)
	{
		if (!dictionary_2_0.TryGetValue(m.Id, out TextBox value))
		{
			return m.KeyBox?.Invoke(this);
		}
		return value;
	}

	internal ModuleCard? GetModuleCardById(string id)
	{
		ModuleInfo moduleInfo = ModuleCatalog.Find(id);
		if ((object)moduleInfo == null)
		{
			return null;
		}
		return CardFor(moduleInfo);
	}

	internal string? GetModuleIdFromCard(ModuleCard card)
	{
		return ModuleCatalog.All.FirstOrDefault((ModuleInfo P_0) => CardFor(P_0) == card)?.Id;
	}

	internal void BuildModuleCards()
	{
		Dictionary<ModuleCategory, Panel> dictionary = new Dictionary<ModuleCategory, Panel>
		{
			[ModuleCategory.Visual] = stackPanel_0,
			[ModuleCategory.Combat] = stackPanel_2,
			[ModuleCategory.Movement] = stackPanel_3,
			[ModuleCategory.Utility] = stackPanel_4
		};
		foreach (Panel value2 in dictionary.Values)
		{
			value2.Children.Clear();
		}
		foreach (ModuleInfo item in ModuleCatalog.All.OrderBy((ModuleInfo P_0) => Array.IndexOf(array, P_0.Id) < 0).ThenBy(delegate(ModuleInfo P_0)
		{
			int num = Array.IndexOf(array, P_0.Id);
			return (num < 0) ? int.MaxValue : num;
		}).ThenBy<ModuleInfo, string>((ModuleInfo P_0) => P_0.Header ?? P_0.Name, StringComparer.OrdinalIgnoreCase))
		{
			if (dictionary.TryGetValue(item.Category, out var value))
			{
				ModuleCard moduleCard = CardFor(item) ?? CreateCard(item);
				dictionary_2[item.Id] = moduleCard;
				value.Children.Add(moduleCard);
			}
		}
	}

	internal ModuleCard CreateCard(ModuleInfo m)
	{
		ModuleCard moduleCard = new ModuleCard
		{
			Header = (m.Header ?? m.Name),
			Description = (m.Description ?? StringDecryptor.Decode_0())
		};
		moduleCard.Checked += ModuleCard_StateChanged;
		moduleCard.Unchecked += ModuleCard_StateChanged;
		bool flag = m.Key != ModuleKey.None;
		if (!flag && m.Settings == null)
		{
			return moduleCard;
		}
		StackPanel stackPanel = new StackPanel();
		if (flag)
		{
			Grid grid = new Grid
			{
				Margin = new Thickness(0.0, 0.0, 0.0, (m.Settings != null) ? 10 : 0)
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			TextBlock textBlock = new TextBlock
			{
				Text = ((m.Key == ModuleKey.Own) ? m.KeyLabel : StringDecryptor.Decode_3364()) + StringDecryptor.Decode_1930(),
				FontSize = 12.0,
				VerticalAlignment = VerticalAlignment.Center
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
			TextBox textBox = new TextBox
			{
				Style = (Style)FindResource(StringDecryptor.Decode_2482()),
				Text = StringDecryptor.Decode_2662()
			};
			Grid.SetColumn(textBox, 1);
			grid.Children.Add(textBlock);
			grid.Children.Add(textBox);
			stackPanel.Children.Add(grid);
			dictionary_2_0[m.Id] = textBox;
		}
		moduleCard.Content = stackPanel;
		return moduleCard;
	}

	internal TextBox? KeyBoxFor(string keybindName)
	{
		TextBox textBox = ModuleCatalog.FindByKey(keybindName)?.KeyBox?.Invoke(this);
		if (textBox != null)
		{
			return textBox;
		}
		(TextBox, string, bool)[] extraKeyBoxes = ExtraKeyBoxes;
		for (int i = 0; i < extraKeyBoxes.Length; i++)
		{
			(TextBox, string, bool) tuple = extraKeyBoxes[i];
			if (string.Equals(tuple.Item2, keybindName, StringComparison.OrdinalIgnoreCase))
			{
				return tuple.Item1;
			}
		}
		return null;
	}

	internal void ModuleCard_StateChanged(object sender, RoutedEventArgs e)
	{
		ModuleCard moduleCard = sender as ModuleCard;
		if (moduleCard == null)
		{
			return;
		}
		Class39 CS_0024_003C_003E8__locals0;
		HandleCardStateChanged(moduleCard, delegate
		{
			Class40 @class = new Class40();
			@class.class39 = default!;
			ModuleInfo moduleInfo = ModuleCatalog.Find(GetModuleIdFromCard(moduleCard));
			if ((object)moduleInfo != null)
			{
				@class.action_1 = moduleInfo.Apply;
				if (@class.action_1 != null)
				{
					if (moduleInfo.ApplyInBackground)
					{
						Task.Run((Action)@class.method_127);
					}
					else
					{
						@class.action_1(this);
					}
				}
			}
		});
	}

	internal void ApplyModule(string id)
	{
		ModuleCatalog.Find(id)?.Apply?.Invoke(this);
	}

	internal string CurrentKey(ModuleInfo m)
	{
		return m.ShownKey?.Invoke() ?? class7.method_30(m.KeyName, StringDecryptor.Decode_55());
	}

	internal void SetupKeybindBoxes()
	{
		FollowInputDevice();
		ModuleInfo[] all = ModuleCatalog.All;
		foreach (ModuleInfo moduleInfo in all)
		{
			ModuleKey key = moduleInfo.Key;
			if ((key == ModuleKey.None || key == ModuleKey.Own) ? true : false)
			{
				UtilityHelper.smethod_3993(StringDecryptor.Decode_3363() + moduleInfo.Id);
			}
			TextBox textBox = KeyBoxOf(moduleInfo);
			if (textBox != null)
			{
				textBox.Text = FormatKeybind(CurrentKey(moduleInfo));
				key = moduleInfo.Key;
				if ((uint)(key - 1) <= 1u)
				{
					UpdateModuleToggleBinding(moduleInfo.Id, class7.method_30(moduleInfo.Id, StringDecryptor.Decode_55()));
					RegisterKeyBox(textBox, moduleInfo.Id, moduleInfo.Mouse);
				}
				else
				{
					RegisterKeyBox(textBox, moduleInfo.KeyName, moduleInfo.Mouse);
				}
			}
		}
		(TextBox, string, bool)[] extraKeyBoxes = ExtraKeyBoxes;
		for (int i = 0; i < extraKeyBoxes.Length; i++)
		{
			var (textBox2, text, allowMouse) = extraKeyBoxes[i];
			if (textBox2 != null)
			{
				textBox2.Text = FormatKeybind(class7.method_30(text, StringDecryptor.Decode_55()));
				RegisterKeyBox(textBox2, text, allowMouse);
			}
		}
	}

	internal void FollowInputDevice()
	{
		if (bool_7)
		{
			return;
		}
		bool_7 = true;
		Class866.smethod_4062(delegate
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				ModuleInfo[] all = ModuleCatalog.All;
				foreach (ModuleInfo m in all)
				{
					TextBox textBox = KeyBoxOf(m);
					if (textBox != null && textBox != textBox_0)
					{
						textBox.Text = FormatKeybind(CurrentKey(m));
					}
				}
				(TextBox, string, bool)[] extraKeyBoxes = ExtraKeyBoxes;
				for (int i = 0; i < extraKeyBoxes.Length; i++)
				{
					var (textBox2, text, _) = extraKeyBoxes[i];
					if (textBox2 != null && textBox2 != textBox_0)
					{
						textBox2.Text = FormatKeybind(class7.method_30(text, StringDecryptor.Decode_55()));
					}
				}
			});
		});
	}

	internal void LoadModuleCards()
	{
		ModuleInfo[] all = ModuleCatalog.All;
		foreach (ModuleInfo moduleInfo in all)
		{
			if (moduleInfo.LoadState)
			{
				ModuleCard moduleCard = CardFor(moduleInfo);
				if (moduleCard != null)
				{
					moduleCard.IsChecked = class7.method_40(moduleInfo.StateKey);
				}
			}
			TextBox textBox = KeyBoxOf(moduleInfo);
			if (textBox != null)
			{
				textBox.Text = FormatKeybind(CurrentKey(moduleInfo));
			}
		}
		(TextBox, string, bool)[] extraKeyBoxes = ExtraKeyBoxes;
		for (int i = 0; i < extraKeyBoxes.Length; i++)
		{
			var (textBox2, text, _) = extraKeyBoxes[i];
			if (textBox2 != null)
			{
				textBox2.Text = FormatKeybind(class7.method_30(text, StringDecryptor.Decode_55()));
			}
		}
	}

	internal void RegisterInitialModuleStates()
	{
		ModuleInfo[] all = ModuleCatalog.All;
		foreach (ModuleInfo moduleInfo in all)
		{
			if (CardFor(moduleInfo) != null && moduleInfo.Startup != ModuleStartup.Skip)
			{
				bool flag = moduleInfo.Startup == ModuleStartup.Track && class7.method_40(moduleInfo.StateKey);
				if (ConcurrentQueue.smethod_4625().method_2466(moduleInfo.Id) != null)
				{
					ConcurrentQueue.smethod_4625().method_2472(moduleInfo.Id, flag);
				}
				else
				{
					ConcurrentQueue.smethod_4625().method_2471(moduleInfo.Name, flag);
				}
			}
		}
		ConcurrentQueue.smethod_4625().method_2472(StringDecryptor.Decode_1227(), class7.method_40(StringDecryptor.Decode_96()) && Class463.smethod_2180().property_200 != 1);
	}

	internal void OnKeybindSet(string keybindName, string raw, bool fromClickGui)
	{
		ModuleInfo moduleInfo = ModuleCatalog.FindByKey(keybindName);
		ModuleKey? moduleKey = moduleInfo?.Key;
		bool flag;
		if (moduleKey.HasValue)
		{
			ModuleKey valueOrDefault = moduleKey.GetValueOrDefault();
			if ((uint)(valueOrDefault - 1) <= 1u)
			{
				flag = true;
				goto IL_0041;
			}
		}
		flag = false;
		goto IL_0041;
		IL_0041:
		if (flag)
		{
			UpdateModuleToggleBinding(moduleInfo.Id, raw);
		}
		if (fromClickGui)
		{
			TextBox textBox = KeyBoxFor(keybindName);
			if (textBox != null)
			{
				textBox.Text = FormatKeybind(raw);
			}
		}
		if (keybindName == null)
		{
			return;
		}
		switch (keybindName.Length)
		{
		case 10:
			switch (keybindName[0])
			{
			case 'b':
				if (keybindName == StringDecryptor.Decode_117())
				{
					Class739.smethod_3557();
				}
				break;
			case 'g':
				if (keybindName == StringDecryptor.Decode_2053())
				{
					GuiOverlayManager.Instance.ConfigureHotkey(raw);
				}
				break;
			}
			break;
		case 4:
			switch (keybindName[0])
			{
			case 'z':
				if (keybindName == StringDecryptor.Decode_2029())
				{
					Class835.smethod_3908(raw);
				}
				break;
			case 'j':
				if (keybindName == StringDecryptor.Decode_77())
				{
					Class359.smethod_1795();
				}
				break;
			}
			break;
		case 9:
			switch (keybindName[0])
			{
			case 'b':
				if (keybindName == StringDecryptor.Decode_1348())
				{
					Class560.smethod_2518();
				}
				break;
			case 'm':
				if (keybindName == StringDecryptor.Decode_80())
				{
					Class378.smethod_1846(raw);
				}
				break;
			case 'l':
				if (keybindName == StringDecryptor.Decode_1133())
				{
					Class364.smethod_1810();
				}
				break;
			case 'a':
				if (keybindName == StringDecryptor.Decode_1220())
				{
					Class454.smethod_2164();
				}
				break;
			}
			break;
		case 8:
			switch (keybindName[0])
			{
			case 'f':
				if (keybindName == StringDecryptor.Decode_1883())
				{
					Class733.smethod_3548();
				}
				break;
			case 'a':
				if (keybindName == StringDecryptor.Decode_1008())
				{
					Class310.smethod_1599(raw);
				}
				break;
			case 'o':
				if (keybindName == StringDecryptor.Decode_54())
				{
					Class269.smethod_1499();
				}
				break;
			}
			break;
		case 14:
			switch (keybindName[0])
			{
			default:
				return;
			case 's':
				if (keybindName == StringDecryptor.Decode_79())
				{
					Class378.smethod_1847(raw);
				}
				return;
			case 'A':
				break;
			case 'h':
				if (keybindName == StringDecryptor.Decode_1239())
				{
					Class461.smethod_2170(raw);
				}
				return;
			}
			if (!(keybindName == StringDecryptor.Decode_1219()))
			{
				break;
			}
			goto IL_0479;
		case 16:
			switch (keybindName[0])
			{
			default:
				return;
			case 'p':
				if (keybindName == StringDecryptor.Decode_86())
				{
					Class479.smethod_2238();
				}
				return;
			case 'a':
				break;
			}
			if (!(keybindName == StringDecryptor.Decode_1186()))
			{
				break;
			}
			goto IL_048b;
		case 17:
		{
			char c = keybindName[9];
			if ((uint)c <= 101u)
			{
				if (c != 'b')
				{
					if (c != 'e' || !(keybindName == StringDecryptor.Decode_1187()))
					{
						break;
					}
					goto IL_048b;
				}
				if (!(keybindName == StringDecryptor.Decode_76()))
				{
					break;
				}
			}
			else
			{
				switch (c)
				{
				default:
					return;
				case 't':
					if (keybindName == StringDecryptor.Decode_83())
					{
						Class520.smethod_2358();
					}
					return;
				case 'j':
					break;
				}
				if (!(keybindName == StringDecryptor.Decode_75()))
				{
					break;
				}
			}
			Class318.smethod_1629();
			break;
		}
		case 11:
			switch (keybindName[0])
			{
			case 'e':
				if (keybindName == StringDecryptor.Decode_2802())
				{
					Class720.smethod_3503();
				}
				break;
			case 'a':
				if (keybindName == StringDecryptor.Decode_171())
				{
					Class410.smethod_1992();
				}
				break;
			}
			break;
		case 7:
			switch (keybindName[1])
			{
			case 'a':
				if (keybindName == StringDecryptor.Decode_838())
				{
					Class251.smethod_1384(raw);
				}
				break;
			case 'i':
				if (keybindName == StringDecryptor.Decode_1007())
				{
					Class307.smethod_1589(raw);
				}
				break;
			case 'u':
				if (keybindName == StringDecryptor.Decode_290())
				{
					Class207.smethod_1259();
				}
				break;
			case 'r':
				if (keybindName == StringDecryptor.Decode_222())
				{
					Class841.smethod_3928().method_2064(raw);
				}
				break;
			}
			break;
		case 15:
			if (keybindName == StringDecryptor.Decode_2010())
			{
				Class805.smethod_3804();
			}
			break;
		case 13:
			if (!(keybindName == StringDecryptor.Decode_2799()))
			{
				break;
			}
			goto IL_0479;
		case 12:
			if (keybindName == StringDecryptor.Decode_1185())
			{
				Class415.smethod_2001();
			}
			break;
		case 5:
			if (keybindName == StringDecryptor.Decode_50())
			{
				Class228.smethod_1316(raw);
			}
			break;
		case 6:
			if (keybindName == StringDecryptor.Decode_1250())
			{
				Class491.smethod_2279();
			}
			break;
		case 18:
			{
				if (keybindName == StringDecryptor.Decode_1988())
				{
					Class793.smethod_3766();
				}
				break;
			}
			IL_0479:
			Class448.smethod_2145();
			break;
			IL_048b:
			Class419.smethod_2028();
			break;
		}
	}

	internal void RefreshFriendsChipsUi()
	{
		if (contentControl_2 != null)
		{
			ContentControl contentControl = contentControl_2;
			if (contentControl.Content == null)
			{
				object obj = (contentControl.Content = FriendsPanel.CreateSafe(206.0));
			}
		}
		if (contentControl_1 != null)
		{
			ContentControl contentControl = contentControl_1;
			if (contentControl.Content == null)
			{
				object obj = (contentControl.Content = PlayerSearchPanel.CreateSafe());
			}
		}
		if (contentControl_3 != null)
		{
			ContentControl contentControl = contentControl_3;
			if (contentControl.Content == null)
			{
				object obj = (contentControl.Content = NameSpoofListPanel.CreateSafe());
			}
		}
	}

	internal void RefreshConfigProfilesUi()
	{
		dropdownClickGui?.RefreshConfigUi();
		if (stackPanel_7 == null)
		{
			return;
		}
		List<string> list = class7.method_11();
		list_1.Clear();
		foreach (string @string in list)
		{
			if (!list_1.Any((string P_0) => string.Equals(P_0, @string, StringComparison.OrdinalIgnoreCase)))
			{
				list_1.Add(@string);
			}
		}
		RenderProfileCards();
	}

	internal void RenderProfileCards()
	{
		if (stackPanel_7 == null)
		{
			return;
		}
		stackPanel_7.Children.Clear();
		string b = class7.method_10();
		foreach (string item in list_1)
		{
			bool flag = string.Equals(item, b, StringComparison.OrdinalIgnoreCase);
			Border border = new Border
			{
				Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(34, 42, 42, 56)),
				BorderThickness = new Thickness(flag ? 1.5 : 1.0),
				CornerRadius = new CornerRadius(8.0),
				Padding = new Thickness(14.0, 10.0, 14.0, 10.0),
				Margin = new Thickness(0.0, 0.0, 0.0, 6.0),
				Cursor = Cursors.Hand,
				Tag = item
			};
			if (flag)
			{
				border.SetResourceReference(Border.BorderBrushProperty, StringDecryptor.Decode_856());
			}
			else
			{
				border.SetResourceReference(Border.BorderBrushProperty, StringDecryptor.Decode_372());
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
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			DockPanel dockPanel = new DockPanel
			{
				VerticalAlignment = VerticalAlignment.Center
			};
			TextBlock element = new TextBlock
			{
				Text = item,
				Foreground = (System.Windows.Media.Brush)FindResource(StringDecryptor.Decode_859()),
				FontSize = 13.0,
				FontWeight = (flag ? FontWeights.Bold : FontWeights.Medium),
				VerticalAlignment = VerticalAlignment.Center
			};
			dockPanel.Children.Add(element);
			TextBlock textBlock = ServerProfilesPanel.Label(item);
			if (textBlock != null)
			{
				dockPanel.Children.Add(textBlock);
			}
			Grid.SetColumn(dockPanel, 0);
			grid.Children.Add(dockPanel);
			string @string = item;
			Button button = new Button
			{
				Content = StringDecryptor.Decode_2770(),
				Style = (Style)FindResource(StringDecryptor.Decode_3365()),
				Foreground = (System.Windows.Media.Brush)FindResource(StringDecryptor.Decode_384()),
				Padding = new Thickness(8.0, 2.0, 8.0, 2.0),
				Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center
			};
			button.Click += delegate(object P_0, RoutedEventArgs P_1)
			{
				P_1.Handled = true;
				ServerProfilesPanel.Toggle(@string);
				RefreshConfigProfilesUi();
			};
			Grid.SetColumn(button, 1);
			grid.Children.Add(button);
			Button button2 = new Button
			{
				Content = StringDecryptor.Decode_2564(),
				Style = (Style)FindResource(StringDecryptor.Decode_3365()),
				Foreground = (System.Windows.Media.Brush)FindResource(StringDecryptor.Decode_384()),
				Padding = new Thickness(8.0, 2.0, 8.0, 2.0),
				Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center,
				Tag = item
			};
			string CardId = item;
			button2.Click += delegate(object P_0, RoutedEventArgs P_1)
			{
				P_1.Handled = true;
				PromptResetProfile(CardId);
			};
			Grid.SetColumn(button2, 2);
			grid.Children.Add(button2);
			Button button3 = new Button
			{
				Content = StringDecryptor.Decode_2773(),
				Style = (Style)FindResource(StringDecryptor.Decode_3365()),
				Foreground = (System.Windows.Media.Brush)FindResource(StringDecryptor.Decode_384()),
				Padding = new Thickness(8.0, 2.0, 8.0, 2.0),
				Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
				VerticalAlignment = VerticalAlignment.Center,
				Tag = item
			};
			string string_1 = item;
			button3.Click += delegate(object P_0, RoutedEventArgs P_1)
			{
				P_1.Handled = true;
				ExecuteExportProfile(string_1);
			};
			Grid.SetColumn(button3, 3);
			grid.Children.Add(button3);
			bool flag2 = string.Equals(item, StringDecryptor.Decode_42(), StringComparison.OrdinalIgnoreCase);
			if (list_1.Count > 1 && !flag2)
			{
				Button button4 = new Button
				{
					Content = StringDecryptor.Decode_2775(),
					Style = (Style)FindResource(StringDecryptor.Decode_3366()),
					VerticalAlignment = VerticalAlignment.Center,
					Tag = item
				};
				string string2 = item;
				button4.Click += delegate(object P_0, RoutedEventArgs P_1)
				{
					P_1.Handled = true;
					ExecuteDeleteProfile(string2);
				};
				Grid.SetColumn(button4, 4);
				grid.Children.Add(button4);
			}
			StackPanel stackPanel = new StackPanel();
			stackPanel.Children.Add(grid);
			if (ServerProfilesPanel.IsOpen(item))
			{
				stackPanel.Children.Add(ServerProfilesPanel.Chips(item));
			}
			border.Child = stackPanel;
			string string_2 = item;
			border.MouseLeftButtonUp += delegate
			{
				if (!string.Equals(class7.method_10(), string_2, StringComparison.OrdinalIgnoreCase))
				{
					SwitchAndApplyProfile(string_2);
				}
			};
			stackPanel_7.Children.Add(border);
		}
	}

	internal void SwitchAndApplyProfile(string profileName)
	{
		try
		{
			bool flag = false;
			if (string.Equals(class7.method_10(), profileName, StringComparison.OrdinalIgnoreCase) || class7.method_12(profileName))
			{
				bool flag2 = bool_3;
				bool_3 = true;
				try
				{
					RefreshConfigProfilesUi();
					ApplyGuiThemeFromConfig();
					SetupKeybindBoxes();
					ApplyAllSettings();
				}
				finally
				{
					bool_3 = flag2;
				}
				NotificationManager.ShowNotification(StringDecryptor.Decode_3367() + class7.method_10(), 2.5, bypassChecks: true);
			}
		}
		catch (Exception)
		{
		}
	}

	internal void CreateProfileBtn_Click(object sender, RoutedEventArgs e)
	{
		ExecuteCreateProfile();
	}

	internal void NewProfileNameBox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			ExecuteCreateProfile();
		}
	}

	internal void ExecuteCreateProfile()
	{
		if (textBox_8 == null)
		{
			return;
		}
		string text = textBox_8.Text?.Trim() ?? string.Empty;
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try
		{
			if (class7.method_13(text))
			{
				textBox_8.Text = string.Empty;
				RefreshConfigProfilesUi();
			}
		}
		catch (Exception)
		{
		}
	}

	internal void ExecuteDeleteProfile(string profileName)
	{
		if (string.Equals(profileName, StringDecryptor.Decode_42(), StringComparison.OrdinalIgnoreCase) || class7.method_11().Count <= 1)
		{
			return;
		}
		try
		{
			if (class7.method_14(profileName))
			{
				Class1008.smethod_4685(profileName);
				RefreshConfigProfilesUi();
				ApplyGuiThemeFromConfig();
				SetupKeybindBoxes();
				ApplyAllSettings();
			}
		}
		catch (Exception)
		{
		}
	}

	internal void ExecuteExportProfile(string profileName)
	{
		try
		{
			string text = class7.method_9();
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Title = StringDecryptor.Decode_3368() + profileName,
				Filter = StringDecryptor.Decode_3369(),
				FileName = profileName + StringDecryptor.Decode_3009(),
				InitialDirectory = text
			};
			if (saveFileDialog.ShowDialog() != true || !class7.method_17(profileName, saveFileDialog.FileName))
			{
				return;
			}
			try
			{
				string directoryName = System.IO.Path.GetDirectoryName(saveFileDialog.FileName);
				if (!string.IsNullOrEmpty(directoryName) && Directory.Exists(directoryName))
				{
					Process.Start(new ProcessStartInfo
					{
						FileName = directoryName,
						UseShellExecute = true
					});
				}
			}
			catch (Exception)
			{
			}
		}
		catch (Exception)
		{
		}
	}

	internal void ImportConfigBtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = StringDecryptor.Decode_3370(),
				Filter = StringDecryptor.Decode_3369(),
				InitialDirectory = class7.method_9()
			};
			if (openFileDialog.ShowDialog() == true && class7.method_18(openFileDialog.FileName, out string text))
			{
				RefreshConfigProfilesUi();
				ApplyGuiThemeFromConfig();
				SetupKeybindBoxes();
				ApplyAllSettings();
				NotificationManager.ShowNotification(StringDecryptor.Decode_3371() + text, 2.5, bypassChecks: true);
			}
		}
		catch (Exception)
		{
		}
	}

	internal void OpenConfigFolderBtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			string text = System.IO.Path.GetDirectoryName(class7.method_8());
			if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
			{
				text = AppDomain.CurrentDomain.BaseDirectory;
			}
			Process.Start(new ProcessStartInfo
			{
				FileName = text,
				UseShellExecute = true
			});
		}
		catch (Exception)
		{
		}
	}

	internal void ReloadConfigBtn_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			class7.method_29();
			RefreshConfigProfilesUi();
			ApplyGuiThemeFromConfig();
			SetupKeybindBoxes();
			ApplyAllSettings();
			NotificationManager.ShowNotification(StringDecryptor.Decode_3372() + class7.method_10(), 2.5, bypassChecks: true);
		}
		catch (Exception)
		{
		}
	}

	internal void PromptResetProfile(string profileName)
	{
		if (!string.IsNullOrWhiteSpace(profileName))
		{
			@string = profileName.Trim();
			if (grid_5 != null && textBlock_4 != null)
			{
				textBlock_3.Text = string.Format(VectorHelper.smethod_4148(StringDecryptor.Decode_3373()), @string);
				textBlock_4.Text = string.Format(VectorHelper.smethod_4148(StringDecryptor.Decode_3374()), @string);
				grid_5.Visibility = Visibility.Visible;
			}
			else if (System.Windows.MessageBox.Show(StringDecryptor.Decode_3375() + @string + StringDecryptor.Decode_3376(), StringDecryptor.Decode_3377() + @string, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
			{
				ExecuteResetProfile(@string);
			}
		}
	}

	internal void ConfigResetConfirmCancel_Click(object sender, RoutedEventArgs e)
	{
		DismissConfigResetConfirmModal();
	}

	internal void ConfigResetConfirmCancel_Click(object sender, MouseButtonEventArgs e)
	{
		DismissConfigResetConfirmModal();
	}

	public void DismissConfigResetConfirmModal()
	{
		@string = null;
		if (grid_5 != null)
		{
			grid_5.Visibility = Visibility.Collapsed;
		}
	}

	internal void ConfigResetConfirmAction_Click(object sender, RoutedEventArgs e)
	{
		string text = @string;
		DismissConfigResetConfirmModal();
		if (!string.IsNullOrEmpty(text))
		{
			ExecuteResetProfile(text);
		}
	}

	internal void ExecuteResetProfile(string profileName)
	{
		try
		{
			if (class7.method_15(profileName))
			{
				if (string.Equals(profileName, class7.method_10(), StringComparison.OrdinalIgnoreCase))
				{
					ApplyGuiThemeFromConfig();
					SetupKeybindBoxes();
					ApplyAllSettings();
				}
				RefreshConfigProfilesUi();
				NotificationManager.ShowNotification(StringDecryptor.Decode_3378() + profileName + StringDecryptor.Decode_3379(), 2.5, bypassChecks: true);
			}
		}
		catch (Exception)
		{
		}
	}

	internal void OnClickGuiProfileAction(string action, string? profileName)
	{
		if (!(action == StringDecryptor.Decode_2772()))
		{
			if (!(action == StringDecryptor.Decode_2774()))
			{
				if (!(action == StringDecryptor.Decode_2776()))
				{
					if (!(action == StringDecryptor.Decode_2778()))
					{
						if (!(action == StringDecryptor.Decode_2779()))
						{
							if (action == StringDecryptor.Decode_2780())
							{
								OpenConfigFolderBtn_Click(this, new RoutedEventArgs());
							}
						}
						else
						{
							ReloadConfigBtn_Click(this, new RoutedEventArgs());
						}
					}
					else
					{
						ImportConfigBtn_Click(this, new RoutedEventArgs());
					}
				}
				else if (profileName != null)
				{
					ExecuteDeleteProfile(profileName);
				}
			}
			else if (profileName != null)
			{
				ExecuteExportProfile(profileName);
			}
		}
		else if (profileName != null)
		{
			PromptResetProfile(profileName);
		}
	}

	internal void ModuleSearchBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (textBlock != null)
		{
			textBlock.Visibility = ((!string.IsNullOrEmpty(textBox_1.Text)) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (button != null)
		{
			button.Visibility = (string.IsNullOrEmpty(textBox_1.Text) ? Visibility.Collapsed : Visibility.Visible);
		}
		ApplyModuleSearch(textBox_1?.Text ?? string.Empty);
	}

	internal void ModuleSearchBox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			if (textBox_1 != null)
			{
				textBox_1.Text = string.Empty;
			}
			OverlayTextBoxHelper.ReleaseFocus(textBox_1);
			e.Handled = true;
		}
	}

	internal void ModuleSearchClearBtn_Click(object sender, RoutedEventArgs e)
	{
		textBox_1.Text = string.Empty;
		textBox_1.Focus();
	}

	internal void ApplyModuleSearch(string query)
	{
		if (stackPanel_0 == null || stackPanel_2 == null || stackPanel_3 == null || stackPanel_4 == null)
		{
			return;
		}
		string text = (query ?? string.Empty).Trim();
		if (string.IsNullOrEmpty(text))
		{
			StackPanel obj = stackPanel_0;
			RadioButton obj2 = radioButton_0;
			obj.Visibility = ((obj2 == null || obj2.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			StackPanel obj3 = stackPanel_2;
			RadioButton obj4 = radioButton_1;
			obj3.Visibility = ((obj4 == null || obj4.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			StackPanel obj5 = stackPanel_3;
			RadioButton obj6 = radioButton_2;
			obj5.Visibility = ((obj6 == null || obj6.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			StackPanel obj7 = stackPanel_4;
			RadioButton obj8 = radioButton_3;
			obj7.Visibility = ((obj8 == null || obj8.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			DockPanel obj9 = dockPanel;
			RadioButton obj10 = radioButton_4;
			obj9.Visibility = ((obj10 == null || obj10.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			if (grid_3 != null)
			{
				Grid obj11 = grid_3;
				RadioButton obj12 = radioButton_6;
				obj11.Visibility = ((obj12 == null || obj12.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			}
			if (grid_2 != null)
			{
				Grid obj13 = grid_2;
				RadioButton obj14 = radioButton_5;
				obj13.Visibility = ((obj14 == null || obj14.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			}
			FilterCardsInPanel(stackPanel_0, null);
			FilterCardsInPanel(stackPanel_2, null);
			FilterCardsInPanel(stackPanel_3, null);
			FilterCardsInPanel(stackPanel_4, null);
		}
		else
		{
			bool flag = FilterCardsInPanel(stackPanel_0, text);
			bool flag2 = FilterCardsInPanel(stackPanel_2, text);
			bool flag3 = FilterCardsInPanel(stackPanel_3, text);
			bool flag4 = FilterCardsInPanel(stackPanel_4, text);
			stackPanel_0.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			stackPanel_2.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
			stackPanel_3.Visibility = ((!flag3) ? Visibility.Collapsed : Visibility.Visible);
			stackPanel_4.Visibility = ((!flag4) ? Visibility.Collapsed : Visibility.Visible);
			dockPanel.Visibility = Visibility.Collapsed;
			if (grid_3 != null)
			{
				grid_3.Visibility = Visibility.Collapsed;
			}
			if (grid_2 != null)
			{
				grid_2.Visibility = Visibility.Collapsed;
			}
		}
	}

	internal bool FilterCardsInPanel(Panel panel, string? query)
	{
		if (panel == null)
		{
			return false;
		}
		bool result = false;
		foreach (object child in panel.Children)
		{
			if (!(child is ModuleCard moduleCard))
			{
				continue;
			}
			if (string.IsNullOrEmpty(query))
			{
				moduleCard.Visibility = Visibility.Visible;
				result = true;
				continue;
			}
			string text = moduleCard.Header?.ToString() ?? string.Empty;
			string text2 = moduleCard.Description ?? string.Empty;
			bool flag = text.Contains(query, StringComparison.OrdinalIgnoreCase) || text2.Contains(query, StringComparison.OrdinalIgnoreCase);
			moduleCard.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			if (flag)
			{
				result = true;
			}
		}
		return result;
	}

	internal void InitServerProfiles()
	{
		Class1008.smethod_4688(delegate
		{
			base.Dispatcher.BeginInvoke(new Action(RefreshConfigProfilesUi));
		});
		Class1008.smethod_4692(delegate(string server, string profile)
		{
			base.Dispatcher.BeginInvoke((Func<Task>)(() => LoadServerProfileAsync(server, profile)));
		});
		Class1008.smethod_4694();
	}

	internal async Task LoadServerProfileAsync(string server, string profile)
	{
		try
		{
			for (int i = 0; i < 120; i++)
			{
				if (!bool_11 && _scanResults != null && enum1 == Enum1.enum1_2)
				{
					break;
				}
				await Task.Delay(500);
			}
			if (!bool_14 && !bool_11 && _scanResults != null && enum1 == Enum1.enum1_2 && !(Class1008.sproperty_19 != server))
			{
				string text = class7.method_11().FirstOrDefault((string P_0) => string.Equals(P_0, profile, StringComparison.OrdinalIgnoreCase));
				if (text != null && !string.Equals(text, class7.method_10(), StringComparison.OrdinalIgnoreCase))
				{
					SwitchAndApplyProfile(text);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	internal void OpenHudField()
	{
		HudField hudField = this.hudField;
		if (hudField == null || !hudField.IsOpen)
		{
			if (this.hudField == null)
			{
				this.hudField = new HudField();
				this.hudField.CloseRequested += CloseHudField;
				contentControl.Content = this.hudField;
			}
			grid_1.Visibility = Visibility.Collapsed;
			border_2.Visibility = Visibility.Collapsed;
			button_0.Visibility = Visibility.Collapsed;
			contentControl.Visibility = Visibility.Visible;
			this.hudField.Open();
		}
	}

	internal void CloseHudField()
	{
		HudField hudField = this.hudField;
		if (hudField != null && hudField.IsOpen)
		{
			this.hudField.Close();
			contentControl.Visibility = Visibility.Collapsed;
			grid_1.Visibility = Visibility.Visible;
			button_0.Visibility = Visibility.Visible;
			bool flag = radioButton_6.IsChecked == true || radioButton_5.IsChecked == true || radioButton_4.IsChecked == true;
			border_2.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	internal void ApplyAllSettings()
	{
		bool flag = bool_11;
		bool_11 = true;
		HashHelper.smethod_2387();
		try
		{
			foreach (var item in ApplySteps())
			{
				item.Run();
			}
		}
		finally
		{
			bool_11 = default!;
			HashHelper.smethod_2388();
		}
	}

	internal async Task<bool> ApplyAllSettingsStepwiseAsync()
	{
		bool flag = bool_11;
		bool_11 = true;
		HashHelper.smethod_2387();
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			foreach (var item2 in ApplySteps())
			{
				Action item = item2.Run;
				_ = stopwatch.ElapsedMilliseconds;
				item();
				if (stopwatch.ElapsedMilliseconds >= 25)
				{
					bool_11 = true;
					await Dispatcher.Yield(DispatcherPriority.Background);
					if (bool_14)
					{
						return false;
					}
					bool_11 = true;
					stopwatch.Restart();
				}
			}
			return true;
		}
		finally
		{
			bool_11 = default!;
			HashHelper.smethod_2388();
		}
	}

	[Conditional("DEBUG")]
	internal static void LogSlowStep(string name, long ms)
	{
		_ = 20;
	}

	internal IEnumerable<(string Name, Action Run)> ApplySteps()
	{
		yield return (Name: StringDecryptor.Decode_3871(), Run: LoadModuleCards);
		yield return (Name: StringDecryptor.Decode_3872(), Run: delegate
		{
			Class1034.smethod_4769(class7);
		});
		foreach (var item in ModuleExtraSteps())
		{
			yield return item;
		}
		yield return (Name: StringDecryptor.Decode_3873(), Run: RegisterInitialModuleStates);
		foreach (var item2 in ApplyModuleSteps())
		{
			yield return item2;
		}
		yield return (Name: StringDecryptor.Decode_3874(), Run: delegate
		{
			if (textBox_1 != null)
			{
				StartTextListening(textBox_1);
			}
			if (textBox_8 != null)
			{
				StartTextListening(textBox_8);
			}
			base.Dispatcher.InvokeAsync(delegate
			{
				ForceUpdateAllRangeSliders();
			}, DispatcherPriority.Render);
		});
		yield return (Name: StringDecryptor.Decode_3875(), Run: delegate
		{
			dropdownClickGui?.RefreshConfigUi();
		});
		yield return (Name: StringDecryptor.Decode_3876(), Run: delegate
		{
			dropdownClickGui?.RefreshAllSettings(class7);
		});
		yield return (Name: StringDecryptor.Decode_3877(), Run: delegate
		{
			dropdownClickGui?.RefreshAllStates(class7);
		});
		yield return (Name: StringDecryptor.Decode_3878(), Run: delegate
		{
			string accent = ClientSettings.Instance.Accent;
			dropdownClickGui?.ApplyTheme(accent);
		});
	}

	internal IEnumerable<(string Name, Action Run)> ModuleExtraSteps()
	{
		yield return (Name: StringDecryptor.Decode_3883(), Run: delegate
		{
			Class294.smethod_1555(Class302.smethod_1581().property_82);
			NotificationManager.NotificationsEnabled = class7.method_40(StringDecryptor.Decode_158());
		});
		yield return (Name: StringDecryptor.Decode_3884(), Run: LoadThemeControls);
		yield return (Name: StringDecryptor.Decode_3885(), Run: delegate
		{
			Class946.smethod_4513(class7.method_40(StringDecryptor.Decode_2365()));
			Class946.smethod_4523(Class950.smethod_4533().property_441);
			bool guiSound = ClientSettings.Instance.GuiSound;
			checkBox.IsChecked = guiSound;
			Class946.smethod_4515(guiSound);
		});
		yield return (Name: StringDecryptor.Decode_3886(), Run: delegate
		{
			ApplyGuiModeFromConfig(forceApply: true);
		});
		yield return (Name: StringDecryptor.Decode_222(), Run: delegate
		{
			if (moduleCard_0 != null)
			{
				List<string> initialFriends = class7.method_19(StringDecryptor.Decode_222(), StringDecryptor.Decode_223(), new List<string>()) ?? new List<string>();
				bool flag = class7.method_42(StringDecryptor.Decode_222(), StringDecryptor.Decode_3415(), true);
				List<string> capeFriends = class7.method_19(StringDecryptor.Decode_222(), StringDecryptor.Decode_224(), new List<string>()) ?? new List<string>();
				Class841.smethod_3928().method_2067(moduleCard_0.IsChecked == true, class7.method_30(StringDecryptor.Decode_222(), StringDecryptor.Decode_55()), initialFriends, flag, capeFriends);
				Class997.smethod_4646();
				FriendsPanel.SaveOnEveryChange();
				RefreshFriendsChipsUi();
			}
			if (comboBox_3 != null)
			{
				comboBox_3.SelectedIndex = class7.method_42(StringDecryptor.Decode_115(), StringDecryptor.Decode_229(), 1);
			}
		});
	}

	internal IEnumerable<(string Name, Action Run)> ApplyModuleSteps()
	{
		if (_scanResults == null)
		{
			yield break;
		}
		foreach (ModuleInfo item in ModuleCatalog.All.Where((ModuleInfo P_0) => P_0.ApplyFirst).Concat(ModuleCatalog.All.Where((ModuleInfo P_0) => !P_0.ApplyFirst)))
		{
			Action<MainWindow> action_1 = item.StartupApply ?? item.Apply;
			if (action_1 == null)
			{
				continue;
			}
			ModuleInfo moduleInfo = item;
			yield return (Name: moduleInfo.Id, Run: delegate
			{
				try
				{
					action_1(this);
				}
				catch (Exception)
				{
				}
			});
		}
		yield return (Name: StringDecryptor.Decode_3870(), Run: Class637.smethod_3028);
		yield return (Name: StringDecryptor.Decode_1454(), Run: Class608.smethod_2842);
	}

	internal void SelfDestructButton_Click(object sender, RoutedEventArgs e)
	{
		ShowSelfDestructConfirm();
	}

	internal void OnModuleCardResetClicked(object sender, RoutedEventArgs e)
	{
		ModuleCard moduleCard = (e.Source as ModuleCard) ?? (e.OriginalSource as ModuleCard);
		if (moduleCard != null)
		{
			string moduleIdFromCard = GetModuleIdFromCard(moduleCard);
			if (!string.IsNullOrEmpty(moduleIdFromCard))
			{
				ResetModuleToDefault(moduleIdFromCard);
			}
		}
	}

	internal void OnClickGuiModuleResetRequested(string moduleId)
	{
		ResetModuleToDefault(moduleId);
	}

	internal void ResetModuleToDefault(string moduleId)
	{
		if (!string.IsNullOrWhiteSpace(moduleId))
		{
			string text = ModuleCatalog.Normalize(moduleId);
			class7.method_49(text);
			SyncModernUiModuleSettings(text);
			dropdownClickGui?.RefreshAllSettings(class7);
			NotificationManager.ShowNotification(((GetModuleCardById(text)?.Header as string) ?? text) + StringDecryptor.Decode_3380(), 2.5, bypassChecks: true);
		}
	}

	internal void SyncModernUiFromConfig(string section)
	{
		foreach (string item in class7.method_45(section))
		{
			object obj = class7.method_43(section, item, true);
			if (obj is JsonArray source)
			{
				try
				{
					obj = source.Select((JsonNode P_0) => P_0.GetValue<bool>()).ToList();
				}
				catch
				{
					continue;
				}
			}
			if (obj != null)
			{
				SyncModernUiSetting(section, item, obj);
			}
		}
	}

	internal void SyncModernUiModuleSettings(string normId)
	{
		SyncModernUiFromConfig(normId);
		ModuleInfo moduleInfo = ModuleCatalog.Find(normId);
		if ((object)moduleInfo != null)
		{
			TextBox textBox = KeyBoxOf(moduleInfo);
			if (textBox != null)
			{
				textBox.Text = FormatKeybind(CurrentKey(moduleInfo));
			}
		}
	}

	internal void SyncModernUiGuiSettings(string section, string key, object value)
	{
		if (key == StringDecryptor.Decode_2738() && checkBox_0 != null)
		{
			checkBox_0.IsChecked = Convert.ToBoolean(value);
		}
		else if (key == StringDecryptor.Decode_2740())
		{
			bool flag = Convert.ToBoolean(value);
			if (flag != Class259.smethod_1410())
			{
				ApplyAnimatedGradient(flag);
			}
		}
		else if (key == StringDecryptor.Decode_2735() && checkBox_2 != null)
		{
			checkBox_2.IsChecked = Convert.ToBoolean(value);
		}
		else if (key == StringDecryptor.Decode_2742() && checkBox != null)
		{
			checkBox.IsChecked = Convert.ToBoolean(value);
			Class946.smethod_4515(Convert.ToBoolean(value));
		}
		else if (key == StringDecryptor.Decode_2748())
		{
			double num = Convert.ToDouble(value);
			if (slider_0 != null)
			{
				slider_0.Value = num * 100.0;
			}
			if (textBlock_0 != null)
			{
				TextBlock obj = textBlock_0;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler.AppendFormatted(Math.Round(num * 100.0), StringDecryptor.Decode_4());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
				obj.Text = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			GuiOverlayManager.Instance.SetScale(num);
		}
		else if (key == StringDecryptor.Decode_2746())
		{
			SyncVisualsTarget();
		}
		else if (key == StringDecryptor.Decode_2750())
		{
			if (Enum.TryParse<GuiOverlayManager.OverlayBackground>(Convert.ToString(value), ignoreCase: true, out var result))
			{
				if (comboBox_1 != null)
				{
					comboBox_1.SelectedIndex = (int)result;
				}
				GuiOverlayManager.Instance.SetBackground(result);
			}
		}
		else if (key == StringDecryptor.Decode_2752() || key == StringDecryptor.Decode_2752())
		{
			bool flag2 = Convert.ToBoolean(value);
			if (checkBox_3 != null)
			{
				checkBox_3.IsChecked = flag2;
			}
			GuiOverlayManager.Instance.SetBlockGameInput(flag2);
		}
	}

	internal void ApplyGuiThemeFromConfig()
	{
		string text = ClientSettings.Instance.Accent;
		string mode = ClientSettings.Instance.Mode;
		if (!Class259.smethod_1418(text, out text))
		{
			text = StringDecryptor.Decode_851();
		}
		bool animatedGradient = ClientSettings.Instance.AnimatedGradient;
		Class259.smethod_1412(animatedGradient);
		if (checkBox_1 != null)
		{
			checkBox_1.IsChecked = animatedGradient;
		}
		if (checkBox_2 != null)
		{
			checkBox_2.IsChecked = ClientSettings.Instance.AllowSharedKeybinds;
		}
		Class259.smethod_1416(this, text, mode);
		dropdownClickGui?.ApplyTheme(text);
		UpdateAppTitleGlowColor();
		bool glassMode = ClientSettings.Instance.GlassMode;
		if (checkBox_0 != null)
		{
			checkBox_0.IsChecked = glassMode;
		}
		ApplyGlassMode(glassMode);
		Class259.smethod_1414(this, false);
	}

	public void EnsureGlassModeApplied()
	{
		bool isGlassModeEnabled = IsGlassModeEnabled;
		(bool, bool)? tuple = nullable_1;
		bool flag = isGlassModeEnabled;
		bool overlayModeEnabled = GuiOverlayManager.Instance.OverlayModeEnabled;
		bool hasValue = tuple.HasValue;
		if (hasValue)
		{
			if (!hasValue)
			{
				return;
			}
			(bool, bool) valueOrDefault = tuple.GetValueOrDefault();
			if (valueOrDefault.Item1 == flag && valueOrDefault.Item2 == overlayModeEnabled)
			{
				return;
			}
		}
		ApplyGlassMode(isGlassModeEnabled);
	}

	public void CacheMaskedElements()
	{
		if (!bool_8)
		{
			bool_8 = true;
			CacheMaskedElements(this);
		}
	}

	internal static void CacheMaskedElements(DependencyObject parent)
	{
		if (parent is UIElement { OpacityMask: not null, CacheMode: null } uIElement)
		{
			uIElement.CacheMode = new BitmapCache(2.0)
			{
				SnapsToDevicePixels = true
			};
		}
		foreach (object child in LogicalTreeHelper.GetChildren(parent))
		{
			if (child is DependencyObject parent2)
			{
				CacheMaskedElements(parent2);
			}
		}
	}

	public void ApplyGlassMode(bool enabled)
	{
		try
		{
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle != IntPtr.Zero)
			{
				bool overlayModeEnabled = GuiOverlayManager.Instance.OverlayModeEnabled;
				nullable_1 = (enabled, overlayModeEnabled);
				ProcessManager.Enum47 @enum = ((!overlayModeEnabled && enabled) ? ProcessManager.Enum47.enum47_2 : ProcessManager.Enum47.enum47);
				ProcessManager.Struct398 structure = new ProcessManager.Struct398
				{
					@int = (int)@enum,
					int_0 = 0,
					int_1 = 0,
					int_2 = 0
				};
				int cb = Marshal.SizeOf(structure);
				nint num = Marshal.AllocHGlobal(cb);
				try
				{
					Marshal.StructureToPtr(structure, num, fDeleteOld: false);
					ProcessManager.Struct399 @struct = new ProcessManager.Struct399
					{
						@int = 19,
						int_0 = cb,
						nint = num
					};
					ProcessManager.smethod_4317(handle, ref @struct);
				}
				finally
				{
					Marshal.FreeHGlobal(num);
				}
				UpdateWindowRegion();
				GuiOverlayManager.Instance.SyncBlurBackdropPosition();
			}
			if (enabled)
			{
				base.Resources[StringDecryptor.Decode_853()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, 8, 8, 20));
				base.Resources[StringDecryptor.Decode_854()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(62, 16, 16, 34));
				base.Resources[StringDecryptor.Decode_855()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(46, 26, 26, 46));
				base.Resources[StringDecryptor.Decode_372()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(48, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				base.Resources[StringDecryptor.Decode_861()] = System.Windows.Media.Brushes.Transparent;
				base.Resources[StringDecryptor.Decode_865()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(46, 26, 26, 46));
				base.Resources[StringDecryptor.Decode_866()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(48, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				System.Windows.Media.Color color = System.Windows.Media.Color.FromRgb(byte.MaxValue, 64, 129);
				if (base.Resources[StringDecryptor.Decode_856()] is SolidColorBrush solidColorBrush)
				{
					color = solidColorBrush.Color;
				}
				byte r = (byte)Math.Clamp((int)((double)(int)color.R * 0.72 + 71.4), 0, 255);
				byte g = (byte)Math.Clamp((int)((double)(int)color.G * 0.72 + 71.4), 0, 255);
				byte b = (byte)Math.Clamp((int)((double)(int)color.B * 0.72 + 71.4), 0, 255);
				base.Resources[StringDecryptor.Decode_3381()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(144, r, g, b));
				base.Resources[StringDecryptor.Decode_3382()] = System.Windows.Media.Brushes.Transparent;
				base.Resources[StringDecryptor.Decode_3383()] = new Thickness(0.0);
				base.Resources[StringDecryptor.Decode_3384()] = null;
			}
			else if (GuiOverlayManager.Instance.OverlayModeEnabled)
			{
				base.Resources[StringDecryptor.Decode_853()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(242, 10, 10, 15));
				base.Resources[StringDecryptor.Decode_854()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(242, 18, 18, 26));
				base.Resources[StringDecryptor.Decode_855()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(242, 26, 26, 36));
				base.Resources[StringDecryptor.Decode_372()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(242, 42, 42, 56));
				base.Resources[StringDecryptor.Decode_861()] = base.Resources[StringDecryptor.Decode_372()];
				base.Resources[StringDecryptor.Decode_865()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(242, 26, 26, 40));
				base.Resources[StringDecryptor.Decode_866()] = new SolidColorBrush(System.Windows.Media.Color.FromArgb(242, 40, 40, 58));
				base.Resources[StringDecryptor.Decode_3381()] = base.Resources[StringDecryptor.Decode_862()];
				base.Resources[StringDecryptor.Decode_3382()] = System.Windows.Media.Brushes.Transparent;
				base.Resources[StringDecryptor.Decode_3383()] = new Thickness(0.0);
				base.Resources[StringDecryptor.Decode_3384()] = null;
			}
			else
			{
				base.Resources[StringDecryptor.Decode_853()] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(10, 10, 15));
				base.Resources[StringDecryptor.Decode_854()] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(18, 18, 26));
				base.Resources[StringDecryptor.Decode_855()] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(26, 26, 36));
				base.Resources[StringDecryptor.Decode_372()] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(42, 42, 56));
				base.Resources[StringDecryptor.Decode_861()] = base.Resources[StringDecryptor.Decode_372()];
				base.Resources[StringDecryptor.Decode_865()] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(26, 26, 40));
				base.Resources[StringDecryptor.Decode_866()] = new SolidColorBrush(System.Windows.Media.Color.FromRgb(40, 40, 58));
				base.Resources[StringDecryptor.Decode_3381()] = base.Resources[StringDecryptor.Decode_862()];
				base.Resources[StringDecryptor.Decode_3382()] = System.Windows.Media.Brushes.Transparent;
				base.Resources[StringDecryptor.Decode_3383()] = new Thickness(0.0);
				base.Resources[StringDecryptor.Decode_3384()] = null;
			}
		}
		catch (Exception)
		{
		}
		GlassIcon.Apply(image, enabled, GlassIcon.AccentOf(this));
		dropdownClickGui?.ApplyGlassMode(enabled);
	}

	public void UpdateGlassWindowRegion(bool enabled)
	{
		UpdateWindowRegion();
	}

	public void UpdateWindowRegion()
	{
		try
		{
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle == IntPtr.Zero)
			{
				return;
			}
			if (GuiOverlayManager.Instance.OverlayModeEnabled)
			{
				ProcessManager.smethod_4404(handle, IntPtr.Zero, true);
				return;
			}
			DpiScale dpi = VisualTreeHelper.GetDpi(this);
			double num = ((dpi.DpiScaleX > 0.0) ? dpi.DpiScaleX : 1.0);
			double num2 = ((dpi.DpiScaleY > 0.0) ? dpi.DpiScaleY : 1.0);
			double num3 = ((base.ActualWidth > 0.0) ? base.ActualWidth : base.Width);
			double num4 = ((base.ActualHeight > 0.0) ? base.ActualHeight : base.Height);
			if (!(num3 <= 0.0) && !(num4 <= 0.0))
			{
				int num5 = (int)Math.Round(num3 * num);
				int num6 = (int)Math.Round(num4 * num2);
				int num7 = (int)Math.Round(6.0 * num);
				int num8 = (int)Math.Round(6.0 * num2);
				nint num9 = ProcessManager.smethod_4402(0, 0, num5 + 1, num6 + 1, num7, num8);
				if (num9 != IntPtr.Zero)
				{
					ProcessManager.smethod_4404(handle, num9, true);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	internal void GlassModeCheck_Changed(object sender, RoutedEventArgs e)
	{
		if (checkBox_0 != null)
		{
			bool valueOrDefault = checkBox_0.IsChecked == true;
			ClientSettings.Instance.method_2569(StringDecryptor.Decode_2738(), valueOrDefault);
			ApplyGlassMode(valueOrDefault);
			dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2738(), valueOrDefault);
		}
	}

	internal void AnimatedGradientCheck_Changed(object sender, RoutedEventArgs e)
	{
		if (checkBox_1 != null)
		{
			bool valueOrDefault = checkBox_1.IsChecked == true;
			if (valueOrDefault != Class259.smethod_1410())
			{
				ClientSettings.Instance.method_2569(StringDecryptor.Decode_2740(), valueOrDefault);
				ApplyAnimatedGradient(valueOrDefault);
				dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2740(), valueOrDefault);
			}
		}
	}

	internal void AllowSharedKeybindsCheck_Changed(object sender, RoutedEventArgs e)
	{
		if (!bool_11 && checkBox_2 != null)
		{
			bool valueOrDefault = checkBox_2.IsChecked == true;
			if (valueOrDefault != ClientSettings.Instance.AllowSharedKeybinds)
			{
				ClientSettings.Instance.method_2569(StringDecryptor.Decode_2735(), valueOrDefault);
				dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2735(), valueOrDefault);
			}
		}
	}

	public void ApplyAnimatedGradient(bool on)
	{
		Class259.smethod_1412(on);
		if (checkBox_1 != null && checkBox_1.IsChecked != on)
		{
			checkBox_1.IsChecked = on;
		}
		string text = ClientSettings.Instance.Accent;
		if (!Class259.smethod_1418(text, out text))
		{
			text = StringDecryptor.Decode_851();
		}
		ApplyTheme(text, lightMode: false, save: false);
	}

	public void UpdateAppTitleGlowColor()
	{
		if (dropShadowEffect != null)
		{
			if (base.Resources[StringDecryptor.Decode_873()] is System.Windows.Media.Color color)
			{
				dropShadowEffect.Color = color;
			}
			else if (base.Resources[StringDecryptor.Decode_856()] is SolidColorBrush solidColorBrush)
			{
				dropShadowEffect.Color = solidColorBrush.Color;
			}
		}
	}

	internal void UpdateGitHubIconForTheme(string? mode)
	{
		bool flag = Class259.smethod_1419(mode);
		if (image_0 != null)
		{
			image_0.Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		}
		if (rectangle != null)
		{
			rectangle.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	internal void LoadThemeControls()
	{
		string accent = ClientSettings.Instance.Accent;
		SetThemeControls(accent, lightMode: false, save: false);
	}

	internal void SetThemeControls(string accent, bool lightMode, bool save)
	{
		if (!Class259.smethod_1418(accent, out string accent2))
		{
			accent2 = StringDecryptor.Decode_851();
		}
		bool_13 = true;
		try
		{
			UpdateThemeColorPicker(accent2);
		}
		finally
		{
			bool_13 = false;
		}
		ApplyTheme(accent2, lightMode: false, save);
	}

	internal void ApplyTheme(string accent, bool lightMode, bool save)
	{
		string text = StringDecryptor.Decode_852();
		Class259.smethod_1416(this, accent, text);
		ApplyGlassMode(ClientSettings.Instance.GlassMode);
		UpdateGitHubIconForTheme(text);
		UpdateAppTitleGlowColor();
		Class694.smethod_3348();
		Class549.smethod_2500();
		dropdownClickGui?.ApplyTheme(accent);
		RefreshConfigProfilesUi();
		if (save)
		{
			ClientSettings.Instance.method_2569(StringDecryptor.Decode_207(), accent);
			ClientSettings.Instance.method_2569(StringDecryptor.Decode_229(), text);
		}
	}

	internal void UpdateThemeColorPicker(string accent)
	{
		if (colorCanvas != null)
		{
			System.Windows.Media.Color value = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(accent);
			colorCanvas.SelectedColor = value;
		}
	}

	internal void ThemeColorCanvas_SelectedColorChanged(object sender, RoutedPropertyChangedEventArgs<System.Windows.Media.Color?> e)
	{
		if (base.IsInitialized && !bool_11 && !bool_13 && colorCanvas != null && e.NewValue.HasValue)
		{
			System.Windows.Media.Color value = e.NewValue.Value;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_484());
			defaultInterpolatedStringHandler.AppendFormatted(value.R, StringDecryptor.Decode_2661());
			defaultInterpolatedStringHandler.AppendFormatted(value.G, StringDecryptor.Decode_2661());
			defaultInterpolatedStringHandler.AppendFormatted(value.B, StringDecryptor.Decode_2661());
			string accent = defaultInterpolatedStringHandler.ToStringAndClear();
			if (Mouse.LeftButton == MouseButtonState.Pressed || GamepadFocus.Editing)
			{
				CardId = accent;
				return;
			}
			CardId = null;
			SetThemeControls(accent, lightMode: false, !bool_11);
		}
	}

	internal void CommitPendingThemeAccent()
	{
		if (CardId != null)
		{
			string accent = CardId;
			CardId = null;
			SetThemeControls(accent, lightMode: false, !bool_11);
		}
	}

	internal void ThemeColorCanvas_MouseReleased(object sender, EventArgs e)
	{
		base.Dispatcher.BeginInvoke(new Action(CommitPendingThemeAccent), DispatcherPriority.Input);
	}

	internal void HookThemeCanvasGamepad(Xceed.Wpf.Toolkit.ColorCanvas canvas, Canvas? shadingCanvas)
	{
		ColorSpectrumSlider colorSpectrumSlider = FindChild<ColorSpectrumSlider>(canvas, StringDecryptor.Decode_3385());
		if (colorSpectrumSlider != null)
		{
			GamepadFocus.Adjustable(colorSpectrumSlider, delegate
			{
			}, delegate
			{
				nullable_1_0 = null;
				CommitPendingThemeAccent();
			});
		}
		if (shadingCanvas == null || colorSpectrumSlider == null)
		{
			return;
		}
		GamepadFocus.Adjustable(shadingCanvas, delegate(double P_0, double P_1)
		{
			(double h, double s, double v) tuple = AccentColorPicker.ToHsv(canvas.SelectedColor ?? Colors.White);
			double item = tuple.s;
			double item2 = tuple.v;
			(double s, double v) obj = nullable_1_0 ?? (item, item2);
			double item3 = obj.s;
			double item4 = obj.v;
			item3 = Math.Clamp(item3 + P_0, 0.0, 1.0);
			item4 = Math.Clamp(item4 + P_1, 0.0, 1.0);
			nullable_1_0 = (item3, item4);
			double value = colorSpectrumSlider.Value;
			double item5 = AccentColorPicker.ToHsv(colorSpectrumSlider.SelectedColor).h;
			canvas.SelectedColor = AccentColorPicker.Hsv(item5, item3, item4);
			if (Math.Abs(colorSpectrumSlider.Value - value) > 0.5)
			{
				colorSpectrumSlider.Value = value;
			}
		}, delegate
		{
			nullable_1_0 = null;
			CommitPendingThemeAccent();
		});
	}

	internal void ThemeColorCanvas_Loaded(object sender, RoutedEventArgs e)
	{
		Xceed.Wpf.Toolkit.ColorCanvas colorCanvas = sender as Xceed.Wpf.Toolkit.ColorCanvas;
		if (colorCanvas == null)
		{
			return;
		}
		colorCanvas.PreviewMouseLeftButtonUp -= ThemeColorCanvas_MouseReleased;
		colorCanvas.PreviewMouseLeftButtonUp += ThemeColorCanvas_MouseReleased;
		colorCanvas.LostMouseCapture -= ThemeColorCanvas_MouseReleased;
		colorCanvas.LostMouseCapture += ThemeColorCanvas_MouseReleased;
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			Class49 @class = new Class49();
			@class.border = FindChild<Border>(colorCanvas, StringDecryptor.Decode_3860());
			if (@class.border != null)
			{
				ApplyRoundedClip(@class.border, 8.0);
			}
			@class.frameworkElement = FindChild<FrameworkElement>(colorCanvas, StringDecryptor.Decode_3861());
			@class.canvas = FindChild<Canvas>(colorCanvas, StringDecryptor.Decode_3862());
			if (@class.frameworkElement != null && @class.canvas != null)
			{
				@class.frameworkElement.SizeChanged += @class.method_141;
				@class.method_140();
			}
			FrameworkElement frameworkElement = FindChild<FrameworkElement>(colorCanvas, StringDecryptor.Decode_3863());
			if (frameworkElement != null)
			{
				ApplyRoundedClip(frameworkElement, 8.0);
			}
			FrameworkElement frameworkElement2 = FindChild<FrameworkElement>(colorCanvas, StringDecryptor.Decode_3864());
			if (frameworkElement2 != null)
			{
				ApplyRoundedClip(frameworkElement2, 6.0);
			}
			foreach (Ellipse item in FindChildren<Ellipse>(colorCanvas))
			{
				item.Stroke = System.Windows.Media.Brushes.White;
				item.StrokeThickness = 2.0;
				item.Effect = new DropShadowEffect
				{
					BlurRadius = 4.0,
					ShadowDepth = 1.0,
					Opacity = 0.5,
					Color = Colors.Black
				};
			}
			UpdateColorSpectrumArrows();
			HookThemeCanvasGamepad(colorCanvas, @class.canvas);
		}, DispatcherPriority.Loaded);
	}

	internal void UpdateColorSpectrumArrows()
	{
		if (colorCanvas == null)
		{
			return;
		}
		System.Windows.Media.Brush white = System.Windows.Media.Brushes.White;
		FrameworkElement frameworkElement = FindChild<FrameworkElement>(colorCanvas, StringDecryptor.Decode_3385());
		if (frameworkElement == null)
		{
			return;
		}
		foreach (System.Windows.Shapes.Path item in FindChildren<System.Windows.Shapes.Path>(frameworkElement))
		{
			item.Fill = white;
			item.StrokeThickness = 0.0;
			item.Effect = new DropShadowEffect
			{
				BlurRadius = 3.0,
				ShadowDepth = 1.0,
				Opacity = 0.5,
				Color = Colors.Black
			};
		}
	}

	internal void ApplyRoundedClip(FrameworkElement element, double radius)
	{
		Class50 CS_0024_003C_003E8__locals7 = new Class50();
		CS_0024_003C_003E8__locals7.frameworkElement = element;
		CS_0024_003C_003E8__locals7.@double = radius;
		CS_0024_003C_003E8__locals7.frameworkElement.SizeChanged += delegate
		{
			CS_0024_003C_003E8__locals7.method_142();
		};
		if (CS_0024_003C_003E8__locals7.frameworkElement.ActualWidth > 0.0 && CS_0024_003C_003E8__locals7.frameworkElement.ActualHeight > 0.0)
		{
			CS_0024_003C_003E8__locals7.method_142();
		}
	}

	internal void MainScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (scrollViewer != null)
		{
			SmoothScrollHelper.GetController(scrollViewer)?.HandleMouseWheel(e);
		}
	}

	internal void ThemeResetButton_Click(object sender, RoutedEventArgs e)
	{
		if (base.IsInitialized && !bool_11)
		{
			SetThemeControls(StringDecryptor.Decode_851(), lightMode: false, !bool_11);
		}
	}

	internal async Task<bool> PerformUpdateCheckAsync()
	{
		loadingPage.SetStatus(StringDecryptor.Decode_3887());
		try
		{
			var (flag, text, text2, text3) = await new Class2().method_0();
			if (text3 != null)
			{
				loadingPage.SetStatus(text3 + StringDecryptor.Decode_3888());
				await Task.Delay(1000);
				return false;
			}
			if (!flag)
			{
				loadingPage.SetStatus(StringDecryptor.Decode_3889());
				await Task.Delay(800);
				return false;
			}
			if (string.IsNullOrEmpty(text))
			{
				loadingPage.SetStatus(StringDecryptor.Decode_3890());
				await Task.Delay(1500);
				return false;
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(51, 2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3891());
			defaultInterpolatedStringHandler.AppendFormatted(text2);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3892());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3893());
			defaultInterpolatedStringHandler.AppendFormatted(Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3894());
			if (System.Windows.MessageBox.Show(defaultInterpolatedStringHandler.ToStringAndClear() + StringDecryptor.Decode_3895(), StringDecryptor.Decode_3896(), MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
			{
				return false;
			}
			return await DownloadNewVersionAsync(text, text2);
		}
		catch (Exception ex)
		{
			loadingPage.SetStatus(StringDecryptor.Decode_3897(), isError: true);
			loadingPage.SetSubStatus(ex.Message);
			return false;
		}
	}

	internal async Task<bool> DownloadNewVersionAsync(string downloadUrl, string latestVersionStr)
	{
		string text = Process.GetCurrentProcess().MainModule?.FileName;
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		string directoryName = System.IO.Path.GetDirectoryName(text);
		string text2 = System.IO.Path.Combine(directoryName, StringDecryptor.Decode_983());
		ShowScreen(Enum1.enum1);
		loadingPage.ShowProgress();
		loadingPage.SetDownloadProgress(StringDecryptor.Decode_3879() + latestVersionStr + StringDecryptor.Decode_1541(), 0.0);
		try
		{
			using (HttpClient httpClient = new HttpClient())
			{
				using HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead);
				httpResponseMessage.EnsureSuccessStatusCode();
				long num = httpResponseMessage.Content.Headers.ContentLength ?? 15000000;
				byte[] array = new byte[8192];
				long num2 = 0L;
				bool result;
				await using (Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync())
				{
					bool flag;
					await using (FileStream fileStream = new FileStream(text2, FileMode.Create, FileAccess.Write))
					{
						while (true)
						{
							int num4;
							int num3 = (num4 = await stream.ReadAsync(array));
							if (num4 <= 0)
							{
								break;
							}
							await fileStream.WriteAsync(array, 0, num3);
							num2 += num3;
							double progress = Math.Min(1.0, (double)num2 / (double)num);
							loadingPage.SetDownloadProgress(StringDecryptor.Decode_3879() + latestVersionStr + StringDecryptor.Decode_1541(), progress, FormatBytes(num2) + StringDecryptor.Decode_3880() + FormatBytes(num));
						}
						loadingPage.SetStatus(StringDecryptor.Decode_3881());
						await Task.Delay(800);
						flag = Class80.smethod_65(text2);
					}
					result = default!;
				}
				return result;
			}
			IL_0614:;
		}
		catch (Exception ex)
		{
			loadingPage.SetStatus(StringDecryptor.Decode_3882(), isError: true);
			loadingPage.SetSubStatus(ex.Message);
			loadingPage.ShowRetryButton(show: true);
			return false;
		}
		bool result2;
		return result2;
	}

	internal static string FormatBytes(long bytes)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (bytes >= 1024)
		{
			if (bytes < 1048576)
			{
				defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
				defaultInterpolatedStringHandler.AppendFormatted((double)bytes / 1024.0, StringDecryptor.Decode_1048());
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3387());
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(3, 1);
			defaultInterpolatedStringHandler.AppendFormatted((double)bytes / 1048576.0, StringDecryptor.Decode_1048());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3388());
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 1);
		defaultInterpolatedStringHandler.AppendFormatted(bytes);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_3386());
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	protected override void OnSourceInitialized(EventArgs e)
	{
		base.OnSourceInitialized(e);
		try
		{
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle != IntPtr.Zero)
			{
				InGameWindows.SetMainWindow(handle);
				SetDwmGlassFrame(isExternalWindow: true);
				uint num = (uint)((IntPtr)ProcessManager.smethod_4286(handle, -16)).ToInt64();
				num |= 0xA0000;
				ProcessManager.smethod_4287(handle, -16, new IntPtr(num));
				((HwndSource)PresentationSource.FromVisual(this))?.AddHook(WndProc);
				bool glassMode = ClientSettings.Instance.GlassMode;
				ApplyGlassMode(glassMode);
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 56, StringDecryptor.Decode_3390());
		}
		if (App.IsDisguised)
		{
			try
			{
				nint handle2 = new WindowInteropHelper(this).Handle;
				if (handle2 != IntPtr.Zero)
				{
					ApplyDisguisedIcon(handle2);
				}
				return;
			}
			catch (Exception ex2)
			{
				MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3389(), 68, StringDecryptor.Decode_3390());
				return;
			}
		}
		try
		{
			nint handle3 = new WindowInteropHelper(this).Handle;
			if (handle3 != IntPtr.Zero)
			{
				ApplyTorioClientIcon(handle3);
			}
		}
		catch (Exception ex3)
		{
			MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3389(), 80, StringDecryptor.Decode_3390());
		}
	}

	public static void ApplyTorioClientIcon(nint hwnd)
	{
		if (hwnd == IntPtr.Zero)
		{
			return;
		}
		try
		{
			if (nint == IntPtr.Zero && nint_0 == IntPtr.Zero)
			{
				try
				{
					string processPath = Environment.ProcessPath;
					if (!string.IsNullOrEmpty(processPath) && File.Exists(processPath))
					{
						ProcessManager.smethod_4399(processPath, 0, out nint_0, out nint, 1u);
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 105, StringDecryptor.Decode_3391());
				}
				if (nint == IntPtr.Zero && nint_0 == IntPtr.Zero)
				{
					try
					{
						StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(StringDecryptor.Decode_3392()));
						if (resourceStream != null)
						{
							using MemoryStream memoryStream = new MemoryStream();
							resourceStream.Stream.CopyTo(memoryStream);
							memoryStream.Position = 0L;
							var icon = memoryStream;
							nint_0 = 0;
							nint = 0;
						}
					}
					catch (Exception ex2)
					{
						MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3389(), 122, StringDecryptor.Decode_3391());
					}
				}
			}
			nint num = ((nint != IntPtr.Zero) ? nint : nint_0);
			nint num2 = ((nint_0 != IntPtr.Zero) ? nint_0 : nint);
			if (num != IntPtr.Zero)
			{
				ProcessManager.smethod_4397(hwnd, 128u, 0, num);
				ProcessManager.smethod_4396(hwnd, -34, num);
			}
			if (num2 != IntPtr.Zero)
			{
				ProcessManager.smethod_4397(hwnd, 128u, 1, num2);
				ProcessManager.smethod_4396(hwnd, -14, num2);
			}
		}
		catch (Exception ex3)
		{
			MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3389(), 140, StringDecryptor.Decode_3391());
		}
	}

	public void ApplyDisguisedIcon(nint hwnd)
	{
		if (hwnd == IntPtr.Zero)
		{
			return;
		}
		try
		{
			nint num = Class915.smethod_4227();
			if (num != IntPtr.Zero)
			{
				ProcessManager.smethod_4397(hwnd, 128u, 0, num);
				ProcessManager.smethod_4397(hwnd, 128u, 1, num);
				ProcessManager.smethod_4396(hwnd, -14, num);
				ProcessManager.smethod_4396(hwnd, -34, num);
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 157, StringDecryptor.Decode_3393());
		}
	}

	public void UpdateTaskbarVisibility()
	{
		if (!base.Dispatcher.CheckAccess())
		{
			base.Dispatcher.BeginInvoke(new Action(UpdateTaskbarVisibility));
			return;
		}
		try
		{
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle == IntPtr.Zero)
			{
				return;
			}
			bool shouldHideTaskbar = ShouldHideTaskbar;
			uint num = (uint)((IntPtr)ProcessManager.smethod_4286(handle, -20)).ToInt64();
			if (shouldHideTaskbar)
			{
				num |= 0x80;
				num &= 0xFFFBFFFFu;
				ProcessManager.smethod_4287(handle, -20, new IntPtr(num));
				ProcessManager.smethod_4289(handle, IntPtr.Zero, 0, 0, 0, 0, 39u);
				base.ShowInTaskbar = false;
				ProcessManager.smethod_4401(handle);
				return;
			}
			num &= 0xFFFFFF7Fu;
			num |= 0x40000;
			ProcessManager.smethod_4287(handle, -20, new IntPtr(num));
			ProcessManager.smethod_4289(handle, IntPtr.Zero, 0, 0, 0, 0, 39u);
			base.ShowInTaskbar = true;
			ProcessManager.smethod_4400(handle);
			if (App.IsDisguised)
			{
				ApplyDisguisedIcon(handle);
			}
			else
			{
				ApplyTorioClientIcon(handle);
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 208, StringDecryptor.Decode_3394());
		}
	}

	public void SetDwmGlassFrame(bool isExternalWindow)
	{
		try
		{
			nint handle = new WindowInteropHelper(this).Handle;
			if (handle != IntPtr.Zero)
			{
				int num = ((!isExternalWindow) ? 1 : 2);
				ProcessManager.smethod_4319(handle, 33u, ref num, 4u);
				int num2 = -2;
				ProcessManager.smethod_4319(handle, 34u, ref num2, 4u);
				if (isExternalWindow)
				{
					UpdateWindowRegion();
				}
				else
				{
					ProcessManager.smethod_4404(handle, IntPtr.Zero, true);
				}
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 233, StringDecryptor.Decode_3395());
		}
	}

	internal nint WndProc(nint hwnd, int msg, nint wParam, nint lParam, ref bool handled)
	{
		if (msg == 33 && GuiOverlayManager.Instance.OverlayModeEnabled && GuiOverlayManager.Instance.OverlayShown)
		{
			handled = true;
			return new IntPtr(3);
		}
		if (msg == 274 && ((int)wParam & 0xFFF0) == 61472 && base.WindowState != System.Windows.WindowState.Minimized && !bool_9)
		{
			handled = true;
			PerformMinimize();
			return IntPtr.Zero;
		}
		return IntPtr.Zero;
	}

	internal void ShowScreen(Enum1 screen)
	{
		bool flag = !bool_16 || enum1 != screen;
		bool_16 = true;
		enum1 = screen;
		bool flag2 = screen == Enum1.enum1_2;
		if (!flag2)
		{
			CloseHudField();
			DismissOverlayConfirmModal();
			ResetMainClientAreaAnimation();
			if (flag)
			{
				base.Topmost = App.IsDisguised || Class283.smethod_1536();
				Activate();
			}
		}
		loadingPage.Visibility = ((screen != Enum1.enum1) ? Visibility.Collapsed : Visibility.Visible);
		unsupportedVersionPage.Visibility = ((screen != Enum1.enum1_0) ? Visibility.Collapsed : Visibility.Visible);
		versionSwitchPage.Visibility = ((screen != Enum1.enum1_1) ? Visibility.Collapsed : Visibility.Visible);
		if (flag2 && GuiOverlayManager.Instance.OverlayModeEnabled && !GuiOverlayManager.Instance.OverlayShown)
		{
			border_0.Visibility = Visibility.Collapsed;
			base.Visibility = Visibility.Collapsed;
		}
		else
		{
			base.Visibility = Visibility.Visible;
			border_0.Visibility = ((!flag2) ? Visibility.Collapsed : Visibility.Visible);
			if (flag2 && !GuiOverlayManager.Instance.OverlayModeEnabled)
			{
				base.Topmost = App.IsDisguised || Class283.smethod_1536();
				ResetMainClientAreaAnimation();
				ResetGuiToModernWindow();
			}
		}
		GuiOverlayManager.Instance.SetIsMainScreen(flag2);
		UpdateTaskbarVisibility();
	}

	internal async void MainWindow_Loaded(object sender, RoutedEventArgs e)
	{
		Activate();
		Focus();
		PreloadCosmetics();
		nint handle = new WindowInteropHelper(this).Handle;
		if (handle != IntPtr.Zero)
		{
			ProcessManager.smethod_4295(handle);
		}
		UpdateTaskbarVisibility();
		Class15 @class = Class16.smethod_58();
		if (@class == null || @class.property_4 == null || !@class.method_58())
		{
			ShowScreen(Enum1.enum1_0);
			unsupportedVersionPage.SetVersionInfo(@class?.property_4 ?? StringDecryptor.Decode_0());
		}
		else
		{
			ShowScreen(Enum1.enum1);
		}
		radioButton = radioButton_0;
		SetTabTextColor(radioButton_0, active: true);
		SetupKeybindBoxes();
		Class699.smethod_3355();
		Class720.smethod_3483();
		Class637.smethod_3010();
		Class810.smethod_3812();
		Class747.smethod_3580();
		Class549.smethod_2458();
		Class694.smethod_3325();
		Class537.smethod_2398();
		NotificationManager.Preload();
		Class294.smethod_1555(Class302.smethod_1581().property_82);
		Class294.smethod_1557();
		Class247.smethod_1375();
		foreach (ComboBox item in FindChildren<ComboBox>(this))
		{
			item.DropDownOpened -= OnComboBoxDropDownOpened;
			item.DropDownOpened += OnComboBoxDropDownOpened;
		}
		RefreshConfigProfilesUi();
		InitServerProfiles();
		SyncMinecraftOptionsKeybinds();
		Class887.smethod_4170(delegate
		{
			base.Dispatcher.Invoke(SyncMinecraftOptionsKeybinds);
		});
		Class887.smethod_4174();
		if (!(await PerformUpdateCheckAsync()))
		{
			Class973.sproperty_17.method_2392();
		}
	}

	internal void SyncMinecraftOptionsKeybinds()
	{
		try
		{
			Dictionary<string, string> dictionary = Class887.smethod_4178();
			if (dictionary == null || dictionary.Count == 0)
			{
				return;
			}
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				class7.method_33(item.Key, item.Value);
			}
			if (dictionary.TryGetValue(StringDecryptor.Decode_77(), out var value))
			{
				Class359.smethod_1786(value);
			}
			if (dictionary.TryGetValue(StringDecryptor.Decode_80(), out var value2) || dictionary.TryGetValue(StringDecryptor.Decode_1055(), out value2))
			{
				Class378.smethod_1846(value2);
			}
			if (dictionary.TryGetValue(StringDecryptor.Decode_79(), out var value3))
			{
				Class378.smethod_1847(value3);
			}
			if (dictionary.TryGetValue(StringDecryptor.Decode_76(), out var _) || dictionary.TryGetValue(StringDecryptor.Decode_75(), out var _))
			{
				Class318.smethod_1629();
			}
			if (dictionary.TryGetValue(StringDecryptor.Decode_83(), out var value6))
			{
				Class520.smethod_2358();
			}
			if (dictionary.TryGetValue(StringDecryptor.Decode_84(), out value6))
			{
				Class440.smethod_2115();
			}
			if (dictionary.TryGetValue(StringDecryptor.Decode_86(), out value6) || dictionary.TryGetValue(StringDecryptor.Decode_1246(), out value6))
			{
				Class479.smethod_2238();
			}
		}
		catch (Exception)
		{
		}
	}

	internal static CustomPopupPlacement[] PlaceComboBoxPopupBelow(System.Windows.Size popupSize, System.Windows.Size targetSize, System.Windows.Point offset)
	{
		return new CustomPopupPlacement[1]
		{
			new CustomPopupPlacement(new System.Windows.Point(0.0, targetSize.Height + 2.0), PopupPrimaryAxis.Horizontal)
		};
	}

	internal static void AdjustComboBoxPopup(ComboBox cb, Popup popup)
	{
		popup.Placement = PlacementMode.Custom;
		popup.CustomPopupPlacementCallback = PlaceComboBoxPopupBelow;
		try
		{
			if (popup.Child is FrameworkElement frameworkElement)
			{
				System.Windows.Point point = cb.PointToScreen(new System.Windows.Point(0.0, cb.ActualHeight));
				double num = PresentationSource.FromVisual(cb)?.CompositionTarget?.TransformToDevice.M22 ?? 1.0;
				double num2 = point.Y / num;
				double num3 = SystemParameters.WorkArea.Bottom - num2 - 16.0;
				if (num3 < 100.0)
				{
					num3 = 180.0;
				}
				frameworkElement.MaxHeight = Math.Min(220.0, Math.Max(100.0, num3));
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 441, StringDecryptor.Decode_3396());
		}
	}

	internal void OnComboBoxDropDownOpened(object? sender, EventArgs e)
	{
		ComboBox comboBox = sender as ComboBox;
		if (comboBox == null)
		{
			return;
		}
		Popup popup = FindPopup(comboBox);
		if (popup != null)
		{
			AdjustComboBoxPopup(comboBox, popup);
			popup.Opened -= Popup_Opened;
			popup.Opened += Popup_Opened;
			if (popup.IsOpen)
			{
				ApplyPopupAffinity(popup);
			}
			return;
		}
		comboBox.Dispatcher.BeginInvoke((Action)delegate
		{
			Popup popup2 = FindPopup(comboBox);
			if (popup2 != null)
			{
				AdjustComboBoxPopup(comboBox, popup2);
				popup2.Opened -= Popup_Opened;
				popup2.Opened += Popup_Opened;
				ApplyPopupAffinity(popup2);
			}
			if (Class283.smethod_1536())
			{
				Class283.smethod_1533(true);
			}
		}, DispatcherPriority.Loaded);
	}

	internal static void Popup_Opened(object? sender, EventArgs e)
	{
		if (sender is Popup popup)
		{
			if (popup.TemplatedParent is ComboBox || popup.PlacementTarget is ComboBox)
			{
				popup.Placement = PlacementMode.Custom;
				popup.CustomPopupPlacementCallback = PlaceComboBoxPopupBelow;
			}
			PopupRepositionManager.RegisterOpenPopup(popup);
			ApplyPopupAffinity(popup);
		}
	}

	internal static void Popup_Closed(object? sender, EventArgs e)
	{
		if (sender is Popup popup)
		{
			PopupRepositionManager.UnregisterOpenPopup(popup);
		}
	}

	internal static void Popup_Unloaded(object? sender, RoutedEventArgs e)
	{
		if (sender is Popup popup)
		{
			PopupRepositionManager.UnregisterOpenPopup(popup);
		}
	}

	internal static void ApplyPopupAffinity(Popup popup)
	{
		Class55 CS_0024_003C_003E8__locals6 = new Class55();
		CS_0024_003C_003E8__locals6.popup = popup;
		if (!Class283.smethod_1536() || CS_0024_003C_003E8__locals6.popup == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals6.method_148();
		CS_0024_003C_003E8__locals6.popup.Dispatcher.BeginInvoke((Action)delegate
		{
			if (CS_0024_003C_003E8__locals6.popup.Child != null && PresentationSource.FromVisual(CS_0024_003C_003E8__locals6.popup.Child) is HwndSource hwndSource && hwndSource.Handle != IntPtr.Zero)
			{
				Class283.smethod_1532(hwndSource.Handle, true);
			}
			else
			{
				Class283.smethod_1533(true);
			}
		}, DispatcherPriority.Loaded);
	}

	internal static Popup? FindPopup(DependencyObject root)
	{
		if (root is Popup result)
		{
			return result;
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(root);
		for (int i = 0; i < childrenCount; i++)
		{
			Popup popup = FindPopup(VisualTreeHelper.GetChild(root, i));
			if (popup != null)
			{
				return popup;
			}
		}
		return null;
	}

	internal static T? FindChild<T>(DependencyObject parent, string childName) where T : DependencyObject
	{
		if (parent == null)
		{
			return null;
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(parent, i);
			if (child is T val && val is FrameworkElement frameworkElement && frameworkElement.Name == childName)
			{
				return val;
			}
			T val2 = FindChild<T>(child, childName);
			if (val2 != null)
			{
				return val2;
			}
		}
		return null;
	}

	internal static List<T> FindChildren<T>(DependencyObject parent) where T : DependencyObject
	{
		List<T> list = new List<T>();
		if (parent == null)
		{
			return list;
		}
		int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(parent, i);
			if (child is T item)
			{
				list.Add(item);
			}
			list.AddRange(FindChildren<T>(child));
		}
		return list;
	}

	internal void OnWindowClosing()
	{
		SafeExitApplication();
	}

	public void SafeExitApplication()
	{
		if (bool_14)
		{
			return;
		}
		bool_14 = true;
		Stopwatch.StartNew();
		ClientCore.smethod_185();
		try
		{
			DismissOverlayConfirmModal();
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 608, StringDecryptor.Decode_3397());
		}
		try
		{
			foreach (Window window in Application.Current.Windows)
			{
				try
				{
					window.Visibility = Visibility.Collapsed;
				}
				catch (Exception ex2)
				{
					MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3389(), 612, StringDecryptor.Decode_3397());
				}
			}
		}
		catch (Exception ex3)
		{
			MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3389(), 614, StringDecryptor.Decode_3397());
		}
		try
		{
			UtilityHelper.smethod_3998();
		}
		catch (Exception ex4)
		{
			MemoryManager.smethod_4230(ex4, StringDecryptor.Decode_3389(), 616, StringDecryptor.Decode_3397());
		}
		try
		{
			Class874.smethod_4087();
		}
		catch (Exception ex5)
		{
			MemoryManager.smethod_4230(ex5, StringDecryptor.Decode_3389(), 617, StringDecryptor.Decode_3397());
		}
		try
		{
			ProcessManager.smethod_4310(IntPtr.Zero);
		}
		catch (Exception ex6)
		{
			MemoryManager.smethod_4230(ex6, StringDecryptor.Decode_3389(), 618, StringDecryptor.Decode_3397());
		}
		try
		{
			Class549.smethod_2461();
		}
		catch (Exception ex7)
		{
			MemoryManager.smethod_4230(ex7, StringDecryptor.Decode_3389(), 619, StringDecryptor.Decode_3397());
		}
		try
		{
			GuiOverlayManager.Instance.Cleanup();
		}
		catch (Exception ex8)
		{
			MemoryManager.smethod_4230(ex8, StringDecryptor.Decode_3389(), 620, StringDecryptor.Decode_3397());
		}
		try
		{
			Class289.smethod_1541();
		}
		catch (Exception ex9)
		{
			MemoryManager.smethod_4230(ex9, StringDecryptor.Decode_3389(), 621, StringDecryptor.Decode_3397());
		}
		Task.Run(delegate
		{
			try
			{
				DirectOverlayEngine.Main.Stop();
			}
			catch (Exception ex10)
			{
				MemoryManager.smethod_4230(ex10, StringDecryptor.Decode_3389(), 626, StringDecryptor.Decode_3397());
			}
			try
			{
				DirectOverlayEngine.Cosmetics.Stop();
			}
			catch (Exception ex11)
			{
				MemoryManager.smethod_4230(ex11, StringDecryptor.Decode_3389(), 627, StringDecryptor.Decode_3397());
			}
			try
			{
				ClientCore.smethod_156();
			}
			catch (Exception ex12)
			{
				MemoryManager.smethod_4230(ex12, StringDecryptor.Decode_3389(), 629, StringDecryptor.Decode_3397());
			}
			try
			{
				class7?.method_28();
			}
			catch (Exception ex13)
			{
				MemoryManager.smethod_4230(ex13, StringDecryptor.Decode_3389(), 630, StringDecryptor.Decode_3397());
			}
			try
			{
				Class294.smethod_1559();
			}
			catch (Exception ex14)
			{
				MemoryManager.smethod_4230(ex14, StringDecryptor.Decode_3389(), 631, StringDecryptor.Decode_3397());
			}
			try
			{
				ConcurrentQueue.smethod_4625().method_2475();
			}
			catch (Exception ex15)
			{
				MemoryManager.smethod_4230(ex15, StringDecryptor.Decode_3389(), 632, StringDecryptor.Decode_3397());
			}
			try
			{
				Class955.smethod_4550();
			}
			catch (Exception ex16)
			{
				MemoryManager.smethod_4230(ex16, StringDecryptor.Decode_3389(), 633, StringDecryptor.Decode_3397());
			}
			try
			{
				Class283.smethod_1518();
			}
			catch (Exception ex17)
			{
				MemoryManager.smethod_4230(ex17, StringDecryptor.Decode_3389(), 634, StringDecryptor.Decode_3397());
			}
			try
			{
				ClientCore.smethod_155();
			}
			catch (Exception ex18)
			{
				MemoryManager.smethod_4230(ex18, StringDecryptor.Decode_3389(), 635, StringDecryptor.Decode_3397());
			}
			try
			{
				Class973.sproperty_17.method_2394();
			}
			catch (Exception ex19)
			{
				MemoryManager.smethod_4230(ex19, StringDecryptor.Decode_3389(), 636, StringDecryptor.Decode_3397());
			}
			try
			{
				Class973.sproperty_17.Dispose();
			}
			catch (Exception ex20)
			{
				MemoryManager.smethod_4230(ex20, StringDecryptor.Decode_3389(), 637, StringDecryptor.Decode_3397());
			}
			try
			{
				Class247.smethod_1374();
			}
			catch (Exception ex21)
			{
				MemoryManager.smethod_4230(ex21, StringDecryptor.Decode_3389(), 638, StringDecryptor.Decode_3397());
			}
			manualResetEventSlim.Set();
			Class965.smethod_4592();
			try
			{
				Process.GetCurrentProcess().Kill();
			}
			catch (Exception ex22)
			{
				MemoryManager.smethod_4230(ex22, StringDecryptor.Decode_3389(), 642, StringDecryptor.Decode_3397());
			}
		});
		Task.Run(async delegate
		{
			await Task.Delay(30000).ConfigureAwait(continueOnCapturedContext: false);
			Class965.smethod_4592();
			try
			{
				Process.GetCurrentProcess().Kill();
			}
			catch (Exception ex10)
			{
				MemoryManager.smethod_4230(ex10, StringDecryptor.Decode_3389(), 650, StringDecryptor.Decode_3397());
			}
		});
	}

	public bool IsAnyInputActive()
	{
		if (!base.Dispatcher.CheckAccess())
		{
			return base.Dispatcher.Invoke((Func<bool>)IsAnyInputActive);
		}
		if (textBox_0 != null || KeybindListeningState.IsListening)
		{
			return true;
		}
		if (bool_5)
		{
			if (this.textBox == textBox_1)
			{
				return false;
			}
			if (dropdownClickGui != null && this.textBox == dropdownClickGui.SearchBox)
			{
				return false;
			}
			return true;
		}
		if (OverlayTextBoxHelper.IsListening)
		{
			if (dropdownClickGui != null && OverlayTextBoxHelper.ActiveBox == dropdownClickGui.SearchBox)
			{
				return false;
			}
			return true;
		}
		if (Keyboard.FocusedElement is TextBox textBox)
		{
			if (textBox == textBox_1)
			{
				return false;
			}
			if (dropdownClickGui != null && textBox == dropdownClickGui.SearchBox)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public void ShowInputError()
	{
		if (!base.Dispatcher.CheckAccess())
		{
			base.Dispatcher.Invoke(ShowInputError);
			return;
		}
		TextBox textBox = this.textBox ?? (Keyboard.FocusedElement as TextBox) ?? textBox_0;
		if (textBox == null)
		{
			return;
		}
		textBox.BorderBrush = System.Windows.Media.Brushes.Red;
		Task.Run(async delegate
		{
			await Task.Delay(500);
			base.Dispatcher.Invoke(delegate
			{
				if (textBox != null)
				{
					if (textBox == textBox_0)
					{
						textBox.BorderBrush = (System.Windows.Media.Brush)FindResource(StringDecryptor.Decode_856());
					}
					else
					{
						ResetKeyBoxVisualState(textBox);
					}
				}
			});
		});
	}

	internal void MainClientArea_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.NewSize.Width > 0.0 && e.NewSize.Height > 0.0)
		{
			border_0.Clip = new RectangleGeometry(new Rect(0.0, 0.0, e.NewSize.Width, e.NewSize.Height), 3.0, 3.0);
		}
	}

	internal void Window_Move(object sender, MouseButtonEventArgs e)
	{
		if (GuiOverlayManager.Instance.OverlayModeEnabled && GuiOverlayManager.Instance.IsMainScreenActive)
		{
			return;
		}
		if (e.OriginalSource is FrameworkElement frameworkElement)
		{
			FrameworkElement frameworkElement2 = frameworkElement;
			while (frameworkElement2 != null && frameworkElement2 != this)
			{
				if (frameworkElement2 is ButtonBase || frameworkElement2 is TextBox || frameworkElement2 is CheckBox || frameworkElement2 is Slider || frameworkElement2 is ComboBox || frameworkElement2 is ListBox)
				{
					e.Handled = true;
					return;
				}
				frameworkElement2 = VisualTreeHelper.GetParent(frameworkElement2) as FrameworkElement;
			}
		}
		try
		{
			DragMove();
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 750, StringDecryptor.Decode_3398());
		}
	}

	public void PerformMinimize()
	{
		if (bool_9)
		{
			return;
		}
		if (Class283.smethod_1536() || App.IsDisguised)
		{
			Class283.smethod_1520();
			return;
		}
		bool_9 = true;
		UpdateGlassWindowRegion(enabled: false);
		SetDwmGlassFrame(isExternalWindow: true);
		TransformGroup transformGroup = new TransformGroup();
		ScaleTransform value = new ScaleTransform(1.0, 1.0);
		TranslateTransform value2 = new TranslateTransform(0.0, 0.0);
		transformGroup.Children.Add(value);
		transformGroup.Children.Add(value2);
		grid.RenderTransformOrigin = new System.Windows.Point(0.5, 1.0);
		grid.RenderTransform = transformGroup;
		CubicEase easingFunction = new CubicEase
		{
			EasingMode = EasingMode.EaseIn
		};
		DoubleAnimation doubleAnimation = new DoubleAnimation(1.0, 0.75, TimeSpan.FromMilliseconds(160L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation, grid);
		Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(StringDecryptor.Decode_3399()));
		DoubleAnimation doubleAnimation2 = new DoubleAnimation(1.0, 0.75, TimeSpan.FromMilliseconds(160L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation2, grid);
		Storyboard.SetTargetProperty(doubleAnimation2, new PropertyPath(StringDecryptor.Decode_3400()));
		DoubleAnimation doubleAnimation3 = new DoubleAnimation(0.0, 45.0, TimeSpan.FromMilliseconds(160L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation3, grid);
		Storyboard.SetTargetProperty(doubleAnimation3, new PropertyPath(StringDecryptor.Decode_3401()));
		DoubleAnimation doubleAnimation4 = new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(160L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation4, grid);
		Storyboard.SetTargetProperty(doubleAnimation4, new PropertyPath(StringDecryptor.Decode_3402()));
		Storyboard obj = new Storyboard();
		obj.Children.Add(doubleAnimation);
		obj.Children.Add(doubleAnimation2);
		obj.Children.Add(doubleAnimation3);
		obj.Children.Add(doubleAnimation4);
		obj.Completed += delegate
		{
			base.WindowState = System.Windows.WindowState.Minimized;
			grid.RenderTransform = null;
			grid.Opacity = 1.0;
			SetDwmGlassFrame(isExternalWindow: false);
			bool_9 = false;
		};
		obj.Begin();
	}

	public void PlayRestoreAnimation()
	{
		if (bool_9 || (GuiOverlayManager.Instance.OverlayModeEnabled && GuiOverlayManager.Instance.OverlayShown))
		{
			return;
		}
		SetDwmGlassFrame(isExternalWindow: true);
		TransformGroup transformGroup = new TransformGroup();
		ScaleTransform value = new ScaleTransform(0.85, 0.85);
		TranslateTransform value2 = new TranslateTransform(0.0, 35.0);
		transformGroup.Children.Add(value);
		transformGroup.Children.Add(value2);
		grid.RenderTransformOrigin = new System.Windows.Point(0.5, 1.0);
		grid.RenderTransform = transformGroup;
		grid.Opacity = 0.0;
		CubicEase easingFunction = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		DoubleAnimation doubleAnimation = new DoubleAnimation(0.85, 1.0, TimeSpan.FromMilliseconds(180L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation, grid);
		Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(StringDecryptor.Decode_3399()));
		DoubleAnimation doubleAnimation2 = new DoubleAnimation(0.85, 1.0, TimeSpan.FromMilliseconds(180L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation2, grid);
		Storyboard.SetTargetProperty(doubleAnimation2, new PropertyPath(StringDecryptor.Decode_3400()));
		DoubleAnimation doubleAnimation3 = new DoubleAnimation(35.0, 0.0, TimeSpan.FromMilliseconds(180L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation3, grid);
		Storyboard.SetTargetProperty(doubleAnimation3, new PropertyPath(StringDecryptor.Decode_3401()));
		DoubleAnimation doubleAnimation4 = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(180L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation4, grid);
		Storyboard.SetTargetProperty(doubleAnimation4, new PropertyPath(StringDecryptor.Decode_3402()));
		Storyboard obj = new Storyboard();
		obj.Children.Add(doubleAnimation);
		obj.Children.Add(doubleAnimation2);
		obj.Children.Add(doubleAnimation3);
		obj.Children.Add(doubleAnimation4);
		obj.Completed += delegate
		{
			grid.RenderTransform = null;
			grid.Opacity = 1.0;
			SetDwmGlassFrame(isExternalWindow: true);
			if (ClientSettings.Instance.GlassMode)
			{
				UpdateGlassWindowRegion(enabled: true);
			}
		};
		obj.Begin();
	}

	internal void MinimizeButton_Click(object sender, RoutedEventArgs e)
	{
		e.Handled = true;
		if (Class283.smethod_1536() || App.IsDisguised)
		{
			Class283.smethod_1520();
		}
		else
		{
			PerformMinimize();
		}
	}

	internal void PowerButton_Click(object sender, RoutedEventArgs e)
	{
		if (enum1 == Enum1.enum1_2)
		{
			ShowExitConfirm();
		}
	}

	internal void OverlayConfirmCancel_Click(object sender, RoutedEventArgs e)
	{
		DismissOverlayConfirmModal();
	}

	internal void OverlayConfirmCancel_Click(object sender, MouseButtonEventArgs e)
	{
		DismissOverlayConfirmModal();
	}

	internal void ShowOverlayConfirm(string title, string description, string confirmText, Action onConfirm)
	{
		if (grid_4 == null)
		{
			onConfirm();
			return;
		}
		VectorHelper.smethod_4162(textBlock_1, title);
		VectorHelper.smethod_4162(textBlock_2, description);
		button_11.Content = VectorHelper.smethod_4148(confirmText);
		action = onConfirm;
		grid_4.Visibility = Visibility.Visible;
	}

	internal void ShowExitConfirm()
	{
		ShowOverlayConfirm(StringDecryptor.Decode_3403(), StringDecryptor.Decode_3404(), StringDecryptor.Decode_3405(), SafeExitApplication);
	}

	internal void ShowSelfDestructConfirm()
	{
		ShowOverlayConfirm(StringDecryptor.Decode_3406(), StringDecryptor.Decode_3407(), StringDecryptor.Decode_3408(), Class279.smethod_1507);
	}

	internal void OverlayConfirmAction_Click(object sender, RoutedEventArgs e)
	{
		Action? obj = action ?? new Action(SafeExitApplication);
		action = null;
		DismissOverlayConfirmModal();
		obj();
	}

	public void DismissOverlayConfirmModal()
	{
		if (grid_4 != null)
		{
			grid_4.Visibility = Visibility.Collapsed;
		}
		DismissConfigResetConfirmModal();
	}

	public void UpdateOverlayHeaderButtons()
	{
		bool overlayModeEnabled = GuiOverlayManager.Instance.OverlayModeEnabled;
		if (button_3 != null)
		{
			button_3.Visibility = ((!overlayModeEnabled) ? Visibility.Collapsed : Visibility.Visible);
		}
		if (button_2 != null)
		{
			button_2.Visibility = (overlayModeEnabled ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	internal void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		if (GuiOverlayManager.Instance.OverlayModeEnabled)
		{
			GuiOverlayManager.Instance.ToggleOverlayVisibility();
		}
		else
		{
			Close();
		}
	}

	internal void Tab_Changed(object sender, RoutedEventArgs e)
	{
		if (stackPanel_0 != null)
		{
			if (textBox_1 != null && !string.IsNullOrEmpty(textBox_1.Text))
			{
				textBox_1.Text = string.Empty;
			}
			stackPanel_0.Visibility = ((radioButton_0.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			stackPanel_2.Visibility = ((radioButton_1.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			stackPanel_3.Visibility = ((radioButton_2.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			stackPanel_4.Visibility = ((radioButton_3.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			dockPanel.Visibility = ((radioButton_4.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			if (grid_3 != null)
			{
				grid_3.Visibility = ((radioButton_6.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			}
			bool flag = (radioButton_5?.IsChecked == true);
			if (grid_2 != null)
			{
				grid_2.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			}
			bool valueOrDefault = radioButton_4.IsChecked == true;
			bool flag2 = radioButton_6.IsChecked == true || flag || valueOrDefault;
			if (valueOrDefault)
			{
				RefreshFriendsChipsUi();
			}
			if (scrollViewer != null)
			{
				scrollViewer.Visibility = (flag2 ? Visibility.Collapsed : Visibility.Visible);
			}
			if (border_2 != null)
			{
				border_2.Visibility = (flag2 ? Visibility.Collapsed : Visibility.Visible);
			}
			if (flag)
			{
				ShowCosmeticsTab();
			}
			else
			{
				StopCosmeticPreviews();
			}
			double value = 0.0;
			if (radioButton_0.IsChecked == true)
			{
				value = 0.0;
			}
			else if (radioButton_1.IsChecked == true)
			{
				value = 60.0;
			}
			else if (radioButton_2.IsChecked == true)
			{
				value = 120.0;
			}
			else if (radioButton_3.IsChecked == true)
			{
				value = 180.0;
			}
			else if (radioButton_4.IsChecked == true)
			{
				value = 240.0;
			}
			else if (flag)
			{
				value = 300.0;
			}
			else if (radioButton_6.IsChecked == true)
			{
				value = 360.0;
			}
			RadioButton radioButton = sender as RadioButton;
			if (radioButton != null)
			{
				SetTabTextColor(radioButton, active: true);
			}
			if (this.radioButton != null && this.radioButton != radioButton)
			{
				SetTabTextColor(this.radioButton, active: false);
			}
			this.radioButton = radioButton;
			DoubleAnimation animation = new DoubleAnimation
			{
				To = value,
				Duration = TimeSpan.FromSeconds(0.16),
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseInOut
				}
			};
			translateTransform.BeginAnimation(TranslateTransform.YProperty, animation);
		}
	}

	internal void SetTabTextColor(RadioButton tab, bool active)
	{
		if (tab.Content is TextBlock textBlock)
		{
			textBlock.Foreground = (active ? System.Windows.Media.Brushes.White : new SolidColorBrush(System.Windows.Media.Color.FromRgb(160, 160, 176)));
		}
	}

	internal void GitHubImage_Click(object sender, MouseButtonEventArgs e)
	{
		OpenUrl(StringDecryptor.Decode_3409());
	}

	internal void DiscordImage_Click(object sender, MouseButtonEventArgs e)
	{
		OpenUrl(StringDecryptor.Decode_810());
	}

	internal void OpenUrl(string url)
	{
		try
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = url,
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			System.Windows.MessageBox.Show(StringDecryptor.Decode_3410() + ex.Message, StringDecryptor.Decode_3411(), MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	public void ResetMainClientAreaAnimation()
	{
		if (border_0 == null)
		{
			return;
		}
		try
		{
			if (storyboard != null)
			{
				storyboard.Stop();
				storyboard = null;
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 1063, StringDecryptor.Decode_3412());
		}
		border_0.BeginAnimation(UIElement.OpacityProperty, null);
		border_0.RenderTransform = null;
		border_0.Opacity = 1.0;
		border_0.CacheMode = null;
	}

	public void PlayOverlayShowAnimation()
	{
		if (border_0 == null)
		{
			return;
		}
		ResetMainClientAreaAnimation();
		if (SuppressNextOverlayShowAnimation)
		{
			SuppressNextOverlayShowAnimation = false;
			return;
		}
		border_0.CacheMode = new BitmapCache(Math.Max(1.0, scaleTransform_1?.ScaleX ?? 1.0))
		{
			SnapsToDevicePixels = true
		};
		border_0.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
		TransformGroup transformGroup = new TransformGroup();
		ScaleTransform value = new ScaleTransform(0.6, 0.6);
		transformGroup.Children.Add(value);
		border_0.RenderTransform = transformGroup;
		border_0.Opacity = 0.0;
		Storyboard storyboard = new Storyboard();
		BackEase easingFunction = new BackEase
		{
			EasingMode = EasingMode.EaseOut,
			Amplitude = 0.35
		};
		CubicEase easingFunction2 = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		DoubleAnimation doubleAnimation = new DoubleAnimation(0.6, 1.0, TimeSpan.FromMilliseconds(260L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation, border_0);
		Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(StringDecryptor.Decode_3399()));
		DoubleAnimation doubleAnimation2 = new DoubleAnimation(0.6, 1.0, TimeSpan.FromMilliseconds(260L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation2, border_0);
		Storyboard.SetTargetProperty(doubleAnimation2, new PropertyPath(StringDecryptor.Decode_3400()));
		DoubleAnimation doubleAnimation3 = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(160L, 0L))
		{
			EasingFunction = easingFunction2
		};
		Storyboard.SetTarget(doubleAnimation3, border_0);
		Storyboard.SetTargetProperty(doubleAnimation3, new PropertyPath(StringDecryptor.Decode_3402()));
		storyboard.Children.Add(doubleAnimation);
		storyboard.Children.Add(doubleAnimation2);
		storyboard.Children.Add(doubleAnimation3);
		this.storyboard = storyboard;
		storyboard.Completed += delegate
		{
			if (this.storyboard == storyboard)
			{
				this.storyboard = null;
				border_0.CacheMode = null;
			}
		};
		storyboard.Begin();
	}

	public void PlayOverlayHideAnimation(Action onCompleted)
	{
		if (border_0 == null)
		{
			onCompleted?.Invoke();
			return;
		}
		try
		{
			if (this.storyboard != null)
			{
				this.storyboard.Stop();
				this.storyboard = null;
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3389(), 1144, StringDecryptor.Decode_3413());
		}
		border_0.RenderTransformOrigin = new System.Windows.Point(0.5, 0.5);
		TransformGroup transformGroup = new TransformGroup();
		ScaleTransform value = new ScaleTransform(1.0, 1.0);
		transformGroup.Children.Add(value);
		border_0.RenderTransform = transformGroup;
		Storyboard storyboard = new Storyboard();
		QuarticEase easingFunction = new QuarticEase
		{
			EasingMode = EasingMode.EaseIn
		};
		DoubleAnimation doubleAnimation = new DoubleAnimation(1.0, 0.9, TimeSpan.FromMilliseconds(200L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation, border_0);
		Storyboard.SetTargetProperty(doubleAnimation, new PropertyPath(StringDecryptor.Decode_3399()));
		DoubleAnimation doubleAnimation2 = new DoubleAnimation(1.0, 0.9, TimeSpan.FromMilliseconds(200L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation2, border_0);
		Storyboard.SetTargetProperty(doubleAnimation2, new PropertyPath(StringDecryptor.Decode_3400()));
		DoubleAnimation doubleAnimation3 = new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(150L, 0L))
		{
			EasingFunction = easingFunction
		};
		Storyboard.SetTarget(doubleAnimation3, border_0);
		Storyboard.SetTargetProperty(doubleAnimation3, new PropertyPath(StringDecryptor.Decode_3402()));
		storyboard.Children.Add(doubleAnimation);
		storyboard.Children.Add(doubleAnimation2);
		storyboard.Children.Add(doubleAnimation3);
		this.storyboard = storyboard;
		storyboard.Completed += delegate
		{
			if (this.storyboard == storyboard)
			{
				this.storyboard = null;
			}
			onCompleted?.Invoke();
		};
		storyboard.Begin();
	}

	internal void AppTitleIcon_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (Random.Shared.NextDouble() < 0.01)
		{
			Class946.smethod_4527();
		}
	}

	internal void GuiSoundToggle_Changed(object sender, RoutedEventArgs e)
	{
		if (!bool_11)
		{
			bool valueOrDefault = checkBox.IsChecked == true;
			ClientSettings.Instance.method_2569(StringDecryptor.Decode_2742(), valueOrDefault);
			dropdownClickGui?.UpdateSettingValue(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2742(), valueOrDefault);
			Class946.smethod_4515(valueOrDefault);
		}
	}

	internal void ApplyDiscordPresence()
	{
		if (class7.method_40(StringDecryptor.Decode_2361()))
		{
			if (!bool_15)
			{
				Class247.smethod_1373(_detectedVersion ?? string.Empty);
				bool_15 = true;
			}
		}
		else if (bool_15)
		{
			Class247.smethod_1374();
			bool_15 = false;
		}
	}

	internal void ApplyStreamProtect()
	{
		Class283.smethod_1516(this, RestoreMainWindowVisibility);
		Class283.smethod_1517(class7.method_40(StringDecryptor.Decode_2349()));
		Class699.smethod_3358();
		Class720.smethod_3486();
		Class294.smethod_1578();
		ModuleCard moduleCardById = GetModuleCardById(StringDecryptor.Decode_2349());
		if (moduleCardById != null)
		{
			moduleCardById.HasError = Class283.smethod_1530();
		}
	}

	internal void RestoreMainWindowVisibility()
	{
		ShowScreen(enum1);
	}

	internal void ApplySystemTray()
	{
		Class289.smethod_1538(this);
		Class289.smethod_1539(class7.method_40(StringDecryptor.Decode_2357()));
	}

	internal void ApplyDeviceIDSpoofer()
	{
		if (moduleCard_4 == null || comboBox_3 == null)
		{
			return;
		}
		bool @bool = moduleCard_4.IsChecked == true;
		int selectedIndex = comboBox_3.SelectedIndex;
		bool bool_1 = selectedIndex == 0;
		bool bool_2 = selectedIndex == 1;
		task = task.ContinueWith(delegate
		{
			try
			{
				Class238.smethod_1346(@bool, string.Empty, bool_2, bool_1);
			}
			catch (Exception)
			{
			}
		}, TaskScheduler.Default);
	}

	internal void SpooferModeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!bool_11 && comboBox_3.SelectedItem != null)
		{
			int selectedIndex = comboBox_3.SelectedIndex;
			class7.method_46(StringDecryptor.Decode_115(), StringDecryptor.Decode_229(), selectedIndex);
			ApplyDeviceIDSpoofer();
		}
	}

	public MainWindow()
	{
		Class955.smethod_4548();
		VectorHelper.smethod_4154();
		VectorHelper.smethod_4144(delegate
		{
			base.Dispatcher.BeginInvoke((Action)delegate
			{
				VectorHelper.smethod_4163(this);
			});
		});
		InitializeComponent();
		BuildModuleCards();
		InitLanguageCombo();
		HookOverlayScaleSlider();
		BuildExtraSettings();
		OverlayTextBoxHelper.Attach(textBox_1, null, delegate
		{
			textBox_1.Text = string.Empty;
			Keyboard.ClearFocus();
		});
		OverlayTextBoxHelper.Attach(textBox_8, ExecuteCreateProfile);
		if (App.IsDisguised)
		{
			base.Title = StringDecryptor.Decode_3064();
			base.Icon = null;
		}
		ApplyGuiThemeFromConfig();
		bool externalOverlayGui = ClientSettings.Instance.ExternalOverlayGui;
		double overlayScale = ClientSettings.Instance.OverlayScale;
		string hotkey = class7.method_30(StringDecryptor.Decode_2053(), StringDecryptor.Decode_55());
		GuiOverlayManager.OverlayBackground background = GuiOverlayManager.ReadBackground();
		bool overlayBlockGameInput = ClientSettings.Instance.OverlayBlockGameInput;
		GuiOverlayManager.Instance.Initialize(this, externalOverlayGui, overlayScale, hotkey, background, overlayBlockGameInput);
		UpdateOverlayHeaderButtons();
		if (Class915.bool_0)
		{
			Class915.smethod_4225();
		}
		UtilityHelper.smethod_3997();
		GamepadNavigator.Start();
		Class866.smethod_4065();
		Class283.smethod_1516(this);
		Class283.smethod_1528(delegate(bool hasError)
		{
			base.Dispatcher.Invoke(delegate
			{
				ModuleCard moduleCardById = GetModuleCardById(StringDecryptor.Decode_2349());
				if (moduleCardById != null)
				{
					moduleCardById.HasError = hasError;
				}
			});
		});
		Class289.smethod_1538(this);
		ConcurrentQueue.smethod_4625().method_2460(delegate(string moduleName, bool enabled)
		{
			if (enabled || !Class955.smethod_4549())
			{
				if (!base.Dispatcher.CheckAccess())
				{
					base.Dispatcher.BeginInvoke((Action)delegate
					{
						SyncCardStateFromModule(moduleName, enabled);
					});
				}
				else
				{
					SyncCardStateFromModule(moduleName, enabled);
				}
			}
		});
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			MainWindow_Loaded(this, new RoutedEventArgs());
		}, DispatcherPriority.Loaded);
		base.ContentRendered += delegate
		{
			UpdateTaskbarVisibility();
			UpdateWindowRegion();
		};
		base.Closing += delegate
		{
			OnWindowClosing();
		};
		base.IsVisibleChanged += delegate
		{
			if (base.Visibility == Visibility.Visible)
			{
				UpdateTaskbarVisibility();
				UpdateWindowRegion();
			}
			else
			{
				UpdateTaskbarVisibility();
			}
		};
		base.StateChanged += delegate
		{
			if (base.WindowState == System.Windows.WindowState.Normal)
			{
				UpdateTaskbarVisibility();
				PlayRestoreAnimation();
				UpdateWindowRegion();
			}
		};
		base.SizeChanged += delegate
		{
			UpdateWindowRegion();
		};
		AddHandler(ModuleCard.ResetClickedEvent, new RoutedEventHandler(OnModuleCardResetClicked));
		base.PreviewMouseDown += MainWindow_PreviewMouseDown;
		if (comboBox_3 != null)
		{
			comboBox_3.DropDownOpened += OnComboBoxDropDownOpened;
		}
		PopupRepositionManager.Initialize(this);
		EventManager.RegisterClassHandler(typeof(Popup), FrameworkElement.LoadedEvent, (RoutedEventHandler)delegate(object P_0, RoutedEventArgs P_1)
		{
			if (P_0 is Popup popup)
			{
				popup.Opened -= Popup_Opened;
				popup.Opened += Popup_Opened;
				popup.Closed -= Popup_Closed;
				popup.Closed += Popup_Closed;
				popup.Unloaded -= Popup_Unloaded;
				popup.Unloaded += Popup_Unloaded;
				if (popup.IsOpen)
				{
					PopupRepositionManager.RegisterOpenPopup(popup);
					ApplyPopupAffinity(popup);
				}
			}
		});
		EventManager.RegisterClassHandler(typeof(ComboBox), FrameworkElement.LoadedEvent, (RoutedEventHandler)delegate(object sender, RoutedEventArgs e)
		{
			if (sender is ComboBox comboBox)
			{
				comboBox.DropDownOpened -= OnComboBoxDropDownOpened;
				comboBox.DropDownOpened += OnComboBoxDropDownOpened;
				Popup popup = FindPopup(comboBox);
				if (popup != null)
				{
					popup.Placement = PlacementMode.Custom;
					popup.CustomPopupPlacementCallback = PlaceComboBoxPopupBelow;
				}
			}
		});
		loadingPage.OnRetryRequested += delegate
		{
			if (Class973.sproperty_17.method_2389() != null)
			{
				DismissOverlayConfirmModal();
				ResetMainClientAreaAnimation();
				GuiOverlayManager.Instance.InvalidateScaleCache();
				Class973.sproperty_17.method_2392();
			}
		};
		loadingPage.OnSwitchVersionRequested += delegate
		{
			ShowScreen(Enum1.enum1_1);
		};
		unsupportedVersionPage.OnRetryRequested += delegate
		{
			if (Class973.sproperty_17.method_2389() != null)
			{
				DismissOverlayConfirmModal();
				ResetMainClientAreaAnimation();
				GuiOverlayManager.Instance.InvalidateScaleCache();
				Class973.sproperty_17.method_2392();
			}
		};
		unsupportedVersionPage.OnSwitchVersionRequested += delegate
		{
			ShowScreen(Enum1.enum1_1);
		};
		versionSwitchPage.OnBackRequested += delegate
		{
			Class15 @class = Class16.smethod_58();
			if (@class == null || @class.property_4 == null || !@class.method_58())
			{
				ShowScreen(Enum1.enum1_0);
				unsupportedVersionPage.SetVersionInfo(@class?.property_4 ?? StringDecryptor.Decode_0());
			}
			else
			{
				ShowScreen(Enum1.enum1);
				loadingPage.SetStatus(StringDecryptor.Decode_0());
				loadingPage.SetSubStatus(StringDecryptor.Decode_0());
			}
		};
		Class973.sproperty_17.method_2384(OnHookStateChanged);
		Class973.sproperty_17.method_2386(OnScanProgressChanged);
		Class841.smethod_3928().method_2065(delegate
		{
			if (base.Dispatcher.CheckAccess())
			{
				RefreshFriendsChipsUi();
			}
			else
			{
				base.Dispatcher.BeginInvoke(new Action(RefreshFriendsChipsUi));
			}
		});
		Class307.action_1 = delegate(bool newState)
		{
			Class64 CS_0024_003C_003E8__locals5 = new Class64();
			CS_0024_003C_003E8__locals5.mainWindow = this;
			CS_0024_003C_003E8__locals5.@bool = newState;
			if (base.Dispatcher.CheckAccess())
			{
				CS_0024_003C_003E8__locals5.method_158();
			}
			else
			{
				base.Dispatcher.BeginInvoke((Action)delegate
				{
					ModuleCard moduleCardById = CS_0024_003C_003E8__locals5.mainWindow.GetModuleCardById(StringDecryptor.Decode_1007());
					if (moduleCardById != null)
					{
						moduleCardById.IsChecked = CS_0024_003C_003E8__locals5.@bool;
					}
				});
			}
		};
		InitializeClickGui();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	public void InitializeComponent()
	{
		if (!bool_17)
		{
			bool_17 = true;
			Uri resourceLocator = new Uri(StringDecryptor.Decode_3414(), UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	internal Delegate _CreateDelegate(Type delegateType, string handler)
	{
		return Delegate.CreateDelegate(delegateType, this, handler);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			((MainWindow)target).MouseLeftButtonDown += Window_Move;
			break;
		case 4:
			grid = (Grid)target;
			break;
		case 5:
			scaleTransform = (ScaleTransform)target;
			break;
		case 6:
			loadingPage = (LoadingPage)target;
			break;
		case 7:
			unsupportedVersionPage = (UnsupportedVersionPage)target;
			break;
		case 8:
			versionSwitchPage = (VersionSwitchPage)target;
			break;
		case 9:
			grid_0 = (Grid)target;
			break;
		case 10:
			scaleTransform_0 = (ScaleTransform)target;
			break;
		case 11:
			dropdownClickGui = (DropdownClickGui)target;
			break;
		case 12:
			border = (Border)target;
			break;
		case 13:
			border_0 = (Border)target;
			border_0.SizeChanged += MainClientArea_SizeChanged;
			break;
		case 14:
			scaleTransform_1 = (ScaleTransform)target;
			break;
		case 15:
			border_1 = (Border)target;
			break;
		case 16:
			image = (System.Windows.Controls.Image)target;
			image.MouseLeftButtonDown += AppTitleIcon_MouseLeftButtonDown;
			break;
		case 17:
			dropShadowEffect = (DropShadowEffect)target;
			break;
		case 18:
			border_2 = (Border)target;
			break;
		case 19:
			textBox_1 = (TextBox)target;
			textBox_1.TextChanged += ModuleSearchBox_TextChanged;
			textBox_1.KeyDown += ModuleSearchBox_KeyDown;
			break;
		case 20:
			textBlock = (TextBlock)target;
			break;
		case 21:
			button = (Button)target;
			button.Click += ModuleSearchClearBtn_Click;
			break;
		case 22:
			button_0 = (Button)target;
			button_0.Click += OverlayEditHudBtn_Click;
			break;
		case 23:
			button_1 = (Button)target;
			button_1.Click += OverlaySwitchToClickGuiBtn_Click;
			break;
		case 24:
			button_2 = (Button)target;
			button_2.Click += MinimizeButton_Click;
			break;
		case 25:
			button_3 = (Button)target;
			button_3.Click += PowerButton_Click;
			break;
		case 26:
			button_4 = (Button)target;
			button_4.Click += CloseButton_Click;
			break;
		case 27:
			contentControl = (ContentControl)target;
			break;
		case 28:
			grid_1 = (Grid)target;
			break;
		case 29:
			border_3 = (Border)target;
			break;
		case 30:
			translateTransform = (TranslateTransform)target;
			break;
		case 31:
			radioButton_0 = (RadioButton)target;
			radioButton_0.Checked += Tab_Changed;
			break;
		case 32:
			radioButton_1 = (RadioButton)target;
			radioButton_1.Checked += Tab_Changed;
			break;
		case 33:
			radioButton_2 = (RadioButton)target;
			radioButton_2.Checked += Tab_Changed;
			break;
		case 34:
			radioButton_3 = (RadioButton)target;
			radioButton_3.Checked += Tab_Changed;
			break;
		case 35:
			radioButton_4 = (RadioButton)target;
			radioButton_4.Checked += Tab_Changed;
			break;
		case 36:
			radioButton_5 = (RadioButton)target;
			radioButton_5.Checked += Tab_Changed;
			break;
		case 37:
			radioButton_6 = (RadioButton)target;
			radioButton_6.Checked += Tab_Changed;
			break;
		case 38:
			((Border)target).MouseLeftButtonDown += GitHubImage_Click;
			break;
		case 39:
			image_0 = (System.Windows.Controls.Image)target;
			break;
		case 40:
			rectangle = (System.Windows.Shapes.Rectangle)target;
			break;
		case 41:
			((Border)target).MouseLeftButtonDown += DiscordImage_Click;
			break;
		case 42:
			image_1 = (System.Windows.Controls.Image)target;
			break;
		case 43:
			scrollViewer = (ScrollViewer)target;
			scrollViewer.PreviewMouseWheel += MainScrollViewer_PreviewMouseWheel;
			break;
		case 44:
			stackPanel = (StackPanel)target;
			break;
		case 45:
			stackPanel_0 = (StackPanel)target;
			break;
		case 46:
			moduleCard = (ModuleCard)target;
			break;
		case 47:
			textBox_2 = (TextBox)target;
			break;
		case 48:
			stackPanel_1 = (StackPanel)target;
			break;
		case 49:
			stackPanel_2 = (StackPanel)target;
			break;
		case 50:
			moduleCard_0 = (ModuleCard)target;
			break;
		case 51:
			textBox_3 = (TextBox)target;
			break;
		case 52:
			moduleCard_1 = (ModuleCard)target;
			break;
		case 53:
			textBox_4 = (TextBox)target;
			break;
		case 54:
			textBox_5 = (TextBox)target;
			break;
		case 55:
			stackPanel_3 = (StackPanel)target;
			break;
		case 56:
			stackPanel_4 = (StackPanel)target;
			break;
		case 57:
			moduleCard_2 = (ModuleCard)target;
			break;
		case 58:
			colorCanvas = (Xceed.Wpf.Toolkit.ColorCanvas)target;
			colorCanvas.SelectedColorChanged += ThemeColorCanvas_SelectedColorChanged;
			colorCanvas.Loaded += ThemeColorCanvas_Loaded;
			break;
		case 59:
			checkBox = (CheckBox)target;
			checkBox.Checked += GuiSoundToggle_Changed;
			checkBox.Unchecked += GuiSoundToggle_Changed;
			break;
		case 60:
			checkBox_0 = (CheckBox)target;
			checkBox_0.Checked += GlassModeCheck_Changed;
			checkBox_0.Unchecked += GlassModeCheck_Changed;
			break;
		case 61:
			checkBox_1 = (CheckBox)target;
			checkBox_1.Checked += AnimatedGradientCheck_Changed;
			checkBox_1.Unchecked += AnimatedGradientCheck_Changed;
			break;
		case 62:
			textBox_6 = (TextBox)target;
			break;
		case 63:
			checkBox_2 = (CheckBox)target;
			checkBox_2.Checked += AllowSharedKeybindsCheck_Changed;
			checkBox_2.Unchecked += AllowSharedKeybindsCheck_Changed;
			break;
		case 64:
			comboBox = (ComboBox)target;
			comboBox.SelectionChanged += LanguageCombo_SelectionChanged;
			break;
		case 65:
			textBox_7 = (TextBox)target;
			break;
		case 66:
			button_5 = (Button)target;
			button_5.Click += SelfDestructButton_Click;
			break;
		case 67:
			moduleCard_3 = (ModuleCard)target;
			break;
		case 68:
			comboBox_0 = (ComboBox)target;
			comboBox_0.SelectionChanged += DisplayModeCombo_SelectionChanged;
			break;
		case 69:
			stackPanel_5 = (StackPanel)target;
			break;
		case 70:
			stackPanel_6 = (StackPanel)target;
			break;
		case 71:
			textBlock_0 = (TextBlock)target;
			break;
		case 72:
			slider_0 = (Slider)target;
			slider_0.ValueChanged += OverlayScaleSlider_ValueChanged;
			slider_0.AddHandler(Thumb.DragStartedEvent, new DragStartedEventHandler(OverlayScaleSlider_DragStarted));
			slider_0.AddHandler(Thumb.DragCompletedEvent, new DragCompletedEventHandler(OverlayScaleSlider_DragCompleted));
			break;
		case 73:
			comboBox_1 = (ComboBox)target;
			comboBox_1.SelectionChanged += OverlayBackgroundCombo_SelectionChanged;
			break;
		case 74:
			checkBox_3 = (CheckBox)target;
			checkBox_3.Checked += OverlayBlockMovementCheck_Changed;
			checkBox_3.Unchecked += OverlayBlockMovementCheck_Changed;
			break;
		case 75:
			comboBox_2 = (ComboBox)target;
			comboBox_2.SelectionChanged += VisualsTargetCombo_SelectionChanged;
			break;
		case 76:
			moduleCard_4 = (ModuleCard)target;
			break;
		case 77:
			comboBox_3 = (ComboBox)target;
			comboBox_3.SelectionChanged += SpooferModeCombo_SelectionChanged;
			break;
		case 78:
			grid_2 = (Grid)target;
			break;
		case 79:
			contentControl_0 = (ContentControl)target;
			break;
		case 80:
			dockPanel = (DockPanel)target;
			break;
		case 81:
			contentControl_1 = (ContentControl)target;
			break;
		case 82:
			contentControl_2 = (ContentControl)target;
			break;
		case 83:
			contentControl_3 = (ContentControl)target;
			break;
		case 84:
			grid_3 = (Grid)target;
			break;
		case 85:
			textBox_8 = (TextBox)target;
			textBox_8.KeyDown += NewProfileNameBox_KeyDown;
			break;
		case 86:
			button_6 = (Button)target;
			button_6.Click += CreateProfileBtn_Click;
			break;
		case 87:
			stackPanel_7 = (StackPanel)target;
			break;
		case 88:
			button_7 = (Button)target;
			button_7.Click += ImportConfigBtn_Click;
			break;
		case 89:
			button_8 = (Button)target;
			button_8.Click += ReloadConfigBtn_Click;
			break;
		case 90:
			button_9 = (Button)target;
			button_9.Click += OpenConfigFolderBtn_Click;
			break;
		case 91:
			grid_4 = (Grid)target;
			break;
		case 92:
			((Border)target).MouseDown += OverlayConfirmCancel_Click;
			break;
		case 93:
			scaleTransform_2 = (ScaleTransform)target;
			break;
		case 94:
			textBlock_1 = (TextBlock)target;
			break;
		case 95:
			textBlock_2 = (TextBlock)target;
			break;
		case 96:
			button_10 = (Button)target;
			button_10.Click += OverlayConfirmCancel_Click;
			break;
		case 97:
			button_11 = (Button)target;
			button_11.Click += OverlayConfirmAction_Click;
			break;
		case 98:
			grid_5 = (Grid)target;
			break;
		case 99:
			((Border)target).MouseDown += ConfigResetConfirmCancel_Click;
			break;
		case 100:
			textBlock_3 = (TextBlock)target;
			break;
		case 101:
			textBlock_4 = (TextBlock)target;
			break;
		case 102:
			button_12 = (Button)target;
			button_12.Click += ConfigResetConfirmCancel_Click;
			break;
		case 103:
			button_13 = (Button)target;
			button_13.Click += ConfigResetConfirmAction_Click;
			break;
		default:
			bool_17 = true;
			break;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IStyleConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 2:
		{
			EventSetter eventSetter = new EventSetter();
			eventSetter.Event = UIElement.PreviewMouseLeftButtonDownEvent;
			eventSetter.Handler = new MouseButtonEventHandler(CustomSlider_PreviewMouseLeftButtonDown);
			((Style)target).Setters.Add(eventSetter);
			eventSetter = new EventSetter();
			eventSetter.Event = UIElement.PreviewMouseMoveEvent;
			eventSetter.Handler = new MouseEventHandler(CustomSlider_PreviewMouseMove);
			((Style)target).Setters.Add(eventSetter);
			eventSetter = new EventSetter();
			eventSetter.Event = UIElement.PreviewMouseLeftButtonUpEvent;
			eventSetter.Handler = new MouseButtonEventHandler(CustomSlider_PreviewMouseLeftButtonUp);
			((Style)target).Setters.Add(eventSetter);
			break;
		}
		case 3:
			((Button)target).Click += ThemeResetButton_Click;
			break;
		}
	}
}
