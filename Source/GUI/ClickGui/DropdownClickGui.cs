using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Cosmetics;
using TorioClient.GUI.Players;
using TorioClient.GUI.Settings;
using ns0;
using ns10;
using ns13;
using ns14;
using ns15;
using ns3;
using ns4;
using ns6;
using ns7;
using ns8;
using ns9;

namespace TorioClient.GUI.ClickGui;

public class DropdownClickGui : UserControl, IComponentConnector
{
	internal Dictionary<string, CategoryPanelControl> _moduleToPanel = new Dictionary<string, CategoryPanelControl>();

	public const double GlassCornerRadius = 8.0;

	internal const double HubBaseScale = 1.12;

	internal TextBlock? _languageText;

	internal bool _locHooked;

	internal StackPanel? _hubCard;

	internal Border? _accentPreview;

	internal TextBox? _accentHexBox;

	internal bool _updatingAccentUi;

	internal const double HubControlHeight = 26.0;

	internal static readonly string[] AccentPresets = new string[15]
	{
		StringDecryptor.Decode_851(),
		StringDecryptor.Decode_2784(),
		StringDecryptor.Decode_2785(),
		StringDecryptor.Decode_2786(),
		StringDecryptor.Decode_2787(),
		StringDecryptor.Decode_2788(),
		StringDecryptor.Decode_2789(),
		StringDecryptor.Decode_2790(),
		StringDecryptor.Decode_2791(),
		StringDecryptor.Decode_2792(),
		StringDecryptor.Decode_2793(),
		StringDecryptor.Decode_2794(),
		StringDecryptor.Decode_2795(),
		StringDecryptor.Decode_2796(),
		StringDecryptor.Decode_869()
	};

	internal const double AccentSwatchSize = 22.0;

	internal List<(Border Swatch, string Hex)> _accentSwatches = new List<(Border, string)>();

	internal Border? _accentCustomButton;

	internal AccentColorPicker? _accentPicker;

	internal FrameworkElement? _accentAnchor;

	internal Func<bool>? _closeAccentOnBack;

	internal bool _hiddenWhileOpen;

	internal static readonly (string KeyName, string DisplayName)[] ExtraKeybinds = new(string, string)[12]
	{
		(StringDecryptor.Decode_1186(), StringDecryptor.Decode_2797()),
		(StringDecryptor.Decode_1187(), StringDecryptor.Decode_2798()),
		(StringDecryptor.Decode_2799(), StringDecryptor.Decode_2800()),
		(StringDecryptor.Decode_2053(), StringDecryptor.Decode_2801()),
		(StringDecryptor.Decode_2802(), StringDecryptor.Decode_2803()),
		(StringDecryptor.Decode_83(), StringDecryptor.Decode_2804()),
		(StringDecryptor.Decode_84(), StringDecryptor.Decode_2805()),
		(StringDecryptor.Decode_86(), StringDecryptor.Decode_2806()),
		(StringDecryptor.Decode_80(), StringDecryptor.Decode_2807()),
		(StringDecryptor.Decode_79(), StringDecryptor.Decode_2808()),
		(StringDecryptor.Decode_76(), StringDecryptor.Decode_2809()),
		(StringDecryptor.Decode_75(), StringDecryptor.Decode_2810())
	};

	internal const double TopBarGap = 8.0;

	internal Class7? _config;

	internal string? _hubTabBeforeHide;

	internal bool _hubHighlightPlaced;

	internal CosmeticsView? _hubCosmetics;

	internal string? _hubTab;

	internal Canvas PanelsCanvas;

	internal CategoryPanelControl CombatPanel;

	internal CategoryPanelControl MovementPanel;

	internal CategoryPanelControl VisualPanel;

	internal CategoryPanelControl UtilityPanel;

	internal CategoryPanelControl ClientPanel;

	internal StackPanel TopBarHost;

	internal Border TopBarBorder;

	internal Border TopBarIconTile;

	internal Image TopBarIcon;

	internal Border SearchBoxBorder;

	internal TextBlock SearchPlaceholder;

	internal TextBox SearchInputBox;

	internal Button SearchClearButton;

	internal Button TopBarCosmeticsButton;

	internal Button TopBarFriendsButton;

	internal Button TopBarConfigButton;

	internal Button TopBarSettingsButton;

	internal Button EditHudButton;

	internal Button BackToModernButton;

	internal Button PowerButton;

	internal Grid HubOverlay;

	internal Border HubBackdrop;

	internal Border HubFlyout;

	internal Image HubTitleIcon;

	internal Border HubTabHighlight;

	internal TranslateTransform HubTabHighlightTransform;

	internal Button HubTabCosmetics;

	internal Button HubTabFriends;

	internal Button HubTabConfig;

	internal Button HubTabSettings;

	internal Button HubCloseButton;

	internal ContentControl HubCosmeticsHost;

	internal DockPanel HubFriendsPage;

	internal ContentControl HubSearchHost;

	internal ScrollViewer HubFriendsScroll;

	internal ContentControl HubFriendsHost;

	internal ContentControl HubNameSpoofHost;

	internal DockPanel HubSettingsPage;

	internal StackPanel HubSettingsStack;

	internal Grid HubConfigPage;

	internal TextBlock NewProfilePlaceholder;

	internal TextBox NewProfileInputBox;

	internal Button CreateProfileButton;

	internal StackPanel ConfigProfilesContainer;

	internal Grid HubPopupLayer;

	internal ContentControl HubPopupHost;

	internal bool _contentLoaded;

	public TextBox SearchBox => SearchInputBox;

	public bool SuppressNextOpenAnimation { get; set; }

	internal static IEnumerable<(string KeyName, string DisplayName)> KnownKeybinds => (from m in ModuleCatalog.All
		where m.Key != ModuleKey.None
		select (KeyName: m.KeyName, Name: m.Name)).Concat(ExtraKeybinds);

	public event Action? SwitchToModernRequested;

	public event Action? EditHudRequested;

	public event Action<string, bool>? ModuleStateToggled;

	public event Action? PanelBoundsChanged;

	public event Action<string>? ProfileSwitched;

	public event Action? PowerButtonClicked;

	public event Action? SelfDestructRequested;

	public event Action<string, string, object>? ModuleSettingChanged;

	public event Action<string, string>? ModuleKeybindChanged;

	public event Action<string>? ModuleResetRequested;

	public event Action<string, string?>? ProfileActionRequested;

	public DropdownClickGui()
	{
		InitializeComponent();
		VectorHelper.smethod_4162(CombatPanel.CategoryTitleText, StringDecryptor.Decode_2713());
		CombatPanel.CategoryIconSource = new BitmapImage(new Uri(StringDecryptor.Decode_2714()));
		VectorHelper.smethod_4162(MovementPanel.CategoryTitleText, StringDecryptor.Decode_2715());
		MovementPanel.CategoryIconSource = new BitmapImage(new Uri(StringDecryptor.Decode_2716()));
		VectorHelper.smethod_4162(VisualPanel.CategoryTitleText, StringDecryptor.Decode_2717());
		VisualPanel.CategoryIconSource = new BitmapImage(new Uri(StringDecryptor.Decode_2718()));
		VectorHelper.smethod_4162(UtilityPanel.CategoryTitleText, StringDecryptor.Decode_2719());
		UtilityPanel.CategoryIconSource = new BitmapImage(new Uri(StringDecryptor.Decode_2720()));
		VectorHelper.smethod_4162(ClientPanel.CategoryTitleText, StringDecryptor.Decode_2721());
		ClientPanel.CategoryIconSource = new BitmapImage(new Uri(StringDecryptor.Decode_2722()));
		if (!_locHooked)
		{
			_locHooked = true;
			VectorHelper.smethod_4144(OnLanguageChanged);
		}
		CombatPanel.ModuleToggled += OnPanelModuleToggled;
		MovementPanel.ModuleToggled += OnPanelModuleToggled;
		VisualPanel.ModuleToggled += OnPanelModuleToggled;
		UtilityPanel.ModuleToggled += OnPanelModuleToggled;
		ClientPanel.ModuleToggled += OnPanelModuleToggled;
		CombatPanel.ModuleResetRequested += OnPanelModuleResetRequested;
		MovementPanel.ModuleResetRequested += OnPanelModuleResetRequested;
		VisualPanel.ModuleResetRequested += OnPanelModuleResetRequested;
		UtilityPanel.ModuleResetRequested += OnPanelModuleResetRequested;
		ClientPanel.ModuleResetRequested += OnPanelModuleResetRequested;
		CombatPanel.PanelBoundsChanged += delegate
		{
			this.PanelBoundsChanged?.Invoke();
		};
		MovementPanel.PanelBoundsChanged += delegate
		{
			this.PanelBoundsChanged?.Invoke();
		};
		VisualPanel.PanelBoundsChanged += delegate
		{
			this.PanelBoundsChanged?.Invoke();
		};
		UtilityPanel.PanelBoundsChanged += delegate
		{
			this.PanelBoundsChanged?.Invoke();
		};
		ClientPanel.PanelBoundsChanged += delegate
		{
			this.PanelBoundsChanged?.Invoke();
		};
		CategoryPanelControl[] array = new CategoryPanelControl[5] { CombatPanel, MovementPanel, VisualPanel, UtilityPanel, ClientPanel };
		foreach (CategoryPanelControl panel in array)
		{
			panel.MinTop = TopBarClearance;
			panel.SizeChanged += delegate(object _, SizeChangedEventArgs e)
			{
				if (e.WidthChanged)
				{
					panel.KeepClearOfTopBar();
				}
			};
		}
		PanelsCanvas.SizeChanged += delegate
		{
			KeepPanelsClearOfTopBar();
		};
		TopBarHost.SizeChanged += delegate
		{
			KeepPanelsClearOfTopBar();
		};
		OverlayTextBoxHelper.SetCaretOffsetX(SearchInputBox, -1.5);
		OverlayTextBoxHelper.Attach(SearchInputBox, delegate
		{
			PerformSearch(SearchInputBox.Text);
			Keyboard.ClearFocus();
		}, delegate
		{
			SearchInputBox.Text = string.Empty;
			Keyboard.ClearFocus();
			PerformSearch(string.Empty);
		});
		OverlayTextBoxHelper.Attach(NewProfileInputBox, delegate
		{
			PerformCreateProfile();
		}, delegate
		{
			NewProfileInputBox.Text = StringDecryptor.Decode_0();
		});
		base.PreviewMouseDown += delegate(object s, MouseButtonEventArgs e)
		{
			if (OverlayTextBoxHelper.IsListening)
			{
				TextBox activeBox = OverlayTextBoxHelper.ActiveBox;
				if (activeBox != null)
				{
					if (e.OriginalSource is DependencyObject dependencyObject)
					{
						bool flag = false;
						for (DependencyObject dependencyObject2 = dependencyObject; dependencyObject2 != null; dependencyObject2 = VisualTreeHelper.GetParent(dependencyObject2))
						{
							if (dependencyObject2 == activeBox)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							OverlayTextBoxHelper.StopListening();
							Keyboard.ClearFocus();
						}
					}
				}
				else
				{
					OverlayTextBoxHelper.StopListening();
					Keyboard.ClearFocus();
				}
			}
		};
		PanelsCanvas.MouseDown += delegate
		{
			OverlayTextBoxHelper.StopListening();
			Keyboard.ClearFocus();
			CloseFlyouts();
		};
		base.IsVisibleChanged += delegate
		{
			if (base.IsVisible)
			{
				bool flag = !SuppressNextOpenAnimation && !_hiddenWhileOpen;
				SuppressNextOpenAnimation = false;
				_hiddenWhileOpen = false;
				if (flag)
				{
					PlayOpenAnimation();
				}
				RestoreHubAfterShow(flag);
				FitCornersSoon();
			}
			else
			{
				_hiddenWhileOpen = GuiOverlayManager.Instance.OverlayShown;
				OverlayTextBoxHelper.StopListening();
				_hubTabBeforeHide = ((HubOverlay.Visibility == Visibility.Visible) ? _hubTab : null);
				CloseFlyouts();
			}
			this.PanelBoundsChanged?.Invoke();
		};
	}

