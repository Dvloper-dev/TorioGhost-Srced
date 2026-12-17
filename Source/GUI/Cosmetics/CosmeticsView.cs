using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Numerics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using TorioClient.GUI.Settings;
using ns1;
using ns2;
using ns3;
using ns4;

namespace TorioClient.GUI.Cosmetics;

internal sealed class CosmeticsView : UserControl
{
	private sealed class Card
	{
		public required CosmeticDef Def;

		public required Border Root;

		public required WriteableBitmap Bitmap;

		public required Image Star;

		public required Border Inner;

		public bool Hover;

		public bool Worn;

		public bool Rendered;
	}

	private const int Oversample = 1;

	private readonly bool _compact;

	private readonly double _cardPreviewW;

	private readonly double _cardPreviewH;

	private readonly List<Card> _cards = new List<Card>();

	private List<Card> _order = new List<Card>();

	private readonly TextBox _search = new TextBox();

	private readonly WrapPanel _categoryBar = new WrapPanel();

	private readonly UniformGrid _grid = new UniformGrid
	{
		Columns = 3,
		VerticalAlignment = VerticalAlignment.Top
	};

	private readonly ScrollViewer _scroll = new ScrollViewer();

	private readonly DispatcherTimer _timer;

	private string _category = StringDecryptor.Decode_2643();

	private CosmeticDef? _selected;

	private bool _built;

	private int _tick;

	private readonly ColumnDefinition _panelColumn = new ColumnDefinition
	{
		Width = new GridLength(0.0)
	};

	private Border? _panel;

	private Func<bool>? _prewarmWhile;

	private static readonly Brush HoverFill = Frozen(new SolidColorBrush(Color.FromArgb(22, byte.MaxValue, byte.MaxValue, byte.MaxValue)));

	private static readonly Brush SelectedFill = Frozen(new SolidColorBrush(Color.FromArgb(38, byte.MaxValue, byte.MaxValue, byte.MaxValue)));

	private static readonly Brush SelectedEdge = Frozen(new SolidColorBrush(Color.FromArgb(153, byte.MaxValue, byte.MaxValue, byte.MaxValue)));

	private readonly Border _streamChip = new Border
	{
		Height = 30.0,
		CornerRadius = new CornerRadius(8.0),
		BorderThickness = new Thickness(1.0),
		Cursor = Cursors.Hand
	};

	private WriteableBitmap? _bigBitmap;

	private readonly List<Struct316> _bigTris = new List<Struct316>(8192);

	private readonly List<Struct294> _bigPolys = new List<Struct294>(8192);

	private readonly Stopwatch _bigClock = Stopwatch.StartNew();

	private double? _userAngle;

	private double _spin;

	private bool _dragging;

	private double _dragX;

	private double _lastRenderT;

	private double _lastMoveT;

	private const double DragRadPerPx = 0.012;

	private readonly List<Struct316> _cardTris = new List<Struct316>(4096);

	private readonly List<Struct294> _cardPolys = new List<Struct294>(4096);

	private const double StillTime = 1.3;

	private readonly Border _info = new Border
	{
		Padding = new Thickness(6.0, 6.0, 6.0, 10.0)
	};

	private readonly TextBlock _infoName = new TextBlock();

	private readonly TextBlock _infoCategory = new TextBlock();

	private readonly StackPanel _infoColor = new StackPanel();

	private readonly ContentControl _infoSettings = new ContentControl
	{
		Focusable = false
	};

	private readonly ScrollViewer _rightScroll = new ScrollViewer();

	private readonly Border _wearButton = new Border();

	private readonly TextBlock _optionsHeader = new TextBlock();

	private static readonly ImageSource StarFilled = LoadImage(StringDecryptor.Decode_2657());

	private static readonly ImageSource StarOutline = LoadImage(StringDecryptor.Decode_2658());

	private double PanelWidth => _compact ? 260 : 215;

	private double BigPreviewH => _compact ? 225 : 185;

	private double Fs
	{
		get
		{
			if (!_compact)
			{
				return 12.0;
			}
			return 13.5;
		}
	}

	public CosmeticsView(bool compact)
	{
		_compact = compact;
		_cardPreviewW = (compact ? 150 : 128);
		_cardPreviewH = (compact ? 150 : 128);
		_timer = new DispatcherTimer(DispatcherPriority.Render)
		{
			Interval = TimeSpan.FromMilliseconds(33L, 0L)
		};
		_timer.Tick += delegate
		{
			OnTick();
		};
		base.IsVisibleChanged += delegate
		{
			if (base.IsVisible)
			{
				Start();
			}
			else
			{
				_timer.Stop();
			}
		};
		base.Loaded += delegate
		{
			CosmeticsService.Changed += OnServiceChanged;
			CosmeticsService.LooksChanged += OnLooksChanged;
		};
		base.Unloaded += delegate
		{
			CosmeticsService.Changed -= OnServiceChanged;
			CosmeticsService.LooksChanged -= OnLooksChanged;
			_timer.Stop();
		};
	}

