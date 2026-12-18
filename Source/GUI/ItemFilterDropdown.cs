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
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns3;

namespace TorioClient.GUI;

public class ItemFilterDropdown : UserControl, IComponentConnector
{
	public class FilterItem
	{
		public string DisplayName { get; set; } = StringDecryptor.Decode_0();

		public string Keyword { get; set; } = StringDecryptor.Decode_0();

		public bool IsSelected { get; set; }

		public string Category { get; set; } = StringDecryptor.Decode_0();
	}

	internal List<FilterItem> _items = new List<FilterItem>();

	internal ItemFilterPreset _preset;

	internal bool _isInitializing;

	internal bool _isItemCheckEnabled = true;

	internal bool _showEnableCheckBox = true;

	internal bool _singleSelection;

	internal Point? _lastAnchor;

	internal Dictionary<FilterItem, CheckBox> _itemCheckBoxes = new Dictionary<FilterItem, CheckBox>();

	internal Dictionary<string, CheckBox> _categoryCheckBoxes = new Dictionary<string, CheckBox>();

	internal bool _isUpdatingCheckState;

	internal Grid HeaderGrid;

	internal TextBlock TitleText;

	internal CheckBox EnableCheckBox;

	internal Grid DropdownContainer;

	internal ToggleButton DropdownToggle;

	internal TextBlock SummaryText;

	internal Popup ItemsPopup;

	internal Border DropDownBorder;

	internal ScrollViewer ItemsScrollViewer;

	internal StackPanel ItemsListPanel;

	internal bool _contentLoaded;

	public bool ShowEnableCheckBox
	{
		get
		{
			return _showEnableCheckBox;
		}
		set
		{
			_showEnableCheckBox = value;
			if (EnableCheckBox != null)
			{
				EnableCheckBox.Visibility = ((!value) ? Visibility.Collapsed : Visibility.Visible);
			}
			if (!value)
			{
				_isItemCheckEnabled = true;
				UpdateContainerState();
			}
		}
	}

	internal bool ShowCategoryHeaders
	{
		get
		{
			bool flag = !_singleSelection;
			if (flag)
			{
				ItemFilterPreset preset = _preset;
				bool flag2 = (uint)(preset - 4) <= 3u;
				flag = !flag2;
			}
			return flag;
		}
	}

	public string Title
	{
		get
		{
			return TitleText?.Text ?? StringDecryptor.Decode_0();
		}
		set
		{
			if (TitleText != null)
			{
				TitleText.Text = value;
			}
		}
	}

	public bool ShowHeader
	{
		get
		{
			Grid headerGrid = HeaderGrid;
			if (headerGrid == null)
			{
				return true;
			}
			return headerGrid.Visibility != Visibility.Collapsed;
		}
		set
		{
			if (HeaderGrid != null)
			{
				HeaderGrid.Visibility = ((!value) ? Visibility.Collapsed : Visibility.Visible);
			}
			if (!value)
			{
				IsItemCheckEnabled = true;
			}
		}
	}

	public bool IsItemCheckEnabled
	{
		get
		{
			return EnableCheckBox?.IsChecked ?? _isItemCheckEnabled;
		}
		set
		{
			_isItemCheckEnabled = value;
			if (EnableCheckBox != null)
			{
				EnableCheckBox.IsChecked = value;
			}
			UpdateContainerState();
		}
	}

	public bool SingleSelection
	{
		get
		{
			return _singleSelection;
		}
		set
		{
			_singleSelection = value;
		}
	}

	public ItemFilterPreset Preset
	{
		get
		{
			return _preset;
		}
		set
		{
			SetPreset(value);
		}
	}

	public string[] SelectedKeywords => (from i in _items
		where i.IsSelected
		select i.Keyword).ToArray();