	public void ApplyGlassMode(bool glass)
	{
		Color panel;
		Color header;
		Color item;
		Color itemHover;
		Color settings;
		Color color;
		Color color2;
		Color color3;
		Color color4;
		Color color5;
		if (glass)
		{
			panel = Argb(26, 10, 10, 20);
			header = Argb(38, 16, 16, 34);
			item = Argb(12, 14, 14, 24);
			itemHover = Argb(48, 37, 37, 62);
			settings = Argb(20, 6, 6, 16);
			color = Argb(51, 16, 19, 27);
			color2 = Argb(26, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			color3 = Argb(64, 17, 20, 29);
			color4 = Argb(48, 11, 13, 19);
			color5 = Argb(31, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		}
		else
		{
			Color color6 = Theme(StringDecryptor.Decode_853(), Argb(200, 10, 10, 15));
			Color color7 = Theme(StringDecryptor.Decode_854(), Argb(180, 18, 18, 26));
			Color color8 = Theme(StringDecryptor.Decode_855(), Argb(160, 26, 26, 36));
			panel = color6;
			header = color7;
			item = Colors.Transparent;
			itemHover = color8;
			settings = color7;
			color = color6;
			color2 = color8;
			color3 = color6;
			color4 = color7;
			color5 = color8;
		}
		CategoryPanelControl[] array = new CategoryPanelControl[5] { CombatPanel, MovementPanel, VisualPanel, UtilityPanel, ClientPanel };
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.ApplyPalette(panel, header, item, itemHover, settings);
		}
		if (!glass)
		{
			FitCornersSoon();
		}
		if (TopBarBorder != null)
		{
			TopBarBorder.Background = new SolidColorBrush(color);
			if (TopBarBorder.Effect is DropShadowEffect dropShadowEffect)
			{
				dropShadowEffect.Opacity = (glass ? 0.0 : 0.45);
			}
		}
		if (SearchBoxBorder != null)
		{
			SearchBoxBorder.Background = new SolidColorBrush(color2);
		}
		GlassIcon.Apply(TopBarIcon, glass, GlassIcon.AccentOf(this));
		GlassIcon.Apply(HubTitleIcon, glass, GlassIcon.AccentOf(this));
		if (HubFlyout != null)
		{
			HubFlyout.Background = new SolidColorBrush(color3);
			if (HubFlyout.Effect is DropShadowEffect dropShadowEffect2)
			{
				dropShadowEffect2.Opacity = (glass ? 0.0 : 0.6);
			}
		}
		if (HubBackdrop != null)
		{
			HubBackdrop.Background = Brushes.Transparent;
		}
		base.Resources[StringDecryptor.Decode_2723()] = new SolidColorBrush(color4);
		base.Resources[StringDecryptor.Decode_2724()] = new SolidColorBrush(color5);
		static Color Argb(byte a, byte r, byte g, byte b)
		{
			return Color.FromArgb(a, r, g, b);
		}
		Color Theme(string key, Color fallback)
		{
			if (!(TryFindResource(key) is SolidColorBrush solidColorBrush))
			{
				return fallback;
			}
			return solidColorBrush.Color;
		}
	}

	public double? SyncGlassCorners(double dpiScale)
	{
		double num = 8.0 * dpiScale;
		FitCorner(TopBarBorder, num);
		if (HubOverlay == null || HubOverlay.Visibility != Visibility.Visible)
		{
			return null;
		}
		if (!FitCorner(HubFlyout, num))
		{
			return null;
		}
		return num;
	}

	internal void FitCornersSoon()
	{
		base.Dispatcher.BeginInvoke(new Action(Fit), DispatcherPriority.Loaded);
		DispatcherTimer later = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(350L, 0L)
		};
		later.Tick += delegate
		{
			later.Stop();
			Fit();
		};
		later.Start();
		void Fit()
		{
			if (base.IsVisible)
			{
				double dpiScaleX = VisualTreeHelper.GetDpi(this).DpiScaleX;
				SyncGlassCorners((dpiScaleX > 0.0) ? dpiScaleX : 1.0);
			}
		}
	}

	internal bool FitCorner(Border? elem, double px)
	{
		if (elem == null || elem.ActualWidth <= 0.0)
		{
			return false;
		}
		(int, int, int, int)? elementScreenRect = GetElementScreenRect(elem);
		if (elementScreenRect.HasValue)
		{
			(int, int, int, int) valueOrDefault = elementScreenRect.GetValueOrDefault();
			if (valueOrDefault.Item3 > 0)
			{
				double num = Math.Round(px / ((double)valueOrDefault.Item3 / elem.ActualWidth), 2);
				if (Math.Abs(elem.CornerRadius.TopLeft - num) > 0.01)
				{
					elem.CornerRadius = new CornerRadius(num);
				}
				return true;
			}
		}
		return false;
	}