	private void OnServiceChanged()
	{
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			Refresh(full: true);
		});
	}

	private void OnLooksChanged()
	{
		base.Dispatcher.BeginInvoke((Action)delegate
		{
			foreach (Card card in _cards)
			{
				card.Rendered = false;
			}
		});
	}

	public void Start()
	{
		if (CosmeticsService.Host != null)
		{
			if (!_built)
			{
				Build();
			}
			SortCards();
			Refresh(full: true);
			_timer.Start();
			if (_selected == null)
			{
				ShowInfo(CosmeticsService.Equipped().FirstOrDefault(HasOptions) ?? CosmeticsService.Equipped().FirstOrDefault() ?? CosmeticsService.Items.FirstOrDefault());
			}
			OnTick();
		}
	}

	public void Prewarm(Func<bool> keepGoing)
	{
		if (CosmeticsService.Host != null && keepGoing())
		{
			if (!_built)
			{
				Build();
			}
			SortCards();
			Refresh(full: true);
			_prewarmWhile = keepGoing;
			PrewarmNext();
		}
	}

	private void PrewarmNext()
	{
		Func<bool>? prewarmWhile = _prewarmWhile;
		if (prewarmWhile == null || !prewarmWhile())
		{
			_prewarmWhile = null;
			return;
		}
		foreach (Card card in _cards)
		{
			if (!card.Rendered)
			{
				card.Rendered = true;
				try
				{
					RenderCardStill(card);
				}
				catch (Exception)
				{
				}
				base.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(PrewarmNext));
				break;
			}
		}
	}

	private void Build()
	{
		_built = true;
		double fs = Fs;
		Grid grid = new Grid();
		for (int i = 0; i < 3; i++)
		{
			grid.RowDefinitions.Add(new RowDefinition
			{
				Height = ((i == 2) ? new GridLength(1.0, GridUnitType.Star) : GridLength.Auto)
			});
		}
		FrameworkElement element = Placeholder(_search, StringDecryptor.Decode_2645(), fs);
		_search.TextChanged += delegate
		{
			ApplyFilter();
		};
		OverlayTextBoxHelper.Attach(_search, null, delegate
		{
			_search.Text = StringDecryptor.Decode_0();
		});
		Grid grid2 = new Grid
		{
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0)
		};
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid2.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid2.Children.Add(element);
		_streamChip.Margin = new Thickness(8.0, 0.0, 0.0, 0.0);
		_streamChip.Padding = new Thickness(12.0, 0.0, 12.0, 0.0);
		_streamChip.Child = new TextBlock
		{
			Text = StringDecryptor.Decode_2646(),
			FontSize = fs,
			FontWeight = FontWeights.SemiBold,
			VerticalAlignment = VerticalAlignment.Center
		};
		_streamChip.ToolTip = StringDecryptor.Decode_2647();
		Clickable(_streamChip, delegate
		{
			CosmeticsService.SetShowOnStream(!CosmeticsService.ShowOnStream);
			RefreshStreamChip();
		});
		Grid.SetColumn(_streamChip, 1);
		grid2.Children.Add(_streamChip);
		grid.Children.Add(grid2);
		string[] categories = CosmeticsService.Categories;
		foreach (string text in categories)
		{
			Border chip = new Border
			{
				CornerRadius = new CornerRadius(12.0),
				Padding = new Thickness(12.0, 4.0, 12.0, 4.0),
				Margin = new Thickness(0.0, 0.0, 6.0, 6.0),
				BorderThickness = new Thickness(1.0),
				Cursor = Cursors.Hand,
				Tag = text,
				Child = new TextBlock
				{
					Text = text,
					FontSize = fs,
					FontWeight = FontWeights.SemiBold
				}
			};
			Clickable(chip, delegate
			{
				_category = (string)chip.Tag;
				ApplyFilter();
				RefreshChips();
			});
			_categoryBar.Children.Add(chip);
		}
		Grid.SetRow(_categoryBar, 1);
		grid.Children.Add(_categoryBar);
		Grid grid3 = new Grid();
		grid3.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid3.ColumnDefinitions.Add(_panelColumn);
		_scroll.Content = _grid;
		_scroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
		_scroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
		_scroll.SetResourceReference(FrameworkElement.StyleProperty, StringDecryptor.Decode_2648());
		_scroll.SizeChanged += delegate
		{
			_grid.Columns = Math.Max(2, (int)((_scroll.ActualWidth - 10.0) / (_cardPreviewW * 0.72 + 9.0)));
		};
		grid3.Children.Add(_scroll);
		double pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		foreach (CosmeticDef item in CosmeticsService.Items)
		{
			_cards.Add(MakeCard(item, pixelsPerDip, fs));
		}
		_rightScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
		_rightScroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
		_rightScroll.SetResourceReference(FrameworkElement.StyleProperty, StringDecryptor.Decode_2648());
		_rightScroll.Loaded += delegate
		{
			_rightScroll.ApplyTemplate();
			if (_rightScroll.Template?.FindName(StringDecryptor.Decode_2659(), _rightScroll) is ScrollBar scrollBar)
			{
				scrollBar.SetBinding(UIElement.VisibilityProperty, new Binding(StringDecryptor.Decode_2660())
				{
					Source = _rightScroll
				});
			}
		};
		_panel = new Border
		{
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Stretch,
			CornerRadius = new CornerRadius(10.0),
			BorderThickness = new Thickness(1.0),
			ClipToBounds = true,
			Child = _rightScroll
		};
		_panel.SetResourceReference(Border.BackgroundProperty, StringDecryptor.Decode_855());
		_panel.SetResourceReference(Border.BorderBrushProperty, StringDecryptor.Decode_372());
		_panelColumn.Width = new GridLength(PanelWidth + 6.0);
		double num2 = PanelWidth - 14.0;
		_bigBitmap = new WriteableBitmap((int)(num2 * pixelsPerDip * 1.0), (int)(BigPreviewH * pixelsPerDip * 1.0), 96.0 * pixelsPerDip * 1.0, 96.0 * pixelsPerDip * 1.0, PixelFormats.Pbgra32, null);
		Image image = new Image
		{
			Source = _bigBitmap,
			Stretch = Stretch.Uniform,
			MaxWidth = num2,
			MaxHeight = BigPreviewH
		};
		RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.LowQuality);
		Border border = new Border
		{
			CornerRadius = new CornerRadius(8.0),
			Background = PreviewBackground(),
			Margin = new Thickness(0.0, 0.0, 0.0, 10.0),
			Child = image,
			ClipToBounds = true
		};
		HookPreviewDrag(border);
		_infoName.FontSize = fs + 3.0;
		_infoName.FontWeight = FontWeights.SemiBold;
		_infoName.TextTrimming = TextTrimming.CharacterEllipsis;
		_infoName.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_859());
		_infoCategory.FontSize = fs - 2.0;
		_infoCategory.FontWeight = FontWeights.SemiBold;
		_infoCategory.Margin = new Thickness(0.0, 1.0, 0.0, 0.0);
		_infoCategory.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
		_wearButton.Height = 32.0;
		_wearButton.CornerRadius = new CornerRadius(8.0);
		_wearButton.BorderThickness = new Thickness(1.0);
		_wearButton.Margin = new Thickness(0.0, 10.0, 0.0, 4.0);
		_wearButton.Cursor = Cursors.Hand;
		_wearButton.Child = new TextBlock
		{
			FontSize = fs + 1.0,
			FontWeight = FontWeights.SemiBold,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		Clickable(_wearButton, delegate
		{
			if (_selected != null)
			{
				CosmeticsService.Toggle(_selected);
				RefreshWearButton();
				Refresh();
			}
		});
		Class885.smethod_4162(_optionsHeader, StringDecryptor.Decode_2649());
		_optionsHeader.FontSize = fs - 2.0;
		_optionsHeader.FontWeight = FontWeights.SemiBold;
		_optionsHeader.Margin = new Thickness(0.0, 12.0, 0.0, 0.0);
		_optionsHeader.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(border);
		stackPanel.Children.Add(_infoName);
		stackPanel.Children.Add(_infoCategory);
		stackPanel.Children.Add(_wearButton);
		stackPanel.Children.Add(_optionsHeader);
		stackPanel.Children.Add(_infoColor);
		stackPanel.Children.Add(_infoSettings);
		_info.Child = stackPanel;
		_rightScroll.Content = _info;
		Grid.SetColumn(_panel, 1);
		grid3.Children.Add(_panel);
		Grid.SetRow(grid3, 2);
		grid.Children.Add(grid3);
		base.Content = grid;
	}

	private Card MakeCard(CosmeticDef def, double dpi, double fs)
	{
		WriteableBitmap writeableBitmap = new WriteableBitmap((int)(_cardPreviewW * dpi * 1.0), (int)(_cardPreviewH * dpi * 1.0), 96.0 * dpi * 1.0, 96.0 * dpi * 1.0, PixelFormats.Pbgra32, null);
		Image image = new Image
		{
			Source = writeableBitmap,
			Stretch = Stretch.Uniform
		};
		RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.LowQuality);
		Image image2 = new Image
		{
			Width = fs + 4.0,
			Height = fs + 4.0,
			Stretch = Stretch.Uniform,
			IsHitTestVisible = false
		};
		RenderOptions.SetBitmapScalingMode(image2, BitmapScalingMode.HighQuality);
		Border border = new Border
		{
			Child = image2,
			Background = Brushes.Transparent,
			Padding = new Thickness(4.0),
			Margin = new Thickness(0.0, 2.0, 3.0, 0.0),
			Cursor = Cursors.Hand,
			HorizontalAlignment = HorizontalAlignment.Right,
			VerticalAlignment = VerticalAlignment.Top
		};
		border.MouseLeftButtonUp += delegate(object _, MouseButtonEventArgs e)
		{
			CosmeticsService.ToggleFavorite(def);
			Refresh(full: true);
			e.Handled = true;
		};
		border.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			e.Handled = true;
		};
		Grid grid = new Grid();
		grid.Children.Add(image);
		grid.Children.Add(border);
		TextBlock textBlock = new TextBlock
		{
			Text = def.Name,
			FontSize = fs - 1.0,
			FontWeight = FontWeights.SemiBold,
			TextTrimming = TextTrimming.CharacterEllipsis,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(6.0, 0.0, 6.0, 7.0),
			ToolTip = def.Name
		};
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
		StackPanel stackPanel = new StackPanel();
		stackPanel.Children.Add(grid);
		stackPanel.Children.Add(textBlock);
		Border border2 = new Border
		{
			CornerRadius = new CornerRadius(8.0),
			Child = stackPanel,
			ClipToBounds = true
		};
		Border border3 = new Border
		{
			Margin = new Thickness(0.0, 0.0, 6.0, 6.0),
			CornerRadius = new CornerRadius(9.0),
			BorderThickness = new Thickness(1.5),
			Cursor = Cursors.Hand,
			ClipToBounds = true,
			BorderBrush = Brushes.Transparent,
			Background = PreviewBackground(),
			Child = border2
		};
		Card card = new Card
		{
			Def = def,
			Root = border3,
			Bitmap = writeableBitmap,
			Star = image2,
			Inner = border2
		};
		border3.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			if (e.ClickCount == 2)
			{
				CosmeticsService.Toggle(def);
				RefreshWearButton();
			}
			if (_selected != def)
			{
				ShowInfo(def);
			}
			Refresh();
			e.Handled = true;
		};
		border3.MouseEnter += delegate
		{
			card.Hover = true;
			StyleCard(card, null);
		};
		border3.MouseLeave += delegate
		{
			card.Hover = false;
			StyleCard(card, null);
		};
		return card;
	}

	private void Refresh(bool full = false)
	{
		if (!_built)
		{
			return;
		}
		if (full)
		{
			CosmeticsService.Invalidate();
		}
		HashSet<CosmeticDef> hashSet = new HashSet<CosmeticDef>(CosmeticsService.Equipped());
		foreach (Card card in _cards)
		{
			StyleCard(card, hashSet.Contains(card.Def));
			bool flag = CosmeticsService.IsFavorite(card.Def);
			card.Star.Source = (flag ? StarFilled : StarOutline);
		}
		RefreshWearButton();
		if (full)
		{
			RefreshChips();
			RefreshStreamChip();
			if (_category == StringDecryptor.Decode_2644())
			{
				ApplyFilter();
			}
		}
	}

	private void StyleCard(Card c, bool? worn)
	{
		if (worn.HasValue)
		{
			bool valueOrDefault = worn == true;
			c.Worn = valueOrDefault;
		}
		bool flag = c.Def == _selected;
		if (c.Worn)
		{
			c.Root.SetResourceReference(Border.BorderBrushProperty, StringDecryptor.Decode_856());
		}
		else
		{
			c.Root.BorderBrush = (flag ? SelectedEdge : Brushes.Transparent);
		}
		c.Inner.Background = (flag ? SelectedFill : (c.Hover ? HoverFill : Brushes.Transparent));
	}

	private void RefreshWearButton()
	{
		if (_wearButton.Child is TextBlock textBlock)
		{
			bool flag = _selected?.IsEquipped() ?? false;
			textBlock.Text = (flag ? StringDecryptor.Decode_2651() : StringDecryptor.Decode_2650());
			if (flag)
			{
				_wearButton.SetResourceReference(Border.BackgroundProperty, StringDecryptor.Decode_855());
				_wearButton.SetResourceReference(Border.BorderBrushProperty, StringDecryptor.Decode_372());
				textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_859());
			}
			else
			{
				_wearButton.SetResourceReference(Border.BackgroundProperty, StringDecryptor.Decode_856());
				_wearButton.BorderBrush = Brushes.Transparent;
				textBlock.Foreground = Brushes.White;
			}
			_wearButton.Visibility = ((_selected == null) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void SortCards()
	{
		HashSet<CosmeticDef> worn = new HashSet<CosmeticDef>(CosmeticsService.Equipped());
		_order = (from c in _cards
			orderby worn.Contains(c.Def) descending, CosmeticsService.IsFavorite(c.Def) descending
			select c).ToList();
		ApplyFilter();
	}

	private void RefreshChips()
	{
		foreach (object child in _categoryBar.Children)
		{
			if (child is Border border)
			{
				bool flag = (string)border.Tag == _category;
				border.SetResourceReference(Border.BackgroundProperty, flag ? StringDecryptor.Decode_856() : StringDecryptor.Decode_855());
				SetChipBorder(border, flag);
				if (flag)
				{
					((TextBlock)border.Child).Foreground = Brushes.White;
				}
				else
				{
					((TextBlock)border.Child).SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
				}
			}
		}
	}

	private void RefreshStreamChip()
	{
		bool showOnStream = CosmeticsService.ShowOnStream;
		_streamChip.SetResourceReference(Border.BackgroundProperty, showOnStream ? StringDecryptor.Decode_856() : StringDecryptor.Decode_855());
		SetChipBorder(_streamChip, showOnStream);
		if (_streamChip.Child is TextBlock textBlock)
		{
			if (showOnStream)
			{
				textBlock.Foreground = Brushes.White;
			}
			else
			{
				textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
			}
		}
	}

	private static void SetChipBorder(Border chip, bool selected)
	{
		if (selected)
		{
			chip.BorderBrush = Brushes.Transparent;
		}
		else
		{
			chip.SetResourceReference(Border.BorderBrushProperty, StringDecryptor.Decode_372());
		}
	}

	private static void Clickable(FrameworkElement element, Action onClick)
	{
		element.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			e.Handled = true;
		};
		element.MouseLeftButtonUp += delegate(object _, MouseButtonEventArgs e)
		{
			onClick();
			e.Handled = true;
		};
	}

	private void ApplyFilter()
	{
		if (!_built)
		{
			return;
		}
		string text = _search.Text.Trim();
		if (_order.Count != _cards.Count)
		{
			_order = _cards.ToList();
		}
		_grid.Children.Clear();
		foreach (Card item in _order)
		{
			bool flag = (_category == StringDecryptor.Decode_2643() || ((_category == StringDecryptor.Decode_2644()) ? CosmeticsService.IsFavorite(item.Def) : (item.Def.Category == _category))) && (text.Length == 0 || item.Def.Name.Contains(text, StringComparison.OrdinalIgnoreCase) || item.Def.Category.Contains(text, StringComparison.OrdinalIgnoreCase));
			item.Root.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			_grid.Children.Add(item.Root);
		}
	}

	private void OnTick()
	{
		if (base.IsVisible && _built)
		{
			if (++_tick % 15 == 0)
			{
				Refresh();
			}
			RenderAll(force: false);
			RenderBig();
		}
	}

	private void HookPreviewDrag(FrameworkElement frame)
	{
		frame.Cursor = Cursors.SizeWE;
		frame.ToolTip = StringDecryptor.Decode_2652();
		frame.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			if (e.ClickCount == 2)
			{
				_userAngle = null;
				_spin = 0.0;
				e.Handled = true;
			}
			else
			{
				CosmeticDef selected = _selected;
				if (selected != null)
				{
					double totalSeconds = _bigClock.Elapsed.TotalSeconds;
					double valueOrDefault = _userAngle.GetValueOrDefault();
					if (!_userAngle.HasValue)
					{
						valueOrDefault = StillAngle(selected) + Math.Sin(totalSeconds * 0.7) * 0.9;
						_userAngle = valueOrDefault;
					}
					_dragging = true;
					_spin = 0.0;
					_dragX = e.GetPosition(frame).X;
					_lastMoveT = totalSeconds;
					frame.CaptureMouse();
					e.Handled = true;
				}
			}
		};
		frame.MouseMove += delegate(object _, MouseEventArgs e)
		{
			if (_dragging)
			{
				double? userAngle = _userAngle;
				if (userAngle.HasValue)
				{
					double valueOrDefault = userAngle.GetValueOrDefault();
					double x = e.GetPosition(frame).X;
					double totalSeconds = _bigClock.Elapsed.TotalSeconds;
					double num = (0.0 - (x - _dragX)) * 0.012;
					double num2 = Math.Max(totalSeconds - _lastMoveT, 0.001);
					_spin = _spin * 0.5 + num / num2 * 0.5;
					_userAngle = valueOrDefault + num;
					_dragX = x;
					_lastMoveT = totalSeconds;
				}
			}
		};
		frame.MouseLeftButtonUp += delegate
		{
			End();
		};
		frame.LostMouseCapture += delegate
		{
			End();
		};
		void End()
		{
			if (_dragging)
			{
				_dragging = false;
				if (_bigClock.Elapsed.TotalSeconds - _lastMoveT > 0.08)
				{
					_spin = 0.0;
				}
				frame.ReleaseMouseCapture();
			}
		}
	}

	private void RenderBig()
	{
		if (_bigBitmap == null)
		{
			return;
		}
		CosmeticDef selected = _selected;
		if (selected == null)
		{
			return;
		}
		double totalSeconds = _bigClock.Elapsed.TotalSeconds;
		double num = Math.Clamp(totalSeconds - _lastRenderT, 0.0, 0.1);
		_lastRenderT = totalSeconds;
		double? userAngle = _userAngle;
		if (userAngle.HasValue)
		{
			double valueOrDefault = userAngle.GetValueOrDefault();
			if (!_dragging && Math.Abs(_spin) > 0.01)
			{
				_userAngle = valueOrDefault + _spin * num;
				_spin *= Math.Exp(-3.5 * num);
			}
		}
		try
		{
			Class579.smethod_2685(selected.BuildColored, selected.Framing, totalSeconds, 0f, _bigBitmap, _bigTris, _bigPolys, 1f, _userAngle ?? (StillAngle(selected) + Math.Sin(totalSeconds * 0.7) * 0.9));
		}
		catch (Exception)
		{
		}
	}

	private bool OnScreen(Card c)
	{
		if (c.Root.Visibility != Visibility.Visible || !c.Root.IsVisible)
		{
			return false;
		}
		try
		{
			double y = c.Root.TranslatePoint(new Point(0.0, 0.0), _scroll).Y;
			return y + c.Root.ActualHeight > 0.0 && y < _scroll.ViewportHeight;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
	}

	private void RenderCardStill(Card c)
	{
		try
		{
			Class579.smethod_2685(c.Def.BuildColored, c.Def.Framing, 1.3, 0f, c.Bitmap, _cardTris, _cardPolys, 1f, StillAngle(c.Def), 1f);
		}
		finally
		{
			_cardTris.Clear();
			_cardPolys.Clear();
		}
	}

	private void RenderAll(bool force)
	{
		int num = (force ? int.MaxValue : 3);
		foreach (Card card in _cards)
		{
			if (!card.Rendered && num > 0 && (force || OnScreen(card)))
			{
				num--;
				card.Rendered = true;
				try
				{
					RenderCardStill(card);
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private static double StillAngle(CosmeticDef d)
	{
		if (d.Id == StringDecryptor.Decode_1409())
		{
			return Class588.smethod_2689(StringDecryptor.Decode_1409()) ? 0.6 : (-0.6);
		}
		string category = d.Category;
		return (!(category == StringDecryptor.Decode_2635()) && !(category == StringDecryptor.Decode_2033())) ? ((!(category == StringDecryptor.Decode_2624())) ? 2.541592653589793 : Math.PI) : 0.6;
	}

	private static bool HasOptions(CosmeticDef d)
	{
		if (d.Settings == null && !d.HasSide && !d.HasRainbow && !d.Colorable)
		{
			return d.Variants != null;
		}
		return true;
	}

	private void ShowInfo(CosmeticDef? def)
	{
		if (_selected != def)
		{
			_userAngle = null;
			_spin = 0.0;
		}
		_selected = def;
		UpdateInfoName();
		_infoColor.Children.Clear();
		_infoSettings.Content = null;
		_rightScroll.ScrollToTop();
		foreach (Card card in _cards)
		{
			StyleCard(card, null);
		}
		RefreshWearButton();
		_optionsHeader.Visibility = ((def == null || !HasOptions(def)) ? Visibility.Collapsed : Visibility.Visible);
		if (def == null)
		{
			return;
		}
		if (def.Settings != null)
		{
			AddModuleSettings(def.Settings);
			return;
		}
		if (def.Variants != null)
		{
			AddVariantChips(def);
		}
		if (def.HasSide)
		{
			AddSideToggle(def);
		}
		if (def.HasRainbow)
		{
			AddRainbowToggle(def);
		}
		if (def.Colorable && !CosmeticsService.IsRainbow(def))
		{
			double fs = Fs;
			List<Struct316> list = new List<Struct316>();
			try
			{
				def.Build(list, 0.0, Vector3.Zero);
			}
			catch
			{
				list.Clear();
			}
			float baseHue;
			Vector4 vector = Class578.smethod_2662(list, out baseHue) ?? new Vector4(1f, 0.3f, 0.3f, 1f);
			GradientStopCollection stops = new GradientStopCollection();
			for (int i = 0; i <= 12; i++)
			{
				Vector4 vector2 = Vector4.Clamp(Class578.smethod_2663(vector, (float)i * 30f - baseHue), Vector4.Zero, Vector4.One);
				stops.Add(new GradientStop(Color.FromRgb((byte)(vector2.X * 255f), (byte)(vector2.Y * 255f), (byte)(vector2.Z * 255f)), (double)i / 12.0));
			}
			Slider slider = HueSlider.Create(stops);
			slider.Margin = new Thickness(0.0, 8.0, 0.0, 0.0);
			slider.Value = (baseHue + Class578.smethod_2655(def.Id)) % 360f;
			slider.Foreground = new SolidColorBrush(HueSlider.ColorAt(stops, slider.Value / 360.0));
			slider.ValueChanged += delegate(object _, RoutedPropertyChangedEventArgs<double> e)
			{
				slider.Foreground = new SolidColorBrush(HueSlider.ColorAt(stops, e.NewValue / 360.0));
				CosmeticsService.SetHue(def, (float)e.NewValue - baseHue);
			};
			TextBlock textBlock = new TextBlock
			{
				Text = StringDecryptor.Decode_2653(),
				FontSize = fs - 1.0,
				Cursor = Cursors.Hand,
				HorizontalAlignment = HorizontalAlignment.Right,
				Margin = new Thickness(0.0, 2.0, 0.0, 0.0)
			};
			textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_856());
			Clickable(textBlock, delegate
			{
				slider.Value = baseHue;
				CosmeticsService.SetHue(def, 0f);
			});
			_infoColor.Children.Add(slider);
			_infoColor.Children.Add(textBlock);
		}
	}

	private void AddModuleSettings(Class1029 settings)
	{
		FrameworkElement frameworkElement = CosmeticsService.Host?.StyleSource;
		if (frameworkElement != null)
		{
			StackPanel stackPanel = new StackPanel
			{
				Margin = new Thickness(0.0, 4.0, 4.0, 0.0)
			};
			try
			{
				SettingsUi.BuildModern(frameworkElement, stackPanel, settings);
			}
			catch (Exception)
			{
				return;
			}
			_infoSettings.Content = stackPanel;
		}
	}

	private void AddVariantChips(CosmeticDef def)
	{
		double fs = Fs;
		WrapPanel wrapPanel = new WrapPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		int num = def.GetVariant?.Invoke() ?? 0;
		for (int i = 0; i < def.Variants.Length; i++)
		{
			int index = i;
			bool flag = num == i;
			TextBlock textBlock = new TextBlock
			{
				Text = def.Variants[i],
				FontSize = fs,
				FontWeight = FontWeights.SemiBold
			};
			Border border = new Border
			{
				CornerRadius = new CornerRadius(10.0),
				Padding = new Thickness(12.0, 3.0, 12.0, 3.0),
				Margin = new Thickness(0.0, 0.0, 6.0, 6.0),
				BorderThickness = new Thickness(1.0),
				Cursor = Cursors.Hand,
				Child = textBlock
			};
			border.SetResourceReference(Border.BackgroundProperty, flag ? StringDecryptor.Decode_856() : StringDecryptor.Decode_855());
			SetChipBorder(border, flag);
			if (flag)
			{
				textBlock.Foreground = Brushes.White;
			}
			else
			{
				textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
			}
			Clickable(border, delegate
			{
				def.SetVariant?.Invoke(index);
				ShowInfo(def);
			});
			wrapPanel.Children.Add(border);
		}
		_infoColor.Children.Add(wrapPanel);
	}

	private void AddSideToggle(CosmeticDef def)
	{
		double fs = Fs;
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		bool[] array = new bool[2] { true, false };
		foreach (bool left in array)
		{
			bool flag = Class588.smethod_2689(def.Id) == left;
			TextBlock textBlock = new TextBlock
			{
				Text = (left ? StringDecryptor.Decode_551() : StringDecryptor.Decode_2654()),
				FontSize = fs,
				FontWeight = FontWeights.SemiBold
			};
			Border border = new Border
			{
				CornerRadius = new CornerRadius(10.0),
				Padding = new Thickness(12.0, 3.0, 12.0, 3.0),
				Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
				BorderThickness = new Thickness(1.0),
				Cursor = Cursors.Hand,
				Child = textBlock
			};
			border.SetResourceReference(Border.BackgroundProperty, flag ? StringDecryptor.Decode_856() : StringDecryptor.Decode_855());
			SetChipBorder(border, flag);
			if (flag)
			{
				textBlock.Foreground = Brushes.White;
			}
			else
			{
				textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
			}
			Clickable(border, delegate
			{
				CosmeticsService.SetSide(def, left);
				ShowInfo(def);
			});
			stackPanel.Children.Add(border);
		}
		_infoColor.Children.Add(stackPanel);
	}

	private void AddRainbowToggle(CosmeticDef def)
	{
		double fs = Fs;
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		bool flag = CosmeticsService.IsRainbow(def);
		bool[] array = new bool[2] { false, true };
		foreach (bool value in array)
		{
			bool flag2 = flag == value;
			TextBlock textBlock = new TextBlock
			{
				Text = (value ? StringDecryptor.Decode_2656() : StringDecryptor.Decode_2655()),
				FontSize = fs,
				FontWeight = FontWeights.SemiBold
			};
			Border border = new Border
			{
				CornerRadius = new CornerRadius(10.0),
				Padding = new Thickness(12.0, 3.0, 12.0, 3.0),
				Margin = new Thickness(0.0, 0.0, 6.0, 0.0),
				BorderThickness = new Thickness(1.0),
				Cursor = Cursors.Hand,
				Child = textBlock
			};
			border.SetResourceReference(Border.BackgroundProperty, flag2 ? StringDecryptor.Decode_856() : StringDecryptor.Decode_855());
			SetChipBorder(border, flag2);
			if (flag2)
			{
				textBlock.Foreground = Brushes.White;
			}
			else
			{
				textBlock.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
			}
			Clickable(border, delegate
			{
				CosmeticsService.SetRainbow(def, value);
				ShowInfo(def);
			});
			stackPanel.Children.Add(border);
		}
		_infoColor.Children.Add(stackPanel);
	}

	private void UpdateInfoName()
	{
		CosmeticDef selected = _selected;
		_infoName.Text = selected?.Name ?? StringDecryptor.Decode_0();
		_infoCategory.Text = selected?.Category.ToUpperInvariant() ?? StringDecryptor.Decode_0();
	}

	private static Brush Frozen(Brush b)
	{
		b.Freeze();
		return b;
	}

	private static ImageSource LoadImage(string name)
	{
		BitmapImage bitmapImage = new BitmapImage(new Uri(StringDecryptor.Decode_2494() + name, UriKind.Absolute));
		bitmapImage.Freeze();
		return bitmapImage;
	}

	private static Brush PreviewBackground()
	{
		return Frozen(new SolidColorBrush(Color.FromArgb(140, 0, 0, 0)));
	}

	private static FrameworkElement Placeholder(TextBox box, string hint, double fs)
	{
		box.Background = Brushes.Transparent;
		box.BorderThickness = new Thickness(0.0);
		box.FontSize = fs;
		box.VerticalContentAlignment = VerticalAlignment.Center;
		box.Padding = new Thickness(8.0, 0.0, 8.0, 0.0);
		box.SetResourceReference(Control.ForegroundProperty, StringDecryptor.Decode_859());
		box.SetResourceReference(TextBoxBase.CaretBrushProperty, StringDecryptor.Decode_856());
		TextBlock hintText = new TextBlock
		{
			Text = hint,
			FontSize = fs,
			Margin = new Thickness(10.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			IsHitTestVisible = false
		};
		hintText.SetResourceReference(TextBlock.ForegroundProperty, StringDecryptor.Decode_384());
		box.TextChanged += delegate
		{
			hintText.Visibility = ((box.Text.Length != 0) ? Visibility.Collapsed : Visibility.Visible);
		};
		Grid grid = new Grid();
		grid.Children.Add(hintText);
		grid.Children.Add(box);
		Border border = new Border();
		border.Height = 30.0;
		border.CornerRadius = new CornerRadius(8.0);
		border.BorderThickness = new Thickness(1.0);
		border.Child = grid;
		border.SetResourceReference(Border.BackgroundProperty, StringDecryptor.Decode_855());
		border.SetResourceReference(Border.BorderBrushProperty, StringDecryptor.Decode_372());
		return border;
	}
}
