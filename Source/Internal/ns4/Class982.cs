using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using Windows.Media.Control;
using Windows.Storage.Streams;
using ns3;

namespace ns4;

public sealed class Class982
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class983
	{
		public static readonly Class983 class983 = new Class983();

		public static Func<GlobalSystemMediaTransportControlsSession, bool> func_2;

		internal bool method_2451(GlobalSystemMediaTransportControlsSession P_0)
		{
			return !smethod_4623(P_0.SourceAppUserModelId);
		}

		internal Class982 method_2452()
		{
			return new Class982();
		}
	}

	[CompilerGenerated]
	internal sealed class Class984
	{
		public MemoryStream memoryStream;

		internal BitmapSource method_2453()
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.StreamSource = memoryStream;
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			return bitmapImage;
		}
	}

	internal static readonly Lazy<Class982> lazy_1 = new Lazy<Class982>(() => new Class982());

	internal GlobalSystemMediaTransportControlsSessionManager? globalSystemMediaTranspo;

	internal GlobalSystemMediaTransportControlsSession? globalSystemMediaTranspo_0;

	internal object @object = new object();

	internal bool @bool;

	internal DispatcherTimer? dispatcherTimer;

	internal DateTime dateTime = DateTime.UtcNow;

	internal TimeSpan timeSpan = TimeSpan.Zero;

	internal bool bool_0;

	internal int @int;

	[CompilerGenerated]
	internal Class981 class981 = new Class981();

	[CompilerGenerated]
	internal Action<Class981>? action_1;

	[CompilerGenerated]
	internal Action<Class981>? action_1_0;

	[CompilerGenerated]
	internal Action<Class981>? action_1_1;

	[SpecialName]
	public static Class982 smethod_4622()
	{
		return lazy_1.Value;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class981 method_2422()
	{
		return class981;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_2423(Class981 P_0)
	{
		class981 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2424(Action<Class981>? value)
	{
		Action<Class981> action = action_1;
		Action<Class981> action2;
		do
		{
			action2 = action;
			Action<Class981> value2 = (Action<Class981>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_1, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2425(Action<Class981>? value)
	{
		Action<Class981> action = action_1;
		Action<Class981> action2;
		do
		{
			action2 = action;
			Action<Class981> value2 = (Action<Class981>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_1, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2426(Action<Class981>? value)
	{
		Action<Class981> action = action_1_0;
		Action<Class981> action2;
		do
		{
			action2 = action;
			Action<Class981> value2 = (Action<Class981>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_1_0, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2427(Action<Class981>? value)
	{
		Action<Class981> action = action_1_0;
		Action<Class981> action2;
		do
		{
			action2 = action;
			Action<Class981> value2 = (Action<Class981>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_1_0, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2428(Action<Class981>? value)
	{
		Action<Class981> action = action_1_1;
		Action<Class981> action2;
		do
		{
			action2 = action;
			Action<Class981> value2 = (Action<Class981>)Delegate.Combine(action2, value);
			action = Interlocked.CompareExchange(ref action_1_1, value2, action2);
		}
		while ((object)action != action2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2429(Action<Class981>? value)
	{
		Action<Class981> action = action_1_1;
		Action<Class981> action2;
		do
		{
			action2 = action;
			Action<Class981> value2 = (Action<Class981>)Delegate.Remove(action2, value);
			action = Interlocked.CompareExchange(ref action_1_1, value2, action2);
		}
		while ((object)action != action2);
	}

	internal Class982()
	{
	}

	internal static bool smethod_4623(string? P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		string text = P_0.ToLowerInvariant();
		if (!text.Contains(StringDecryptor.Decode_3223()) && !text.Contains(StringDecryptor.Decode_3224()) && !text.Contains(StringDecryptor.Decode_3225()) && !text.Contains(StringDecryptor.Decode_3226()) && !text.Contains(StringDecryptor.Decode_308()) && !text.Contains(StringDecryptor.Decode_3227()))
		{
			return text.Contains(StringDecryptor.Decode_3228());
		}
		return true;
	}

	public async Task method_2430()
	{
		lock (@object)
		{
			if (@bool)
			{
				return;
			}
			@bool = true;
		}
		try
		{
			globalSystemMediaTranspo = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
			if (globalSystemMediaTranspo != null)
			{
				globalSystemMediaTranspo.CurrentSessionChanged += method_2432;
				globalSystemMediaTranspo.SessionsChanged += method_2433;
				await method_2434();
			}
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				dispatcherTimer = new DispatcherTimer(DispatcherPriority.Normal)
				{
					Interval = TimeSpan.FromMilliseconds(500L, 0L)
				};
				dispatcherTimer.Tick += method_2443;
				dispatcherTimer.Start();
			});
		}
		catch (Exception)
		{
		}
	}

	public void method_2431()
	{
		lock (@object)
		{
			@bool = false;
		}
		try
		{
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
				dispatcherTimer.Tick -= method_2443;
				dispatcherTimer = null;
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3229(), 120, StringDecryptor.Decode_2061());
		}
		try
		{
			if (globalSystemMediaTranspo != null)
			{
				globalSystemMediaTranspo.CurrentSessionChanged -= method_2432;
				globalSystemMediaTranspo.SessionsChanged -= method_2433;
				globalSystemMediaTranspo = null;
			}
		}
		catch (Exception ex2)
		{
			MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3229(), 131, StringDecryptor.Decode_2061());
		}
		try
		{
			if (globalSystemMediaTranspo_0 != null)
			{
				globalSystemMediaTranspo_0.MediaPropertiesChanged -= method_2437;
				globalSystemMediaTranspo_0.PlaybackInfoChanged -= method_2438;
				globalSystemMediaTranspo_0.TimelinePropertiesChanged -= method_2439;
				globalSystemMediaTranspo_0 = null;
			}
		}
		catch (Exception ex3)
		{
			MemoryManager.smethod_4230(ex3, StringDecryptor.Decode_3229(), 143, StringDecryptor.Decode_2061());
		}
	}

	internal async void method_2432(GlobalSystemMediaTransportControlsSessionManager P_0, CurrentSessionChangedEventArgs P_1)
	{
		await method_2434();
	}

	internal async void method_2433(GlobalSystemMediaTransportControlsSessionManager P_0, SessionsChangedEventArgs P_1)
	{
		await method_2434();
	}

	public async Task method_2434()
	{
		if (globalSystemMediaTranspo == null)
		{
			return;
		}
		try
		{
			List<GlobalSystemMediaTransportControlsSession> list = (from P_0 in globalSystemMediaTranspo.GetSessions()
				where !smethod_4623(P_0.SourceAppUserModelId)
				select P_0).ToList();
			GlobalSystemMediaTransportControlsSession globalSystemMediaTransportControlsSession = null;
			foreach (GlobalSystemMediaTransportControlsSession item in list)
			{
				try
				{
					GlobalSystemMediaTransportControlsSessionPlaybackInfo playbackInfo = item.GetPlaybackInfo();
					if ((object)playbackInfo != null && playbackInfo.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)
					{
						globalSystemMediaTransportControlsSession = item;
						break;
					}
				}
				catch (Exception ex)
				{
					MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3229(), 179, StringDecryptor.Decode_3848());
				}
			}
			if (globalSystemMediaTransportControlsSession == null && globalSystemMediaTranspo_0 != null && list.Contains(globalSystemMediaTranspo_0))
			{
				globalSystemMediaTransportControlsSession = globalSystemMediaTranspo_0;
			}
			if (globalSystemMediaTransportControlsSession == null)
			{
				try
				{
					GlobalSystemMediaTransportControlsSession currentSession = globalSystemMediaTranspo.GetCurrentSession();
					if (currentSession != null && !smethod_4623(currentSession.SourceAppUserModelId))
					{
						globalSystemMediaTransportControlsSession = currentSession;
					}
				}
				catch (Exception ex2)
				{
					MemoryManager.smethod_4230(ex2, StringDecryptor.Decode_3229(), 197, StringDecryptor.Decode_3848());
				}
			}
			if (globalSystemMediaTransportControlsSession == null && list.Count > 0)
			{
				globalSystemMediaTransportControlsSession = list[0];
			}
			if (globalSystemMediaTranspo_0 != globalSystemMediaTransportControlsSession)
			{
				method_2436();
				globalSystemMediaTranspo_0 = globalSystemMediaTransportControlsSession;
				method_2435();
			}
			await method_2440();
		}
		catch (Exception)
		{
		}
	}

	internal void method_2435()
	{
		if (!(globalSystemMediaTranspo_0 == null))
		{
			globalSystemMediaTranspo_0.MediaPropertiesChanged += method_2437;
			globalSystemMediaTranspo_0.PlaybackInfoChanged += method_2438;
			globalSystemMediaTranspo_0.TimelinePropertiesChanged += method_2439;
		}
	}

	internal void method_2436()
	{
		if (!(globalSystemMediaTranspo_0 == null))
		{
			globalSystemMediaTranspo_0.MediaPropertiesChanged -= method_2437;
			globalSystemMediaTranspo_0.PlaybackInfoChanged -= method_2438;
			globalSystemMediaTranspo_0.TimelinePropertiesChanged -= method_2439;
		}
	}

	internal async void method_2437(GlobalSystemMediaTransportControlsSession P_0, MediaPropertiesChangedEventArgs P_1)
	{
		await method_2440();
	}

	internal async void method_2438(GlobalSystemMediaTransportControlsSession P_0, PlaybackInfoChangedEventArgs P_1)
	{
		GlobalSystemMediaTransportControlsSessionPlaybackInfo playbackInfo = P_0.GetPlaybackInfo();
		if ((object)playbackInfo == null || playbackInfo.PlaybackStatus != GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)
		{
			await method_2434();
		}
		else
		{
			await method_2440();
		}
	}

	internal void method_2439(GlobalSystemMediaTransportControlsSession P_0, TimelinePropertiesChangedEventArgs P_1)
	{
		try
		{
			GlobalSystemMediaTransportControlsSessionTimelineProperties timelineProperties = P_0.GetTimelineProperties();
			if (timelineProperties != null)
			{
				timeSpan = timelineProperties.Position;
				dateTime = DateTime.UtcNow;
				method_2422().method_2417(timelineProperties.Position);
				method_2422().method_2419(timelineProperties.EndTime);
				action_1_1?.Invoke(method_2422());
			}
		}
		catch (Exception ex)
		{
			MemoryManager.smethod_4230(ex, StringDecryptor.Decode_3229(), 268, StringDecryptor.Decode_3230());
		}
	}

	public async Task method_2440()
	{
		if (globalSystemMediaTranspo_0 == null)
		{
			method_2423(new Class981());
			bool_0 = false;
			method_2444();
			return;
		}
		try
		{
			GlobalSystemMediaTransportControlsSessionMediaProperties globalSystemMediaTransportControlsSessionMediaProperties = await globalSystemMediaTranspo_0.TryGetMediaPropertiesAsync();
			GlobalSystemMediaTransportControlsSessionPlaybackInfo playbackInfo = globalSystemMediaTranspo_0.GetPlaybackInfo();
			GlobalSystemMediaTransportControlsSessionTimelineProperties timelineProperties = globalSystemMediaTranspo_0.GetTimelineProperties();
			string text = globalSystemMediaTranspo_0.SourceAppUserModelId ?? string.Empty;
			string text2 = method_2441(text, globalSystemMediaTransportControlsSessionMediaProperties?.Title);
			bool flag = (bool_0 = (object)playbackInfo != null && playbackInfo.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing);
			TimeSpan timeSpan = timelineProperties?.Position ?? TimeSpan.Zero;
			TimeSpan timeSpan2 = timelineProperties?.EndTime ?? TimeSpan.Zero;
			this.timeSpan = timeSpan;
			dateTime = DateTime.UtcNow;
			BitmapSource property_ = null;
			if (globalSystemMediaTransportControlsSessionMediaProperties?.Thumbnail != null)
			{
				property_ = await method_2442(globalSystemMediaTransportControlsSessionMediaProperties.Thumbnail);
			}
			string text3 = globalSystemMediaTransportControlsSessionMediaProperties?.Title ?? string.Empty;
			string text4 = globalSystemMediaTransportControlsSessionMediaProperties?.Artist ?? globalSystemMediaTransportControlsSessionMediaProperties?.AlbumArtist ?? string.Empty;
			Class982 @class = this;
			Class981 obj = new Class981();
			obj.method_2405(text3);
			obj.method_2407(text4);
			obj.method_2409(globalSystemMediaTransportControlsSessionMediaProperties?.AlbumTitle ?? string.Empty);
			obj.method_2411(text2);
			obj.method_2413(text);
			obj.property_444 = property_;
			obj.method_2415(flag);
			obj.method_2417(timeSpan);
			obj.method_2419(timeSpan2);
			@class.method_2423(obj);
			method_2444();
		}
		catch (Exception)
		{
		}
	}

	internal string method_2441(string P_0, string? title)
	{
		string text = (P_0 ?? string.Empty).ToLowerInvariant();
		string text2 = (title ?? string.Empty).ToLowerInvariant();
		if (text.Contains(StringDecryptor.Decode_3231()))
		{
			return StringDecryptor.Decode_3232();
		}
		if (text.Contains(StringDecryptor.Decode_3233()) || text2.Contains(StringDecryptor.Decode_3233()))
		{
			return StringDecryptor.Decode_3234();
		}
		if (text.Contains(StringDecryptor.Decode_3235()) || text.Contains(StringDecryptor.Decode_3236()) || text2.Contains(StringDecryptor.Decode_3235()) || text2.Contains(StringDecryptor.Decode_3237()))
		{
			return StringDecryptor.Decode_3238();
		}
		if (text.Contains(StringDecryptor.Decode_519()) || text.Contains(StringDecryptor.Decode_3239()))
		{
			return StringDecryptor.Decode_3240();
		}
		if (text.Contains(StringDecryptor.Decode_3241()))
		{
			return StringDecryptor.Decode_3242();
		}
		if (text.Contains(StringDecryptor.Decode_3243()))
		{
			return StringDecryptor.Decode_3244();
		}
		if (text.Contains(StringDecryptor.Decode_3245()))
		{
			return StringDecryptor.Decode_3246();
		}
		if (text.Contains(StringDecryptor.Decode_3247()) || text.Contains(StringDecryptor.Decode_3248()) || text.Contains(StringDecryptor.Decode_3249()) || text.Contains(StringDecryptor.Decode_3250()))
		{
			return StringDecryptor.Decode_1002();
		}
		if (text.Contains(StringDecryptor.Decode_3251()) || text.Contains(StringDecryptor.Decode_3252()) || text.Contains(StringDecryptor.Decode_3253()) || text.Contains(StringDecryptor.Decode_3254()) || text.Contains(StringDecryptor.Decode_3255()) || text.Contains(StringDecryptor.Decode_3256()) || text.Contains(StringDecryptor.Decode_3257()) || text.Contains(StringDecryptor.Decode_3258()))
		{
			return StringDecryptor.Decode_3259();
		}
		return StringDecryptor.Decode_3260();
	}

	internal async Task<BitmapSource?> method_2442(IRandomAccessStreamReference P_0)
	{
		_ = 2;
		try
		{
			using IRandomAccessStreamWithContentType windowsruntimeStream = await P_0.OpenReadAsync();
			using Stream stream = windowsruntimeStream.AsStreamForRead();
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				await stream.CopyToAsync(memoryStream);
				memoryStream.Position = 0L;
				return await Application.Current.Dispatcher.InvokeAsync((Func<BitmapSource>)delegate
				{
					BitmapImage bitmapImage = new BitmapImage();
					bitmapImage.BeginInit();
					bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
					bitmapImage.StreamSource = memoryStream;
					bitmapImage.EndInit();
					bitmapImage.Freeze();
					return bitmapImage;
				});
			}
			finally
			{
				if (memoryStream != null)
				{
					((IDisposable)memoryStream).Dispose();
				}
			}
		}
		catch (Exception)
		{
			return null;
		}
	}

	internal async void method_2443(object? sender, EventArgs P_1)
	{
		if (bool_0 && method_2422().method_2420() && method_2422().method_2418().TotalSeconds > 0.0)
		{
			TimeSpan timeSpan = DateTime.UtcNow - dateTime;
			TimeSpan timeSpan2 = this.timeSpan + timeSpan;
			if (timeSpan2 <= method_2422().method_2418())
			{
				method_2422().method_2417(timeSpan2);
			}
			action_1_1?.Invoke(method_2422());
		}
		@int++;
		if (@int >= 4)
		{
			@int = 0;
			if (!bool_0 || !method_2422().method_2420())
			{
				await method_2434();
			}
		}
	}

	internal void method_2444()
	{
		Application.Current?.Dispatcher.BeginInvoke((Action)delegate
		{
			action_1?.Invoke(method_2422());
			action_1_0?.Invoke(method_2422());
			action_1_1?.Invoke(method_2422());
		});
	}

	public async Task<bool> method_2445()
	{
		if (globalSystemMediaTranspo_0 == null || !method_2422().method_2420())
		{
			return false;
		}
		try
		{
			bool result = await globalSystemMediaTranspo_0.TryTogglePlayPauseAsync();
			await Task.Delay(100);
			await method_2440();
			return result;
		}
		catch
		{
			return false;
		}
	}

	public async Task<bool> method_2446()
	{
		if (globalSystemMediaTranspo_0 == null || !method_2422().method_2420())
		{
			return false;
		}
		try
		{
			bool result = await globalSystemMediaTranspo_0.TrySkipNextAsync();
			await Task.Delay(150);
			await method_2440();
			return result;
		}
		catch
		{
			return false;
		}
	}

	public async Task<bool> method_2447()
	{
		if (globalSystemMediaTranspo_0 == null || !method_2422().method_2420())
		{
			return false;
		}
		try
		{
			bool result = await globalSystemMediaTranspo_0.TrySkipPreviousAsync();
			await Task.Delay(150);
			await method_2440();
			return result;
		}
		catch
		{
			return false;
		}
	}

	public async Task<bool> method_2448(TimeSpan P_0)
	{
		if (globalSystemMediaTranspo_0 == null || !method_2422().method_2420())
		{
			return false;
		}
		try
		{
			long requestedPlaybackPosition = (long)(P_0.TotalSeconds * 10000000.0);
			bool result = await globalSystemMediaTranspo_0.TryChangePlaybackPositionAsync(requestedPlaybackPosition);
			timeSpan = P_0;
			dateTime = DateTime.UtcNow;
			method_2422().method_2417(P_0);
			action_1_1?.Invoke(method_2422());
			return result;
		}
		catch
		{
			return false;
		}
	}

	[CompilerGenerated]
	internal void method_2449()
	{
		dispatcherTimer = new DispatcherTimer(DispatcherPriority.Normal)
		{
			Interval = TimeSpan.FromMilliseconds(500L, 0L)
		};
		dispatcherTimer.Tick += method_2443;
		dispatcherTimer.Start();
	}

	[CompilerGenerated]
	internal void method_2450()
	{
		action_1?.Invoke(method_2422());
		action_1_0?.Invoke(method_2422());
		action_1_1?.Invoke(method_2422());
	}
}
