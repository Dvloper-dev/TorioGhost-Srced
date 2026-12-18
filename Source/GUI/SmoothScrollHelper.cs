using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;

namespace TorioClient.GUI;

public sealed class SmoothScrollHelper
{
	public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached(StringDecryptor.Decode_2473(), typeof(bool), typeof(SmoothScrollHelper), new PropertyMetadata(false, OnIsEnabledChanged));

	public static readonly DependencyProperty StepSizeProperty = DependencyProperty.RegisterAttached(StringDecryptor.Decode_2474(), typeof(double), typeof(SmoothScrollHelper), new PropertyMetadata(88.0, OnStepSizeChanged));

	public static readonly DependencyProperty DecayRateProperty = DependencyProperty.RegisterAttached(StringDecryptor.Decode_2475(), typeof(double), typeof(SmoothScrollHelper), new PropertyMetadata(3.8, OnDecayRateChanged));

	public static readonly DependencyProperty AirDragProperty = DependencyProperty.RegisterAttached(StringDecryptor.Decode_2476(), typeof(double), typeof(SmoothScrollHelper), new PropertyMetadata(0.00045, OnAirDragChanged));

	public static readonly DependencyProperty ControllerProperty = DependencyProperty.RegisterAttached(StringDecryptor.Decode_2477(), typeof(SmoothScrollHelper), typeof(SmoothScrollHelper), new PropertyMetadata(null));

	internal ScrollViewer _scrollViewer;

	internal double _currentOffset;

	internal double _velocity;

	internal bool _isAnimating;

	internal bool _isProgrammaticScroll;

	internal long _lastTimestamp;

	internal long _lastWheelTimestamp;

	public double StepSize { get; set; } = 88.0;

	public double DecayRate { get; set; } = 3.8;

	public double AirDrag { get; set; } = 0.00045;

	public bool FlickAccelerationEnabled { get; set; } = true;