	internal void HubOverlay_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		double width = e.NewSize.Width;
		double height = e.NewSize.Height;
		if (!(width <= 0.0) && !(height <= 0.0))
		{
			double val = Math.Min((width - 32.0) / HubFlyout.Width, (height - 32.0) / HubFlyout.Height);
			double num = Math.Clamp(Math.Min(1.12, val), 0.5, 1.12);
			if (!(HubFlyout.LayoutTransform is ScaleTransform scaleTransform) || !(Math.Abs(scaleTransform.ScaleX - num) < 0.001))
			{
				HubFlyout.LayoutTransform = new ScaleTransform(num, num);
				SyncHubSearchClearScale();
				this.PanelBoundsChanged?.Invoke();
				FitCornersSoon();
			}
		}
	}

	public List<(int x, int y, int width, int height)> GetGlassBackdropRects()
	{
		if (HubOverlay != null && HubOverlay.Visibility == Visibility.Visible)
		{
			List<(int, int, int, int)> list = new List<(int, int, int, int)>();
			(int, int, int, int)? elementScreenRect = GetElementScreenRect(HubFlyout);
			if (elementScreenRect.HasValue)
			{
				(int, int, int, int) valueOrDefault = elementScreenRect.GetValueOrDefault();
				list.Add(valueOrDefault);
			}
			return list;
		}
		List<(int, int, int, int)> panelScreenRects = GetPanelScreenRects();
		if (base.Visibility == Visibility.Visible)
		{
			(int, int, int, int)? elementScreenRect = GetElementScreenRect(TopBarBorder);
			if (elementScreenRect.HasValue)
			{
				(int, int, int, int) valueOrDefault2 = elementScreenRect.GetValueOrDefault();
				panelScreenRects.Add(valueOrDefault2);
			}
		}
		return panelScreenRects;
	}

	public List<(int x, int y, int width, int height)> GetPanelScreenRects()
	{
		List<(int, int, int, int)> list = new List<(int, int, int, int)>();
		if (base.Visibility != Visibility.Visible)
		{
			return list;
		}
		CategoryPanelControl[] array = new CategoryPanelControl[5] { CombatPanel, MovementPanel, VisualPanel, UtilityPanel, ClientPanel };
		foreach (CategoryPanelControl categoryPanelControl in array)
		{
			if (categoryPanelControl != null)
			{
				(int, int, int, int)? screenRect = categoryPanelControl.GetScreenRect();
				if (screenRect.HasValue)
				{
					list.Add(screenRect.Value);
				}
			}
		}
		return list;
	}

	public (int x, int y, int width, int height)? GetElementScreenRect(FrameworkElement? elem)
	{
		if (elem == null || elem.Visibility != Visibility.Visible || elem.ActualWidth <= 0.0 || elem.ActualHeight <= 0.0)
		{
			return null;
		}
		try
		{
			Point point = elem.PointToScreen(new Point(0.0, 0.0));
			Point point2 = elem.PointToScreen(new Point(elem.ActualWidth, elem.ActualHeight));
			int item = (int)Math.Floor(Math.Min(point.X, point2.X));
			int item2 = (int)Math.Floor(Math.Min(point.Y, point2.Y));
			int item3 = (int)Math.Ceiling(Math.Abs(point2.X - point.X));
			int item4 = (int)Math.Ceiling(Math.Abs(point2.Y - point.Y));
			return (item, item2, item3, item4);
		}
		catch
		{
			return null;
		}
	}

	public List<(int x, int y, int width, int height)> GetInteractiveScreenRects()
	{
		List<(int, int, int, int)> panelScreenRects = GetPanelScreenRects();
		if (base.Visibility != Visibility.Visible)
		{
			return panelScreenRects;
		}
		(int, int, int, int)? elementScreenRect = GetElementScreenRect(TopBarBorder);
		if (elementScreenRect.HasValue)
		{
			panelScreenRects.Add(elementScreenRect.Value);
		}
		if (HubOverlay != null && HubOverlay.Visibility == Visibility.Visible)
		{
			(int, int, int, int)? elementScreenRect2 = GetElementScreenRect(HubOverlay);
			if (elementScreenRect2.HasValue)
			{
				panelScreenRects.Add(elementScreenRect2.Value);
			}
		}
		return panelScreenRects;
	}

	public bool CloseAnyOpenFlyouts()
	{
		int num;
		if (HubOverlay != null)
		{
			num = ((HubOverlay.Visibility == Visibility.Visible) ? 1 : 0);
			if (num != 0)
			{
				CloseFlyouts();
				Action? action = this.PanelBoundsChanged;
				if (action == null)
				{
					return (byte)num != 0;
				}
				action();
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	internal void OnPanelModuleResetRequested(string moduleId)
	{
		if (_config != null)
		{
			_config.method_49(moduleId);
			RefreshAllSettings(_config);
		}
		this.ModuleResetRequested?.Invoke(moduleId);
	}

	public void InitializeModules(Class7 cfg)
	{
		InitializePositions(cfg);
		RefreshConfigUi();
		CombatPanel.KeyConflictFinder = (string name, string k) => FindKeyConflict(cfg, name, k);
		MovementPanel.KeyConflictFinder = (string name, string k) => FindKeyConflict(cfg, name, k);
		VisualPanel.KeyConflictFinder = (string name, string k) => FindKeyConflict(cfg, name, k);
		UtilityPanel.KeyConflictFinder = (string name, string k) => FindKeyConflict(cfg, name, k);
		ClientPanel.KeyConflictFinder = (string name, string k) => FindKeyConflict(cfg, name, k);
		_moduleToPanel.Clear();
		CombatPanel.ClearModules();
		MovementPanel.ClearModules();
		VisualPanel.ClearModules();
		UtilityPanel.ClearModules();
		ClientPanel.ClearModules();
		Dictionary<string, Action<StackPanel>> dictionary = ClickGuiRows(cfg);
		ModuleInfo[] all = ModuleCatalog.All;
		foreach (ModuleInfo moduleInfo in all)
		{
			if (!moduleInfo.InClickGui)
			{
				continue;
			}
			CategoryPanelControl panel = PanelFor(moduleInfo.Category);
			if (panel == null)
			{
				continue;
			}
			if (dictionary.TryGetValue(moduleInfo.Id, out var value))
			{
				AddModule(panel, moduleInfo.Id, cfg, value);
				continue;
			}
			Func<SettingBase> settings = moduleInfo.Settings;
			if (settings != null)
			{
				AddModule(panel, moduleInfo.Id, cfg, delegate(StackPanel s)
				{
					SettingsUi.BuildClickGui(panel, s, settings());
				});
			}
			else
			{
				AddModule(panel, moduleInfo.Id, cfg);
			}
		}
		ClientPanel.AddButtonItem(StringDecryptor.Decode_2725(), ResetPanelPositions);
		(string Code, string Name)[] langs = VectorHelper.array;
		_languageText = ClientPanel.AddButtonItem(LanguageRowText(), delegate
		{
			VectorHelper.smethod_4147(langs[(LangIndex() + 1) % langs.Length].Code);
		}, null, delegate(StackPanel s)
		{
			s.Children.Add(ClientPanel.CreateComboSetting(StringDecryptor.Decode_2727(), Array.ConvertAll(langs, ((string Code, string Name) l) => l.Name), LangIndex(), delegate(int idx)
			{
				VectorHelper.smethod_4147(langs[idx].Code);
			}, StringDecryptor.Decode_2333(), StringDecryptor.Decode_2999(), (object v) => Array.FindIndex(langs, ((string Code, string Name) l) => l.Code == v as string)));
		});
		VectorHelper.smethod_4159(_languageText);
		ClientPanel.AddButtonItem(StringDecryptor.Decode_2726(), delegate
		{
			this.SelfDestructRequested?.Invoke();
		}, null, delegate(StackPanel s)
		{
			s.Children.Add(ClientPanel.CreateKeybindSetting(StringDecryptor.Decode_3808(), cfg.method_30(StringDecryptor.Decode_2401(), StringDecryptor.Decode_55()) ?? StringDecryptor.Decode_2662(), delegate(string k)
			{
				OnKeybindChanged(StringDecryptor.Decode_2401(), k, cfg);
			}, allowMouse: false, StringDecryptor.Decode_45(), StringDecryptor.Decode_2401()));
		});
		BuildHubSettings(cfg);
		string accent = ClientSettings.Instance.Accent;
		ApplyTheme(accent);
		RefreshFriendsUi();
		CategoryPanelControl[] array = new CategoryPanelControl[4] { CombatPanel, MovementPanel, VisualPanel, UtilityPanel };
		for (int num = 0; num < array.Length; num++)
		{
			array[num].SortModulesAlphabetically();
		}
		VectorHelper.smethod_4163(this);
		int LangIndex()
		{
			return Math.Max(0, Array.FindIndex(langs, ((string Code, string Name) l) => l.Code == VectorHelper.smethod_4142()));
		}
	}

	internal static string LanguageRowText()
	{
		return VectorHelper.smethod_4148(StringDecryptor.Decode_2727()) + StringDecryptor.Decode_1054() + VectorHelper.smethod_4151(VectorHelper.smethod_4142());
	}

	internal void OnLanguageChanged()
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
			VectorHelper.smethod_4163(this);
			if (_languageText != null)
			{
				_languageText.Text = LanguageRowText();
			}
		}
	}

	internal void AddHubSection(string title)
	{
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(new TextBlock
		{
			Text = title,
			FontSize = 13.0,
			FontWeight = FontWeights.Bold,
			Foreground = Brushes.White
		});
		((TextBlock)stackPanel.Children[0]).Margin = new Thickness(0.0, 0.0, 0.0, 6.0);
		Border border = new Border
		{
			CornerRadius = new CornerRadius(10.0),
			BorderBrush = new SolidColorBrush(Color.FromArgb(18, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			Padding = new Thickness(14.0, 10.0, 14.0, 8.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 8.0),
			Child = stackPanel
		};
		border.SetResourceReference(Border.BackgroundProperty, StringDecryptor.Decode_2723());
		HubSettingsStack.Children.Add(border);
		_hubCard = stackPanel;
	}

	internal void AddHubRow(UIElement row)
	{
		_hubCard?.Children.Add(row);
	}

	internal void BuildHubSettings(Class7 cfg)
	{
		AddHubSection(StringDecryptor.Decode_2728());
		AddHubRow(HubSegmented(StringDecryptor.Decode_2729(), new string[2]
		{
			StringDecryptor.Decode_2730(),
			StringDecryptor.Decode_2731()
		}, ClientSettings.Instance.ExternalOverlayGui ? 1 : 0, delegate(int idx)
		{
			this.ModuleStateToggled?.Invoke(StringDecryptor.Decode_2337(), idx == 1);
		}, StringDecryptor.Decode_2333(), StringDecryptor.Decode_2732(), (object v) => Convert.ToBoolean(v) ? 1 : 0));
		AddHubRow(ClientPanel.CreateKeybindSetting(StringDecryptor.Decode_2733(), cfg.method_30(StringDecryptor.Decode_2053(), StringDecryptor.Decode_55()) ?? StringDecryptor.Decode_2058(), delegate(string k)
		{
			OnKeybindChanged(StringDecryptor.Decode_2053(), k, cfg);
		}, allowMouse: false, StringDecryptor.Decode_45(), StringDecryptor.Decode_2053(), boxed: true));
		AddHubRow(HubToggle(StringDecryptor.Decode_2734(), ClientSettings.Instance.AllowSharedKeybinds, delegate(bool v)
		{
			OnSettingChanged(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2735(), v, cfg);
		}, StringDecryptor.Decode_2333(), StringDecryptor.Decode_2735()));
		AddHubSection(StringDecryptor.Decode_2736());
		AddHubRow(BuildAccentPicker(cfg));
		AddHubRow(HubToggle(StringDecryptor.Decode_2737(), ClientSettings.Instance.GlassMode, delegate(bool v)
		{
			OnSettingChanged(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2738(), v, cfg);
		}, StringDecryptor.Decode_2333(), StringDecryptor.Decode_2738()));
		AddHubRow(HubToggle(StringDecryptor.Decode_2739(), ClientSettings.Instance.AnimatedGradient, delegate(bool v)
		{
			OnSettingChanged(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2740(), v, cfg);
		}, StringDecryptor.Decode_2333(), StringDecryptor.Decode_2740()));
		AddHubRow(HubToggle(StringDecryptor.Decode_2741(), ClientSettings.Instance.GuiSound, delegate(bool v)
		{
			OnSettingChanged(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2742(), v, cfg);
		}, StringDecryptor.Decode_2333(), StringDecryptor.Decode_2742()));
		AddHubSection(StringDecryptor.Decode_2743());
		AddHubRow(HubSegmented(StringDecryptor.Decode_2744(), new string[2]
		{
			StringDecryptor.Decode_2745(),
			StringDecryptor.Decode_2731()
		}, ClientSettings.Instance.OverlayInGame ? 1 : 0, delegate(int idx)
		{
			OnSettingChanged(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2746(), idx == 1, cfg);
		}, StringDecryptor.Decode_2333(), StringDecryptor.Decode_2746(), (object v) => Convert.ToBoolean(v) ? 1 : 0));
		AddHubRow(HubScaleSlider(StringDecryptor.Decode_2747(), 50.0, 150.0, 5.0, ClientSettings.Instance.OverlayScale * 100.0, delegate(double v)
		{
			OnSettingChanged(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2748(), Math.Round(v) / 100.0, cfg);
		}, StringDecryptor.Decode_2333(), StringDecryptor.Decode_2748(), (double v) => (!(v <= 2.0)) ? v : (v * 100.0)));
		string[] backgrounds = Enum.GetNames<GuiOverlayManager.OverlayBackground>();
		AddHubRow(HubSegmented(StringDecryptor.Decode_2749(), backgrounds, (int)GuiOverlayManager.ReadBackground(), delegate(int idx)
		{
			if (idx >= 0 && idx < backgrounds.Length)
			{
				OnSettingChanged(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2750(), backgrounds[idx], cfg);
			}
		}, StringDecryptor.Decode_2333(), StringDecryptor.Decode_2750(), (object v) => (int)(Enum.TryParse<GuiOverlayManager.OverlayBackground>(Convert.ToString(v), ignoreCase: true, out var result) ? result : GuiOverlayManager.OverlayBackground.Blur)));
		AddHubRow(HubToggle(StringDecryptor.Decode_2751(), ClientSettings.Instance.OverlayBlockGameInput, delegate(bool v)
		{
			OnSettingChanged(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2752(), v, cfg);
		}, StringDecryptor.Decode_2333(), StringDecryptor.Decode_2752()));
	}

	internal static Grid HubRowFrame(string label, UIElement control)
	{
		Grid obj = new Grid
		{
			Margin = new Thickness(0.0, 4.0, 0.0, 4.0),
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
			FontSize = 12.5,
			Foreground = Brushes.White,
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 12.0, 0.0)
		};
		obj.Children.Add(element);
		if (control is FrameworkElement frameworkElement)
		{
			frameworkElement.VerticalAlignment = VerticalAlignment.Center;
		}
		Grid.SetColumn(control, 1);
		obj.Children.Add(control);
		return obj;
	}

	internal UIElement HubToggle(string label, bool initial, Action<bool> onChanged, string section, string key)
	{
		bool updating = false;
		CheckBox cb = new CheckBox
		{
			Style = (Style)ClientPanel.FindResource(StringDecryptor.Decode_2696()),
			IsChecked = initial
		};
		cb.Checked += delegate
		{
			if (!updating)
			{
				onChanged(obj: true);
			}
		};
		cb.Unchecked += delegate
		{
			if (!updating)
			{
				onChanged(obj: false);
			}
		};
		ClientPanel.RegisterSettingUpdater(section, key, delegate(object v)
		{
			updating = true;
			try
			{
				cb.IsChecked = Convert.ToBoolean(v);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2755(), 553, StringDecryptor.Decode_3809());
			}
			finally
			{
				updating = false;
			}
		});
		return HubRowFrame(label, cb);
	}

	internal UIElement HubSegmented(string label, string[] options, int initial, Action<int> onChanged, string section, string key, Func<object, int> valueToIndex)
	{
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal
		};
		Border control = new Border
		{
			CornerRadius = new CornerRadius(7.0),
			Padding = new Thickness(2.0),
			Height = 26.0,
			Child = stackPanel,
			Background = new SolidColorBrush(Color.FromArgb(48, 0, 0, 0)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(30, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0)
		};
		List<(Border Cell, TextBlock Text)> cells = new List<(Border, TextBlock)>();
		int selected = Math.Clamp(initial, 0, options.Length - 1);
		for (int i = 0; i < options.Length; i++)
		{
			int index = i;
			TextBlock textBlock = new TextBlock
			{
				Text = options[i],
				FontSize = 11.5,
				FontWeight = FontWeights.SemiBold,
				VerticalAlignment = VerticalAlignment.Center
			};
			Border border = new Border
			{
				CornerRadius = new CornerRadius(5.0),
				Padding = new Thickness(11.0, 0.0, 11.0, 0.0),
				Cursor = Cursors.Hand,
				Child = textBlock
			};
			border.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
			{
				e.Handled = true;
				if (selected != index)
				{
					selected = index;
					Paint();
					onChanged(index);
				}
			};
			cells.Add((border, textBlock));
			stackPanel.Children.Add(border);
		}
		Paint();
		ClientPanel.RegisterSettingUpdater(section, key, delegate(object v)
		{
			try
			{
				selected = Math.Clamp(valueToIndex(v), 0, options.Length - 1);
				Paint();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2755(), 607, StringDecryptor.Decode_3810());
			}
		});
		return HubRowFrame(label, control);
		void Paint()
		{
			for (int j = 0; j < cells.Count; j++)
			{
				var (border2, textBlock2) = cells[j];
				if (j == selected)
				{
					border2.SetResourceReference(Border.BackgroundProperty, StringDecryptor.Decode_2708());
					textBlock2.Foreground = Brushes.White;
				}
				else
				{
					border2.Background = Brushes.Transparent;
					textBlock2.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
				}
			}
		}
	}

	internal UIElement HubScaleSlider(string label, double min, double max, double step, double initial, Action<double> onCommitted, string section, string key, Func<double, double> valueMapper)
	{
		TextBlock value = new TextBlock
		{
			FontSize = 12.0,
			FontWeight = FontWeights.SemiBold,
			Width = 40.0,
			TextAlignment = TextAlignment.Right,
			VerticalAlignment = VerticalAlignment.Center
		};
		value.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
		Slider slider = new Slider
		{
			Style = (Style)ClientPanel.FindResource(StringDecryptor.Decode_2694()),
			Minimum = min,
			Maximum = max,
			Width = 170.0,
			TickFrequency = step,
			IsSnapToTickEnabled = true,
			SmallChange = step,
			LargeChange = step * 2.0,
			Value = Math.Clamp(initial, min, max),
			VerticalAlignment = VerticalAlignment.Center,
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0)
		};
		TextBlock textBlock = value;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted(slider.Value, StringDecryptor.Decode_1093());
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
		textBlock.Text = defaultInterpolatedStringHandler.ToStringAndClear();
		bool dragging = false;
		bool updating = false;
		double committed = slider.Value;
		slider.AddHandler(Thumb.DragStartedEvent, (DragStartedEventHandler)delegate
		{
			dragging = true;
		});
		slider.AddHandler(Thumb.DragCompletedEvent, (DragCompletedEventHandler)delegate
		{
			dragging = false;
			Commit();
		});
		slider.ValueChanged += delegate(object _, RoutedPropertyChangedEventArgs<double> e)
		{
			TextBlock textBlock2 = value;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
			defaultInterpolatedStringHandler2.AppendFormatted(e.NewValue, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_388());
			textBlock2.Text = defaultInterpolatedStringHandler2.ToStringAndClear();
			if (!dragging)
			{
				Commit();
			}
		};
		ClientPanel.RegisterSettingUpdater(section, key, delegate(object v)
		{
			try
			{
				double num = Math.Clamp(valueMapper(Convert.ToDouble(v)), min, max);
				updating = true;
				slider.Value = default!;
				committed = default!;
				TextBlock textBlock2 = value;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler2 = new DefaultInterpolatedStringHandler(1, 1);
				defaultInterpolatedStringHandler2.AppendFormatted(num, StringDecryptor.Decode_1093());
				defaultInterpolatedStringHandler2.AppendLiteral(StringDecryptor.Decode_388());
				textBlock2.Text = defaultInterpolatedStringHandler2.ToStringAndClear();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2755(), 653, StringDecryptor.Decode_3811());
			}
			finally
			{
				updating = false;
			}
		});
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Height = 26.0
		};
		stackPanel.Children.Add(slider);
		stackPanel.Children.Add(value);
		return HubRowFrame(label, stackPanel);
		void Commit()
		{
			if (!updating && !(Math.Abs(slider.Value - committed) < 0.01))
			{
				committed = slider.Value;
				onCommitted(slider.Value);
			}
		}
	}

	internal UIElement BuildAccentPicker(Class7 cfg)
	{
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 2.0, 0.0, 6.0)
		};
		Grid grid = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
		};
		grid.Children.Add(new TextBlock
		{
			Text = StringDecryptor.Decode_2753(),
			Foreground = Brushes.White,
			FontSize = 12.5,
			VerticalAlignment = VerticalAlignment.Center
		});
		StackPanel stackPanel2 = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Right
		};
		_accentPreview = new Border
		{
			Width = 18.0,
			Height = 18.0,
			CornerRadius = new CornerRadius(5.0),
			Margin = new Thickness(0.0, 0.0, 8.0, 0.0),
			BorderBrush = new SolidColorBrush(Color.FromArgb(64, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			Cursor = Cursors.Hand
		};
		_accentPreview.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			e.Handled = true;
			OpenAccentPicker(_accentPreview, cfg);
		};
		_accentHexBox = new TextBox
		{
			Width = 74.0,
			Height = 22.0,
			FontSize = 11.5,
			Foreground = Brushes.White,
			CaretBrush = Brushes.White,
			Background = new SolidColorBrush(Color.FromArgb(48, 0, 0, 0)),
			BorderBrush = new SolidColorBrush(Color.FromArgb(37, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			VerticalContentAlignment = VerticalAlignment.Center,
			Padding = new Thickness(4.0, 0.0, 4.0, 0.0)
		};
		_accentHexBox.KeyDown += delegate(object s, KeyEventArgs e)
		{
			if (e.Key == Key.Return)
			{
				CommitAccent(_accentHexBox.Text, cfg);
			}
		};
		_accentHexBox.LostKeyboardFocus += delegate
		{
			CommitAccent(_accentHexBox.Text, cfg);
		};
		stackPanel2.Children.Add(_accentPreview);
		stackPanel2.Children.Add(_accentHexBox);
		grid.Children.Add(stackPanel2);
		stackPanel.Children.Add(grid);
		WrapPanel wrapPanel = new WrapPanel
		{
			HorizontalAlignment = HorizontalAlignment.Left
		};
		_accentSwatches.Clear();
		string[] accentPresets = AccentPresets;
		foreach (string hex in accentPresets)
		{
			Border border = NewAccentCell(new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex)));
			border.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
			{
				e.Handled = true;
				CommitAccent(hex, cfg);
			};
			_accentSwatches.Add((border, hex));
			wrapPanel.Children.Add(border);
		}
		Ellipse child = new Ellipse
		{
			Width = 18.0,
			Height = 18.0,
			IsHitTestVisible = false,
			Fill = ColorWheelBrush()
		};
		_accentCustomButton = NewAccentCell(new SolidColorBrush(Color.FromArgb(30, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		_accentCustomButton.Child = child;
		_accentCustomButton.ToolTip = StringDecryptor.Decode_2754();
		_accentCustomButton.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			e.Handled = true;
			OpenAccentPicker(_accentCustomButton, cfg);
		};
		wrapPanel.Children.Add(_accentCustomButton);
		stackPanel.Children.Add(wrapPanel);
		UpdateAccentUi(ClientSettings.Instance.Accent);
		return stackPanel;
	}

	internal static Border NewAccentCell(Brush fill)
	{
		Border cell = new Border
		{
			Width = 22.0,
			Height = 22.0,
			CornerRadius = new CornerRadius(11.0),
			Margin = new Thickness(0.0, 0.0, 7.0, 4.0),
			Background = fill,
			Cursor = Cursors.Hand,
			BorderBrush = new SolidColorBrush(Color.FromArgb(38, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
			BorderThickness = new Thickness(1.0),
			RenderTransformOrigin = new Point(0.5, 0.5),
			RenderTransform = new ScaleTransform(1.0, 1.0)
		};
		cell.MouseEnter += delegate
		{
			ScaleTransform obj = (ScaleTransform)cell.RenderTransform;
			double scaleX = (((ScaleTransform)cell.RenderTransform).ScaleY = 1.15);
			obj.ScaleX = scaleX;
		};
		cell.MouseLeave += delegate
		{
			ScaleTransform obj = (ScaleTransform)cell.RenderTransform;
			double scaleX = (((ScaleTransform)cell.RenderTransform).ScaleY = 1.0);
			obj.ScaleX = scaleX;
		};
		return cell;
	}

	internal static Brush ColorWheelBrush()
	{
		DrawingGroup drawingGroup = new DrawingGroup();
		for (int i = 0; i < 36; i++)
		{
			double num = (double)(i * 2) * Math.PI / 36.0;
			double num2 = ((double)i + 1.05) * 2.0 * Math.PI / 36.0;
			PathFigure pathFigure = new PathFigure
			{
				StartPoint = new Point(0.5, 0.5),
				IsClosed = true
			};
			pathFigure.Segments.Add(new LineSegment(new Point(0.5 + 0.5 * Math.Cos(num), 0.5 + 0.5 * Math.Sin(num)), isStroked: false));
			pathFigure.Segments.Add(new ArcSegment(new Point(0.5 + 0.5 * Math.Cos(num2), 0.5 + 0.5 * Math.Sin(num2)), new Size(0.5, 0.5), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: false));
			PathGeometry geometry = new PathGeometry(new PathFigure[1] { pathFigure });
			drawingGroup.Children.Add(new GeometryDrawing(new SolidColorBrush(AccentColorPicker.Hsv((double)i * 360.0 / 36.0, 1.0, 1.0)), null, geometry));
		}
		RadialGradientBrush brush = new RadialGradientBrush(Color.FromArgb(192, byte.MaxValue, byte.MaxValue, byte.MaxValue), Color.FromArgb(0, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		drawingGroup.Children.Add(new GeometryDrawing(brush, null, new EllipseGeometry(new Point(0.5, 0.5), 0.5, 0.5)));
		DrawingBrush drawingBrush = new DrawingBrush(drawingGroup);
		drawingBrush.Stretch = Stretch.Fill;
		drawingBrush.Freeze();
		return drawingBrush;
	}

	internal void OpenAccentPicker(FrameworkElement anchor, Class7 cfg)
	{
		Color color;
		try
		{
			color = (Color)ColorConverter.ConvertFromString(ClientSettings.Instance.Accent);
		}
		catch
		{
			color = Colors.HotPink;
		}
		if (_accentPicker == null)
		{
			_accentPicker = new AccentColorPicker(color);
			_accentPicker.ColorChanging += delegate(Color c)
			{
				_updatingAccentUi = true;
				try
				{
					if (_accentPreview != null)
					{
						_accentPreview.Background = new SolidColorBrush(c);
					}
					if (_accentHexBox != null)
					{
						TextBox? accentHexBox = _accentHexBox;
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
						defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_484());
						defaultInterpolatedStringHandler.AppendFormatted(c.R, StringDecryptor.Decode_2661());
						defaultInterpolatedStringHandler.AppendFormatted(c.G, StringDecryptor.Decode_2661());
						defaultInterpolatedStringHandler.AppendFormatted(c.B, StringDecryptor.Decode_2661());
						accentHexBox.Text = defaultInterpolatedStringHandler.ToStringAndClear();
					}
				}
				finally
				{
					_updatingAccentUi = false;
				}
			};
			_accentPicker.ColorCommitted += delegate(Color c)
			{
				DropdownClickGui dropdownClickGui = this;
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 3);
				defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_484());
				defaultInterpolatedStringHandler.AppendFormatted(c.R, StringDecryptor.Decode_2661());
				defaultInterpolatedStringHandler.AppendFormatted(c.G, StringDecryptor.Decode_2661());
				defaultInterpolatedStringHandler.AppendFormatted(c.B, StringDecryptor.Decode_2661());
				dropdownClickGui.CommitAccent(defaultInterpolatedStringHandler.ToStringAndClear(), cfg);
			};
		}
		else
		{
			_accentPicker.SetColor(color);
		}
		HubPopupHost.Content = _accentPicker;
		HubPopupLayer.Visibility = Visibility.Visible;
		HubPopupLayer.UpdateLayout();
		Point point = anchor.TranslatePoint(new Point(0.0, anchor.ActualHeight + 6.0), HubPopupLayer);
		double actualWidth = _accentPicker.ActualWidth;
		double actualHeight = _accentPicker.ActualHeight;
		double left = Math.Clamp(point.X, 8.0, Math.Max(8.0, HubPopupLayer.ActualWidth - actualWidth - 8.0));
		double val = ((point.Y + actualHeight > HubPopupLayer.ActualHeight - 8.0) ? (anchor.TranslatePoint(new Point(0.0, 0.0), HubPopupLayer).Y - actualHeight - 6.0) : point.Y);
		HubPopupHost.Margin = new Thickness(left, Math.Max(8.0, val), 0.0, 0.0);
		_accentAnchor = anchor;
		GamepadFocus.OnBack(delegate
		{
			if (HubPopupLayer == null || HubPopupLayer.Visibility != Visibility.Visible)
			{
				return false;
			}
			CloseAccentPicker();
			if (_accentAnchor != null)
			{
				GamepadFocus.Reselect(_accentAnchor);
			}
			return true;
		});
		if (Class866.smethod_4061() && GamepadFocus.Current != null)
		{
			GamepadFocus.SelectFirstIn(_accentPicker);
		}
	}

	internal void CloseAccentPicker()
	{
		if (HubPopupLayer != null && HubPopupLayer.Visibility == Visibility.Visible)
		{
			HubPopupLayer.Visibility = Visibility.Collapsed;
			HubPopupHost.Content = null;
		}
	}

	internal void HubPopupLayer_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		CloseAccentPicker();
	}

	internal void CommitAccent(string? hex, Class7 cfg)
	{
		if (!_updatingAccentUi)
		{
			if (!Class259.smethod_1418(hex, out string text))
			{
				UpdateAccentUi(ClientSettings.Instance.Accent);
				return;
			}
			UpdateAccentUi(text);
			OnSettingChanged(StringDecryptor.Decode_2333(), StringDecryptor.Decode_207(), text, cfg);
		}
	}

	public void UpdateAccentUi(string? hex)
	{
		if (!Class259.smethod_1418(hex, out string text))
		{
			return;
		}
		Color color = (Color)ColorConverter.ConvertFromString(text);
		_updatingAccentUi = true;
		try
		{
			if (_accentPreview != null)
			{
				_accentPreview.Background = new SolidColorBrush(color);
			}
			if (_accentHexBox != null && !_accentHexBox.IsKeyboardFocused)
			{
				_accentHexBox.Text = default!;
			}
			bool flag = false;
			foreach (var accentSwatch in _accentSwatches)
			{
				Border item = accentSwatch.Swatch;
				bool flag2 = string.Equals(accentSwatch.Hex, text, StringComparison.OrdinalIgnoreCase);
				flag = flag || flag2;
				SetAccentCellSelected(item, flag2);
			}
			if (_accentCustomButton != null)
			{
				SetAccentCellSelected(_accentCustomButton, !flag);
			}
		}
		finally
		{
			_updatingAccentUi = false;
		}
	}

	internal static void SetAccentCellSelected(Border cell, bool on)
	{
		cell.BorderBrush = (on ? Brushes.White : new SolidColorBrush(Color.FromArgb(38, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
		cell.BorderThickness = new Thickness((!on) ? 1 : 2);
	}

	public static bool GetModuleStateFromConfig(Class7 cfg, string normalizedId)
	{
		if (normalizedId == StringDecryptor.Decode_2337())
		{
			return ClientSettings.Instance.ExternalOverlayGui;
		}
		return cfg.method_40(ModuleCatalog.StateKeyOf(normalizedId));
	}

	public void RefreshAllStates(Class7 cfg)
	{
		foreach (KeyValuePair<string, CategoryPanelControl> item in _moduleToPanel)
		{
			string key = item.Key;
			bool moduleStateFromConfig = GetModuleStateFromConfig(cfg, key);
			item.Value.SetModuleState(key, moduleStateFromConfig);
		}
	}

	public void PlayOpenAnimation()
	{
		CombatPanel.PlayOpenAnimation();
		MovementPanel.PlayOpenAnimation(25.0);
		VisualPanel.PlayOpenAnimation(50.0);
		UtilityPanel.PlayOpenAnimation(75.0);
		ClientPanel.PlayOpenAnimation(100.0);
	}

	public void ApplyTheme(string? accentHex)
	{
		if (!Class259.smethod_1418(accentHex, out string text))
		{
			text = StringDecryptor.Decode_851();
		}
		UpdateAccentUi(text);
		try
		{
			Color accentColor = (Color)ColorConverter.ConvertFromString(text);
			CombatPanel.ApplyAccentColor(accentColor);
			MovementPanel.ApplyAccentColor(accentColor);
			VisualPanel.ApplyAccentColor(accentColor);
			UtilityPanel.ApplyAccentColor(accentColor);
			ClientPanel.ApplyAccentColor(accentColor);
			base.Resources[StringDecryptor.Decode_2708()] = ClientPanel.Resources[StringDecryptor.Decode_2708()];
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2755(), 913, StringDecryptor.Decode_2756());
		}
	}

	internal void OnSettingChanged(string section, string key, object value, Class7 cfg)
	{
		cfg.method_46(section, key, value);
		this.ModuleSettingChanged?.Invoke(section, key, value);
	}

	public static string? FindKeyConflict(Class7 cfg, string currentName, string candidateKey)
	{
		bool flag = ClientSettings.Instance.AllowSharedKeybinds && !IsGuiKey(currentName);
		foreach (var (name, result) in KeyClashes(cfg, currentName, candidateKey))
		{
			if (!flag || IsGuiKey(name))
			{
				return result;
			}
		}
		return null;
	}

	internal static bool IsGuiKey(string name)
	{
		return name.Equals(StringDecryptor.Decode_2053(), StringComparison.OrdinalIgnoreCase);
	}

	internal static IEnumerable<(string KeyName, string Display)> KeyClashes(Class7 cfg, string currentName, string candidateKey)
	{
		if (string.IsNullOrWhiteSpace(candidateKey) || candidateKey.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
		{
			yield break;
		}
		string normCur = (currentName.StartsWith(StringDecryptor.Decode_56(), StringComparison.OrdinalIgnoreCase) ? currentName.Substring(7) : currentName);
		Dictionary<string, string> dictionary = cfg.method_31();
		Dictionary<string, string> knownMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (var knownKeybind in KnownKeybinds)
		{
			string item = knownKeybind.KeyName;
			string item2 = knownKeybind.DisplayName;
			string key = (item.StartsWith(StringDecryptor.Decode_56(), StringComparison.OrdinalIgnoreCase) ? item.Substring(7) : item);
			knownMap[item] = item2;
			knownMap[key] = item2;
		}
		foreach (KeyValuePair<string, string> item3 in dictionary)
		{
			string key2 = item3.Key;
			string value = item3.Value;
			if (string.IsNullOrWhiteSpace(value) || value.Equals(StringDecryptor.Decode_55(), StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			string text = (key2.StartsWith(StringDecryptor.Decode_56(), StringComparison.OrdinalIgnoreCase) ? key2.Substring(7) : key2);
			if (string.Equals(text, normCur, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			bool num = key2.StartsWith(StringDecryptor.Decode_56(), StringComparison.OrdinalIgnoreCase);
			bool flag = knownMap.ContainsKey(key2) || knownMap.ContainsKey(text);
			if ((num || flag) && !text.Equals(StringDecryptor.Decode_83(), StringComparison.OrdinalIgnoreCase) && !text.Equals(StringDecryptor.Decode_84(), StringComparison.OrdinalIgnoreCase) && !text.Equals(StringDecryptor.Decode_86(), StringComparison.OrdinalIgnoreCase) && !text.Equals(StringDecryptor.Decode_80(), StringComparison.OrdinalIgnoreCase) && !text.Equals(StringDecryptor.Decode_79(), StringComparison.OrdinalIgnoreCase) && !text.Equals(StringDecryptor.Decode_76(), StringComparison.OrdinalIgnoreCase) && !text.Equals(StringDecryptor.Decode_75(), StringComparison.OrdinalIgnoreCase) && (!normCur.Equals(StringDecryptor.Decode_1219(), StringComparison.OrdinalIgnoreCase) || !text.Equals(StringDecryptor.Decode_2799(), StringComparison.OrdinalIgnoreCase)) && (!normCur.Equals(StringDecryptor.Decode_2799(), StringComparison.OrdinalIgnoreCase) || !text.Equals(StringDecryptor.Decode_1219(), StringComparison.OrdinalIgnoreCase)) && ((!normCur.Equals(StringDecryptor.Decode_50(), StringComparison.OrdinalIgnoreCase) && !normCur.Equals(StringDecryptor.Decode_52(), StringComparison.OrdinalIgnoreCase) && !normCur.Equals(StringDecryptor.Decode_51(), StringComparison.OrdinalIgnoreCase)) || (!text.Equals(StringDecryptor.Decode_50(), StringComparison.OrdinalIgnoreCase) && !text.Equals(StringDecryptor.Decode_52(), StringComparison.OrdinalIgnoreCase) && !text.Equals(StringDecryptor.Decode_51(), StringComparison.OrdinalIgnoreCase))) && Class864.smethod_4060(value, candidateKey))
			{
				if (knownMap.TryGetValue(key2, out string value2) || knownMap.TryGetValue(text, out value2))
				{
					yield return (KeyName: text, Display: value2);
				}
				else
				{
					yield return (KeyName: text, Display: text);
				}
			}
		}
	}

	internal void OnKeybindChanged(string keybindName, string newKey, Class7 cfg)
	{
		cfg.method_32(keybindName, newKey);
		this.ModuleKeybindChanged?.Invoke(keybindName, newKey);
	}

	internal CategoryPanelControl? PanelFor(ModuleCategory category)
	{
		return category switch
		{
			ModuleCategory.Combat => CombatPanel, 
			ModuleCategory.Movement => MovementPanel, 
			ModuleCategory.Visual => VisualPanel, 
			ModuleCategory.Utility => UtilityPanel, 
			_ => null, 
		};
	}

	internal Dictionary<string, Action<StackPanel>?> ClickGuiRows(Class7 cfg)
	{
		return new Dictionary<string, Action<StackPanel>>
		{
			[StringDecryptor.Decode_94()] = delegate(StackPanel s)
			{
				s.Children.Add(CombatPanel.CreateKeybindSetting(StringDecryptor.Decode_3812(), cfg.method_30(StringDecryptor.Decode_1186(), StringDecryptor.Decode_55()) ?? StringDecryptor.Decode_965(), delegate(string k)
				{
					OnKeybindChanged(StringDecryptor.Decode_1186(), k, cfg);
				}, allowMouse: true, StringDecryptor.Decode_45(), StringDecryptor.Decode_1186()));
				s.Children.Add(CombatPanel.CreateKeybindSetting(StringDecryptor.Decode_3813(), cfg.method_30(StringDecryptor.Decode_1187(), StringDecryptor.Decode_55()) ?? StringDecryptor.Decode_503(), delegate(string k)
				{
					OnKeybindChanged(StringDecryptor.Decode_1187(), k, cfg);
				}, allowMouse: true, StringDecryptor.Decode_45(), StringDecryptor.Decode_1187()));
				SettingsUi.BuildClickGui(CombatPanel, s, Class424.smethod_2030());
			},
			[StringDecryptor.Decode_96()] = delegate(StackPanel s)
			{
				SettingsUi.BuildClickGui(CombatPanel, s, Class463.smethod_2180());
			},
			[StringDecryptor.Decode_98()] = delegate(StackPanel s)
			{
				SettingsUi.BuildClickGui(CombatPanel, s, Class452.smethod_2146());
			},
			[StringDecryptor.Decode_100()] = delegate(StackPanel s)
			{
				SettingsUi.BuildClickGui(CombatPanel, s, Class417.smethod_2002());
			},
			[StringDecryptor.Decode_222()] = null,
			[StringDecryptor.Decode_128()] = delegate(StackPanel s)
			{
				SettingsUi.BuildClickGui(MovementPanel, s, Class316.smethod_1622());
			},
			[StringDecryptor.Decode_1007()] = null,
			[StringDecryptor.Decode_1008()] = null,
			[StringDecryptor.Decode_1133()] = null,
			[StringDecryptor.Decode_117()] = null,
			[StringDecryptor.Decode_2029()] = delegate(StackPanel s)
			{
				SettingsUi.BuildClickGui(VisualPanel, s, Class839.smethod_3925());
			},
			[StringDecryptor.Decode_1348()] = null,
			[StringDecryptor.Decode_1883()] = null,
			[StringDecryptor.Decode_2007()] = delegate(StackPanel s)
			{
				SettingsUi.BuildClickGui(VisualPanel, s, Class808.smethod_3805());
			},
			[StringDecryptor.Decode_1706()] = delegate(StackPanel s)
			{
				SettingsUi.BuildClickGui(VisualPanel, s, Class709.smethod_3408());
			},
			[StringDecryptor.Decode_838()] = delegate(StackPanel s)
			{
				SettingsUi.BuildClickGui(UtilityPanel, s, Class253.smethod_1392());
			},
			[StringDecryptor.Decode_50()] = delegate(StackPanel s)
			{
				SettingsUi.BuildClickGui(UtilityPanel, s, Class231.smethod_1327());
			},
			[StringDecryptor.Decode_290()] = delegate(StackPanel s)
			{
				SettingsUi.BuildClickGui(UtilityPanel, s, Class209.smethod_1260());
			},
			[StringDecryptor.Decode_115()] = delegate(StackPanel s)
			{
				s.Children.Add(UtilityPanel.CreateComboSetting(StringDecryptor.Decode_3814(), new string[2]
				{
					StringDecryptor.Decode_3815(),
					StringDecryptor.Decode_3816()
				}, Math.Clamp(cfg.method_42(StringDecryptor.Decode_115(), StringDecryptor.Decode_229(), 1), 0, 1), delegate(int idx)
				{
					OnSettingChanged(StringDecryptor.Decode_115(), StringDecryptor.Decode_229(), idx, cfg);
				}, StringDecryptor.Decode_115(), StringDecryptor.Decode_229()));
			}
		};
	}

	internal void AddModule(CategoryPanelControl panel, string id, Class7 cfg, Action<StackPanel>? buildSettings = null)
	{
		ModuleInfo info = ModuleCatalog.Find(id) ?? throw new ArgumentException(StringDecryptor.Decode_2757() + id);
		string id2 = info.Id;
		bool moduleStateFromConfig = GetModuleStateFromConfig(cfg, id2);
		Action<StackPanel> buildSettings2 = delegate(StackPanel s)
		{
			ModuleKey key = info.Key;
			if ((uint)(key - 1) <= 1u)
			{
				s.Children.Add(panel.CreateKeybindSetting(StringDecryptor.Decode_3364(), cfg.method_30(info.Id, StringDecryptor.Decode_55()), delegate(string k)
				{
					OnKeybindChanged(info.Id, k, cfg);
				}, info.Mouse, StringDecryptor.Decode_45(), info.Id));
			}
			else if (info.Key == ModuleKey.Own)
			{
				s.Children.Add(panel.CreateKeybindSetting(info.KeyLabel, info.ShownKey?.Invoke() ?? cfg.method_30(info.KeyName, StringDecryptor.Decode_55()), delegate(string k)
				{
					OnKeybindChanged(info.KeyName, k, cfg);
				}, info.Mouse, StringDecryptor.Decode_45(), info.KeyName));
			}
			buildSettings?.Invoke(s);
		};
		panel.AddModuleItem(id2, info.Name, moduleStateFromConfig, buildSettings2);
		_moduleToPanel[id2] = panel;
	}

	public void SyncModuleState(string moduleId, bool isActive)
	{
		string text = ModuleCatalog.Normalize(moduleId);
		if (_moduleToPanel.TryGetValue(text, out CategoryPanelControl value))
		{
			value.SetModuleState(text, isActive, animate: true);
		}
		if (text == StringDecryptor.Decode_2337())
		{
			UpdateSettingValue(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2732(), isActive);
		}
	}

	internal void OnPanelModuleToggled(string moduleId, bool newState)
	{
		string arg = ModuleCatalog.StateKeyOf(ModuleCatalog.Normalize(moduleId));
		this.ModuleStateToggled?.Invoke(arg, newState);
	}

	public void UpdateSettingValue(string section, string key, object value)
	{
		CombatPanel.UpdateSettingValue(section, key, value);
		MovementPanel.UpdateSettingValue(section, key, value);
		VisualPanel.UpdateSettingValue(section, key, value);
		UtilityPanel.UpdateSettingValue(section, key, value);
		ClientPanel.UpdateSettingValue(section, key, value);
	}

	public void RefreshAllSettings(Class7? cfg = null)
	{
		Class7 @class = cfg ?? _config;
		if (@class != null)
		{
			CombatPanel.RefreshAllSettings(@class);
			MovementPanel.RefreshAllSettings(@class);
			VisualPanel.RefreshAllSettings(@class);
			UtilityPanel.RefreshAllSettings(@class);
			ClientPanel.RefreshAllSettings(@class);
		}
	}

	internal double TopBarClearance(double left, double width)
	{
		double actualWidth = TopBarHost.ActualWidth;
		if (actualWidth <= 0.0 || PanelsCanvas.ActualWidth <= 0.0)
		{
			return 0.0;
		}
		double num = (PanelsCanvas.ActualWidth - actualWidth) / 2.0;
		if (!(left + width <= num) && !(left >= num + actualWidth))
		{
			return TopBarHost.Margin.Top + TopBarHost.ActualHeight + 8.0;
		}
		return 0.0;
	}

	internal void KeepPanelsClearOfTopBar()
	{
		CategoryPanelControl[] array = new CategoryPanelControl[5] { CombatPanel, MovementPanel, VisualPanel, UtilityPanel, ClientPanel };
		for (int i = 0; i < array.Length; i++)
		{
			array[i].KeepClearOfTopBar();
		}
	}

	public void InitializePositions(Class7 cfg)
	{
		_config = cfg;
		LoadPanelPos(cfg, StringDecryptor.Decode_2758(), CombatPanel, 20.0, 75.0);
		LoadPanelPos(cfg, StringDecryptor.Decode_2759(), MovementPanel, 260.0, 75.0);
		LoadPanelPos(cfg, StringDecryptor.Decode_2760(), VisualPanel, 500.0, 75.0);
		LoadPanelPos(cfg, StringDecryptor.Decode_2761(), UtilityPanel, 740.0, 75.0);
		LoadPanelPos(cfg, StringDecryptor.Decode_2762(), ClientPanel, 980.0, 75.0);
		KeepPanelsClearOfTopBar();
		CombatPanel.DragEnded -= OnPanelPositionOrStateChanged;
		MovementPanel.DragEnded -= OnPanelPositionOrStateChanged;
		VisualPanel.DragEnded -= OnPanelPositionOrStateChanged;
		UtilityPanel.DragEnded -= OnPanelPositionOrStateChanged;
		ClientPanel.DragEnded -= OnPanelPositionOrStateChanged;
		CombatPanel.CollapsedChanged -= OnPanelCollapsedChanged;
		MovementPanel.CollapsedChanged -= OnPanelCollapsedChanged;
		VisualPanel.CollapsedChanged -= OnPanelCollapsedChanged;
		UtilityPanel.CollapsedChanged -= OnPanelCollapsedChanged;
		ClientPanel.CollapsedChanged -= OnPanelCollapsedChanged;
		CombatPanel.DragEnded += OnPanelPositionOrStateChanged;
		MovementPanel.DragEnded += OnPanelPositionOrStateChanged;
		VisualPanel.DragEnded += OnPanelPositionOrStateChanged;
		UtilityPanel.DragEnded += OnPanelPositionOrStateChanged;
		ClientPanel.DragEnded += OnPanelPositionOrStateChanged;
		CombatPanel.CollapsedChanged += OnPanelCollapsedChanged;
		MovementPanel.CollapsedChanged += OnPanelCollapsedChanged;
		VisualPanel.CollapsedChanged += OnPanelCollapsedChanged;
		UtilityPanel.CollapsedChanged += OnPanelCollapsedChanged;
		ClientPanel.CollapsedChanged += OnPanelCollapsedChanged;
	}

	public void ResetPanelPositions()
	{
		CategoryPanelControl[] array = new CategoryPanelControl[5] { CombatPanel, MovementPanel, VisualPanel, UtilityPanel, ClientPanel };
		double[] array2 = new double[5] { 20.0, 260.0, 500.0, 740.0, 980.0 };
		for (int i = 0; i < array.Length; i++)
		{
			Canvas.SetLeft(array[i], array2[i]);
			Canvas.SetTop(array[i], 75.0);
			array[i].SetCollapsed(collapsed: false);
			array[i].ScrollToTop();
			array[i].UpdateMaxScrollHeight();
		}
		if (_config != null)
		{
			SavePositions(_config);
		}
		this.PanelBoundsChanged?.Invoke();
	}

	internal void OnPanelPositionOrStateChanged()
	{
		if (_config != null)
		{
			SavePositions(_config);
		}
	}

	internal void OnPanelCollapsedChanged(bool _)
	{
		if (_config != null)
		{
			SavePositions(_config);
		}
	}

	internal static void LoadPanelPos(Class7 cfg, string panelName, CategoryPanelControl panel, double defaultX, double defaultY)
	{
		double num = cfg.method_42(StringDecryptor.Decode_2763(), panelName + StringDecryptor.Decode_2567(), defaultX);
		double num2 = cfg.method_42(StringDecryptor.Decode_2763(), panelName + StringDecryptor.Decode_2568(), defaultY);
		bool collapsed = cfg.method_42(StringDecryptor.Decode_2763(), panelName + StringDecryptor.Decode_2764(), false);
		if (double.IsNaN(num) || num < 0.0)
		{
			num = defaultX;
		}
		if (double.IsNaN(num2) || num2 < 0.0)
		{
			num2 = defaultY;
		}
		if (num2 > 1500.0)
		{
			num2 = defaultY;
		}
		Canvas.SetLeft(panel, num);
		Canvas.SetTop(panel, num2);
		panel.SetCollapsed(collapsed);
		panel.UpdateMaxScrollHeight();
	}

	public void SavePositions(Class7 cfg)
	{
		SavePanelPos(cfg, StringDecryptor.Decode_2758(), CombatPanel);
		SavePanelPos(cfg, StringDecryptor.Decode_2759(), MovementPanel);
		SavePanelPos(cfg, StringDecryptor.Decode_2760(), VisualPanel);
		SavePanelPos(cfg, StringDecryptor.Decode_2761(), UtilityPanel);
		SavePanelPos(cfg, StringDecryptor.Decode_2762(), ClientPanel);
	}

	internal static void SavePanelPos(Class7 cfg, string panelName, CategoryPanelControl panel)
	{
		double left = Canvas.GetLeft(panel);
		double top = Canvas.GetTop(panel);
		if (!double.IsNaN(left))
		{
			cfg.method_46(StringDecryptor.Decode_2763(), panelName + StringDecryptor.Decode_2567(), left);
		}
		if (!double.IsNaN(top))
		{
			cfg.method_46(StringDecryptor.Decode_2763(), panelName + StringDecryptor.Decode_2568(), top);
		}
		cfg.method_46(StringDecryptor.Decode_2763(), panelName + StringDecryptor.Decode_2764(), panel.IsCollapsed);
	}

	internal void SearchInputBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		string text = SearchInputBox.Text;
		SearchPlaceholder.Visibility = ((!string.IsNullOrEmpty(text)) ? Visibility.Collapsed : Visibility.Visible);
		SearchClearButton.Visibility = (string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible);
		PerformSearch(text);
	}

	internal void SearchInputBox_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			PerformSearch(SearchInputBox.Text);
			OverlayTextBoxHelper.StopListening();
			Keyboard.ClearFocus();
			e.Handled = true;
		}
		else if (e.Key == Key.Escape)
		{
			SearchInputBox.Text = string.Empty;
			OverlayTextBoxHelper.StopListening();
			Keyboard.ClearFocus();
			PerformSearch(string.Empty);
			e.Handled = true;
		}
	}

	internal void PerformSearch(string query)
	{
		CombatPanel.FilterModules(query);
		MovementPanel.FilterModules(query);
		VisualPanel.FilterModules(query);
		UtilityPanel.FilterModules(query);
		ClientPanel.FilterModules(query);
		this.PanelBoundsChanged?.Invoke();
	}

	internal void SearchClearButton_Click(object sender, RoutedEventArgs e)
	{
		SearchInputBox.Text = string.Empty;
		SearchInputBox.Focus();
		PerformSearch(string.Empty);
	}

	public void CloseFlyouts()
	{
		if (HubOverlay != null)
		{
			HubOverlay.Visibility = Visibility.Collapsed;
		}
		SetHubBackgroundHidden(hidden: false);
		UpdateTopBarHubButtons(null);
	}

	internal void SetHubBackgroundHidden(bool hidden)
	{
		Visibility visibility = (hidden ? Visibility.Hidden : Visibility.Visible);
		if (PanelsCanvas != null)
		{
			PanelsCanvas.Visibility = visibility;
		}
		if (TopBarHost != null)
		{
			TopBarHost.Visibility = visibility;
		}
	}

	internal void TopBarHubButton_Click(object sender, RoutedEventArgs e)
	{
		string text = ((sender == TopBarFriendsButton) ? StringDecryptor.Decode_222() : ((sender == TopBarConfigButton) ? StringDecryptor.Decode_65() : ((sender == TopBarSettingsButton) ? StringDecryptor.Decode_2765() : StringDecryptor.Decode_1633())));
		bool flag = HubOverlay.Visibility == Visibility.Visible;
		if (flag && _hubTab == text)
		{
			CloseFlyouts();
			this.PanelBoundsChanged?.Invoke();
		}
		else if (flag)
		{
			ShowHubTab(text);
			UpdateTopBarHubButtons(text);
			this.PanelBoundsChanged?.Invoke();
		}
		else
		{
			CloseFlyouts();
			OpenHub(text);
			this.PanelBoundsChanged?.Invoke();
		}
	}

	internal void OpenHub(string tab)
	{
		HubFlyout.BeginAnimation(UIElement.OpacityProperty, null);
		HubBackdrop.BeginAnimation(UIElement.OpacityProperty, null);
		HubFlyout.Opacity = 1.0;
		HubBackdrop.Opacity = 1.0;
		HubFlyout.RenderTransform = null;
		HubFlyout.CacheMode = null;
		HubOverlay.Visibility = Visibility.Visible;
		SetHubBackgroundHidden(hidden: true);
		ShowHubTab(tab);
		FitCornersSoon();
	}

	internal void RestoreHubAfterShow(bool animate)
	{
		string hubTabBeforeHide = _hubTabBeforeHide;
		_hubTabBeforeHide = null;
		if (hubTabBeforeHide != null)
		{
			OpenHub(hubTabBeforeHide);
			UpdateTopBarHubButtons(hubTabBeforeHide);
			if (animate)
			{
				PlayHubPopAnimation();
			}
		}
	}

	internal void PlayHubPopAnimation()
	{
		TimeSpan timeSpan = TimeSpan.FromMilliseconds(260L, 0L);
		BackEase easingFunction = new BackEase
		{
			EasingMode = EasingMode.EaseOut,
			Amplitude = 0.35
		};
		CubicEase easingFunction2 = new CubicEase
		{
			EasingMode = EasingMode.EaseOut
		};
		ScaleTransform scaleTransform = new ScaleTransform(0.6, 0.6);
		HubFlyout.RenderTransformOrigin = new Point(0.5, 0.5);
		HubFlyout.RenderTransform = scaleTransform;
		HubFlyout.CacheMode = new BitmapCache(1.0);
		DoubleAnimation animation = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(160L, 0L))
		{
			EasingFunction = easingFunction2
		};
		DoubleAnimation doubleAnimation = new DoubleAnimation(0.6, 1.0, timeSpan)
		{
			EasingFunction = easingFunction
		};
		doubleAnimation.Completed += delegate
		{
			HubFlyout.RenderTransform = null;
			HubFlyout.CacheMode = null;
			this.PanelBoundsChanged?.Invoke();
		};
		HubBackdrop.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(160L, 0L)));
		HubFlyout.BeginAnimation(UIElement.OpacityProperty, animation);
		scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, doubleAnimation);
		scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, doubleAnimation);
	}

	internal void TorioIcon_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (Random.Shared.NextDouble() < 0.01)
		{
			Class946.smethod_4527();
		}
	}

	internal void BackToModernButton_Click(object sender, RoutedEventArgs e)
	{
		CloseFlyouts();
		this.SwitchToModernRequested?.Invoke();
	}

	internal void EditHudButton_Click(object sender, RoutedEventArgs e)
	{
		CloseFlyouts();
		this.EditHudRequested?.Invoke();
	}

	internal void UpdateTopBarHubButtons(string? openTab)
	{
		if (TopBarCosmeticsButton != null)
		{
			TopBarCosmeticsButton.Tag = ((openTab == StringDecryptor.Decode_1633()) ? StringDecryptor.Decode_2766() : null);
		}
		if (TopBarFriendsButton != null)
		{
			TopBarFriendsButton.Tag = ((openTab == StringDecryptor.Decode_222()) ? StringDecryptor.Decode_2766() : null);
		}
		if (TopBarConfigButton != null)
		{
			TopBarConfigButton.Tag = ((openTab == StringDecryptor.Decode_65()) ? StringDecryptor.Decode_2766() : null);
		}
		if (TopBarSettingsButton != null)
		{
			TopBarSettingsButton.Tag = ((openTab == StringDecryptor.Decode_2765()) ? StringDecryptor.Decode_2766() : null);
		}
	}

	internal void HubCloseButton_Click(object sender, RoutedEventArgs e)
	{
		CloseFlyouts();
		this.PanelBoundsChanged?.Invoke();
	}

	internal void MoveHubTabHighlight(string tab)
	{
		int num = ((tab == StringDecryptor.Decode_222()) ? 1 : ((tab == StringDecryptor.Decode_65()) ? 2 : ((tab == StringDecryptor.Decode_2765()) ? 3 : 0)));
		double num2 = num * 42;
		if (!_hubHighlightPlaced || !HubTabHighlight.IsVisible)
		{
			HubTabHighlightTransform.BeginAnimation(TranslateTransform.YProperty, null);
			HubTabHighlightTransform.Y = num2;
			_hubHighlightPlaced = true;
		}
		else
		{
			HubTabHighlightTransform.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation
			{
				To = num2,
				Duration = TimeSpan.FromSeconds(0.16),
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseInOut
				}
			});
		}
	}

	internal void HubTab_Click(object sender, RoutedEventArgs e)
	{
		ShowHubTab((sender == HubTabFriends) ? StringDecryptor.Decode_222() : ((sender == HubTabConfig) ? StringDecryptor.Decode_65() : ((sender == HubTabSettings) ? StringDecryptor.Decode_2765() : StringDecryptor.Decode_1633())));
	}

	internal void ShowHubTab(string tab)
	{
		if (tab != StringDecryptor.Decode_222() && tab != StringDecryptor.Decode_65() && tab != StringDecryptor.Decode_2765())
		{
			tab = StringDecryptor.Decode_1633();
		}
		CloseAccentPicker();
		_hubTab = tab;
		UpdateTopBarHubButtons(tab);
		HubCosmeticsHost.Visibility = ((!(tab == StringDecryptor.Decode_1633())) ? Visibility.Collapsed : Visibility.Visible);
		HubFriendsPage.Visibility = ((!(tab == StringDecryptor.Decode_222())) ? Visibility.Collapsed : Visibility.Visible);
		HubConfigPage.Visibility = ((!(tab == StringDecryptor.Decode_65())) ? Visibility.Collapsed : Visibility.Visible);
		HubTabCosmetics.Tag = ((tab == StringDecryptor.Decode_1633()) ? StringDecryptor.Decode_2766() : null);
		HubTabFriends.Tag = ((tab == StringDecryptor.Decode_222()) ? StringDecryptor.Decode_2766() : null);
		HubTabConfig.Tag = ((tab == StringDecryptor.Decode_65()) ? StringDecryptor.Decode_2766() : null);
		HubSettingsPage.Visibility = ((!(tab == StringDecryptor.Decode_2765())) ? Visibility.Collapsed : Visibility.Visible);
		HubTabSettings.Tag = ((tab == StringDecryptor.Decode_2765()) ? StringDecryptor.Decode_2766() : null);
		MoveHubTabHighlight(tab);
		if (tab == StringDecryptor.Decode_1633())
		{
			if (_hubCosmetics == null)
			{
				_hubCosmetics = new CosmeticsView(compact: true);
				HubCosmeticsHost.Content = _hubCosmetics;
			}
			_hubCosmetics.Start();
		}
		else if (tab == StringDecryptor.Decode_222())
		{
			RefreshFriendsUi();
		}
		else
		{
			RefreshConfigUi();
		}
		_config?.method_46(StringDecryptor.Decode_2767(), StringDecryptor.Decode_2768(), tab);
		this.PanelBoundsChanged?.Invoke();
	}

	internal void HubBackdrop_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		CloseFlyouts();
		this.PanelBoundsChanged?.Invoke();
		e.Handled = true;
	}

	internal void PowerButton_Click(object sender, RoutedEventArgs e)
	{
		this.PowerButtonClicked?.Invoke();
	}

	public void RefreshConfigUi()
	{
		if (_config == null || ConfigProfilesContainer == null)
		{
			return;
		}
		string b = _config.method_10();
		ConfigProfilesContainer.Children.Clear();
		List<string> list = _config.method_11();
		Color color = ((TryFindResource(StringDecryptor.Decode_856()) is SolidColorBrush solidColorBrush) ? solidColorBrush.Color : Color.FromRgb(byte.MaxValue, 64, 129));
		color.A = byte.MaxValue;
		foreach (string item in list)
		{
			string prof = item;
			bool flag = string.Equals(prof, b, StringComparison.OrdinalIgnoreCase);
			SolidColorBrush idleBg = (flag ? new SolidColorBrush(Color.FromArgb(28, color.R, color.G, color.B)) : new SolidColorBrush(Color.FromArgb(8, byte.MaxValue, byte.MaxValue, byte.MaxValue)));
			SolidColorBrush hoverBg = new SolidColorBrush(Color.FromArgb(20, byte.MaxValue, byte.MaxValue, byte.MaxValue));
			Border row = new Border
			{
				Background = idleBg,
				BorderBrush = (flag ? new SolidColorBrush(Color.FromArgb(85, color.R, color.G, color.B)) : new SolidColorBrush(Color.FromArgb(16, byte.MaxValue, byte.MaxValue, byte.MaxValue))),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(8.0),
				Padding = new Thickness(14.0, 0.0, 8.0, 0.0),
				Margin = new Thickness(0.0, 0.0, 0.0, 6.0),
				Cursor = (flag ? Cursors.Arrow : Cursors.Hand)
			};
			Grid grid = new Grid
			{
				Height = 42.0
			};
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
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			TextBlock element = new TextBlock
			{
				Text = prof,
				Foreground = (flag ? Brushes.White : new SolidColorBrush(Color.FromRgb(204, 208, 223))),
				FontSize = 13.0,
				FontWeight = (flag ? FontWeights.Bold : FontWeights.SemiBold),
				TextTrimming = TextTrimming.CharacterEllipsis,
				VerticalAlignment = VerticalAlignment.Center
			};
			DockPanel dockPanel = new DockPanel
			{
				VerticalAlignment = VerticalAlignment.Center
			};
			dockPanel.Children.Add(element);
			TextBlock textBlock = ServerProfilesPanel.Label(prof);
			if (textBlock != null)
			{
				dockPanel.Children.Add(textBlock);
			}
			Grid.SetColumn(dockPanel, 0);
			grid.Children.Add(dockPanel);
			if (flag)
			{
				Path element2 = new Path
				{
					Data = Geometry.Parse(StringDecryptor.Decode_2769()),
					Stroke = new SolidColorBrush(color),
					StrokeThickness = 2.0,
					StrokeStartLineCap = PenLineCap.Round,
					StrokeEndLineCap = PenLineCap.Round,
					StrokeLineJoin = PenLineJoin.Round,
					Width = 16.0,
					Height = 14.0,
					Margin = new Thickness(0.0, 0.0, 10.0, 0.0),
					VerticalAlignment = VerticalAlignment.Center
				};
				Grid.SetColumn(element2, 1);
				grid.Children.Add(element2);
			}
			string serversProfile = prof;
			Button button = new Button
			{
				Content = StringDecryptor.Decode_2770(),
				Style = (Style)FindResource(StringDecryptor.Decode_2771()),
				VerticalAlignment = VerticalAlignment.Center
			};
			button.Click += delegate(object s, RoutedEventArgs e)
			{
				e.Handled = true;
				ServerProfilesPanel.Toggle(serversProfile);
				RefreshConfigUi();
			};
			Grid.SetColumn(button, 2);
			grid.Children.Add(button);
			RowButton(StringDecryptor.Decode_2564(), StringDecryptor.Decode_2772(), 3, StringDecryptor.Decode_2771());
			RowButton(StringDecryptor.Decode_2773(), StringDecryptor.Decode_2774(), 4, StringDecryptor.Decode_2771());
			bool flag2 = string.Equals(prof, StringDecryptor.Decode_42(), StringComparison.OrdinalIgnoreCase);
			if (list.Count > 1 && !flag2)
			{
				RowButton(StringDecryptor.Decode_2775(), StringDecryptor.Decode_2776(), 5, StringDecryptor.Decode_2777()).Margin = new Thickness(2.0, 0.0, 0.0, 0.0);
			}
			if (!flag)
			{
				string switchTarget = prof;
				if (!ServerProfilesPanel.IsOpen(prof))
				{
					row.MouseEnter += delegate
					{
						row.Background = hoverBg;
					};
					row.MouseLeave += delegate
					{
						row.Background = idleBg;
					};
				}
				row.MouseLeftButtonDown += delegate
				{
					SwitchToProfile(switchTarget);
				};
			}
			StackPanel stackPanel = new StackPanel();
			stackPanel.Children.Add(grid);
			if (ServerProfilesPanel.IsOpen(prof))
			{
				stackPanel.Children.Add(ServerProfilesPanel.Chips(prof));
			}
			row.Child = stackPanel;
			ConfigProfilesContainer.Children.Add(row);
			Button RowButton(string text, string action, int column, string style = "RowTextBtnStyle")
			{
				Button button2 = new Button
				{
					Content = text,
					Style = (Style)FindResource(style),
					VerticalAlignment = VerticalAlignment.Center
				};
				string target = prof;
				button2.Click += delegate(object s, RoutedEventArgs e)
				{
					e.Handled = true;
					this.ProfileActionRequested?.Invoke(action, target);
				};
				Grid.SetColumn(button2, column);
				grid.Children.Add(button2);
				return button2;
			}
		}
	}

	internal void ImportProfileButton_Click(object sender, RoutedEventArgs e)
	{
		this.ProfileActionRequested?.Invoke(StringDecryptor.Decode_2778(), null);
	}

	internal void ReloadProfileButton_Click(object sender, RoutedEventArgs e)
	{
		this.ProfileActionRequested?.Invoke(StringDecryptor.Decode_2779(), null);
	}

	internal void OpenConfigFolderButton_Click(object sender, RoutedEventArgs e)
	{
		this.ProfileActionRequested?.Invoke(StringDecryptor.Decode_2780(), null);
	}

	public void SwitchToProfile(string profileName)
	{
		if (_config == null || string.IsNullOrWhiteSpace(profileName))
		{
			return;
		}
		try
		{
			if (_config.method_12(profileName))
			{
				RefreshConfigUi();
				RefreshFriendsUi();
				this.ProfileSwitched?.Invoke(profileName);
			}
		}
		catch (Exception)
		{
		}
	}

	internal void CreateProfileButton_Click(object sender, RoutedEventArgs e)
	{
		PerformCreateProfile();
	}

	internal void PerformCreateProfile()
	{
		if (_config == null)
		{
			return;
		}
		string text = NewProfileInputBox.Text.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try
		{
			if (_config.method_13(text))
			{
				NewProfileInputBox.Text = StringDecryptor.Decode_0();
				SwitchToProfile(text);
				NotificationManager.ShowNotification(StringDecryptor.Decode_2781() + text, 2.0);
			}
			else
			{
				NotificationManager.ShowNotification(StringDecryptor.Decode_2782() + text, 2.0);
			}
		}
		catch (Exception)
		{
		}
	}

	internal void NewProfileInputBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		NewProfilePlaceholder.Visibility = ((!string.IsNullOrEmpty(NewProfileInputBox.Text)) ? Visibility.Collapsed : Visibility.Visible);
	}

	public void RefreshFriendsUi()
	{
		if (HubFriendsPage.Visibility == Visibility.Visible)
		{
			if (HubFriendsScroll.Style == null && PlayerUi.ThinScroll != null)
			{
				HubFriendsScroll.Style = PlayerUi.ThinScroll;
			}
			ContentControl hubFriendsHost = HubFriendsHost;
			if (hubFriendsHost.Content == null)
			{
				object obj = (hubFriendsHost.Content = FriendsPanel.CreateSafe(206.0));
			}
			hubFriendsHost = HubSearchHost;
			if (hubFriendsHost.Content == null)
			{
				object obj = (hubFriendsHost.Content = PlayerSearchPanel.CreateSafe());
			}
			hubFriendsHost = HubNameSpoofHost;
			if (hubFriendsHost.Content == null)
			{
				object obj = (hubFriendsHost.Content = NameSpoofListPanel.CreateSafe());
			}
			SyncHubSearchClearScale();
		}
	}

	internal void SyncHubSearchClearScale()
	{
		if (HubSearchHost.Content is PlayerSearchPanel playerSearchPanel)
		{
			double num = ((HubFlyout.LayoutTransform is ScaleTransform { ScaleX: >0.0 } scaleTransform) ? scaleTransform.ScaleX : 1.0);
			playerSearchPanel.SetClearButtonScale(1.0 / num);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri(StringDecryptor.Decode_2783(), UriKind.Relative);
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
			PanelsCanvas = (Canvas)target;
			break;
		case 2:
			CombatPanel = (CategoryPanelControl)target;
			break;
		case 3:
			MovementPanel = (CategoryPanelControl)target;
			break;
		case 4:
			VisualPanel = (CategoryPanelControl)target;
			break;
		case 5:
			UtilityPanel = (CategoryPanelControl)target;
			break;
		case 6:
			ClientPanel = (CategoryPanelControl)target;
			break;
		case 7:
			TopBarHost = (StackPanel)target;
			break;
		case 8:
			TopBarBorder = (Border)target;
			break;
		case 9:
			TopBarIconTile = (Border)target;
			break;
		case 10:
			TopBarIcon = (Image)target;
			TopBarIcon.MouseLeftButtonDown += TorioIcon_MouseLeftButtonDown;
			break;
		case 11:
			SearchBoxBorder = (Border)target;
			break;
		case 12:
			SearchPlaceholder = (TextBlock)target;
			break;
		case 13:
			SearchInputBox = (TextBox)target;
			SearchInputBox.TextChanged += SearchInputBox_TextChanged;
			SearchInputBox.KeyDown += SearchInputBox_KeyDown;
			break;
		case 14:
			SearchClearButton = (Button)target;
			SearchClearButton.Click += SearchClearButton_Click;
			break;
		case 15:
			TopBarCosmeticsButton = (Button)target;
			TopBarCosmeticsButton.Click += TopBarHubButton_Click;
			break;
		case 16:
			TopBarFriendsButton = (Button)target;
			TopBarFriendsButton.Click += TopBarHubButton_Click;
			break;
		case 17:
			TopBarConfigButton = (Button)target;
			TopBarConfigButton.Click += TopBarHubButton_Click;
			break;
		case 18:
			TopBarSettingsButton = (Button)target;
			TopBarSettingsButton.Click += TopBarHubButton_Click;
			break;
		case 19:
			EditHudButton = (Button)target;
			EditHudButton.Click += EditHudButton_Click;
			break;
		case 20:
			BackToModernButton = (Button)target;
			BackToModernButton.Click += BackToModernButton_Click;
			break;
		case 21:
			PowerButton = (Button)target;
			PowerButton.Click += PowerButton_Click;
			break;
		case 22:
			HubOverlay = (Grid)target;
			HubOverlay.SizeChanged += HubOverlay_SizeChanged;
			break;
		case 23:
			HubBackdrop = (Border)target;
			HubBackdrop.MouseLeftButtonDown += HubBackdrop_MouseLeftButtonDown;
			break;
		case 24:
			HubFlyout = (Border)target;
			break;
		case 25:
			HubTitleIcon = (Image)target;
			break;
		case 26:
			HubTabHighlight = (Border)target;
			break;
		case 27:
			HubTabHighlightTransform = (TranslateTransform)target;
			break;
		case 28:
			HubTabCosmetics = (Button)target;
			HubTabCosmetics.Click += HubTab_Click;
			break;
		case 29:
			HubTabFriends = (Button)target;
			HubTabFriends.Click += HubTab_Click;
			break;
		case 30:
			HubTabConfig = (Button)target;
			HubTabConfig.Click += HubTab_Click;
			break;
		case 31:
			HubTabSettings = (Button)target;
			HubTabSettings.Click += HubTab_Click;
			break;
		case 32:
			HubCloseButton = (Button)target;
			HubCloseButton.Click += HubCloseButton_Click;
			break;
		case 33:
			HubCosmeticsHost = (ContentControl)target;
			break;
		case 34:
			HubFriendsPage = (DockPanel)target;
			break;
		case 35:
			HubSearchHost = (ContentControl)target;
			break;
		case 36:
			HubFriendsScroll = (ScrollViewer)target;
			break;
		case 37:
			HubFriendsHost = (ContentControl)target;
			break;
		case 38:
			HubNameSpoofHost = (ContentControl)target;
			break;
		case 39:
			HubSettingsPage = (DockPanel)target;
			break;
		case 40:
			HubSettingsStack = (StackPanel)target;
			break;
		case 41:
			HubConfigPage = (Grid)target;
			break;
		case 42:
			NewProfilePlaceholder = (TextBlock)target;
			break;
		case 43:
			NewProfileInputBox = (TextBox)target;
			NewProfileInputBox.TextChanged += NewProfileInputBox_TextChanged;
			break;
		case 44:
			CreateProfileButton = (Button)target;
			CreateProfileButton.Click += CreateProfileButton_Click;
			break;
		case 45:
			ConfigProfilesContainer = (StackPanel)target;
			break;
		case 46:
			((Button)target).Click += ImportProfileButton_Click;
			break;
		case 47:
			((Button)target).Click += ReloadProfileButton_Click;
			break;
		case 48:
			((Button)target).Click += OpenConfigFolderButton_Click;
			break;
		case 49:
			HubPopupLayer = (Grid)target;
			break;
		case 50:
			((Border)target).MouseLeftButtonDown += HubPopupLayer_MouseLeftButtonDown;
			break;
		case 51:
			HubPopupHost = (ContentControl)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