	public string SelectedKeywordsString
	{
		get
		{
			return string.Join(StringDecryptor.Decode_248(), SelectedKeywords);
		}
		set
		{
			_isInitializing = true;
			try
			{
				if (string.IsNullOrWhiteSpace(value))
				{
					foreach (FilterItem item2 in _items)
					{
						item2.IsSelected = false;
					}
				}
				else
				{
					string[] source = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
					bool flag = false;
					foreach (FilterItem item in _items)
					{
						bool flag2 = source.Any((string p) => p.Equals(item.Keyword, StringComparison.OrdinalIgnoreCase) || p.Equals(item.DisplayName, StringComparison.OrdinalIgnoreCase) || (p.Equals(StringDecryptor.Decode_725(), StringComparison.OrdinalIgnoreCase) && item.Category.Contains(StringDecryptor.Decode_742())) || (p.Equals(StringDecryptor.Decode_727(), StringComparison.OrdinalIgnoreCase) && item.Category.Contains(StringDecryptor.Decode_744())) || (p.Equals(StringDecryptor.Decode_202(), StringComparison.OrdinalIgnoreCase) && item.Category.Contains(StringDecryptor.Decode_745())) || (p.Equals(StringDecryptor.Decode_3761(), StringComparison.OrdinalIgnoreCase) && item.Category.Contains(StringDecryptor.Decode_3762())) || (p.Equals(StringDecryptor.Decode_3763(), StringComparison.OrdinalIgnoreCase) && item.Category.Contains(StringDecryptor.Decode_3764())) || (p.Equals(StringDecryptor.Decode_3765(), StringComparison.OrdinalIgnoreCase) && (item.Category.Contains(StringDecryptor.Decode_3766()) || item.Category.Contains(StringDecryptor.Decode_2107()))) || (p.Equals(StringDecryptor.Decode_898(), StringComparison.OrdinalIgnoreCase) && (item.Category.Contains(StringDecryptor.Decode_3766()) || item.Category.Contains(StringDecryptor.Decode_2107()))) || (p.Equals(StringDecryptor.Decode_3767(), StringComparison.OrdinalIgnoreCase) && (item.Category.Contains(StringDecryptor.Decode_3766()) || item.Category.Contains(StringDecryptor.Decode_2107()))) || (p.Equals(StringDecryptor.Decode_3766(), StringComparison.OrdinalIgnoreCase) && (item.Category.Contains(StringDecryptor.Decode_3766()) || item.Category.Contains(StringDecryptor.Decode_2107()))) || (p.Equals(StringDecryptor.Decode_3768(), StringComparison.OrdinalIgnoreCase) && item.Category.Contains(StringDecryptor.Decode_2098())));
						item.IsSelected = flag2 && (!_singleSelection || !flag);
						flag |= item.IsSelected;
					}
				}
				if (ItemsListPanel != null && ItemsListPanel.Children.Count > 0 && _itemCheckBoxes.Count > 0)
				{
					SyncAllCheckBoxes();
				}
				else
				{
					RebuildUi();
				}
			}
			finally
			{
				_isInitializing = false;
			}
		}
	}

	public event RoutedEventHandler? ItemCheckChanged;

	public event RoutedEventHandler? SelectionChanged;

	public ItemFilterDropdown()
	{
		InitializeComponent();
		base.Loaded += delegate
		{
			if (EnableCheckBox != null)
			{
				EnableCheckBox.IsChecked = _isItemCheckEnabled;
				EnableCheckBox.Visibility = ((!_showEnableCheckBox) ? Visibility.Collapsed : Visibility.Visible);
			}
			UpdateContainerState();
			RebuildUi();
			HookParentWindowEvents();
		};
		ItemsPopup.CustomPopupPlacementCallback = PlacePopupBelow;
		ItemsPopup.Opened += delegate
		{
			PopupRepositionManager.RegisterOpenPopup(ItemsPopup);
			_lastAnchor = AnchorOnScreen();
			base.LayoutUpdated -= FollowAnchor;
			base.LayoutUpdated += FollowAnchor;
			if (DropDownBorder != null)
			{
				DropDownBorder.Background = new SolidColorBrush(Color.FromRgb(24, 24, 36));
				UpdatePopupMaxHeight();
			}
			if (Class283.smethod_1536() && ItemsPopup.Child != null)
			{
				base.Dispatcher.BeginInvoke((Action)delegate
				{
					if (PresentationSource.FromVisual(ItemsPopup.Child) is HwndSource hwndSource && hwndSource.Handle != IntPtr.Zero)
					{
						Class283.smethod_1532(hwndSource.Handle, true);
					}
					else
					{
						Class283.smethod_1533(true);
					}
				}, DispatcherPriority.Loaded);
			}
		};
		ItemsPopup.Closed += delegate
		{
			base.LayoutUpdated -= FollowAnchor;
			if (DropdownToggle != null)
			{
				DropdownToggle.IsChecked = false;
			}
			PopupRepositionManager.UnregisterOpenPopup(ItemsPopup);
		};
		base.Unloaded += delegate
		{
			base.LayoutUpdated -= FollowAnchor;
			PopupRepositionManager.UnregisterOpenPopup(ItemsPopup);
		};
		SetPreset(ItemFilterPreset.Weapons);
	}

