using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Windows.ApplicationModel;
using Windows.Management.Deployment;
using ns0;
using ns3;
using ns4;

namespace TorioClient;

public class VersionSwitchPage : UserControl, IComponentConnector
{
	internal class Class24
	{
		[CompilerGenerated]
		internal string @string = StringDecryptor.Decode_0();

		[CompilerGenerated]
		internal string CardId = StringDecryptor.Decode_0();

		[CompilerGenerated]
		internal string string_1 = StringDecryptor.Decode_0();

		[SpecialName]
		[CompilerGenerated]
		public string method_68()
		{
			return @string;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_69(string P_0)
		{
			@string = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_70()
		{
			return CardId;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_71(string P_0)
		{
			CardId = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_72()
		{
			return string_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_73(string P_0)
		{
			string_1 = P_0;
		}
	}

	internal class Class25
	{
		[CompilerGenerated]
		internal Border border;

		[CompilerGenerated]
		internal Button button;

		[CompilerGenerated]
		internal Border border_0;

		[CompilerGenerated]
		internal Border border_1;

		[CompilerGenerated]
		internal TextBlock textBlock;

		[CompilerGenerated]
		internal Border border_2;

		[CompilerGenerated]
		internal Class24 class24;

		[CompilerGenerated]
		internal bool @bool;

		[SpecialName]
		[CompilerGenerated]
		public Border method_74()
		{
			return border;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_75(Border P_0)
		{
			border = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Button method_76()
		{
			return button;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_77(Button P_0)
		{
			button = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Border method_78()
		{
			return border_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_79(Border P_0)
		{
			border_0 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Border method_80()
		{
			return border_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_81(Border P_0)
		{
			border_1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public TextBlock method_82()
		{
			return textBlock;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_83(TextBlock P_0)
		{
			textBlock = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Border method_84()
		{
			return border_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_85(Border P_0)
		{
			border_2 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Class24 method_86()
		{
			return class24;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_87(Class24 P_0)
		{
			class24 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool method_88()
		{
			return @bool;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_89(bool P_0)
		{
			@bool = P_0;
		}
	}

	internal class Class26 : IComparer<string>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class Class27
		{
			public static readonly Class27 class27 = new Class27();

			public static Func<string, int> func_2;

			public static Func<string, int> func_2_0;

			internal int method_90(string P_0)
			{
				if (!int.TryParse(P_0, out var result))
				{
					return 0;
				}
				return result;
			}

			internal int method_91(string P_0)
			{
				if (!int.TryParse(P_0, out var result))
				{
					return 0;
				}
				return result;
			}
		}

		public int Compare(string? P_0, string? P_1)
		{
			if (P_0 == null || P_1 == null)
			{
				return 0;
			}
			int result;
			int[] array = (from s in P_0.Split('.')
				select int.TryParse(s, out result) ? result : 0).ToArray();
			int[] array2 = (from s in P_1.Split('.')
				select int.TryParse(s, out result) ? result : 0).ToArray();
			int num = Math.Max(array.Length, array2.Length);
			for (int num2 = 0; num2 < num; num2++)
			{
				int num3 = ((num2 < array.Length) ? array[num2] : 0);
				int num4 = ((num2 < array2.Length) ? array2[num2] : 0);
				if (num3 != num4)
				{
					return num3.CompareTo(num4);
				}
			}
			return 0;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class28
	{
		public static readonly Class28 class28 = new Class28();

		public static Func<bool> func_1;

		public static Func<Class24, bool> func_2;

		public static Func<Class24, string> func_2_0;

		public static Func<IGrouping<string, Class24>, Class24> func_2_1;

		public static Func<Class24, string> func_2_2;

		public static Action action;

		public static Func<bool> func_1_0;

		internal bool method_92()
		{
			return Class13.smethod_53(true);
		}

		internal bool method_93(Class24 P_0)
		{
			return IsAtLeastVersion1_26_30(P_0.method_68());
		}

		internal string method_94(Class24 P_0)
		{
			return P_0.method_70();
		}

		internal Class24 method_95(IGrouping<string, Class24> P_0)
		{
			return P_0.First();
		}

		internal string method_96(Class24 P_0)
		{
			return P_0.method_68();
		}

		internal void method_97()
		{
			ReplaceGameLaunchHelper();
		}

		internal bool method_98()
		{
			return Class13.smethod_53(true);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct Struct3
	{
		public List<Class24> list_1;
	}

	[CompilerGenerated]
	internal sealed class Class29
	{
		public VersionSwitchPage versionSwitchPage;

		public Class25 class25;

		internal async void method_99(object P_0, RoutedEventArgs P_1)
		{
			await versionSwitchPage.OnDownloadItemClicked(class25);
		}
	}

	[CompilerGenerated]
	internal sealed class Class30
	{
		public Class25 class25;

		public VersionSwitchPage versionSwitchPage;

		internal void method_100()
		{
			SetButtonStateInstalling(class25);
		}

		internal void method_101()
		{
			versionSwitchPage.SetButtonStateInstalled(class25);
		}
	}

	[CompilerGenerated]
	internal sealed class Class31
	{
		public Class25 class25;
	}

	[CompilerGenerated]
	internal sealed class Class32
	{
		public int @int;

		public Class31 class31;

		internal void method_102()
		{
			SetButtonStateDownloading(class31.class25, @int);
		}
	}

	[CompilerGenerated]
	internal sealed class Class33
	{
		public int @int;

		public Class31 class31;

		internal void method_103()
		{
			SetButtonStateDownloading(class31.class25, @int);
		}
	}

	[CompilerGenerated]
	internal sealed class Class34
	{
		public CancellationTokenSource cancellationTokenSource;

		public Class25 class25;

		internal async Task<bool>? method_104()
		{
			while (!cancellationTokenSource.Token.IsCancellationRequested)
			{
				try
				{
					await Task.Delay(500, cancellationTokenSource.Token);
					if (IsVersionMatch(Class16.smethod_57(), class25.method_86().method_68(), class25.method_86().method_72()))
					{
						return true;
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_386(), 740, StringDecryptor.Decode_3859());
				}
			}
			return false;
		}
	}

	[CompilerGenerated]
	internal Action? action;

	internal static readonly HttpClient httpClient = new HttpClient();

	internal CancellationTokenSource? cancellationTokenSource;

	internal List<Class25> list_1 = new List<Class25>();

	internal bool @bool;

	internal bool bool_0;

	internal double @double;

	internal bool bool_1;

	internal string? @string;

	internal Border border;

	internal StackPanel stackPanel;

	internal bool bool_2;

	public event Action? OnBackRequested
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref this.action, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref this.action, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	internal void RootBorder_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		if (e.NewSize.Width > 0.0 && e.NewSize.Height > 0.0)
		{
			border.Clip = new RectangleGeometry(new Rect(0.0, 0.0, e.NewSize.Width, e.NewSize.Height), 3.0, 3.0);
		}
	}

	public VersionSwitchPage()
	{
		InitializeComponent();
		base.Loaded += async delegate
		{
			Task.Run(() => Class13.smethod_53(true));
			StartVersionMonitoring();
			if (!bool_0)
			{
				bool_0 = true;
				await LoadAndPopulateVersionsAsync();
			}
			else if (!@bool)
			{
				RefreshAllInstalledStates();
			}
		};
		base.Unloaded += delegate
		{
			StopVersionMonitoring();
		};
	}

	internal void StartVersionMonitoring()
	{
		if (!bool_1)
		{
			bool_1 = true;
			@double = (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
			CompositionTarget.Rendering += OnRenderingVersionCheck;
		}
		@string = Class16.smethod_57();
	}

	internal void StopVersionMonitoring()
	{
		if (bool_1)
		{
			bool_1 = false;
			CompositionTarget.Rendering -= OnRenderingVersionCheck;
		}
	}

	internal void OnRenderingVersionCheck(object? sender, EventArgs e)
	{
		if (!bool_1 || @bool)
		{
			return;
		}
		double num = (double)Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
		if (num - @double >= 1.0)
		{
			@double = default!;
			string text = Class16.smethod_57();
			if (text != @string)
			{
				@string = default!;
				RefreshAllInstalledStates();
			}
		}
	}

	internal async Task LoadAndPopulateVersionsAsync()
	{
		stackPanel.Children.Clear();
		this.list_1.Clear();
		TextBlock element = new TextBlock
		{
			Text = StringDecryptor.Decode_3342(),
			Foreground = (Brush)FindResource(StringDecryptor.Decode_384()),
			FontSize = 14.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 30.0, 0.0, 0.0),
			FontFamily = new FontFamily(new Uri(StringDecryptor.Decode_380()), StringDecryptor.Decode_381())
		};
		stackPanel.Children.Add(element);
		try
		{
			(string, bool)[] array = new(string, bool)[2]
			{
				(StringDecryptor.Decode_3343(), true),
				(StringDecryptor.Decode_3344(), false)
			};
			string text = null;
			(string Url, bool GitHubApi)[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				var (requestUri, flag) = array2[i];
				try
				{
					using (HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, requestUri))
					{
						if (flag)
						{
							httpRequestMessage.Headers.UserAgent.ParseAdd(StringDecryptor.Decode_3345());
							httpRequestMessage.Headers.Accept.ParseAdd(StringDecryptor.Decode_3346());
						}
						using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage);
						if (httpResponseMessage.IsSuccessStatusCode)
						{
							text = await httpResponseMessage.Content.ReadAsStringAsync();
							break;
						}
					}
					continue;
				}
				catch (HttpRequestException)
				{
					continue;
				}
			}
			if (text == null)
			{
				ShowError(StringDecryptor.Decode_3347());
				return;
			}
			using JsonDocument jsonDocument = JsonDocument.Parse(text);
			List<Class24> list_1 = new List<Class24>();
			if (jsonDocument.RootElement.TryGetProperty(StringDecryptor.Decode_3348(), out var value))
			{
				ProcessCategory(value);
			}
			if (list_1.Count == 0)
			{
				ShowError(StringDecryptor.Decode_3349());
				return;
			}
			List<Class24> list = (from P_0 in list_1
				where IsAtLeastVersion1_26_30(P_0.method_68())
				group P_0 by P_0.method_70() into P_0
				select P_0.First()).OrderByDescending((Class24 P_0) => P_0.method_68(), new Class26()).ToList();
			string rawInstalled = (@string = Class16.smethod_57());
			stackPanel.Children.Clear();
			foreach (Class24 item in list)
			{
				bool isInstalled = IsVersionMatch(rawInstalled, item.method_68(), item.method_72());
				Class25 @class = CreateVersionItemUI(item, isInstalled);
				this.list_1.Add(@class);
				stackPanel.Children.Add(@class.method_74());
			}
			void ProcessCategory(JsonElement catElement)
			{
				foreach (JsonProperty item2 in catElement.EnumerateObject())
				{
					string name = item2.Name;
					string text2 = StringDecryptor.Decode_0();
					foreach (JsonElement item3 in item2.Value.EnumerateArray())
					{
						string text3 = item3.GetString();
						if (!string.IsNullOrEmpty(text3))
						{
							text2 = text3;
							break;
						}
					}
					if (!string.IsNullOrEmpty(text2))
					{
						string text4 = FormatDisplayVersion(name);
						List<Class24> list2 = list_1;
						Class24 class2 = new Class24();
						class2.method_69(name);
						class2.method_71(text4);
						class2.method_73(text2);
						list2.Add(class2);
					}
				}
			}
		}
		catch (Exception ex2)
		{
			ShowError(StringDecryptor.Decode_3350() + ex2.Message);
		}
	}

	internal static string? ExtractVersionFromUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		Match match = Regex.Match(url, StringDecryptor.Decode_378());
		if (match.Success)
		{
			return match.Groups[1].Value;
		}
		Match match2 = Regex.Match(url, StringDecryptor.Decode_379());
		if (match2.Success)
		{
			return match2.Groups[1].Value;
		}
		return null;
	}

	internal static bool IsVersionMatch(string? rawInstalled, string versionKey, string downloadUrl = "")
	{
		if (string.IsNullOrEmpty(rawInstalled))
		{
			return false;
		}
		string text = rawInstalled.TrimStart('v', 'V').Trim();
		string text2 = ExtractVersionFromUrl(downloadUrl);
		if (!string.IsNullOrEmpty(text2))
		{
			string value = text2.TrimStart('v', 'V').Trim();
			return text.Equals(value, StringComparison.OrdinalIgnoreCase);
		}
		return MatchVersionParts(text, versionKey);
	}

	internal static bool MatchVersionParts(string v1, string v2)
	{
		string[] array = v1.Split('.');
		string[] array2 = v2.Split('.');
		if (array.Length >= 3 && array2.Length >= 3 && int.TryParse(array[0], out var result) && int.TryParse(array2[0], out var result2) && int.TryParse(array[1], out var result3) && int.TryParse(array2[1], out var result4) && int.TryParse(array[2], out var result5) && int.TryParse(array2[2], out var result6))
		{
			if (result == result2 && result3 == result4)
			{
				return result5 == result6;
			}
			return false;
		}
		return false;
	}

	internal static string FormatDisplayVersion(string verKey)
	{
		string[] array = verKey.Split('.');
		if (array.Length >= 3)
		{
			string text = array[1];
			string text2 = array[2];
			return text + StringDecryptor.Decode_3() + text2;
		}
		return verKey;
	}

	internal static bool IsAtLeastVersion1_26_30(string verKey)
	{
		string[] array = verKey.Split('.');
		if (array.Length >= 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
		{
			if (result > 1)
			{
				return true;
			}
			if (result == 1)
			{
				if (result2 > 26)
				{
					return true;
				}
				if (result2 == 26 && array.Length >= 3 && int.TryParse(array[2], out var result3))
				{
					return result3 >= 30;
				}
			}
		}
		return false;
	}

	internal void ShowError(string msg)
	{
		stackPanel.Children.Clear();
		stackPanel.Children.Add(new TextBlock
		{
			Text = msg,
			Foreground = Brushes.Tomato,
			FontSize = 14.0,
			HorizontalAlignment = HorizontalAlignment.Center,
			Margin = new Thickness(0.0, 30.0, 0.0, 0.0),
			FontFamily = new FontFamily(new Uri(StringDecryptor.Decode_380()), StringDecryptor.Decode_381())
		});
	}

	internal Class25 CreateVersionItemUI(Class24 info, bool isInstalled)
	{
		Border border = new Border
		{
			Background = new SolidColorBrush(Color.FromRgb(26, 26, 36)),
			CornerRadius = new CornerRadius(10.0),
			Padding = new Thickness(18.0, 8.0, 18.0, 8.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 6.0),
			BorderBrush = new SolidColorBrush(Color.FromRgb(42, 42, 56)),
			BorderThickness = new Thickness(1.0)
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
		TextBlock element = new TextBlock
		{
			Text = info.method_70(),
			Foreground = Brushes.White,
			FontSize = 18.0,
			FontWeight = FontWeights.Bold,
			VerticalAlignment = VerticalAlignment.Center,
			FontFamily = new FontFamily(new Uri(StringDecryptor.Decode_380()), StringDecryptor.Decode_381())
		};
		Grid.SetColumn(element, 0);
		grid.Children.Add(element);
		Grid grid2 = new Grid
		{
			Width = 135.0,
			Height = 36.0,
			ClipToBounds = true
		};
		Border border2 = new Border
		{
			CornerRadius = new CornerRadius(8.0),
			Background = (isInstalled ? ((Brush)new SolidColorBrush(Color.FromRgb(42, 42, 56))) : ((Brush)new LinearGradientBrush(Color.FromRgb(0, 200, 83), Color.FromRgb(0, 230, 118), 0.0)))
		};
		grid2.Children.Add(border2);
		Border border3 = new Border
		{
			CornerRadius = new CornerRadius(8.0),
			HorizontalAlignment = HorizontalAlignment.Left,
			Width = 0.0,
			Background = new LinearGradientBrush(Color.FromRgb(byte.MaxValue, 64, 129), Color.FromRgb(233, 30, 99), 0.0)
		};
		grid2.Children.Add(border3);
		StackPanel stackPanel = new StackPanel
		{
			Orientation = Orientation.Horizontal,
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock textBlock = new TextBlock
		{
			Text = (isInstalled ? StringDecryptor.Decode_383() : StringDecryptor.Decode_382()),
			Foreground = (isInstalled ? ((Brush)FindResource(StringDecryptor.Decode_384())) : Brushes.White),
			FontSize = 13.0,
			FontWeight = FontWeights.Bold,
			VerticalAlignment = VerticalAlignment.Center,
			FontFamily = new FontFamily(new Uri(StringDecryptor.Decode_380()), StringDecryptor.Decode_381())
		};
		stackPanel.Children.Add(textBlock);
		Border border4 = new Border
		{
			Width = 17.0,
			Height = 17.0,
			Background = (isInstalled ? ((Brush)FindResource(StringDecryptor.Decode_384())) : Brushes.White),
			Margin = new Thickness(6.0, -2.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			Visibility = (isInstalled ? Visibility.Collapsed : Visibility.Visible)
		};
		RenderOptions.SetBitmapScalingMode(border4, BitmapScalingMode.HighQuality);
		RenderOptions.SetEdgeMode(border4, EdgeMode.Aliased);
		try
		{
			ImageBrush opacityMask = new ImageBrush(new BitmapImage(new Uri(StringDecryptor.Decode_385())));
			border4.OpacityMask = opacityMask;
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_386(), 425, StringDecryptor.Decode_387());
		}
		stackPanel.Children.Add(border4);
		grid2.Children.Add(stackPanel);
		Button button = new Button
		{
			Cursor = Cursors.Hand,
			IsEnabled = !isInstalled,
			Content = grid2,
			Background = Brushes.Transparent,
			BorderThickness = new Thickness(0.0),
			Padding = new Thickness(0.0)
		};
		ControlTemplate controlTemplate = new ControlTemplate(typeof(Button));
		FrameworkElementFactory visualTree = new FrameworkElementFactory(typeof(ContentPresenter));
		controlTemplate.VisualTree = visualTree;
		button.Template = controlTemplate;
		Grid.SetColumn(button, 1);
		grid.Children.Add(button);
		border.Child = grid;
		Class25 @class = new Class25();
		@class.method_75(border);
		@class.method_77(button);
		@class.method_79(border2);
		@class.method_81(border3);
		@class.method_83(textBlock);
		@class.method_85(border4);
		@class.method_87(info);
		@class.method_89(isInstalled);
		Class25 class25 = default!;
		button.Click += async delegate
		{
			await OnDownloadItemClicked(class25);
		};
		return class25;
	}

	internal async Task OnDownloadItemClicked(Class25 targetUI)
	{
		if (@bool)
		{
			return;
		}
		@bool = true;
		foreach (Class25 item in list_1)
		{
			item.method_76().IsEnabled = false;
		}
		cancellationTokenSource?.Cancel();
		cancellationTokenSource = new CancellationTokenSource();
		CancellationToken token = cancellationTokenSource.Token;
		try
		{
			SetButtonStateDownloading(targetUI, 0);
			string text = StringDecryptor.Decode_3340();
			if (targetUI.method_86().method_72().EndsWith(StringDecryptor.Decode_3351(), StringComparison.OrdinalIgnoreCase))
			{
				text = StringDecryptor.Decode_3351();
			}
			else if (targetUI.method_86().method_72().EndsWith(StringDecryptor.Decode_3352(), StringComparison.OrdinalIgnoreCase))
			{
				text = StringDecryptor.Decode_3352();
			}
			string text2 = Path.Combine(Path.GetTempPath(), StringDecryptor.Decode_3353() + targetUI.method_86().method_68().Replace(StringDecryptor.Decode_3(), StringDecryptor.Decode_74()) + text);
			await DownloadFileWithButtonProgress(targetUI, targetUI.method_86().method_72(), text2, token);
			base.Dispatcher.Invoke(delegate
			{
				SetButtonStateInstalling(targetUI);
			});
			await InstallAppxPackage(text2, targetUI);
			await Task.Run(delegate
			{
				ReplaceGameLaunchHelper();
			});
			Task.Run(() => Class13.smethod_53(true));
			base.Dispatcher.Invoke(delegate
			{
				SetButtonStateInstalled(targetUI);
			});
			await Task.Delay(1000);
			base.Dispatcher.Invoke(RefreshAllInstalledStates);
			try
			{
				File.Delete(text2);
			}
			catch (Exception ex)
			{
				MemoryManager.smethod_4230(ex, StringDecryptor.Decode_386(), 505, StringDecryptor.Decode_3354());
			}
		}
		catch (OperationCanceledException)
		{
			ResetButtonToDownload(targetUI);
		}
		catch (Exception ex3)
		{
			SetButtonStateError(targetUI, ex3.Message);
			await Task.Delay(3000);
			ResetButtonToDownload(targetUI);
		}
		finally
		{
			@bool = false;
			foreach (Class25 item2 in list_1)
			{
				if (!item2.method_88())
				{
					item2.method_76().IsEnabled = true;
				}
			}
		}
	}

	internal void RefreshAllInstalledStates()
	{
		string rawInstalled = (@string = Class16.smethod_57());
		foreach (Class25 item in list_1)
		{
			bool flag = IsVersionMatch(rawInstalled, item.method_86().method_68(), item.method_86().method_72());
			item.method_89(flag);
			if (flag)
			{
				SetButtonStateInstalled(item);
			}
			else
			{
				ResetButtonToDownload(item);
			}
		}
	}

	internal static void SetButtonStateDownloading(Class25 ui, int percentage)
	{
		ui.method_76().IsEnabled = false;
		ui.method_78().Background = new SolidColorBrush(Color.FromRgb(26, 26, 36));
		ui.method_80().Background = new LinearGradientBrush(Color.FromRgb(byte.MaxValue, 64, 129), Color.FromRgb(233, 30, 99), 0.0);
		double value = 135.0 * ((double)Math.Max(0, Math.Min(percentage, 100)) / 100.0);
		ui.method_80().BeginAnimation(FrameworkElement.WidthProperty, new DoubleAnimation
		{
			To = value,
			Duration = TimeSpan.FromMilliseconds(150L, 0L),
			EasingFunction = new CubicEase
			{
				EasingMode = EasingMode.EaseOut
			}
		});
		ui.method_84().Visibility = Visibility.Collapsed;
		TextBlock textBlock = ui.method_82();
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 1);
		defaultInterpolatedStringHandler.AppendFormatted(percentage);
		defaultInterpolatedStringHandler.AppendLiteral(StringDecryptor.Decode_388());
		textBlock.Text = defaultInterpolatedStringHandler.ToStringAndClear();
		ui.method_82().Foreground = Brushes.White;
	}

	internal static void SetButtonStateInstalling(Class25 ui)
	{
		ui.method_76().IsEnabled = false;
		ui.method_78().Background = new SolidColorBrush(Color.FromRgb(26, 26, 36));
		ui.method_80().Background = new LinearGradientBrush(Color.FromRgb(byte.MaxValue, 145, 0), Color.FromRgb(byte.MaxValue, 171, 64), 0.0);
		ui.method_80().BeginAnimation(FrameworkElement.WidthProperty, new DoubleAnimation
		{
			To = 135.0,
			Duration = TimeSpan.FromMilliseconds(200L, 0L)
		});
		ui.method_84().Visibility = Visibility.Collapsed;
		ui.method_82().Text = StringDecryptor.Decode_389();
		ui.method_82().Foreground = Brushes.White;
	}

	internal void SetButtonStateInstalled(Class25 ui)
	{
		ui.method_89(true);
		ui.method_76().IsEnabled = false;
		ui.method_78().Background = new SolidColorBrush(Color.FromRgb(42, 42, 56));
		ui.method_80().BeginAnimation(FrameworkElement.WidthProperty, null);
		ui.method_80().Width = 0.0;
		ui.method_84().Visibility = Visibility.Collapsed;
		ui.method_82().Text = StringDecryptor.Decode_383();
		ui.method_82().Foreground = (Brush)FindResource(StringDecryptor.Decode_384());
	}

	internal static void SetButtonStateError(Class25 ui, string error)
	{
		ui.method_78().Background = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 82, 82));
		ui.method_82().Text = StringDecryptor.Decode_390();
	}

	internal static void ResetButtonToDownload(Class25 ui)
	{
		ui.method_89(false);
		ui.method_76().IsEnabled = true;
		ui.method_78().Background = new LinearGradientBrush(Color.FromRgb(0, 200, 83), Color.FromRgb(0, 230, 118), 0.0);
		ui.method_80().BeginAnimation(FrameworkElement.WidthProperty, null);
		ui.method_80().Width = 0.0;
		ui.method_84().Visibility = Visibility.Visible;
		ui.method_84().Background = Brushes.White;
		ui.method_82().Text = StringDecryptor.Decode_382();
		ui.method_82().Foreground = Brushes.White;
	}

	internal async Task DownloadFileWithButtonProgress(Class25 ui, string url, string filePath, CancellationToken ct)
	{
		using HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
		httpResponseMessage.EnsureSuccessStatusCode();
		long num = httpResponseMessage.Content.Headers.ContentLength ?? (-1);
		using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync(ct);
		using FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, useAsync: true);
		byte[] array = new byte[16384];
		long num2 = 0L;
		int num3 = -1;
		while (true)
		{
			int num5;
			int num4 = (num5 = await stream.ReadAsync(array, 0, array.Length, ct));
			if (num5 <= 0)
			{
				break;
			}
			await fileStream.WriteAsync(array, 0, num4, ct);
			num2 += num4;
			if (num > 0)
			{
				int @int = (int)((double)num2 / (double)num * 100.0);
				if (@int != num3)
				{
					num3 = @int;
					base.Dispatcher.Invoke(delegate
					{
						SetButtonStateDownloading(ui, @int);
					});
				}
				continue;
			}
			long num6 = 1200000000L;
			int int2 = (int)((double)num2 / (double)num6 * 100.0);
			int2 = Math.Min(int2, 99);
			if (int2 != num3)
			{
				num3 = int2;
				base.Dispatcher.Invoke(delegate
				{
					SetButtonStateDownloading(ui, int2);
				});
			}
		}
	}

	internal static bool IsGamingServicesInstalled()
	{
		try
		{
			using IEnumerator<Package> enumerator = new PackageManager().FindPackagesForUser(StringDecryptor.Decode_0(), StringDecryptor.Decode_391()).GetEnumerator();
			if (enumerator.MoveNext())
			{
				_ = enumerator.Current;
				return true;
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_386(), 676, StringDecryptor.Decode_392());
		}
		return false;
	}

	internal static async Task CloseMinecraftAsync()
	{
		Process[] processesByName = Process.GetProcessesByName(StringDecryptor.Decode_3112());
		foreach (Process process in processesByName)
		{
			using (process)
			{
				try
				{
					if (process.HasExited)
					{
						goto end_IL_0042;
					}
					process.Kill();
					using (CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(10L)))
					{
						await process.WaitForExitAsync(cancellationTokenSource.Token);
					}
					goto end_IL_003c;
					end_IL_0042:;
				}
				catch (OperationCanceledException)
				{
					goto end_IL_003c;
				}
				catch (Exception ex2)
				{
					MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_386(), 697, StringDecryptor.Decode_3339());
					goto end_IL_003c;
				}
				end_IL_003c:;
			}
		}
		_ = Process.GetProcessesByName(StringDecryptor.Decode_3112()).LongLength;
	}

	internal static async Task InstallAppxPackage(string appxPath, Class25 targetUI)
	{
		await CloseMinecraftAsync();
		new TaskCompletionSource<bool>();
		if (appxPath.EndsWith(StringDecryptor.Decode_3340(), StringComparison.OrdinalIgnoreCase) && !IsGamingServicesInstalled())
		{
			throw new Exception(StringDecryptor.Decode_3341());
		}
		PackageManager packageManager = new PackageManager();
		Uri packageUri = new Uri(appxPath);
		AddPackageOptions options = new AddPackageOptions
		{
			ForceAppShutdown = true,
			ForceUpdateFromAnyVersion = true
		};
		Task<DeploymentResult> task = packageManager.AddPackageByUriAsync(packageUri, options).AsTask();
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
		try
		{
			Task<bool> task2 = Task.Run(async delegate
			{
				while (!cancellationTokenSource.Token.IsCancellationRequested)
				{
					try
					{
						await Task.Delay(500, cancellationTokenSource.Token);
						if (IsVersionMatch(Class16.smethod_57(), targetUI.method_86().method_68(), targetUI.method_86().method_72()))
						{
							return true;
						}
					}
					catch (Exception ex)
					{
						MemoryManager.smethod_4230(ex, StringDecryptor.Decode_386(), 740, StringDecryptor.Decode_3859());
					}
				}
				return false;
			}, cancellationTokenSource.Token);
			try
			{
				if (await Task.WhenAny(task, task2) == task)
				{
					await task;
				}
			}
			finally
			{
				cancellationTokenSource.Cancel();
			}
		}
		finally
		{
			if (cancellationTokenSource != null)
			{
				((IDisposable)cancellationTokenSource).Dispose();
			}
		}
	}

	internal static void ReplaceGameLaunchHelper()
	{
		try
		{
			Package package = new PackageManager().FindPackagesForUser(string.Empty, StringDecryptor.Decode_341()).FirstOrDefault();
			if (package == null)
			{
				return;
			}
			string path = Path.Combine(package.InstalledPath, StringDecryptor.Decode_393());
			using Stream stream = Class1019.smethod_4722(StringDecryptor.Decode_393());
			if (stream == null)
			{
				return;
			}
			using FileStream destination = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
			stream.CopyTo(destination);
		}
		catch (Exception)
		{
		}
	}

	internal void BackButton_Click(object sender, RoutedEventArgs e)
	{
		action?.Invoke();
	}

	internal void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		Application.Current.MainWindow?.Close();
	}

	internal void MinimizeButton_Click(object sender, RoutedEventArgs e)
	{
		if (Class283.smethod_1536() || App.IsDisguised)
		{
			Class283.smethod_1520();
		}
		else if (Application.Current?.MainWindow is MainWindow mainWindow)
		{
			mainWindow.PerformMinimize();
		}
		else if (Application.Current?.MainWindow != null)
		{
			Application.Current.MainWindow.WindowState = WindowState.Minimized;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.8.0")]
	public void InitializeComponent()
	{
		if (!bool_2)
		{
			bool_2 = true;
			Uri resourceLocator = new Uri(StringDecryptor.Decode_394(), UriKind.Relative);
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
			border = (Border)target;
			border.SizeChanged += RootBorder_SizeChanged;
			break;
		case 2:
			((Button)target).Click += MinimizeButton_Click;
			break;
		case 3:
			((Button)target).Click += CloseButton_Click;
			break;
		case 4:
			((Button)target).Click += BackButton_Click;
			break;
		case 5:
			stackPanel = (StackPanel)target;
			break;
		default:
			bool_2 = true;
			break;
		}
	}
}