	public static bool GetIsEnabled(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsEnabledProperty);
	}

	public static void SetIsEnabled(DependencyObject obj, bool value)
	{
		obj.SetValue(IsEnabledProperty, value);
	}

	public static double GetStepSize(DependencyObject obj)
	{
		return (double)obj.GetValue(StepSizeProperty);
	}

	public static void SetStepSize(DependencyObject obj, double value)
	{
		obj.SetValue(StepSizeProperty, value);
	}

	public static double GetDecayRate(DependencyObject obj)
	{
		return (double)obj.GetValue(DecayRateProperty);
	}

	public static void SetDecayRate(DependencyObject obj, double value)
	{
		obj.SetValue(DecayRateProperty, value);
	}

	public static double GetAirDrag(DependencyObject obj)
	{
		return (double)obj.GetValue(AirDragProperty);
	}

	public static void SetAirDrag(DependencyObject obj, double value)
	{
		obj.SetValue(AirDragProperty, value);
	}

	public static SmoothScrollHelper? GetController(DependencyObject obj)
	{
		return (SmoothScrollHelper)obj.GetValue(ControllerProperty);
	}

	internal static void OnIsEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (!(d is ScrollViewer scrollViewer))
		{
			return;
		}
		if ((bool)e.NewValue)
		{
			if (scrollViewer.GetValue(ControllerProperty) == null)
			{
				double stepSize = GetStepSize(scrollViewer);
				double decayRate = GetDecayRate(scrollViewer);
				double airDrag = GetAirDrag(scrollViewer);
				SmoothScrollHelper value = new SmoothScrollHelper(scrollViewer, stepSize, decayRate, airDrag);
				scrollViewer.SetValue(ControllerProperty, value);
			}
		}
		else if (scrollViewer.GetValue(ControllerProperty) is SmoothScrollHelper smoothScrollHelper)
		{
			smoothScrollHelper.Detach();
			scrollViewer.ClearValue(ControllerProperty);
		}
	}

	internal static void OnStepSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ScrollViewer scrollViewer && scrollViewer.GetValue(ControllerProperty) is SmoothScrollHelper smoothScrollHelper)
		{
			smoothScrollHelper.StepSize = (double)e.NewValue;
		}
	}

	internal static void OnDecayRateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ScrollViewer scrollViewer && scrollViewer.GetValue(ControllerProperty) is SmoothScrollHelper smoothScrollHelper)
		{
			smoothScrollHelper.DecayRate = (double)e.NewValue;
		}
	}

	internal static void OnAirDragChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is ScrollViewer scrollViewer && scrollViewer.GetValue(ControllerProperty) is SmoothScrollHelper smoothScrollHelper)
		{
			smoothScrollHelper.AirDrag = (double)e.NewValue;
		}
	}

	public SmoothScrollHelper(ScrollViewer scrollViewer, double stepSize = 88.0, double decayRate = 3.8, double airDrag = 0.00045)
	{
		_scrollViewer = scrollViewer ?? throw new ArgumentNullException(StringDecryptor.Decode_2472());
		StepSize = stepSize;
		DecayRate = decayRate;
		AirDrag = airDrag;
		_currentOffset = _scrollViewer.VerticalOffset;
		_velocity = 0.0;
		if (_scrollViewer.GetValue(ControllerProperty) == null)
		{
			_scrollViewer.SetValue(ControllerProperty, this);
		}
		_scrollViewer.PreviewMouseWheel += OnPreviewMouseWheel;
		_scrollViewer.ScrollChanged += OnScrollChanged;
		_scrollViewer.Unloaded += OnUnloaded;
	}

	public void Detach()
	{
		Stop();
		_scrollViewer.PreviewMouseWheel -= OnPreviewMouseWheel;
		_scrollViewer.ScrollChanged -= OnScrollChanged;
		_scrollViewer.Unloaded -= OnUnloaded;
		_scrollViewer.ClearValue(ControllerProperty);
	}

	internal void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		HandleMouseWheel(e);
	}

	public void HandleMouseWheel(MouseWheelEventArgs e)
	{
		if (e.Handled || _scrollViewer == null || _scrollViewer.Visibility != Visibility.Visible || !_scrollViewer.IsVisible || !IsFromOwnVisualTree(e.OriginalSource))
		{
			return;
		}
		double scrollableHeight = _scrollViewer.ScrollableHeight;
		if (scrollableHeight <= 0.0)
		{
			return;
		}
		if (!_isAnimating || Math.Abs(_scrollViewer.VerticalOffset - _currentOffset) > 8.0)
		{
			_currentOffset = _scrollViewer.VerticalOffset;
			if (!_isAnimating)
			{
				_velocity = 0.0;
			}
		}
		double num = (double)e.Delta / 120.0;
		bool flag = num < 0.0;
		if (num > 0.0 && _currentOffset <= 0.0)
		{
			_currentOffset = 0.0;
			_velocity = 0.0;
			e.Handled = true;
			return;
		}
		if (flag && _currentOffset >= scrollableHeight)
		{
			_currentOffset = scrollableHeight;
			_velocity = 0.0;
			e.Handled = true;
			return;
		}
		long timestamp = Stopwatch.GetTimestamp();
		double num2 = ((_lastWheelTimestamp > 0) ? ((double)(timestamp - _lastWheelTimestamp) / (double)Stopwatch.Frequency) : 1.0);
		_lastWheelTimestamp = timestamp;
		double num3 = Math.Clamp((double)SystemParameters.WheelScrollLines / 3.0, 0.75, 3.0);
		double num4 = StepSize * num3;
		double num5 = Math.Max(0.5, DecayRate);
		double num6 = num4 * num5;
		double num7 = 1.0;
		if (FlickAccelerationEnabled && num2 < 0.22)
		{
			num7 = Math.Clamp(1.0 + (0.22 - num2) * 3.0, 1.0, 2.2);
		}
		double num8 = Math.Abs(num) * num6 * num7;
		double num9 = (flag ? num8 : (0.0 - num8));
		if ((_velocity > 0.0 && num9 < 0.0) || (_velocity < 0.0 && num9 > 0.0))
		{
			_velocity = 0.0;
		}
		_velocity += num9;
		double num10 = 5000.0;
		_velocity = Math.Clamp(_velocity, 0.0 - num10, num10);
		double num11 = Math.Clamp(num9 * 0.012, -22.0, 22.0);
		_currentOffset = Math.Clamp(_currentOffset + num11, 0.0, scrollableHeight);
		ApplyScrollOffset(_currentOffset);
		if (!_isAnimating)
		{
			_isAnimating = true;
			_lastTimestamp = Stopwatch.GetTimestamp();
			CompositionTarget.Rendering += OnRendering;
		}
		e.Handled = true;
	}

	internal bool IsFromOwnVisualTree(object? originalSource)
	{
		DependencyObject dependencyObject = originalSource as DependencyObject;
		if (dependencyObject == null)
		{
			return false;
		}
		try
		{
			PresentationSource presentationSource = PresentationSource.FromVisual(_scrollViewer);
			PresentationSource presentationSource2 = PresentationSource.FromDependencyObject(dependencyObject);
			if (presentationSource != null && presentationSource2 != null && presentationSource != presentationSource2)
			{
				return false;
			}
			while (dependencyObject != null)
			{
				if (dependencyObject == _scrollViewer)
				{
					return true;
				}
				dependencyObject = ((!(dependencyObject is Visual) && !(dependencyObject is Visual3D)) ? LogicalTreeHelper.GetParent(dependencyObject) : VisualTreeHelper.GetParent(dependencyObject));
			}
		}
		catch
		{
			return false;
		}
		return false;
	}

	internal void OnRendering(object? sender, EventArgs e)
	{
		if (_scrollViewer == null || !_isAnimating)
		{
			Stop();
			return;
		}
		long timestamp = Stopwatch.GetTimestamp();
		double num = (double)(timestamp - _lastTimestamp) / (double)Stopwatch.Frequency;
		_lastTimestamp = timestamp;
		if (num > 0.05)
		{
			num = 0.05;
		}
		if (num <= 0.0001)
		{
			return;
		}
		double scrollableHeight = _scrollViewer.ScrollableHeight;
		if (scrollableHeight <= 0.0)
		{
			Stop();
			return;
		}
		double num2 = Math.Abs(_velocity);
		double num3 = Math.Max(0.5, DecayRate) + AirDrag * num2;
		if (num2 < 45.0)
		{
			double num4 = 1.0 + (1.0 - num2 / 45.0) * 1.6;
			num3 *= num4;
		}
		double num5 = Math.Exp((0.0 - num3) * num);
		double num6 = _velocity * ((1.0 - num5) / num3);
		_velocity *= num5;
		_currentOffset += num6;
		if (_currentOffset <= 0.0)
		{
			_currentOffset = 0.0;
			_velocity = 0.0;
			ApplyScrollOffset(0.0);
			Stop();
			return;
		}
		if (_currentOffset >= scrollableHeight)
		{
			_currentOffset = scrollableHeight;
			_velocity = 0.0;
			ApplyScrollOffset(scrollableHeight);
			Stop();
			return;
		}
		ApplyScrollOffset(_currentOffset);
		if (Math.Abs(_velocity) < 0.3)
		{
			_velocity = 0.0;
			Stop();
		}
	}

	internal void ApplyScrollOffset(double offset)
	{
		_isProgrammaticScroll = true;
		try
		{
			_scrollViewer.ScrollToVerticalOffset(offset);
		}
		finally
		{
			_isProgrammaticScroll = false;
		}
	}

	internal void OnScrollChanged(object sender, ScrollChangedEventArgs e)
	{
		if (!_isProgrammaticScroll && e.VerticalChange != 0.0 && Math.Abs(_scrollViewer.VerticalOffset - _currentOffset) > 2.0)
		{
			_currentOffset = _scrollViewer.VerticalOffset;
			_velocity = 0.0;
			if (_isAnimating)
			{
				Stop();
			}
		}
	}

	internal void OnUnloaded(object sender, RoutedEventArgs e)
	{
		Stop();
	}

	public void Stop()
	{
		if (_isAnimating)
		{
			_isAnimating = false;
			CompositionTarget.Rendering -= OnRendering;
		}
		_velocity = 0.0;
	}
}
