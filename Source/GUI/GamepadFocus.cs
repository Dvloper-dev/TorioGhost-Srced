using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;

namespace TorioClient.GUI;

internal static class GamepadFocus
{
	public enum Dir
	{
		Up,
		Down,
		Left,
		Right
	}

	internal sealed record Adjuster(Action<double, double> Adjust, Action End)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3756());
			stringBuilder.Append(StringDecryptor.Decode_1113());
			if (PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			builder.Append(StringDecryptor.Decode_3757());
			builder.Append(Adjust);
			builder.Append(StringDecryptor.Decode_3758());
			builder.Append(End);
			return true;
		}
	}

	internal sealed class FocusAdorner : Adorner
	{
		public FocusAdorner(UIElement el)
			: base(el)
		{
			base.IsHitTestVisible = false;
		}

		protected override void OnRender(DrawingContext dc)
		{
			FrameworkElement frameworkElement = (FrameworkElement)base.AdornedElement;
			Color color = ((Application.Current?.MainWindow?.TryFindResource(StringDecryptor.Decode_856()) is SolidColorBrush solidColorBrush) ? solidColorBrush.Color : Color.FromRgb(byte.MaxValue, 64, 129));
			bool flag = Editing && _current != null && frameworkElement == Frame(_current);
			bool flag2 = OnScreenKeyboard.Owns(frameworkElement);
			double num = ((flag || flag2) ? 3 : 2);
			Rect r = new Rect(num / 2.0, num / 2.0, Math.Max(0.0, frameworkElement.ActualWidth - num), Math.Max(0.0, frameworkElement.ActualHeight - num));
			SolidColorBrush solidColorBrush2 = new SolidColorBrush(Color.FromArgb((byte)((!flag2) ? (flag ? 68 : 34) : 0), color.R, color.G, color.B));
			Pen pen = new Pen(new SolidColorBrush(color), num);
			solidColorBrush2.Freeze();
			pen.Freeze();
			dc.DrawGeometry(solidColorBrush2, pen, RoundedRect(r, RadiusOf(frameworkElement), num / 2.0));
		}

		internal static CornerRadius RadiusOf(FrameworkElement el)
		{
			if (el is Border border)
			{
				return border.CornerRadius;
			}
			DependencyObject dependencyObject = el;
			for (int i = 0; i < 4; i++)
			{
				if (VisualTreeHelper.GetChildrenCount(dependencyObject) <= 0)
				{
					break;
				}
				dependencyObject = VisualTreeHelper.GetChild(dependencyObject, 0);
				if (dependencyObject is Border border2 && border2.ActualWidth >= el.ActualWidth - 2.0 && border2.ActualHeight >= el.ActualHeight - 2.0)
				{
					return border2.CornerRadius;
				}
			}
			return new CornerRadius(4.0);
		}

		internal static Geometry RoundedRect(Rect r, CornerRadius c, double inset)
		{
			double max = Math.Min(r.Width, r.Height) / 2.0;
			double num = Math.Clamp(c.TopLeft - inset, 0.0, max);
			double num2 = Math.Clamp(c.TopRight - inset, 0.0, max);
			double num3 = Math.Clamp(c.BottomRight - inset, 0.0, max);
			double num4 = Math.Clamp(c.BottomLeft - inset, 0.0, max);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(new Point(r.Left + num, r.Top), isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(new Point(r.Right - num2, r.Top), isStroked: true, isSmoothJoin: false);
				if (num2 > 0.0)
				{
					streamGeometryContext.ArcTo(new Point(r.Right, r.Top + num2), new Size(num2, num2), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
				}
				streamGeometryContext.LineTo(new Point(r.Right, r.Bottom - num3), isStroked: true, isSmoothJoin: false);
				if (num3 > 0.0)
				{
					streamGeometryContext.ArcTo(new Point(r.Right - num3, r.Bottom), new Size(num3, num3), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
				}
				streamGeometryContext.LineTo(new Point(r.Left + num4, r.Bottom), isStroked: true, isSmoothJoin: false);
				if (num4 > 0.0)
				{
					streamGeometryContext.ArcTo(new Point(r.Left, r.Bottom - num4), new Size(num4, num4), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
				}
				streamGeometryContext.LineTo(new Point(r.Left, r.Top + num), isStroked: true, isSmoothJoin: false);
				if (num > 0.0)
				{
					streamGeometryContext.ArcTo(new Point(r.Left + num, r.Top), new Size(num, num), 0.0, isLargeArc: false, SweepDirection.Clockwise, isStroked: true, isSmoothJoin: false);
				}
			}
			streamGeometry.Freeze();
			return streamGeometry;
		}
	}

	internal static FrameworkElement? _current;

	internal static FocusAdorner? _adorner;

	internal static volatile int _cursorX = int.MinValue;

	internal static volatile int _cursorY;

	internal static readonly RoutedEvent[] ClickEvents = new RoutedEvent[5]
	{
		UIElement.MouseLeftButtonDownEvent,
		UIElement.PreviewMouseLeftButtonDownEvent,
		UIElement.MouseLeftButtonUpEvent,
		UIElement.MouseDownEvent,
		UIElement.MouseUpEvent
	};

	internal static readonly PropertyInfo? HandlersStore = typeof(UIElement).GetProperty(StringDecryptor.Decode_2040(), BindingFlags.Instance | BindingFlags.NonPublic);

	internal static MethodInfo? _getHandlers;

	internal static bool _editing;

	internal static readonly ConditionalWeakTable<FrameworkElement, Adjuster> Adjusters = new ConditionalWeakTable<FrameworkElement, Adjuster>();

	internal static volatile bool _adjusting;

	internal static readonly List<Func<bool>> BackHandlers = new List<Func<bool>>();

	public static FrameworkElement? Modal;

	internal static Window? Root => Application.Current?.MainWindow;

	public static FrameworkElement? Current
	{
		get
		{
			if (_current == null || !IsUsable(_current))
			{
				return null;
			}
			return _current;
		}
	}

	public static bool Editing
	{
		get
		{
			if (_editing)
			{
				if (!(Current is Slider))
				{
					return AdjusterOf(Current) != null;
				}
				return true;
			}
			return false;
		}
	}

	public static bool Adjusting => _adjusting;

	public static void Adjustable(FrameworkElement el, Action<double, double> adjust, Action end)
	{
		Adjusters.AddOrUpdate(el, new Adjuster(adjust, end));
	}

	internal static Adjuster? AdjusterOf(FrameworkElement? el)
	{
		if (el == null || !Adjusters.TryGetValue(el, out Adjuster value))
		{
			return null;
		}
		return value;
	}

	public static void Adjust(double dx, double dy)
	{
		if (Editing && !(Current is Slider))
		{
			AdjusterOf(Current)?.Adjust(dx, dy);
		}
	}

	internal static void StopEdit()
	{
		bool editing = _editing;
		_editing = false;
		_adjusting = false;
		if (!editing)
		{
			return;
		}
		Adjuster adjuster = AdjusterOf(_current);
		if ((object)adjuster != null)
		{
			try
			{
				adjuster.End();
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2031(), 82, StringDecryptor.Decode_2032());
			}
		}
	}

	public static void OnBack(Func<bool> handler)
	{
		if (!BackHandlers.Contains(handler))
		{
			BackHandlers.Add(handler);
		}
	}

	public static bool Back()
	{
		for (int num = BackHandlers.Count - 1; num >= 0; num--)
		{
			try
			{
				if (BackHandlers[num]())
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2031(), 95, StringDecryptor.Decode_2033());
			}
		}
		return false;
	}

	public static bool PressSlider()
	{
		if (Current is ComboBox { IsDropDownOpen: not false } comboBox)
		{
			comboBox.IsDropDownOpen = false;
			return true;
		}
		FrameworkElement current = Current;
		if (current != null && OnScreenKeyboard.Press(current))
		{
			return true;
		}
		if (Current is TextBox { IsReadOnly: false } textBox)
		{
			OnScreenKeyboard.Open(textBox);
			return true;
		}
		if (!(Current is Slider) && AdjusterOf(Current) == null)
		{
			return false;
		}
		if (_editing)
		{
			StopEdit();
		}
		else
		{
			_editing = true;
			_adjusting = !(Current is Slider);
		}
		_adorner?.InvalidateVisual();
		return true;
	}

	public static bool EndEdit()
	{
		if (Current is ComboBox { IsDropDownOpen: not false } comboBox)
		{
			comboBox.IsDropDownOpen = false;
			return true;
		}
		if (!Editing)
		{
			return false;
		}
		StopEdit();
		_adorner?.InvalidateVisual();
		return true;
	}

	public static void Begin()
	{
		Mouse.OverrideCursor = Cursors.None;
		if (Current != null)
		{
			Show(_current);
			return;
		}
		Window root = Root;
		if (root == null)
		{
			return;
		}
		Point position = Mouse.GetPosition(root);
		FrameworkElement frameworkElement = null;
		double num = double.MaxValue;
		foreach (var item2 in Candidates(root))
		{
			FrameworkElement item = item2.El;
			double lengthSquared = (Center(item2.R) - position).LengthSquared;
			if (lengthSquared < num)
			{
				num = lengthSquared;
				frameworkElement = item;
			}
		}
		if (frameworkElement != null)
		{
			Select(frameworkElement);
		}
	}

	public static void End()
	{
		if (OnScreenKeyboard.IsOpen)
		{
			OnScreenKeyboard.Close();
		}
		StopEdit();
		RemoveAdorner();
		_current = null;
		Mouse.OverrideCursor = null;
		_cursorX = int.MinValue;
	}

	public static void SelectFirstIn(FrameworkElement scope)
	{
		Window root = Root;
		if (root == null)
		{
			return;
		}
		FrameworkElement frameworkElement = null;
		Rect rect = Rect.Empty;
		foreach (var (frameworkElement2, rect2) in Candidates(root))
		{
			if (frameworkElement2.IsDescendantOf(scope) && (frameworkElement == null || rect2.Top < rect.Top - 4.0 || (Math.Abs(rect2.Top - rect.Top) <= 4.0 && rect2.Left < rect.Left)))
			{
				frameworkElement = frameworkElement2;
				rect = rect2;
			}
		}
		if (frameworkElement != null)
		{
			Select(frameworkElement);
		}
	}

	public static Point? CurrentCenterIn(FrameworkElement? scope)
	{
		if (scope != null)
		{
			FrameworkElement current = Current;
			if (current != null && current.IsDescendantOf(scope))
			{
				Window root = Root;
				if (root != null)
				{
					return Center(Bounds(current, root));
				}
			}
		}
		return null;
	}

	public static void SelectNearestIn(FrameworkElement scope, Point? at)
	{
		if (at.HasValue)
		{
			Point valueOrDefault = at.GetValueOrDefault();
			Window root = Root;
			if (root != null)
			{
				FrameworkElement frameworkElement = null;
				double num = double.MaxValue;
				foreach (var (frameworkElement2, r) in Candidates(root))
				{
					if (frameworkElement2.IsDescendantOf(scope))
					{
						double lengthSquared = (Center(r) - valueOrDefault).LengthSquared;
						if (lengthSquared < num)
						{
							num = lengthSquared;
							frameworkElement = frameworkElement2;
						}
					}
				}
				if (frameworkElement != null)
				{
					Select(frameworkElement);
				}
				return;
			}
		}
		SelectFirstIn(scope);
	}

	public static void Reselect(FrameworkElement el)
	{
		if (IsUsable(el))
		{
			Select(el);
		}
	}

	public static bool IsOwnCursorAt(int x, int y)
	{
		if (_cursorX != int.MinValue && Math.Abs(x - _cursorX) <= 3)
		{
			return Math.Abs(y - _cursorY) <= 3;
		}
		return false;
	}

	public static bool UserMovedMouse()
	{
		int cursorX = _cursorX;
		if (cursorX == int.MinValue || !ProcessManager.smethod_4326(out var @struct))
		{
			return false;
		}
		if (Math.Abs(@struct.@int - cursorX) <= 3)
		{
			return Math.Abs(@struct.int_0 - _cursorY) > 3;
		}
		return true;
	}

	public static bool Move(Dir dir)
	{
		Window root = Root;
		if (root == null)
		{
			return false;
		}
		FrameworkElement current = Current;
		if (current == null)
		{
			Begin();
			return Current != null;
		}
		bool flag;
		if (current is ComboBox { IsDropDownOpen: not false } comboBox)
		{
			flag = (uint)dir <= 1u;
			if (flag && comboBox.Items.Count > 0)
			{
				int index = (comboBox.SelectedIndex = Math.Clamp(comboBox.SelectedIndex + ((dir == Dir.Down) ? 1 : (-1)), 0, comboBox.Items.Count - 1));
				(comboBox.ItemContainerGenerator.ContainerFromIndex(index) as FrameworkElement)?.BringIntoView();
			}
			return true;
		}
		if (Editing && current is Slider { Orientation: Orientation.Vertical } slider)
		{
			if ((uint)dir <= 1u)
			{
				StepSlider(slider, dir == Dir.Up);
			}
			return true;
		}
		flag = Editing;
		if (flag)
		{
			bool flag2 = (uint)dir <= 1u;
			flag = flag2;
		}
		if (flag)
		{
			return true;
		}
		if (Editing && !(current is Slider))
		{
			Adjuster adjuster = AdjusterOf(current);
			if ((object)adjuster != null)
			{
				Action<double, double> adjust = adjuster.Adjust;
				adjust(dir switch
				{
					Dir.Left => -0.01, 
					Dir.Right => 0.01, 
					_ => 0.0, 
				}, dir switch
				{
					Dir.Up => 0.01, 
					Dir.Down => -0.01, 
					_ => 0.0, 
				});
				return true;
			}
		}
		if (Editing && current is Slider slider2)
		{
			StepSlider(slider2, dir == Dir.Right);
			return true;
		}
		ScrollViewer scrollViewer = ScrollableToward(current, dir);
		FrameworkElement frameworkElement = Nearest(root, current, dir, scrollViewer);
		if (frameworkElement == null && scrollViewer != null)
		{
			scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + (double)((dir == Dir.Down) ? 80 : (-80)));
			scrollViewer.UpdateLayout();
			frameworkElement = Nearest(root, current, dir, scrollViewer);
			if (frameworkElement == null)
			{
				return true;
			}
		}
		if (frameworkElement == null)
		{
			frameworkElement = Nearest(root, current, dir, null);
		}
		if (frameworkElement == null)
		{
			return false;
		}
		Select(frameworkElement);
		return true;
	}

	internal static void StepSlider(Slider slider, bool up)
	{
		double num = slider.Maximum - slider.Minimum;
		double num2 = ((slider.SmallChange >= num / 200.0 && slider.SmallChange < num / 4.0) ? slider.SmallChange : (num / 50.0));
		if (slider.TickFrequency > 0.0 && slider.IsSnapToTickEnabled)
		{
			num2 = Math.Max(num2, slider.TickFrequency);
		}
		if (slider.IsDirectionReversed)
		{
			up = !up;
		}
		slider.Value = Math.Clamp(slider.Value + (up ? num2 : (0.0 - num2)), slider.Minimum, slider.Maximum);
	}

	internal static FrameworkElement? Nearest(Window root, FrameworkElement cur, Dir dir, ScrollViewer? within)
	{
		Rect r = Bounds(Frame(cur), root);
		Point point = Center(r);
		FrameworkElement result = null;
		double num = double.MaxValue;
		foreach (var (frameworkElement, rect) in Candidates(root))
		{
			if (frameworkElement == cur || (within != null && !frameworkElement.IsDescendantOf(within)))
			{
				continue;
			}
			Point point2 = Center(rect);
			bool flag = r.IntersectsWith(rect);
			double num2;
			double num3;
			switch (dir)
			{
			case Dir.Up:
				num2 = (flag ? point.Y : r.Top) - point2.Y;
				num3 = Math.Abs(point2.X - point.X);
				break;
			case Dir.Down:
				num2 = point2.Y - (flag ? point.Y : r.Bottom);
				num3 = Math.Abs(point2.X - point.X);
				break;
			case Dir.Left:
				num2 = (flag ? point.X : r.Left) - point2.X;
				num3 = Math.Abs(point2.Y - point.Y);
				break;
			default:
				num2 = point2.X - (flag ? point.X : r.Right);
				num3 = Math.Abs(point2.Y - point.Y);
				break;
			}
			if (!(flag ? (num2 < 4.0) : (num2 < -2.0)))
			{
				bool flag2 = (uint)(dir - 2) <= 1u;
				bool flag3 = ((!flag2) ? (rect.Left < r.Right - 1.0 && rect.Right > r.Left + 1.0) : (rect.Top < r.Bottom - 1.0 && rect.Bottom > r.Top + 1.0));
				double num4 = Math.Max(0.0, num2) + (flag3 ? 0.0 : (10000.0 + num3 * 2.0));
				if (num4 < num)
				{
					num = num4;
					result = frameworkElement;
				}
			}
		}
		return result;
	}

	internal static ScrollViewer? ScrollableToward(FrameworkElement cur, Dir dir)
	{
		if ((uint)(dir - 2) <= 1u)
		{
			return null;
		}
		for (DependencyObject parent = VisualTreeHelper.GetParent(cur); parent != null; parent = VisualTreeHelper.GetParent(parent))
		{
			if (parent is ScrollViewer { ScrollableHeight: 0 } scrollViewer && ((dir == Dir.Down) ? (scrollViewer.VerticalOffset < scrollViewer.ScrollableHeight - 0.5) : (scrollViewer.VerticalOffset > 0.5)))
			{
				return scrollViewer;
			}
		}
		return null;
	}

	public static bool CursorToCurrent()
	{
		FrameworkElement current = Current;
		if (current == null)
		{
			return false;
		}
		try
		{
			Window root = Root;
			if (root != null)
			{
				Point? point = HitPoint(current, root, Bounds(current, root));
				if (point.HasValue)
				{
					Point valueOrDefault = point.GetValueOrDefault();
					Point point2 = root.PointToScreen(valueOrDefault);
					int num = (int)Math.Round(point2.X);
					int num2 = (_cursorY = (int)Math.Round(point2.Y));
					_cursorX = default!;
					ProcessManager.smethod_4314(num, num2);
					return true;
				}
			}
			return false;
		}
		catch (InvalidOperationException)
		{
			return false;
		}
	}

	internal static void Select(FrameworkElement el)
	{
		StopEdit();
		_current = el;
		el.BringIntoView();
		Show(el);
		CursorToCurrent();
	}

	internal static void Show(FrameworkElement el)
	{
		el = Frame(el);
		if (_adorner?.AdornedElement != el)
		{
			RemoveAdorner();
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(el);
			if (adornerLayer != null)
			{
				_adorner = new FocusAdorner(el);
				adornerLayer.Add(_adorner);
			}
		}
	}

	internal static FrameworkElement Frame(FrameworkElement el)
	{
		if (!(el is TextBoxBase))
		{
			return el;
		}
		FrameworkElement result = el;
		DependencyObject parent = VisualTreeHelper.GetParent(el);
		int num = 0;
		while (num < 4 && parent != null && parent is FrameworkElement frameworkElement && !(frameworkElement.ActualHeight > el.ActualHeight * 3.0 + 12.0) && !(frameworkElement.ActualWidth > el.ActualWidth * 1.8 + 40.0))
		{
			if (frameworkElement is Border { BorderThickness: var borderThickness } border && (borderThickness.Left > 0.0 || border.Background != null))
			{
				result = border;
			}
			num++;
			parent = VisualTreeHelper.GetParent(parent);
		}
		return result;
	}

	internal static void RemoveAdorner()
	{
		if (_adorner != null)
		{
			AdornerLayer.GetAdornerLayer(_adorner.AdornedElement)?.Remove(_adorner);
			_adorner = null;
		}
	}

	internal static List<(FrameworkElement El, Rect R)> Candidates(Window root)
	{
		List<(FrameworkElement, Rect)> list = new List<(FrameworkElement, Rect)>();
		double maxW = root.ActualWidth * 0.6;
		double maxH = root.ActualHeight * 0.5;
		Walk(root);
		FrameworkElement modal = Modal;
		if (modal != null)
		{
			list.RemoveAll(((FrameworkElement, Rect) c) => !c.Item1.IsDescendantOf(modal));
		}
		list.RemoveAll(((FrameworkElement, Rect) a) => list.Exists(((FrameworkElement, Rect) b) => a.Item1 != b.Item1 && b.Item1.IsDescendantOf(a.Item1) && Math.Abs(a.Item2.Width - b.Item2.Width) < 4.0 && Math.Abs(a.Item2.Height - b.Item2.Height) < 4.0));
		return list;
		void Walk(DependencyObject d)
		{
			int childrenCount = VisualTreeHelper.GetChildrenCount(d);
			for (int i = 0; i < childrenCount; i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(d, i);
				if ((!(child is UIElement uIElement) || (uIElement.IsVisible && !(uIElement.Opacity <= 0.01))) && !(child is ScrollBar))
				{
					if (child is FrameworkElement { IsHitTestVisible: not false, IsEnabled: not false } frameworkElement && TakesClick(frameworkElement) && frameworkElement.ActualWidth >= 6.0 && frameworkElement.ActualHeight >= 6.0 && frameworkElement.ActualWidth <= maxW && frameworkElement.ActualHeight <= maxH)
					{
						Rect r = Bounds(frameworkElement, root);
						if (HitPoint(frameworkElement, root, r).HasValue)
						{
							list.Add((frameworkElement, Bounds(Frame(frameworkElement), root)));
						}
						if ((frameworkElement is Slider || frameworkElement is TextBoxBase || frameworkElement is ComboBox) ? true : false)
						{
							continue;
						}
					}
					Walk(child);
				}
			}
		}
	}

	internal static bool TakesClick(FrameworkElement fe)
	{
		if ((fe is ButtonBase || fe is Slider || fe is TextBoxBase || fe is ComboBox) ? true : false)
		{
			return true;
		}
		if (fe is Thumb || fe is ScrollBar || fe is Window)
		{
			return false;
		}
		object obj = HandlersStore?.GetValue(fe);
		if (obj == null)
		{
			return false;
		}
		if ((object)_getHandlers == null)
		{
			_getHandlers = obj.GetType().GetMethod(StringDecryptor.Decode_2034(), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		}
		if (_getHandlers == null)
		{
			return false;
		}
		RoutedEvent[] clickEvents = ClickEvents;
		foreach (RoutedEvent routedEvent in clickEvents)
		{
			if (_getHandlers.Invoke(obj, new object[1] { routedEvent }) is Array { Length: >0 })
			{
				return true;
			}
		}
		return false;
	}

	internal static Point? HitPoint(FrameworkElement fe, Window root, Rect r)
	{
		if (r.IsEmpty)
		{
			return null;
		}
		double y = r.Y + r.Height / 2.0;
		double num = Math.Min(8.0, r.Width / 4.0);
		double[] array = new double[5]
		{
			r.X + r.Width / 2.0,
			r.X + num,
			r.Right - num,
			r.X + r.Width / 4.0,
			r.Right - r.Width / 4.0
		};
		foreach (double x in array)
		{
			Point point = new Point(x, y);
			if (OnTop(fe, root, point))
			{
				return point;
			}
		}
		return null;
	}

	internal static bool OnTop(FrameworkElement fe, Window root, Point p)
	{
		if (p.X < 0.0 || p.Y < 0.0 || p.X > root.ActualWidth || p.Y > root.ActualHeight)
		{
			return false;
		}
		if (!(root.InputHitTest(p) is DependencyObject dependencyObject))
		{
			return false;
		}
		for (DependencyObject dependencyObject2 = dependencyObject; dependencyObject2 != null; dependencyObject2 = VisualTreeHelper.GetParent(dependencyObject2) ?? LogicalTreeHelper.GetParent(dependencyObject2))
		{
			if (dependencyObject2 == fe)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsUsable(FrameworkElement fe)
	{
		if (fe.IsVisible && PresentationSource.FromVisual(fe) != null)
		{
			Window root = Root;
			if (root != null)
			{
				return fe.IsDescendantOf(root);
			}
		}
		return false;
	}

	internal static Rect Bounds(FrameworkElement fe, Visual root)
	{
		try
		{
			return fe.TransformToAncestor(root).TransformBounds(new Rect(0.0, 0.0, fe.ActualWidth, fe.ActualHeight));
		}
		catch (InvalidOperationException)
		{
			return Rect.Empty;
		}
	}

	internal static Point Center(Rect r)
	{
		return new Point(r.X + r.Width / 2.0, r.Y + r.Height / 2.0);
	}

	[Conditional("DEBUG")]
	internal static void Log(string msg)
	{
	}

	internal static string Describe(FrameworkElement el, Rect r)
	{
		string value = (string.IsNullOrEmpty(el.Name) ? StringDecryptor.Decode_0() : (StringDecryptor.Decode_2035() + el.Name + StringDecryptor.Decode_421()));
		string text2;
		if (el is ContentControl contentControl)
		{
			if (!(contentControl.Content is string text))
			{
				goto IL_0084;
			}
			text2 = StringDecryptor.Decode_493() + text + StringDecryptor.Decode_339();
		}
		else
		{
			if (!(el is TextBlock textBlock))
			{
				goto IL_0084;
			}
			text2 = StringDecryptor.Decode_493() + textBlock.Text + StringDecryptor.Decode_339();
		}
		goto IL_00aa;
		IL_0084:
		string text3 = FirstText(el);
		text2 = ((text3 != null) ? (StringDecryptor.Decode_2036() + text3 + StringDecryptor.Decode_2037()) : StringDecryptor.Decode_0());
		goto IL_00aa;
		IL_00aa:
		string value2 = text2;
		string text4;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler;
		if (!r.IsEmpty)
		{
			defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(6, 4);
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_2038());
			defaultInterpolatedStringHandler.AppendFormatted(r.X, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_504());
			defaultInterpolatedStringHandler.AppendFormatted(r.Y, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
			defaultInterpolatedStringHandler.AppendFormatted(r.Width, StringDecryptor.Decode_1093());
			defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_503());
			defaultInterpolatedStringHandler.AppendFormatted(r.Height, StringDecryptor.Decode_1093());
			text4 = defaultInterpolatedStringHandler.ToStringAndClear();
		}
		else
		{
			text4 = StringDecryptor.Decode_2039();
		}
		string value3 = text4;
		defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 4);
		defaultInterpolatedStringHandler.AppendFormatted(el.GetType().Name);
		defaultInterpolatedStringHandler.AppendFormatted(value);
		defaultInterpolatedStringHandler.AppendFormatted(value2);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_73());
		defaultInterpolatedStringHandler.AppendFormatted(value3);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	internal static string? FirstText(DependencyObject d)
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(d, i);
			if (child is TextBlock { Text: { Length: >0 } } textBlock)
			{
				if (textBlock.Text.Length <= 24)
				{
					return textBlock.Text;
				}
				return textBlock.Text.Substring(0, 24);
			}
			string text2 = FirstText(child);
			if (text2 != null)
			{
				return text2;
			}
		}
		return null;
	}

	[Conditional("DEBUG")]
	public static void LogPress(string button)
	{
		if (Current != null)
		{
			_ = Root;
		}
	}
}
