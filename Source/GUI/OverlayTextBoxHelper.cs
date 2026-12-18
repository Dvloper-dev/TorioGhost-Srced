using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns3;

namespace TorioClient.GUI;

public static class OverlayTextBoxHelper
{
	public readonly record struct Modifiers(bool Shift, bool Ctrl, bool Alt, bool Caps)
	{
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StringDecryptor.Decode_3771());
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
			builder.Append(StringDecryptor.Decode_3772());
			builder.Append(Shift.ToString());
			builder.Append(StringDecryptor.Decode_3773());
			builder.Append(Ctrl.ToString());
			builder.Append(StringDecryptor.Decode_3774());
			builder.Append(Alt.ToString());
			builder.Append(StringDecryptor.Decode_3775());
			builder.Append(Caps.ToString());
			return true;
		}
	}

	internal static bool _isListening = false;

	internal static TextBox? _activeBox = null;

	internal static OverlayCaretAdorner? _activeAdorner = null;

	internal static Brush? _savedCaretBrush = null;

	internal static Action? _onEnter = null;

	internal static Action? _onEscape = null;

	internal static bool _prevBlockHotkeys = false;

	internal static bool _currentBlockHotkeysSetting = true;

	internal static readonly ConditionalWeakTable<TextBox, object> _caretOffsets = new ConditionalWeakTable<TextBox, object>();

	internal static readonly ConditionalWeakTable<Window, object> _hookedWindows = new ConditionalWeakTable<Window, object>();

	internal static volatile bool _lShift;

	internal static volatile bool _rShift;

	internal static volatile bool _lCtrl;

	internal static volatile bool _rCtrl;

	internal static volatile bool _lAlt;

	internal static volatile bool _rAlt;

	internal static volatile bool _caps;

	public static bool IsListening => _isListening;

	public static TextBox? ActiveBox => _activeBox;

	public static Modifiers CurrentModifiers => new Modifiers(_lShift || _rShift, _lCtrl || _rCtrl, _lAlt || _rAlt, _caps);

	public static event Action? ListeningChanged;

	public static void SetCaretOffsetX(TextBox box, double dx)
	{
		_caretOffsets.AddOrUpdate(box, dx);
	}

	internal static double GetCaretOffsetX(TextBox box)
	{
		if (!_caretOffsets.TryGetValue(box, out object value))
		{
			return 0.0;
		}
		return (double)value;
	}

	public static void Attach(TextBox box, Action? onEnter = null, Action? onEscape = null, bool blockHotkeys = true)
	{
		if (box == null)
		{
			return;
		}
		box.PreviewMouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e)
		{
			if (GuiOverlayManager.Instance.OverlayModeEnabled)
			{
				Point position = e.GetPosition(box);
				int insertionIndexFromPoint = GetInsertionIndexFromPoint(box, position);
				box.CaretIndex = insertionIndexFromPoint;
				box.SelectionLength = 0;
				if (_isListening && _activeBox == box)
				{
					_activeAdorner?.ResetBlink();
					e.Handled = true;
				}
				else
				{
					StartListening(box, onEnter, onEscape, blockHotkeys);
					e.Handled = true;
				}
			}
		};
		box.LostFocus += delegate
		{
			if (_activeBox == box)
			{
				StopListening();
			}
		};
		box.Loaded += delegate
		{
			HookWindowClicks(Window.GetWindow(box));
		};
		HookWindowClicks(Window.GetWindow(box));
		box.IsVisibleChanged += delegate
		{
			if (!box.IsVisible)
			{
				if (_activeBox == box)
				{
					StopListening();
				}
				else
				{
					ReleaseFocus(box);
				}
			}
		};
		box.KeyDown += delegate(object s, KeyEventArgs e)
		{
			if (e.Key == Key.Return)
			{
				onEnter?.Invoke();
				ReleaseFocus(box);
				e.Handled = true;
			}
			else if (e.Key == Key.Escape)
			{
				onEscape?.Invoke();
				ReleaseFocus(box);
				e.Handled = true;
			}
		};
	}

	internal static void HookWindowClicks(Window? window)
	{
		if (window != null && !_hookedWindows.TryGetValue(window, out object _))
		{
			_hookedWindows.Add(window, new object());
			window.AddHandler(UIElement.PreviewMouseDownEvent, new MouseButtonEventHandler(OnWindowMouseDown), handledEventsToo: true);
		}
	}

	internal static void OnWindowMouseDown(object sender, MouseButtonEventArgs e)
	{
		TextBox activeBox = _activeBox;
		if (!_isListening || activeBox == null || Window.GetWindow(activeBox) != sender || (e.OriginalSource is DependencyObject d && OnScreenKeyboard.Owns(d)))
		{
			return;
		}
		for (DependencyObject dependencyObject = e.OriginalSource as DependencyObject; dependencyObject != null; dependencyObject = ((dependencyObject is Visual || dependencyObject is Visual3D) ? VisualTreeHelper.GetParent(dependencyObject) : LogicalTreeHelper.GetParent(dependencyObject)))
		{
			if (dependencyObject == activeBox)
			{
				return;
			}
		}
		StopListening();
	}

	public static void StartListening(TextBox box, Action? onEnter = null, Action? onEscape = null, bool blockHotkeys = true)
	{
		if (GuiOverlayManager.Instance.OverlayModeEnabled)
		{
			StopListening();
			_isListening = true;
			_caps = (GetKeyState(20) & 1) != 0;
			_activeBox = box;
			_onEnter = onEnter;
			_onEscape = onEscape;
			_currentBlockHotkeysSetting = blockHotkeys;
			_prevBlockHotkeys = UtilityHelper.smethod_3984();
			if (blockHotkeys)
			{
				UtilityHelper.smethod_3985(true);
			}
			_savedCaretBrush = box.CaretBrush;
			box.CaretBrush = Brushes.Transparent;
			box.Focus();
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(box);
			if (adornerLayer != null)
			{
				_activeAdorner = new OverlayCaretAdorner(box);
				adornerLayer.Add(_activeAdorner);
			}
			_activeAdorner?.ResetBlink();
			OverlayTextBoxHelper.ListeningChanged?.Invoke();
		}
	}

	[DllImport("user32.dll")]
	internal static extern int ToUnicode(uint virtualKeyCode, uint scanCode, byte[] keyboardState, [Out][MarshalAs(UnmanagedType.LPWStr)] StringBuilder receivingBuffer, int bufferSize, uint flags);

	[DllImport("user32.dll")]
	internal static extern bool GetKeyboardState(byte[] lpKeyState);

	[DllImport("user32.dll")]
	internal static extern short GetKeyState(int nVirtKey);

	public static void TrackModifier(uint vk, bool down)
	{
		switch (vk)
		{
		case 16u:
		case 160u:
			_lShift = down;
			break;
		case 161u:
			_rShift = down;
			break;
		case 17u:
		case 162u:
			_lCtrl = down;
			break;
		case 163u:
			_rCtrl = down;
			break;
		case 18u:
		case 164u:
			_lAlt = down;
			break;
		case 165u:
			_rAlt = down;
			break;
		case 20u:
			if (down && _isListening)
			{
				_caps = !_caps;
			}
			break;
		}
	}

	public static void HandleKey(uint vk, bool isKeyDown)
	{
		HandleKey(vk, isKeyDown, CurrentModifiers);
	}

	public static void HandleKey(uint vk, bool isKeyDown, Modifiers mods)
	{
		if (!_isListening || _activeBox == null || !isKeyDown)
		{
			return;
		}
		TextBox activeBox = _activeBox;
		if (!activeBox.IsVisible || !activeBox.IsLoaded)
		{
			StopListening();
			return;
		}
		switch (vk)
		{
		case 27u:
		{
			Action? onEscape = _onEscape;
			StopListening();
			onEscape?.Invoke();
			Keyboard.ClearFocus();
			return;
		}
		case 13u:
		{
			Action? onEnter = _onEnter;
			StopListening();
			onEnter?.Invoke();
			Keyboard.ClearFocus();
			return;
		}
		}
		_ = mods.Shift;
		bool flag = mods.Ctrl && !mods.Alt;
		if (flag && vk == 86)
		{
			try
			{
				if (Clipboard.ContainsText())
				{
					string text = Clipboard.GetText();
					if (!string.IsNullOrEmpty(text))
					{
						InsertTextAtCaret(activeBox, text);
						_activeAdorner?.ResetBlink();
					}
				}
				return;
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_2465(), 381, StringDecryptor.Decode_2466());
				return;
			}
		}
		if (flag && vk == 65)
		{
			activeBox.SelectAll();
			return;
		}
		if (flag && vk == 67)
		{
			try
			{
				string text2 = ((activeBox.SelectionLength > 0) ? activeBox.SelectedText : activeBox.Text);
				if (!string.IsNullOrEmpty(text2))
				{
					Clipboard.SetText(text2);
				}
				return;
			}
			catch (Exception ex2)
			{
				MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_2465(), 394, StringDecryptor.Decode_2466());
				return;
			}
		}
		if (flag && vk == 88)
		{
			try
			{
				string text3 = ((activeBox.SelectionLength > 0) ? activeBox.SelectedText : activeBox.Text);
				if (!string.IsNullOrEmpty(text3))
				{
					Clipboard.SetText(text3);
					if (activeBox.SelectionLength > 0)
					{
						int selectionStart = activeBox.SelectionStart;
						activeBox.SelectedText = string.Empty;
						activeBox.CaretIndex = selectionStart;
					}
					else
					{
						activeBox.Text = string.Empty;
						activeBox.CaretIndex = 0;
					}
					_activeAdorner?.ResetBlink();
				}
				return;
			}
			catch (Exception ex3)
			{
				MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_2465(), 418, StringDecryptor.Decode_2466());
				return;
			}
		}
		switch (vk)
		{
		case 8u:
			if (activeBox.SelectionLength > 0)
			{
				int selectionStart2 = activeBox.SelectionStart;
				activeBox.SelectedText = string.Empty;
				activeBox.CaretIndex = selectionStart2;
			}
			else if (activeBox.CaretIndex > 0 && activeBox.Text.Length > 0)
			{
				int caretIndex = activeBox.CaretIndex;
				activeBox.Select(caretIndex - 1, 1);
				activeBox.SelectedText = string.Empty;
				activeBox.CaretIndex = caretIndex - 1;
			}
			_activeAdorner?.ResetBlink();
			return;
		case 46u:
			if (activeBox.SelectionLength > 0)
			{
				int selectionStart3 = activeBox.SelectionStart;
				activeBox.SelectedText = string.Empty;
				activeBox.CaretIndex = selectionStart3;
			}
			else if (activeBox.CaretIndex < activeBox.Text.Length)
			{
				int caretIndex2 = activeBox.CaretIndex;
				activeBox.Select(caretIndex2, 1);
				activeBox.SelectedText = string.Empty;
				activeBox.CaretIndex = caretIndex2;
			}
			_activeAdorner?.ResetBlink();
			return;
		case 37u:
			if (activeBox.CaretIndex > 0)
			{
				activeBox.CaretIndex--;
				activeBox.SelectionLength = 0;
			}
			_activeAdorner?.ResetBlink();
			return;
		case 39u:
			if (activeBox.CaretIndex < activeBox.Text.Length)
			{
				activeBox.CaretIndex++;
				activeBox.SelectionLength = 0;
			}
			_activeAdorner?.ResetBlink();
			return;
		case 36u:
			activeBox.CaretIndex = 0;
			activeBox.SelectionLength = 0;
			_activeAdorner?.ResetBlink();
			return;
		case 35u:
			activeBox.CaretIndex = activeBox.Text.Length;
			activeBox.SelectionLength = 0;
			_activeAdorner?.ResetBlink();
			return;
		}
		byte[] array = new byte[256];
		if (mods.Shift)
		{
			byte b;
			array[160] = (b = 128);
			array[16] = b;
		}
		if (mods.Ctrl)
		{
			byte b;
			array[162] = (b = 128);
			array[17] = b;
		}
		if (mods.Alt)
		{
			byte b;
			array[164] = (b = 128);
			array[18] = b;
		}
		if (mods.Caps)
		{
			array[20] = 1;
		}
		StringBuilder stringBuilder = new StringBuilder(2);
		if (ToUnicode(vk, 0u, array, stringBuilder, stringBuilder.Capacity, 0u) > 0)
		{
			string text4 = stringBuilder.ToString();
			if (!string.IsNullOrEmpty(text4) && !char.IsControl(text4[0]))
			{
				InsertTextAtCaret(activeBox, text4);
				_activeAdorner?.ResetBlink();
			}
		}
	}

	public static void ReleaseFocus(TextBox? box)
	{
		if (box != null)
		{
			DependencyObject focusScope = FocusManager.GetFocusScope(box);
			if (focusScope != null && FocusManager.GetFocusedElement(focusScope) is DependencyObject dependencyObject && (dependencyObject == box || (dependencyObject is Visual descendant && box.IsAncestorOf(descendant))))
			{
				FocusManager.SetFocusedElement(focusScope, null);
			}
			if (box.IsKeyboardFocusWithin)
			{
				Keyboard.ClearFocus();
			}
		}
	}

	public static void EndTyping(Window? window)
	{
		StopListening();
		if (Keyboard.FocusedElement is TextBox box)
		{
			ReleaseFocus(box);
		}
		if (window != null && FocusManager.GetFocusedElement(window) is TextBox box2)
		{
			ReleaseFocus(box2);
		}
	}

	public static void CaretMoved()
	{
		_activeAdorner?.ResetBlink();
	}

	public static void StopListening()
	{
		TextBox? activeBox = _activeBox;
		_isListening = false;
		if (_activeAdorner != null)
		{
			_activeAdorner.Stop();
			if (_activeBox != null)
			{
				AdornerLayer.GetAdornerLayer(_activeBox)?.Remove(_activeAdorner);
				if (_savedCaretBrush != null)
				{
					_activeBox.CaretBrush = _savedCaretBrush;
				}
			}
			_activeAdorner = null;
		}
		if (_activeBox != null && _currentBlockHotkeysSetting)
		{
			UtilityHelper.smethod_3985(_prevBlockHotkeys && GuiOverlayManager.Instance.OverlayShown);
		}
		_activeBox = null;
		_onEnter = null;
		_onEscape = null;
		ReleaseFocus(activeBox);
		if (activeBox != null)
		{
			OverlayTextBoxHelper.ListeningChanged?.Invoke();
		}
	}

	internal static int GetInsertionIndexFromPoint(TextBox box, Point clickPt)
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
}