	internal Point? AnchorOnScreen()
	{
		try
		{
			FrameworkElement frameworkElement = (FrameworkElement)(((object)DropdownContainer) ?? ((object)this));
			return (PresentationSource.FromVisual(frameworkElement) == null) ? ((Point?)null) : new Point?(frameworkElement.PointToScreen(new Point(0.0, 0.0)));
		}
		catch
		{
			return null;
		}
	}

	internal void FollowAnchor(object? sender, EventArgs e)
	{
		if (!ItemsPopup.IsOpen)
		{
			base.LayoutUpdated -= FollowAnchor;
			return;
		}
		Point? point = AnchorOnScreen();
		if (!point.HasValue || point == _lastAnchor)
		{
			return;
		}
		_lastAnchor = point;
		ScrollViewer scrollViewer = FindVisualParent<ScrollViewer>(VisualTreeHelper.GetParent(this));
		if (scrollViewer != null && DropdownContainer != null)
		{
			Rect rect = DropdownContainer.TransformToVisual(scrollViewer).TransformBounds(new Rect(0.0, 0.0, DropdownContainer.ActualWidth, DropdownContainer.ActualHeight));
			if (rect.Bottom < 0.0 || rect.Top > scrollViewer.ViewportHeight)
			{
				ClosePopup();
				return;
			}
		}
		double horizontalOffset = ItemsPopup.HorizontalOffset;
		ItemsPopup.HorizontalOffset = horizontalOffset + 0.01;
		ItemsPopup.HorizontalOffset = horizontalOffset;
	}

	internal CustomPopupPlacement[] PlacePopupBelow(Size popupSize, Size targetSize, Point offset)
	{
		return new CustomPopupPlacement[1]
		{
			new CustomPopupPlacement(new Point(0.0, targetSize.Height + 2.0), PopupPrimaryAxis.Horizontal)
		};
	}

	internal void UpdatePopupMaxHeight()
	{
		try
		{
			FrameworkElement frameworkElement = (FrameworkElement)(((object)DropdownContainer) ?? ((object)this));
			Point point = frameworkElement.PointToScreen(new Point(0.0, frameworkElement.ActualHeight));
			double num = PresentationSource.FromVisual(this)?.CompositionTarget?.TransformToDevice.M22 ?? 1.0;
			double num2 = point.Y / num;
			double num3 = SystemParameters.WorkArea.Bottom - num2 - 16.0;
			if (num3 < 100.0)
			{
				num3 = 200.0;
			}
			DropDownBorder.MaxHeight = Math.Min(260.0, Math.Max(100.0, num3));
		}
		catch
		{
			DropDownBorder.MaxHeight = 260.0;
		}
	}

