using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using MahApps.Metro.Controls;
using TorioClient.GUI.ClickGui;
using ns0;
using ns17;
using ns18;
using ns3;
using ns4;

namespace TorioClient.GUI.Settings;

internal static class SettingsUi
{
	public static void BuildClickGui(CategoryPanelControl panel, Panel host, SettingBase s)
	{
		string sec = StringDecryptor.Decode_1069() + s.method_2561();
		List<(Class1028 Def, UIElement Element)> rows = new List<(Class1028, UIElement)>();
		Dictionary<string, Action> hues = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);
		foreach (Class1028 item2 in s.method_2562())
		{
			SettingAttributeBase property_ = item2.property_447;
			SettingEnum @class = property_ as SettingEnum;
			UIElement uIElement;
			if (@class == null)
			{
				SettingRange class2 = property_ as SettingRange;
				if (class2 == null)
				{
					if (!(property_ is SettingColor h))
					{
						SettingChoice class3 = property_ as SettingChoice;
						if (class3 == null)
						{
							SettingRange2 class4 = property_ as SettingRange2;
							if (class4 == null)
							{
								SettingRange3 class5 = property_ as SettingRange3;
								if (class5 == null)
								{
									SettingSimple class6 = property_ as SettingSimple;
									if (class6 == null)
									{
										SettingSlots class7 = property_ as SettingSlots;
										if (class7 == null)
										{
											SettingItems class8 = property_ as SettingItems;
											if (class8 == null)
											{
												SettingFilter class9 = property_ as SettingFilter;
												uIElement = ((class9 == null) ? null : panel.CreateItemFilterSetting(class9.method_2586(), (bool)s.method_2567(class9.method_2585()), PresetChoices(class9.method_2633()), (string)s.method_2567(class9.method_2632()), delegate(bool on)
												{
													s.method_2569(class9.method_2585(), on);
												}, delegate(string items)
												{
													s.method_2569(class9.method_2632(), items);
												}, sec, class9.method_2585(), class9.method_2632()));
											}
											else
											{
												uIElement = panel.CreateItemFilterSetting(class8.method_2586(), initialCheck: true, PresetChoices(class8.method_2634()), (string)s.method_2567(class8.method_2585()), delegate
												{
												}, delegate(string items)
												{
													s.method_2569(class8.method_2585(), items);
												}, sec, null, class8.method_2585(), alwaysOpen: true);
											}
										}
										else
										{
											uIElement = panel.CreateMultiSlotPickerSetting(class7.method_2586(), (bool)s.method_2567(class7.method_2585()), (List<bool>)s.method_2567(class7.method_2631()), delegate(bool on, List<bool> slots)
											{
												s.method_2569(class7.method_2585(), new Class1052(on, slots.ToArray()));
											}, sec, class7.method_2585(), class7.method_2631());
										}
									}
									else
									{
										uIElement = panel.CreateTextSetting(class6.method_2586(), (string)s.method_2567(class6.method_2585()), delegate(string v)
										{
											s.method_2569(class6.method_2585(), v);
										}, sec, class6.method_2585());
									}
								}
								else
								{
									uIElement = panel.CreateRangeSliderSetting(WithUnit(class5.method_2586(), class5.Unit), class5.method_2621() * class5.Scale, class5.method_2622() * class5.Scale, Convert.ToDouble(s.method_2567(class5.method_2585())) * class5.Scale, Convert.ToDouble(s.method_2567(class5.method_2620())) * class5.Scale, class5.Format, delegate(double lo, double hi)
									{
										s.method_2569(class5.method_2585(), new Struct444(lo / class5.Scale, hi / class5.Scale));
									}, sec, class5.method_2585(), class5.method_2620());
								}
							}
							else
							{
								uIElement = panel.CreateComboSetting(class4.method_2586(), class4.method_2618(), class4.method_2619(s.method_2567(class4.method_2585())), delegate(int i)
								{
									s.method_2569(class4.method_2585(), i);
								}, sec, class4.method_2585(), class4.method_2619);
							}
						}
						else
						{
							uIElement = panel.CreateComboSetting(class3.method_2586(), class3.method_2607(), class3.method_2610(s.method_2567(class3.method_2585())), delegate(int i)
							{
								s.method_2569(class3.method_2585(), i);
							}, sec, class3.method_2585(), class3.method_2610);
						}
					}
					else
					{
						uIElement = ClickGuiHue(h);
					}
				}
				else
				{
					uIElement = panel.CreateSliderSetting(WithUnit(class2.method_2586(), class2.Unit), class2.method_2588() * class2.Scale, class2.method_2589() * class2.Scale, Convert.ToDouble(s.method_2567(class2.method_2585())) * class2.Scale, class2.Format, delegate(double v)
					{
						s.method_2569(class2.method_2585(), v / class2.Scale);
					}, sec, class2.method_2585(), null, (double v) => class2.method_2602(v / class2.Scale));
				}
			}
			else
			{
				uIElement = panel.CreateToggleSetting(@class.method_2586(), (bool)s.method_2567(@class.method_2585()), delegate(bool v)
				{
					s.method_2569(@class.method_2585(), v);
				}, sec, @class.method_2585());
			}
			UIElement uIElement2 = uIElement;
			if (uIElement2 != null)
			{
				host.Children.Add(uIElement2);
				rows.Add((item2, uIElement2));
			}
		}
		Follow(host, s, Refresh);
		UIElement ClickGuiHue(SettingColor class10)
		{
			var (result, value) = HueRow(s, class10, 12.5, 14, new Thickness(0.0, 3.0, 0.0, 5.0), s.method_2569);
			hues[class10.method_2585()] = value;
			return result;
		}
		void Refresh(string key)
		{
			foreach (var (a, action2) in hues)
			{
				if (key == StringDecryptor.Decode_514() || string.Equals(a, key, StringComparison.OrdinalIgnoreCase))
				{
					action2();
				}
			}
			foreach (var item3 in rows)
			{
				Class1028 item = item3.Def;
				foreach (string item4 in item.method_2559())
				{
					if (key == StringDecryptor.Decode_514() || string.Equals(item4, key, StringComparison.OrdinalIgnoreCase))
					{
						object obj = s.method_2567(item4);
						if (obj != null)
						{
							panel.UpdateSettingValue(sec, item4, Shown(item, obj));
						}
					}
				}
			}
			foreach (var item5 in rows)
			{
				var (class10, _) = item5;
				item5.Element.Visibility = ((!s.method_2571(class10)) ? Visibility.Collapsed : Visibility.Visible);
			}
		}
	}

	public static void BuildModern(FrameworkElement resources, Panel host, SettingBase s, Action<ComboBox>? prepareCombo = null)
	{
		List<(Class1028 Def, FrameworkElement Element, Action<string> Update)> rows = new List<(Class1028, FrameworkElement, Action<string>)>();
		bool updating = true;
		foreach (Class1028 item in s.method_2562())
		{
			SettingAttributeBase property_ = item.property_447;
			(FrameworkElement, Action<string>)? tuple = ((property_ is SettingEnum t) ? new(FrameworkElement, Action<string>)?(ModernToggle(resources, s, t, Write)) : ((property_ is SettingRange a) ? new(FrameworkElement, Action<string>)?(ModernSlider(resources, s, a, Write)) : ((property_ is SettingColor a2) ? new(FrameworkElement, Action<string>)?(ModernHue(s, a2, Write)) : ((property_ is SettingChoice @class) ? new(FrameworkElement, Action<string>)?(ModernChoice(resources, s, @class.method_2585(), @class.method_2586(), @class.method_2607(), @class.method_2610, Write, prepareCombo)) : ((property_ is SettingRange2 class2) ? new(FrameworkElement, Action<string>)?(ModernChoice(resources, s, class2.method_2585(), class2.method_2586(), class2.method_2618(), class2.method_2619, Write, prepareCombo)) : ((property_ is SettingRange3 r) ? new(FrameworkElement, Action<string>)?(ModernRange(resources, s, r, Write)) : ((property_ is SettingSimple t2) ? new(FrameworkElement, Action<string>)?(ModernText(resources, s, t2, Write)) : ((property_ is SettingSlots a3) ? new(FrameworkElement, Action<string>)?(ModernSlots(resources, s, a3, Write)) : ((property_ is SettingFilter a4) ? new(FrameworkElement, Action<string>)?(ModernItemFilter(s, a4, Write)) : ((!(property_ is SettingItems a5)) ? (((FrameworkElement, Action<string>)?)null) : new(FrameworkElement, Action<string>)?(ModernItems(s, a5, Write))))))))))));
			(FrameworkElement, Action<string>)? tuple2 = tuple;
			if (tuple2.HasValue)
			{
				(FrameworkElement, Action<string>) valueOrDefault = tuple2.GetValueOrDefault();
				host.Children.Add(valueOrDefault.Item1);
				rows.Add((item, valueOrDefault.Item1, valueOrDefault.Item2));
			}
		}
		Follow(host, s, Refresh);
		updating = false;
		void Refresh(string key)
		{
			updating = true;
			try
			{
				foreach (var (class3, _, action) in rows)
				{
					foreach (string item2 in class3.method_2559())
					{
						if (key == StringDecryptor.Decode_514() || string.Equals(item2, key, StringComparison.OrdinalIgnoreCase))
						{
							action(item2);
							break;
						}
					}
				}
			}
			finally
			{
				updating = false;
			}
			foreach (var item3 in rows)
			{
				var (class4, _, _) = item3;
				item3.Element.Visibility = ((!s.method_2571(class4)) ? Visibility.Collapsed : Visibility.Visible);
			}
		}
		void Write(string key, object value)
		{
			if (!updating)
			{
				s.method_2569(key, value);
			}
		}
	}

	internal static void Follow(FrameworkElement host, SettingBase s, Action<string> refresh)
	{
		host.Loaded += delegate
		{
			s.method_2564(OnChanged);
			s.method_2563(OnChanged);
			refresh(StringDecryptor.Decode_514());
		};
		host.Unloaded += delegate
		{
			s.method_2564(OnChanged);
		};
		if (host.IsLoaded)
		{
			s.method_2563(OnChanged);
		}
		refresh(StringDecryptor.Decode_514());
		void OnChanged(string key)
		{
			if (host.Dispatcher.CheckAccess())
			{
				refresh(key);
			}
			else
			{
				host.Dispatcher.BeginInvoke((Action)delegate
				{
					refresh(key);
				});
			}
		}
	}

	internal static void OnLanguage(FrameworkElement owner, Action relabel)
	{
		owner.Loaded += delegate
		{
			VectorHelper.smethod_4145(Changed);
			VectorHelper.smethod_4144(Changed);
			relabel();
		};
		owner.Unloaded += delegate
		{
			VectorHelper.smethod_4145(Changed);
		};
		void Changed()
		{
			if (owner.Dispatcher.CheckAccess())
			{
				relabel();
			}
			else
			{
				owner.Dispatcher.BeginInvoke(relabel);
			}
		}
	}

	internal static (string Name, string Keyword)[] PresetChoices(ItemFilterPreset preset)
	{
		return (from i in ItemFilterDropdown.PresetItems(preset)
			select (DisplayName: i.DisplayName, Keyword: i.Keyword)).ToArray();
	}

	internal static object Shown(Class1028 d, object stored)
	{
		SettingAttributeBase property_ = d.property_447;
		if (!(property_ is SettingRange @class))
		{
			if (property_ is SettingRange3 class2)
			{
				return Convert.ToDouble(stored) * class2.Scale;
			}
			return stored;
		}
		return Convert.ToDouble(stored) * @class.Scale;
	}

	internal static string WithUnit(string label, string unit)
	{
		if (!string.IsNullOrWhiteSpace(unit))
		{
			return label + StringDecryptor.Decode_16() + unit.Trim() + StringDecryptor.Decode_49();
		}
		return label;
	}

	internal static string Show(double v, string format, string unit)
	{
		return v.ToString(format) + unit;
	}

	internal static TextBlock Caption(string text, string brush, double size = 12.0, Thickness? margin = null)
	{
		TextBlock textBlock = new TextBlock();
		textBlock.Text = default!;
		textBlock.FontSize = size;
		textBlock.Margin = margin ?? new Thickness(0.0, 8.0, 0.0, 4.0);
		textBlock.SetResourceReference(TextBlock.ForegroundProperty, brush);
		return textBlock;
	}

	internal static Grid Limits(string min, string max)
	{
		Grid obj = new Grid
		{
			Margin = new Thickness(0.0, 4.0, 0.0, 0.0)
		};
		TextBlock element = Caption(min, StringDecryptor.Decode_384(), 10.0, new Thickness(0.0));
		TextBlock textBlock = Caption(max, StringDecryptor.Decode_384(), 10.0, new Thickness(0.0));
		textBlock.HorizontalAlignment = HorizontalAlignment.Right;
		obj.Children.Add(element);
		obj.Children.Add(textBlock);
		return obj;
	}

	internal static (FrameworkElement, Action<string>) ModernToggle(FrameworkElement res, SettingBase s, SettingEnum t, Action<string, object> write)
	{
		CheckBox check = new CheckBox
		{
			Style = (Style)res.FindResource(StringDecryptor.Decode_2118()),
			Margin = new Thickness(0.0, 8.0, 0.0, 4.0),
			Content = Caption(t.method_2586(), StringDecryptor.Decode_384(), 12.0, new Thickness(0.0))
		};
		check.Checked += Changed;
		check.Unchecked += Changed;
		return (check, delegate
		{
			check.IsChecked = (bool)s.method_2567(t.method_2585());
		});
		void Changed(object _, RoutedEventArgs __)
		{
			write(t.method_2585(), check.IsChecked == true);
		}
	}

	internal static (FrameworkElement, Action<string>) ModernSlider(FrameworkElement res, SettingBase s, SettingRange a, Action<string, object> write)
	{
		StackPanel stackPanel = new StackPanel();
		TextBlock text = Caption(StringDecryptor.Decode_0(), StringDecryptor.Decode_856());
		Slider slider = new Slider
		{
			Style = (Style)res.FindResource(StringDecryptor.Decode_2072()),
			Minimum = a.method_2588() * a.Scale,
			Maximum = a.method_2589() * a.Scale,
			TickFrequency = a.Step * a.Scale,
			IsSnapToTickEnabled = true,
			SmallChange = a.Step * a.Scale,
			LargeChange = a.Step * a.Scale * 5.0
		};
		OnLanguage(stackPanel, Label);
		slider.ValueChanged += delegate
		{
			Label();
			write(a.method_2585(), slider.Value / a.Scale);
		};
		stackPanel.Children.Add(text);
		stackPanel.Children.Add(slider);
		stackPanel.Children.Add(Limits(a.MinText ?? Show(a.method_2588() * a.Scale, a.Format, a.Unit), a.MaxText ?? Show(a.method_2589() * a.Scale, a.Format, a.Unit)));
		return (stackPanel, delegate
		{
			slider.Value = Convert.ToDouble(s.method_2567(a.method_2585())) * a.Scale;
			Label();
		});
		void Label()
		{
			text.Text = VectorHelper.smethod_4148(a.method_2586()) + StringDecryptor.Decode_1054() + Value(slider.Value);
		}
		string Value(double v)
		{
			string text2 = a.method_2602(v / a.Scale);
			if (text2 == null)
			{
				return Show(v, a.Format, a.Unit);
			}
			return VectorHelper.smethod_4148(text2);
		}
	}

	internal static (FrameworkElement, Action<string>) ModernHue(SettingBase s, SettingColor a, Action<string, object> write)
	{
		var (item, update) = HueRow(s, a, 12.0, 16, new Thickness(0.0, 8.0, 0.0, 4.0), write);
		return (item, delegate
		{
			update();
		});
	}

	internal static (FrameworkElement Row, Action Update) HueRow(SettingBase s, SettingColor a, double fontSize, int thumb, Thickness margin, Action<string, object> write)
	{
		GradientStopCollection gradientStopCollection = new GradientStopCollection();
		for (int i = 0; i <= 12; i++)
		{
			gradientStopCollection.Add(new GradientStop(Class259.smethod_1408(i * 30), (double)i / 12.0));
		}
		Slider slider = HueSlider.Create(gradientStopCollection, thumb);
		slider.SmallChange = 5.0;
		slider.LargeChange = 30.0;
		TextBlock label = Caption(StringDecryptor.Decode_0(), StringDecryptor.Decode_384(), fontSize, new Thickness(0.0));
		TextBlock reset = Caption(StringDecryptor.Decode_0(), StringDecryptor.Decode_856(), fontSize - 1.0, new Thickness(0.0));
		reset.HorizontalAlignment = HorizontalAlignment.Right;
		reset.VerticalAlignment = VerticalAlignment.Center;
		reset.Cursor = Cursors.Hand;
		Grid grid = new Grid();
		grid.Children.Add(label);
		grid.Children.Add(reset);
		StackPanel obj = new StackPanel
		{
			Margin = margin,
			Children = 
			{
				(UIElement)grid,
				(UIElement)slider
			}
		};
		Relabel();
		OnLanguage(obj, Relabel);
		bool updating = false;
		slider.ValueChanged += delegate(object _, RoutedPropertyChangedEventArgs<double> e)
		{
			if (!updating)
			{
				write(a.method_2585(), (int)Math.Round(e.NewValue));
			}
		};
		reset.MouseLeftButtonDown += delegate(object _, MouseButtonEventArgs e)
		{
			e.Handled = true;
		};
		reset.MouseLeftButtonUp += delegate(object _, MouseButtonEventArgs e)
		{
			write(a.method_2585(), -1);
			e.Handled = true;
		};
		return (Row: obj, Update: Update);
		void Relabel()
		{
			label.Text = VectorHelper.smethod_4148(a.method_2586());
			reset.Text = VectorHelper.smethod_4148(StringDecryptor.Decode_2653());
		}
		void Update()
		{
			int num = Convert.ToInt32(s.method_2567(a.method_2585()));
			bool flag = num >= 0;
			Color color = (flag ? Class259.smethod_1408(num) : ((a.DefaultHue >= 0) ? Class259.smethod_1408(a.DefaultHue) : Class259.smethod_1404()));
			double num2 = (flag ? ((double)num) : (Class914.smethod_4223(color).H * 360.0));
			updating = true;
			try
			{
				if (Math.Abs(slider.Value - num2) > 0.51)
				{
					slider.Value = num2;
				}
			}
			finally
			{
				updating = false;
			}
			slider.Foreground = new SolidColorBrush(color);
			reset.Visibility = ((!flag) ? Visibility.Hidden : Visibility.Visible);
		}
	}

	internal static (FrameworkElement, Action<string>) ModernChoice(FrameworkElement res, SettingBase s, string key, string label, string[] options, Func<object?, int> indexOf, Action<string, object> write, Action<ComboBox>? prepare)
	{
		StackPanel stackPanel = new StackPanel();
		ComboBox combo = new ComboBox
		{
			Style = (Style)res.FindResource(StringDecryptor.Decode_2478()),
			Margin = new Thickness(0.0, 0.0, 0.0, 4.0)
		};
		prepare?.Invoke(combo);
		string[] array = options;
		foreach (string text in array)
		{
			combo.Items.Add(new ComboBoxItem
			{
				Content = VectorHelper.smethod_4148(text)
			});
		}
		bool relabeling = false;
		OnLanguage(stackPanel, delegate
		{
			for (int j = 0; j < options.Length && j < combo.Items.Count; j++)
			{
				if (combo.Items[j] is ComboBoxItem comboBoxItem)
				{
					comboBoxItem.Content = VectorHelper.smethod_4148(options[j]);
				}
			}
			int selectedIndex = combo.SelectedIndex;
			if (selectedIndex < 0)
			{
				return;
			}
			relabeling = true;
			try
			{
				combo.SelectedIndex = -1;
				combo.SelectedIndex = selectedIndex;
			}
			finally
			{
				relabeling = false;
			}
		});
		combo.SelectionChanged += delegate
		{
			if (!relabeling && combo.SelectedIndex >= 0)
			{
				write(key, combo.SelectedIndex);
			}
		};
		stackPanel.Children.Add(Caption(label, StringDecryptor.Decode_384(), 12.0, new Thickness(0.0, 0.0, 0.0, 6.0)));
		stackPanel.Children.Add(combo);
		return (stackPanel, delegate
		{
			combo.SelectedIndex = indexOf(s.method_2567(key));
		});
	}

	internal static (FrameworkElement, Action<string>) ModernRange(FrameworkElement res, SettingBase s, SettingRange3 r, Action<string, object> write)
	{
		StackPanel obj = new StackPanel
		{
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		Run minRun = new Run();
		Run maxRun = new Run();
		minRun.SetResourceReference(TextElement.ForegroundProperty, StringDecryptor.Decode_856());
		maxRun.SetResourceReference(TextElement.ForegroundProperty, StringDecryptor.Decode_856());
		TextBlock textBlock = Caption(StringDecryptor.Decode_0(), StringDecryptor.Decode_384(), 12.0, new Thickness(0.0, 0.0, 0.0, 4.0));
		Run labelRun = new Run(VectorHelper.smethod_4148(r.method_2586()) + StringDecryptor.Decode_1054());
		textBlock.Inlines.Add(labelRun);
		OnLanguage(obj, delegate
		{
			labelRun.Text = VectorHelper.smethod_4148(r.method_2586()) + StringDecryptor.Decode_1054();
		});
		textBlock.Inlines.Add(minRun);
		textBlock.Inlines.Add(new Run(StringDecryptor.Decode_1188()));
		textBlock.Inlines.Add(maxRun);
		textBlock.Inlines.Add(new Run(r.Unit));
		RangeSlider slider = new RangeSlider
		{
			Style = (Style)res.FindResource(StringDecryptor.Decode_2479()),
			Minimum = r.method_2621() * r.Scale,
			Maximum = r.method_2622() * r.Scale,
			SmallChange = r.Step * r.Scale,
			LowerValue = r.method_2621() * r.Scale,
			UpperValue = r.method_2622() * r.Scale
		};
		slider.RangeSelectionChanged += delegate
		{
			Label();
			write(r.method_2585(), new Struct444(slider.LowerValue / r.Scale, slider.UpperValue / r.Scale));
		};
		slider.IsVisibleChanged += delegate(object _, DependencyPropertyChangedEventArgs e)
		{
			object newValue = e.NewValue;
			if (newValue is bool && (bool)newValue)
			{
				double lowerValue = slider.LowerValue;
				double upperValue = slider.UpperValue;
				slider.UpdateLayout();
				slider.LowerValue = lowerValue - 0.0001;
				slider.UpperValue = upperValue - 0.0001;
				slider.LowerValue = lowerValue;
				slider.UpperValue = upperValue;
			}
		};
		obj.Children.Add(textBlock);
		obj.Children.Add(slider);
		obj.Children.Add(Limits(Show(r.method_2621() * r.Scale, r.Format, r.Unit), Show(r.method_2622() * r.Scale, r.Format, r.Unit)));
		return (obj, delegate
		{
			double num = Convert.ToDouble(s.method_2567(r.method_2585())) * r.Scale;
			double upperValue = Convert.ToDouble(s.method_2567(r.method_2620())) * r.Scale;
			if (num > slider.UpperValue)
			{
				slider.UpperValue = upperValue;
				slider.LowerValue = default!;
			}
			else
			{
				slider.LowerValue = default!;
				slider.UpperValue = upperValue;
			}
			Label();
		});
		void Label()
		{
			minRun.Text = slider.LowerValue.ToString(r.Format);
			maxRun.Text = slider.UpperValue.ToString(r.Format);
		}
	}

	internal static (FrameworkElement, Action<string>) ModernSlots(FrameworkElement res, SettingBase s, SettingSlots a, Action<string, object> write)
	{
		StackPanel stackPanel = new StackPanel
		{
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		CheckBox check = new CheckBox
		{
			Style = (Style)res.FindResource(StringDecryptor.Decode_2118()),
			Content = Caption(a.method_2586(), StringDecryptor.Decode_384(), 12.0, new Thickness(0.0))
		};
		StackPanel row = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			Margin = new Thickness(0.0, 6.0, 0.0, 0.0)
		};
		TextBlock textBlock = Caption(StringDecryptor.Decode_2480(), StringDecryptor.Decode_384(), 11.0, new Thickness(0.0, 0.0, 8.0, 0.0));
		textBlock.VerticalAlignment = VerticalAlignment.Center;
		row.Children.Add(textBlock);
		CheckBox[] boxes = new CheckBox[9];
		for (int i = 0; i < 9; i++)
		{
			boxes[i] = new CheckBox
			{
				Style = (Style)res.FindResource(StringDecryptor.Decode_2481()),
				Content = i.ToString()
			};
			boxes[i].Checked += SlotChanged;
			boxes[i].Unchecked += SlotChanged;
			row.Children.Add(boxes[i]);
		}
		check.Checked += CheckChanged;
		check.Unchecked += CheckChanged;
		stackPanel.Children.Add(check);
		stackPanel.Children.Add(row);
		return (stackPanel, delegate
		{
			bool flag = (bool)s.method_2567(a.method_2585());
			List<bool> list = (List<bool>)s.method_2567(a.method_2631());
			check.IsChecked = default!;
			row.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
			for (int j = 0; j < 9; j++)
			{
				boxes[j].IsChecked = j < list.Count && list[j];
			}
		});
		void CheckChanged(object _, RoutedEventArgs __)
		{
			row.Visibility = ((check.IsChecked != true) ? Visibility.Collapsed : Visibility.Visible);
			write(a.method_2585(), check.IsChecked == true);
		}
		void SlotChanged(object _, RoutedEventArgs __)
		{
			write(a.method_2631(), boxes.Select((CheckBox b) => b.IsChecked == true).ToList());
		}
	}

	internal static (FrameworkElement, Action<string>) ModernItemFilter(SettingBase s, SettingFilter a, Action<string, object> write)
	{
		ItemFilterDropdown dd = new ItemFilterDropdown
		{
			Title = a.method_2586(),
			Margin = new Thickness(0.0, 8.0, 0.0, 0.0)
		};
		dd.SetPreset(a.method_2633());
		dd.ItemCheckChanged += delegate
		{
			write(a.method_2585(), dd.IsItemCheckEnabled);
		};
		dd.SelectionChanged += delegate
		{
			write(a.method_2632(), dd.SelectedKeywordsString);
		};
		return (dd, delegate
		{
			dd.IsItemCheckEnabled = (bool)s.method_2567(a.method_2585());
			dd.SelectedKeywordsString = (string)s.method_2567(a.method_2632());
		});
	}

	internal static (FrameworkElement, Action<string>) ModernItems(SettingBase s, SettingItems a, Action<string, object> write)
	{
		ItemFilterDropdown dd = new ItemFilterDropdown
		{
			Title = a.method_2586(),
			ShowEnableCheckBox = false,
			Margin = new Thickness(0.0, 4.0, 0.0, 8.0)
		};
		dd.SetPreset(a.method_2634());
		dd.SelectionChanged += delegate
		{
			write(a.method_2585(), dd.SelectedKeywordsString);
		};
		return (dd, delegate
		{
			dd.SelectedKeywordsString = (string)s.method_2567(a.method_2585());
		});
	}

	internal static (FrameworkElement, Action<string>) ModernText(FrameworkElement res, SettingBase s, SettingSimple t, Action<string, object> write)
	{
		StackPanel stackPanel = new StackPanel();
		TextBox box = new TextBox
		{
			Style = (Style)res.FindResource(StringDecryptor.Decode_2482()),
			Width = double.NaN,
			HorizontalAlignment = HorizontalAlignment.Stretch,
			IsReadOnly = false,
			TextAlignment = TextAlignment.Left,
			Padding = new Thickness(6.0, 0.0, 6.0, 0.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 4.0)
		};
		string committed = StringDecryptor.Decode_0();
		OverlayTextBoxHelper.Attach(box, Commit, delegate
		{
			box.Text = committed;
		});
		box.LostFocus += delegate
		{
			Commit();
		};
		stackPanel.Children.Add(Caption(t.method_2586(), StringDecryptor.Decode_384()));
		stackPanel.Children.Add(box);
		return (stackPanel, delegate
		{
			committed = (string)s.method_2567(t.method_2585());
			box.Text = committed;
		});
		void Commit()
		{
			if (!(box.Text == committed))
			{
				committed = box.Text;
				write(t.method_2585(), committed);
			}
		}
	}
}
