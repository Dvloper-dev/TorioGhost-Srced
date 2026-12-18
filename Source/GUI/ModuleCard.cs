using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;

namespace TorioClient.GUI;

public class ModuleCard : HeaderedContentControl
{
	public static readonly DependencyProperty IsCheckedProperty;

	public static readonly DependencyProperty DescriptionProperty;

	public static readonly DependencyProperty ShowToggleProperty;

	public static readonly DependencyProperty HasErrorProperty;

	public static readonly RoutedEvent ResetClickedEvent;

	internal bool _isChanging;

	internal Border? _headerBorder;

	internal Border? _bodyWrapper;

	internal CheckBox? _toggleSwitch;

	internal TextBlock? _headerText;

	internal TextBlock? _errorText;

	internal Border? _settingsIconContainer;

	internal RotateTransform? _settingsIconRotation;

	internal Border? _resetButtonContainer;

	internal FrameworkElement? _descriptionContainer;

	internal TextBlock? _descriptionText;

	internal static readonly DependencyPropertyDescriptor VisibilityDescriptor;

	public bool? IsChecked
	{
		get
		{
			return (bool?)GetValue(IsCheckedProperty);
		}
		set
		{
			SetValue(IsCheckedProperty, value);
		}
	}

	public string Description
	{
		get
		{
			return (string)GetValue(DescriptionProperty);
		}
		set
		{
			SetValue(DescriptionProperty, value);
		}
	}

	public bool ShowToggle
	{
		get
		{
			return (bool)GetValue(ShowToggleProperty);
		}
		set
		{
			SetValue(ShowToggleProperty, value);
		}
	}

	public bool HasError
	{
		get
		{
			return (bool)GetValue(HasErrorProperty);
		}
		set
		{
			SetValue(HasErrorProperty, value);
		}
	}

	internal bool IsCardExpanded
	{
		get
		{
			if (_bodyWrapper != null)
			{
				if (double.IsNaN(_bodyWrapper.Height))
				{
					return _bodyWrapper.ActualHeight > 0.0;
				}
				return _bodyWrapper.Height > 0.0;
			}
			return false;
		}
	}

	public event RoutedEventHandler? Checked;

	public event RoutedEventHandler? Unchecked;

	public event RoutedEventHandler ResetClicked
	{
		add
		{
			AddHandler(ResetClickedEvent, value);
		}
		remove
		{
			RemoveHandler(ResetClickedEvent, value);
		}
	}

