using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;

namespace TorioClient.GUI;

public static class PopupRepositionManager
{
	internal static readonly HashSet<Popup> _openPopups = new HashSet<Popup>();

	internal static readonly object _lock = new object();

	internal static readonly MethodInfo? _repositionMethod = typeof(Popup).GetMethod(StringDecryptor.Decode_2468(), BindingFlags.Instance | BindingFlags.NonPublic);

	internal static bool _classHandlerRegistered = false;

	public static void Initialize(Window window)
	{
		if (window != null)
		{
			window.AddHandler(ScrollViewer.ScrollChangedEvent, new ScrollChangedEventHandler(OnScrollChanged), handledEventsToo: true);
			window.LocationChanged += delegate
			{
				RepositionAll();
			};
			window.SizeChanged += delegate
			{
				RepositionAll();
			};
			window.Deactivated += delegate
			{
				CloseAll();
			};
			if (!_classHandlerRegistered)
			{
				_classHandlerRegistered = true;
				EventManager.RegisterClassHandler(typeof(ScrollViewer), ScrollViewer.ScrollChangedEvent, new ScrollChangedEventHandler(OnScrollChanged), handledEventsToo: true);
			}
		}
	}

	public static void RegisterOpenPopup(Popup? popup)
	{
		if (popup == null)
		{
			return;
		}
		lock (_lock)
		{
			_openPopups.Add(popup);
		}
	}

	public static void UnregisterOpenPopup(Popup? popup)
	{
		if (popup == null)
		{
			return;
		}
		lock (_lock)
		{
			_openPopups.Remove(popup);
		}
	}

	public static void Reposition(Popup? popup)
	{
		if (popup == null || !popup.IsOpen)
		{
			return;
		}
		try
		{
			if (_repositionMethod != null)
			{
				_repositionMethod.Invoke(popup, null);
				return;
			}
			double horizontalOffset = popup.HorizontalOffset;
			popup.HorizontalOffset = horizontalOffset + 0.0001;
			popup.HorizontalOffset = horizontalOffset;
		}
		catch
		{
			try
			{
				double horizontalOffset2 = popup.HorizontalOffset;
				popup.HorizontalOffset = horizontalOffset2 + 0.0001;
				popup.HorizontalOffset = horizontalOffset2;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2467(), 86, StringDecryptor.Decode_2468());
			}
		}
	}

	public static void RepositionAll()
	{
		List<Popup> list;
		lock (_lock)
		{
			list = _openPopups.ToList();
		}
		foreach (Popup item in list)
		{
			if (item == null || !item.IsOpen)
			{
				UnregisterOpenPopup(item);
			}
			else
			{
				Reposition(item);
			}
		}
	}

	public static void CloseAll()
	{
		List<Popup> list;
		lock (_lock)
		{
			list = _openPopups.ToList();
		}
		foreach (Popup item in list)
		{
			if (item != null && item.IsOpen)
			{
				item.IsOpen = false;
			}
		}
	}

	internal static void OnScrollChanged(object sender, ScrollChangedEventArgs e)
	{
		if (Math.Abs(e.VerticalChange) < 0.001 && Math.Abs(e.HorizontalChange) < 0.001)
		{
			return;
		}
		ScrollViewer scrollViewer = (e.OriginalSource as ScrollViewer) ?? (sender as ScrollViewer);
		if (scrollViewer == null)
		{
			return;
		}
		List<Popup> list;
		lock (_lock)
		{
			list = _openPopups.ToList();
		}
		if (list.Count == 0)
		{
			return;
		}
		foreach (Popup item in list)
		{
			if (item == null || !item.IsOpen)
			{
				UnregisterOpenPopup(item);
			}
			else
			{
				if (item.Child != null && IsDescendantOf(scrollViewer, item.Child))
				{
					continue;
				}
				FrameworkElement frameworkElement = (item.PlacementTarget as FrameworkElement) ?? (item.TemplatedParent as FrameworkElement) ?? (VisualTreeHelper.GetParent(item) as FrameworkElement);
				if (frameworkElement == null)
				{
					Reposition(item);
				}
				else
				{
					if (!IsDescendantOf(frameworkElement, scrollViewer))
					{
						continue;
					}
					try
					{
						if (frameworkElement.ActualWidth > 0.0 && frameworkElement.ActualHeight > 0.0)
						{
							Rect rect = frameworkElement.TransformToVisual(scrollViewer).TransformBounds(new Rect(0.0, 0.0, frameworkElement.ActualWidth, frameworkElement.ActualHeight));
							if (!new Rect(0.0, 0.0, scrollViewer.ActualWidth, scrollViewer.ActualHeight).IntersectsWith(rect))
							{
								item.IsOpen = false;
								continue;
							}
						}
					}
					catch
					{
						item.IsOpen = false;
						continue;
					}
					Reposition(item);
				}
			}
		}
	}

	internal static bool IsDescendantOf(DependencyObject? node, DependencyObject? parent)
	{
		if (node == null || parent == null)
		{
			return false;
		}
		for (DependencyObject dependencyObject = node; dependencyObject != null; dependencyObject = VisualTreeHelper.GetParent(dependencyObject) ?? LogicalTreeHelper.GetParent(dependencyObject))
		{
			if (dependencyObject == parent)
			{
				return true;
			}
		}
		return false;
	}
}