	internal void DropdownContainer_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (IsClickInsidePopup(e.OriginalSource as DependencyObject))
		{
			return;
		}
		e.Handled = true;
		if (ItemsPopup.IsOpen)
		{
			ClosePopup();
			return;
		}
		ItemsPopup.IsOpen = true;
		if (DropdownToggle != null)
		{
			DropdownToggle.IsChecked = true;
		}
	}

	internal void OnWindowMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (ItemsPopup.IsOpen && (!(e.OriginalSource is DependencyObject node) || DropdownContainer == null || !IsInside(node, DropdownContainer)))
		{
			ClosePopup();
		}
	}

	internal static bool IsInside(DependencyObject node, DependencyObject parent)
	{
		for (DependencyObject dependencyObject = node; dependencyObject != null; dependencyObject = VisualTreeHelper.GetParent(dependencyObject) ?? LogicalTreeHelper.GetParent(dependencyObject))
		{
			if (dependencyObject == parent)
			{
				return true;
			}
		}
		return false;
	}

	internal bool IsClickInsidePopup(DependencyObject? source)
	{
		if (source == null || ItemsPopup == null)
		{
			return false;
		}
		for (DependencyObject dependencyObject = source; dependencyObject != null; dependencyObject = VisualTreeHelper.GetParent(dependencyObject) ?? LogicalTreeHelper.GetParent(dependencyObject))
		{
			if (dependencyObject == ItemsPopup || dependencyObject == DropDownBorder || dependencyObject == ItemsScrollViewer || dependencyObject == ItemsListPanel)
			{
				return true;
			}
			if (dependencyObject == ItemsPopup.Child)
			{
				return true;
			}
		}
		return false;
	}

	internal void DropDownBorder_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		if (ItemsScrollViewer != null && ItemsScrollViewer.ScrollableHeight > 0.0)
		{
			double num = 36.0 * ((double)e.Delta / 120.0);
			double offset = Math.Clamp(ItemsScrollViewer.VerticalOffset - num, 0.0, ItemsScrollViewer.ScrollableHeight);
			ItemsScrollViewer.ScrollToVerticalOffset(offset);
		}
		e.Handled = true;
	}

	internal void HookParentWindowEvents()
	{
		Window window = Window.GetWindow(this);
		if (window != null)
		{
			window.Deactivated += delegate
			{
				ClosePopup();
			};
			window.LocationChanged += delegate
			{
				ClosePopup();
			};
			window.IsVisibleChanged += delegate
			{
				ClosePopup();
			};
			window.PreviewMouseDown -= OnWindowMouseDown;
			window.PreviewMouseDown += OnWindowMouseDown;
		}
	}

	public void ClosePopup()
	{
		if (ItemsPopup != null && ItemsPopup.IsOpen)
		{
			ItemsPopup.IsOpen = false;
		}
		if (DropdownToggle != null)
		{
			DropdownToggle.IsChecked = false;
		}
	}

	internal void EnableCheckBox_Changed(object sender, RoutedEventArgs e)
	{
		_isItemCheckEnabled = (EnableCheckBox?.IsChecked == true);
		UpdateContainerState();
		if (!_isInitializing)
		{
			this.ItemCheckChanged?.Invoke(this, new RoutedEventArgs());
		}
	}

	internal void UpdateContainerState()
	{
		if (DropdownContainer != null)
		{
			DropdownContainer.IsEnabled = _isItemCheckEnabled;
			DropdownContainer.Opacity = (_isItemCheckEnabled ? 1.0 : 0.45);
		}
	}

	public void SetPreset(ItemFilterPreset preset)
	{
		_preset = preset;
		_items.Clear();
		_items.AddRange(PresetItems(preset));
		RebuildUi();
	}

	public static List<FilterItem> PresetItems(ItemFilterPreset preset)
	{
		List<FilterItem> list = new List<FilterItem>();
		switch (preset)
		{
		case ItemFilterPreset.Weapons:
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2073(),
				Keyword = StringDecryptor.Decode_578(),
				Category = StringDecryptor.Decode_742(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2074(),
				Keyword = StringDecryptor.Decode_574(),
				Category = StringDecryptor.Decode_742(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2075(),
				Keyword = StringDecryptor.Decode_721(),
				Category = StringDecryptor.Decode_742(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2076(),
				Keyword = StringDecryptor.Decode_722(),
				Category = StringDecryptor.Decode_742(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2077(),
				Keyword = StringDecryptor.Decode_1283(),
				Category = StringDecryptor.Decode_742(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2078(),
				Keyword = StringDecryptor.Decode_573(),
				Category = StringDecryptor.Decode_744(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2079(),
				Keyword = StringDecryptor.Decode_575(),
				Category = StringDecryptor.Decode_744(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2080(),
				Keyword = StringDecryptor.Decode_576(),
				Category = StringDecryptor.Decode_744(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_909(),
				Keyword = StringDecryptor.Decode_577(),
				Category = StringDecryptor.Decode_744(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2081(),
				Keyword = StringDecryptor.Decode_839(),
				Category = StringDecryptor.Decode_2082(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2083(),
				Keyword = StringDecryptor.Decode_740(),
				Category = StringDecryptor.Decode_2082(),
				IsSelected = false
			});
			break;
		case ItemFilterPreset.RightClick:
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_745(),
				Keyword = StringDecryptor.Decode_2084(),
				Category = StringDecryptor.Decode_745(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2085(),
				Keyword = StringDecryptor.Decode_1205(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2086(),
				Keyword = StringDecryptor.Decode_515(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2087(),
				Keyword = StringDecryptor.Decode_731(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2088(),
				Keyword = StringDecryptor.Decode_732(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2089(),
				Keyword = StringDecryptor.Decode_738(),
				Category = StringDecryptor.Decode_2090(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2091(),
				Keyword = StringDecryptor.Decode_719(),
				Category = StringDecryptor.Decode_2090(),
				IsSelected = false
			});
			break;
		case ItemFilterPreset.Projectiles:
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2085(),
				Keyword = StringDecryptor.Decode_1205(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2092(),
				Keyword = StringDecryptor.Decode_733(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2093(),
				Keyword = StringDecryptor.Decode_1206(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2086(),
				Keyword = StringDecryptor.Decode_515(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2087(),
				Keyword = StringDecryptor.Decode_731(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2088(),
				Keyword = StringDecryptor.Decode_732(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2094(),
				Keyword = StringDecryptor.Decode_1208(),
				Category = StringDecryptor.Decode_398(),
				IsSelected = false
			});
			break;
		case ItemFilterPreset.Bows:
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2095(),
				Keyword = StringDecryptor.Decode_723(),
				Category = StringDecryptor.Decode_2095(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2096(),
				Keyword = StringDecryptor.Decode_724(),
				Category = StringDecryptor.Decode_2095(),
				IsSelected = false
			});
			break;
		case ItemFilterPreset.BlockESP:
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2097(),
				Keyword = StringDecryptor.Decode_586(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_1371(),
				Keyword = StringDecryptor.Decode_968(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2099(),
				Keyword = StringDecryptor.Decode_757(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2100(),
				Keyword = StringDecryptor.Decode_970(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2101(),
				Keyword = StringDecryptor.Decode_587(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_1382(),
				Keyword = StringDecryptor.Decode_692(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_1383(),
				Keyword = StringDecryptor.Decode_1367(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2102(),
				Keyword = StringDecryptor.Decode_684(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2103(),
				Keyword = StringDecryptor.Decode_973(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2104(),
				Keyword = StringDecryptor.Decode_971(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2105(),
				Keyword = StringDecryptor.Decode_972(),
				Category = StringDecryptor.Decode_2098(),
				IsSelected = false
			});
			break;
		case ItemFilterPreset.StorageESP:
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2106(),
				Keyword = StringDecryptor.Decode_148(),
				Category = StringDecryptor.Decode_2107(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2108(),
				Keyword = StringDecryptor.Decode_149(),
				Category = StringDecryptor.Decode_2107(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2109(),
				Keyword = StringDecryptor.Decode_150(),
				Category = StringDecryptor.Decode_2107(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2110(),
				Keyword = StringDecryptor.Decode_151(),
				Category = StringDecryptor.Decode_2107(),
				IsSelected = true
			});
			break;
		case ItemFilterPreset.ItemESP:
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_1370(),
				Keyword = StringDecryptor.Decode_586(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2111(),
				Keyword = StringDecryptor.Decode_585(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_902(),
				Keyword = StringDecryptor.Decode_1226(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2112(),
				Keyword = StringDecryptor.Decode_763(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_917(),
				Keyword = StringDecryptor.Decode_750(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2113(),
				Keyword = StringDecryptor.Decode_455(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_912(),
				Keyword = StringDecryptor.Decode_730(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2114(),
				Keyword = StringDecryptor.Decode_764(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_910(),
				Keyword = StringDecryptor.Decode_721(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = true
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_1374(),
				Keyword = StringDecryptor.Decode_757(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_1372(),
				Keyword = StringDecryptor.Decode_970(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_1373(),
				Keyword = StringDecryptor.Decode_587(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_2115(),
				Keyword = StringDecryptor.Decode_151(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_1214(),
				Keyword = StringDecryptor.Decode_515(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = false
			});
			list.Add(new FilterItem
			{
				DisplayName = StringDecryptor.Decode_1216(),
				Keyword = StringDecryptor.Decode_766(),
				Category = StringDecryptor.Decode_748(),
				IsSelected = false
			});
			break;
		case ItemFilterPreset.ESPTargets:
		{
			(string, string, bool)[] array_ = Class79.array;
			for (int i = 0; i < array_.Length; i++)
			{
				var (displayName3, keyword3, isSelected3) = array_[i];
				list.Add(new FilterItem
				{
					DisplayName = displayName3,
					Keyword = keyword3,
					Category = StringDecryptor.Decode_2116(),
					IsSelected = isSelected3
				});
			}
			break;
		}
		case ItemFilterPreset.ChestStealer:
		{
			(string, string, bool)[] array_ = Class233.array;
			for (int i = 0; i < array_.Length; i++)
			{
				var (displayName2, keyword2, isSelected2) = array_[i];
				list.Add(new FilterItem
				{
					DisplayName = displayName2,
					Keyword = keyword2,
					Category = StringDecryptor.Decode_2117(),
					IsSelected = isSelected2
				});
			}
			break;
		}
		case ItemFilterPreset.SorterJunk:
		{
			(string, string, bool)[] array_ = Class263.array_1;
			for (int i = 0; i < array_.Length; i++)
			{
				var (displayName, keyword, isSelected) = array_[i];
				list.Add(new FilterItem
				{
					DisplayName = displayName,
					Keyword = keyword,
					Category = StringDecryptor.Decode_1230(),
					IsSelected = isSelected
				});
			}
			break;
		}
		}
		return list;
	}

	internal void SetItemSelection(FilterItem item, bool isSelected)
	{
		if (item.IsSelected == isSelected)
		{
			return;
		}
		if (_singleSelection && isSelected)
		{
			foreach (FilterItem item2 in _items)
			{
				if (item2 == item || !item2.IsSelected)
				{
					continue;
				}
				item2.IsSelected = false;
				if (_itemCheckBoxes.TryGetValue(item2, out CheckBox value))
				{
					_isUpdatingCheckState = true;
					try
					{
						value.IsChecked = false;
					}
					finally
					{
						_isUpdatingCheckState = false;
					}
				}
			}
		}
		item.IsSelected = isSelected;
		if (_itemCheckBoxes.TryGetValue(item, out CheckBox value2))
		{
			_isUpdatingCheckState = true;
			try
			{
				value2.IsChecked = isSelected;
			}
			finally
			{
				_isUpdatingCheckState = false;
			}
		}
		UpdateCategoryCheckState(item.Category);
		UpdateSummary();
		if (!_isInitializing)
		{
			this.SelectionChanged?.Invoke(this, new RoutedEventArgs());
		}
		if (_singleSelection && isSelected)
		{
			ClosePopup();
		}
	}

	internal void UpdateCategoryCheckState(string category)
	{
		if (string.IsNullOrEmpty(category) || !_categoryCheckBoxes.TryGetValue(category, out CheckBox value))
		{
			return;
		}
		List<FilterItem> list = _items.Where((FilterItem i) => i.Category == category).ToList();
		if (list.Count == 0)
		{
			return;
		}
		bool flag = list.All((FilterItem i) => i.IsSelected);
		bool flag2 = list.Any((FilterItem i) => i.IsSelected);
		_isUpdatingCheckState = true;
		try
		{
			value.IsChecked = (flag ? new bool?(true) : (flag2 ? ((bool?)null) : new bool?(false)));
		}
		finally
		{
			_isUpdatingCheckState = false;
		}
	}

	internal void SyncAllCheckBoxes()
	{
		_isUpdatingCheckState = true;
		try
		{
			foreach (FilterItem item in _items)
			{
				if (_itemCheckBoxes.TryGetValue(item, out CheckBox value))
				{
					value.IsChecked = item.IsSelected;
				}
			}
			foreach (IGrouping<string, FilterItem> item2 in from i in _items
				group i by i.Category)
			{
				if (_categoryCheckBoxes.TryGetValue(item2.Key, out CheckBox value2))
				{
					bool flag = item2.All((FilterItem i) => i.IsSelected);
					bool flag2 = item2.Any((FilterItem i) => i.IsSelected);
					value2.IsChecked = (flag ? new bool?(true) : (flag2 ? ((bool?)null) : new bool?(false)));
				}
			}
		}
		finally
		{
			_isUpdatingCheckState = false;
		}
		UpdateSummary();
	}

	internal static T? FindVisualParent<T>(DependencyObject? child) where T : DependencyObject
	{
		for (DependencyObject dependencyObject = child; dependencyObject != null; dependencyObject = VisualTreeHelper.GetParent(dependencyObject))
		{
			if (dependencyObject is T result)
			{
				return result;
			}
		}
		return null;
	}

	internal void RebuildUi()
	{
		if (ItemsListPanel == null)
		{
			return;
		}
		ItemsListPanel.Children.Clear();
		_itemCheckBoxes.Clear();
		_categoryCheckBoxes.Clear();
		Style style = TryFindResource(StringDecryptor.Decode_2118()) as Style;
		foreach (IGrouping<string, FilterItem> item2 in (from i in _items
			group i by i.Category).ToList())
		{
			string categoryName = item2.Key;
			List<FilterItem> list = item2.ToList();
			if (ShowCategoryHeaders && list.Count > 1)
			{
				Border headerBorder = new Border
				{
					Background = new SolidColorBrush(Color.FromArgb(51, byte.MaxValue, 64, 129)),
					CornerRadius = new CornerRadius(5.0),
					Padding = new Thickness(8.0, 5.0, 8.0, 5.0),
					Margin = new Thickness(3.0, 4.0, 3.0, 2.0),
					Cursor = Cursors.Hand
				};
				headerBorder.MouseEnter += delegate
				{
					headerBorder.Background = new SolidColorBrush(Color.FromArgb(85, byte.MaxValue, 64, 129));
				};
				headerBorder.MouseLeave += delegate
				{
					headerBorder.Background = new SolidColorBrush(Color.FromArgb(51, byte.MaxValue, 64, 129));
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
				TextBlock textBlock = new TextBlock
				{
					Text = categoryName,
					FontSize = 11.0,
					FontWeight = FontWeights.SemiBold,
					VerticalAlignment = VerticalAlignment.Center
				};
				textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
				Grid.SetColumn(textBlock, 0);
				bool flag = list.All((FilterItem i) => i.IsSelected);
				bool flag2 = list.Any((FilterItem i) => i.IsSelected);
				CheckBox checkBox = new CheckBox
				{
					IsThreeState = true,
					IsChecked = (flag ? new bool?(true) : (flag2 ? ((bool?)null) : new bool?(false))),
					VerticalAlignment = VerticalAlignment.Center,
					Focusable = false
				};
				if (style != null)
				{
					checkBox.Style = style;
				}
				else
				{
					checkBox.SetResourceReference(FrameworkElement.StyleProperty, StringDecryptor.Decode_2118());
				}
				Grid.SetColumn(checkBox, 1);
				_categoryCheckBoxes[categoryName] = checkBox;
				Action toggleCategory = delegate
				{
					List<FilterItem> list2 = _items.Where((FilterItem i) => i.Category == categoryName).ToList();
					bool isSelected = !list2.All((FilterItem i) => i.IsSelected);
					foreach (FilterItem item3 in list2)
					{
						SetItemSelection(item3, isSelected);
					}
				};
				headerBorder.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
				{
					if (!(e.OriginalSource is DependencyObject child) || FindVisualParent<CheckBox>(child) == null)
					{
						toggleCategory();
						e.Handled = true;
					}
				};
				checkBox.Click += delegate(object s, RoutedEventArgs e)
				{
					toggleCategory();
					e.Handled = true;
				};
				grid.Children.Add(textBlock);
				grid.Children.Add(checkBox);
				headerBorder.Child = grid;
				ItemsListPanel.Children.Add(headerBorder);
			}
			foreach (FilterItem item in list)
			{
				bool flag3 = list.Count == 1;
				bool flag4 = _singleSelection || flag3 || !ShowCategoryHeaders;
				Border rowBorder = new Border
				{
					Tag = item,
					Background = Brushes.Transparent,
					CornerRadius = new CornerRadius(5.0),
					Padding = new Thickness(flag4 ? 10 : 16, 5.0, 10.0, 5.0),
					Margin = new Thickness(3.0, 1.0, 3.0, 1.0),
					Cursor = Cursors.Hand
				};
				rowBorder.MouseEnter += delegate
				{
					rowBorder.Background = new SolidColorBrush(Color.FromArgb(34, byte.MaxValue, byte.MaxValue, byte.MaxValue));
				};
				rowBorder.MouseLeave += delegate
				{
					rowBorder.Background = Brushes.Transparent;
				};
				Grid grid2 = new Grid();
				grid2.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = new GridLength(1.0, GridUnitType.Star)
				});
				if (!_singleSelection)
				{
					grid2.ColumnDefinitions.Add(new ColumnDefinition
					{
						Width = GridLength.Auto
					});
				}
				TextBlock textBlock2 = new TextBlock
				{
					Text = (flag3 ? categoryName : item.DisplayName),
					FontSize = 12.0,
					VerticalAlignment = VerticalAlignment.Center
				};
				textBlock2.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_859());
				Grid.SetColumn(textBlock2, 0);
				rowBorder.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
				{
					if (!(e.OriginalSource is DependencyObject child) || FindVisualParent<CheckBox>(child) == null)
					{
						if (_singleSelection)
						{
							SetItemSelection(item, isSelected: true);
						}
						else
						{
							SetItemSelection(item, !item.IsSelected);
						}
						e.Handled = true;
					}
				};
				if (!_singleSelection)
				{
					CheckBox checkBox2 = new CheckBox
					{
						IsChecked = item.IsSelected,
						VerticalAlignment = VerticalAlignment.Center,
						Tag = item,
						Focusable = false
					};
					if (style != null)
					{
						checkBox2.Style = style;
					}
					else
					{
						checkBox2.SetResourceReference(FrameworkElement.StyleProperty, StringDecryptor.Decode_2118());
					}
					Grid.SetColumn(checkBox2, 1);
					_itemCheckBoxes[item] = checkBox2;
					checkBox2.Checked += delegate(object s, RoutedEventArgs e)
					{
						if (!_isUpdatingCheckState)
						{
							SetItemSelection(item, isSelected: true);
							e.Handled = true;
						}
					};
					checkBox2.Unchecked += delegate(object s, RoutedEventArgs e)
					{
						if (!_isUpdatingCheckState)
						{
							SetItemSelection(item, isSelected: false);
							e.Handled = true;
						}
					};
					checkBox2.Click += delegate(object s, RoutedEventArgs e)
					{
						e.Handled = true;
					};
					grid2.Children.Add(checkBox2);
				}
				grid2.Children.Add(textBlock2);
				rowBorder.Child = grid2;
				ItemsListPanel.Children.Add(rowBorder);
			}
		}
		UpdateSummary();
	}

	internal void UpdateSummary()
	{
		if (SummaryText == null)
		{
			return;
		}
		List<FilterItem> list = _items.Where((FilterItem i) => i.IsSelected).ToList();
		if (list.Count == 0)
		{
			VectorHelper.smethod_4162(SummaryText, StringDecryptor.Decode_2119());
			SummaryText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
			return;
		}
		if (list.Count == _items.Count)
		{
			VectorHelper.smethod_4162(SummaryText, StringDecryptor.Decode_2120());
			SummaryText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_859());
			return;
		}
		ItemFilterPreset preset = _preset;
		if ((uint)(preset - 4) > 3u)
		{
			List<IGrouping<string, FilterItem>> source = (from i in _items
				group i by i.Category).ToList();
			List<string> list2 = (from g in source
				where g.All((FilterItem i) => i.IsSelected)
				select g.Key).ToList();
			int num = source.Sum((IGrouping<string, FilterItem> g) => g.Count((FilterItem i) => !i.IsSelected));
			if (list2.Count > 0 && num == source.Where((IGrouping<string, FilterItem> g) => !g.All((FilterItem i) => i.IsSelected)).Sum((IGrouping<string, FilterItem> g) => g.Count()))
			{
				if (list2.Count == 1)
				{
					SummaryText.Text = StringDecryptor.Decode_2121() + list2[0];
					SummaryText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_859());
					return;
				}
				if (list2.Count <= 2)
				{
					SummaryText.Text = string.Join(StringDecryptor.Decode_248(), list2);
					SummaryText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_859());
					return;
				}
			}
		}
		List<string> list3 = list.Select((FilterItem i) => i.DisplayName).ToList();
		if (list3.Count <= 2)
		{
			SummaryText.Text = string.Join(StringDecryptor.Decode_248(), list3);
			SummaryText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_859());
			return;
		}
		TextBlock summaryText = SummaryText;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(15, 1);
		defaultInterpolatedStringHandler.AppendFormatted(list3.Count);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2122());
		summaryText.Text = defaultInterpolatedStringHandler.ToStringAndClear();
		SummaryText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_859());
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri(StringDecryptor.Decode_2123(), UriKind.Relative);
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
			HeaderGrid = (Grid)target;
			break;
		case 2:
			TitleText = (TextBlock)target;
			break;
		case 3:
			EnableCheckBox = (CheckBox)target;
			EnableCheckBox.Checked += EnableCheckBox_Changed;
			EnableCheckBox.Unchecked += EnableCheckBox_Changed;
			break;
		case 4:
			DropdownContainer = (Grid)target;
			DropdownContainer.PreviewMouseLeftButtonDown += DropdownContainer_PreviewMouseLeftButtonDown;
			break;
		case 5:
			DropdownToggle = (ToggleButton)target;
			break;
		case 6:
			SummaryText = (TextBlock)target;
			break;
		case 7:
			ItemsPopup = (Popup)target;
			break;
		case 8:
			DropDownBorder = (Border)target;
			DropDownBorder.PreviewMouseWheel += DropDownBorder_PreviewMouseWheel;
			break;
		case 9:
			ItemsScrollViewer = (ScrollViewer)target;
			break;
		case 10:
			ItemsListPanel = (StackPanel)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