	static ModuleCard()
	{
		IsCheckedProperty = DependencyProperty.Register(StringDecryptor.Decode_2124(), typeof(bool?), typeof(ModuleCard), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnIsCheckedChanged));
		DescriptionProperty = DependencyProperty.Register(StringDecryptor.Decode_2125(), typeof(string), typeof(ModuleCard), new PropertyMetadata(string.Empty, OnDescriptionChanged));
		ShowToggleProperty = DependencyProperty.Register(StringDecryptor.Decode_2126(), typeof(bool), typeof(ModuleCard), new PropertyMetadata(true, OnShowToggleChanged));
		HasErrorProperty = DependencyProperty.Register(StringDecryptor.Decode_2127(), typeof(bool), typeof(ModuleCard), new PropertyMetadata(false, OnHasErrorChanged));
		ResetClickedEvent = EventManager.RegisterRoutedEvent(StringDecryptor.Decode_2128(), RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(ModuleCard));
		VisibilityDescriptor = DependencyPropertyDescriptor.FromProperty(UIElement.VisibilityProperty, typeof(UIElement));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ModuleCard), new FrameworkPropertyMetadata(typeof(ModuleCard)));
	}

	public ModuleCard()
	{
		base.Loaded += ModuleCard_Loaded;
		base.MouseEnter += ModuleCard_MouseEnter;
		base.MouseLeave += ModuleCard_MouseLeave;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_headerBorder = GetTemplateChild(StringDecryptor.Decode_2129()) as Border;
		_bodyWrapper = GetTemplateChild(StringDecryptor.Decode_2130()) as Border;
		_toggleSwitch = GetTemplateChild(StringDecryptor.Decode_2131()) as CheckBox;
		_headerText = GetTemplateChild(StringDecryptor.Decode_2132()) as TextBlock;
		if (_headerText != null)
		{
			VectorHelper.smethod_4159(_headerText);
		}
		_errorText = GetTemplateChild(StringDecryptor.Decode_2133()) as TextBlock;
		_settingsIconContainer = GetTemplateChild(StringDecryptor.Decode_2134()) as Border;
		_settingsIconRotation = GetTemplateChild(StringDecryptor.Decode_2135()) as RotateTransform;
		_resetButtonContainer = GetTemplateChild(StringDecryptor.Decode_2136()) as Border;
		_descriptionContainer = GetTemplateChild(StringDecryptor.Decode_2137()) as FrameworkElement;
		_descriptionText = GetTemplateChild(StringDecryptor.Decode_2138()) as TextBlock;
		if (_resetButtonContainer != null)
		{
			_resetButtonContainer.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
			{
				e.Handled = true;
				RaiseEvent(new RoutedEventArgs(ResetClickedEvent, this));
			};
		}
		if (_headerBorder != null)
		{
			_headerBorder.MouseLeftButtonDown += HeaderBorder_MouseLeftButtonDown;
		}
		if (_toggleSwitch != null)
		{
			_toggleSwitch.IsChecked = IsChecked;
			_toggleSwitch.Checked += ToggleSwitch_Checked;
			_toggleSwitch.Unchecked += ToggleSwitch_Unchecked;
		}
		if (_headerText != null)
		{
			_headerText.Text = (base.Header as string) ?? string.Empty;
		}
		if (_descriptionText != null)
		{
			VectorHelper.smethod_4162(_descriptionText, Description);
		}
		HookContent(base.Content);
		UpdateCursor();
		UpdateToggleVisibility();
		UpdateErrorVisibility();
		UpdateSettingsIconVisibility();
		UpdateDescriptionVisibility(animate: false);
	}

	internal static void OnDescriptionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ModuleCard { _descriptionText: not null } moduleCard)
		{
			VectorHelper.smethod_4162(moduleCard._descriptionText, (e.NewValue as string) ?? string.Empty);
		}
	}

	internal void ModuleCard_MouseEnter(object sender, MouseEventArgs e)
	{
		if (!IsCardExpanded && !string.IsNullOrWhiteSpace(Description))
		{
			FadeDescription(show: true);
		}
	}

	internal void ModuleCard_MouseLeave(object sender, MouseEventArgs e)
	{
		FadeDescription(show: false);
	}

	internal void FadeDescription(bool show)
	{
		if (_descriptionContainer == null)
		{
			return;
		}
		_descriptionContainer.BeginAnimation(UIElement.OpacityProperty, null);
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			To = (show ? 1.0 : 0.0),
			Duration = TimeSpan.FromSeconds(show ? 0.22 : 0.15),
			EasingFunction = new QuadraticEase
			{
				EasingMode = (show ? EasingMode.EaseOut : EasingMode.EaseIn)
			}
		};
		if (show)
		{
			_descriptionContainer.Visibility = Visibility.Visible;
		}
		else
		{
			doubleAnimation.Completed += delegate
			{
				if (_descriptionContainer.Opacity == 0.0)
				{
					_descriptionContainer.Visibility = Visibility.Collapsed;
				}
			};
		}
		_descriptionContainer.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
	}

	internal void UpdateDescriptionVisibility(bool animate)
	{
		if (_descriptionContainer == null)
		{
			return;
		}
		if (IsCardExpanded || string.IsNullOrWhiteSpace(Description) || !base.IsMouseOver)
		{
			if (animate)
			{
				FadeDescription(show: false);
				return;
			}
			_descriptionContainer.Opacity = 0.0;
			_descriptionContainer.Visibility = Visibility.Collapsed;
		}
		else if (base.IsMouseOver)
		{
			if (animate)
			{
				FadeDescription(show: true);
				return;
			}
			_descriptionContainer.Opacity = 1.0;
			_descriptionContainer.Visibility = Visibility.Visible;
		}
	}

	internal void HookContent(object? content)
	{
		if (content is UIElement uIElement)
		{
			uIElement.IsVisibleChanged -= Content_IsVisibleChanged;
			uIElement.IsVisibleChanged += Content_IsVisibleChanged;
			VisibilityDescriptor.RemoveValueChanged(uIElement, OnContentVisibilityPropertyChanged);
			VisibilityDescriptor.AddValueChanged(uIElement, OnContentVisibilityPropertyChanged);
		}
	}

	internal void UnhookContent(object? content)
	{
		if (content is UIElement uIElement)
		{
			uIElement.IsVisibleChanged -= Content_IsVisibleChanged;
			VisibilityDescriptor.RemoveValueChanged(uIElement, OnContentVisibilityPropertyChanged);
		}
	}

	internal void OnContentVisibilityPropertyChanged(object? sender, EventArgs e)
	{
		UpdateCursor();
		UpdateSettingsIconVisibility();
		if (!HasVisibleContent() && base.IsMouseOver)
		{
			FadeDescription(show: true);
		}
	}

	internal bool HasVisibleContent()
	{
		if (base.Content == null)
		{
			return false;
		}
		if (base.Content is UIElement uIElement)
		{
			return uIElement.Visibility == Visibility.Visible;
		}
		return true;
	}

	internal void Content_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		UpdateCursor();
		UpdateSettingsIconVisibility();
		if (!HasVisibleContent() && base.IsMouseOver)
		{
			FadeDescription(show: true);
		}
	}

	internal void ModuleCard_Loaded(object sender, RoutedEventArgs e)
	{
		HookContent(base.Content);
		UpdateCursor();
		UpdateSettingsIconVisibility();
	}

	public void UpdateSettingsState()
	{
		UpdateCursor();
		UpdateSettingsIconVisibility();
	}

	internal void UpdateCursor()
	{
		bool flag = HasVisibleContent();
		if (_headerBorder != null)
		{
			_headerBorder.Cursor = (flag ? Cursors.Hand : Cursors.Arrow);
			if (!flag && _bodyWrapper != null)
			{
				_bodyWrapper.Visibility = Visibility.Collapsed;
				_bodyWrapper.Height = 0.0;
				if (_settingsIconRotation != null)
				{
					_settingsIconRotation.Angle = 0.0;
				}
			}
		}
		UpdateSettingsIconVisibility();
	}

	internal void UpdateSettingsIconVisibility()
	{
		if (_settingsIconContainer != null)
		{
			_settingsIconContainer.Visibility = ((!HasVisibleContent()) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	protected override void OnHeaderChanged(object oldHeader, object newHeader)
	{
		base.OnHeaderChanged(oldHeader, newHeader);
		if (_headerText != null)
		{
			_headerText.Text = (newHeader as string) ?? string.Empty;
		}
	}

	protected override void OnContentChanged(object oldContent, object newContent)
	{
		base.OnContentChanged(oldContent, newContent);
		UnhookContent(oldContent);
		HookContent(newContent);
		UpdateCursor();
		UpdateSettingsIconVisibility();
	}

	internal static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (!(d is ModuleCard { _isChanging: false } moduleCard))
		{
			return;
		}
		bool? obj = (bool?)e.OldValue;
		bool? flag = (bool?)e.NewValue;
		if (obj == flag)
		{
			return;
		}
		moduleCard._isChanging = true;
		try
		{
			if (moduleCard._toggleSwitch != null && moduleCard._toggleSwitch.IsChecked != flag)
			{
				moduleCard._toggleSwitch.IsChecked = default!;
			}
			RoutedEventArgs e2 = new RoutedEventArgs();
			if (flag == true)
			{
				moduleCard.Checked?.Invoke(moduleCard, e2);
			}
			else
			{
				moduleCard.Unchecked?.Invoke(moduleCard, e2);
			}
		}
		finally
		{
			moduleCard._isChanging = false;
		}
	}

	internal static void OnShowToggleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ModuleCard moduleCard)
		{
			moduleCard.UpdateToggleVisibility();
		}
	}

	internal static void OnHasErrorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ModuleCard moduleCard)
		{
			moduleCard.UpdateErrorVisibility();
		}
	}

	internal void UpdateToggleVisibility()
	{
		if (_toggleSwitch != null)
		{
			_toggleSwitch.Visibility = ((!ShowToggle) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	internal void UpdateErrorVisibility()
	{
		if (_errorText != null)
		{
			_errorText.Visibility = ((!HasError) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	internal void ToggleSwitch_Checked(object sender, RoutedEventArgs e)
	{
		if (!_isChanging)
		{
			IsChecked = true;
		}
	}

	internal void ToggleSwitch_Unchecked(object sender, RoutedEventArgs e)
	{
		if (!_isChanging)
		{
			IsChecked = false;
		}
	}

	internal void HeaderBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (HasVisibleContent() && _bodyWrapper != null)
		{
			if ((!double.IsNaN(_bodyWrapper.Height)) ? (_bodyWrapper.Height > 0.0) : (_bodyWrapper.ActualHeight > 0.0))
			{
				CollapseCard();
			}
			else
			{
				ExpandCard();
			}
		}
	}

	internal void ExpandCard()
	{
		if (_bodyWrapper != null)
		{
			FadeDescription(show: false);
			_bodyWrapper.Visibility = Visibility.Visible;
			_bodyWrapper.Height = double.NaN;
			_bodyWrapper.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double height = _bodyWrapper.DesiredSize.Height;
			_bodyWrapper.Height = 0.0;
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				From = 0.0,
				To = height,
				Duration = TimeSpan.FromSeconds(0.22),
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseOut
				}
			};
			doubleAnimation.Completed += delegate
			{
				_bodyWrapper.BeginAnimation(FrameworkElement.HeightProperty, null);
				_bodyWrapper.Height = double.NaN;
			};
			_bodyWrapper.BeginAnimation(FrameworkElement.HeightProperty, doubleAnimation);
			if (_settingsIconRotation != null)
			{
				DoubleAnimation animation = new DoubleAnimation
				{
					To = 90.0,
					Duration = TimeSpan.FromSeconds(0.22),
					EasingFunction = new CubicEase
					{
						EasingMode = EasingMode.EaseOut
					}
				};
				_settingsIconRotation.BeginAnimation(RotateTransform.AngleProperty, animation);
			}
		}
	}

	internal void CollapseCard()
	{
		if (_bodyWrapper == null)
		{
			return;
		}
		double actualHeight = _bodyWrapper.ActualHeight;
		_bodyWrapper.Height = actualHeight;
		DoubleAnimation doubleAnimation = new DoubleAnimation
		{
			From = actualHeight,
			To = 0.0,
			Duration = TimeSpan.FromSeconds(0.2),
			EasingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseIn
			}
		};
		doubleAnimation.Completed += delegate
		{
			_bodyWrapper.BeginAnimation(FrameworkElement.HeightProperty, null);
			_bodyWrapper.Height = 0.0;
			_bodyWrapper.Visibility = Visibility.Collapsed;
			if (base.IsMouseOver)
			{
				FadeDescription(show: true);
			}
		};
		_bodyWrapper.BeginAnimation(FrameworkElement.HeightProperty, doubleAnimation);
		if (_settingsIconRotation != null)
		{
			DoubleAnimation animation = new DoubleAnimation
			{
				To = 0.0,
				Duration = TimeSpan.FromSeconds(0.2),
				EasingFunction = new CubicEase
				{
					EasingMode = EasingMode.EaseIn
				}
			};
			_settingsIconRotation.BeginAnimation(RotateTransform.AngleProperty, animation);
		}
	}
}
