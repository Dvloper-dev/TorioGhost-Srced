using System;
using System.Diagnostics;
using ns3;

namespace TorioClient.GUI;

public static class KeybindListeningState
{
	internal static readonly object _lock = new object();

	internal static Action? _activeUnbindAction;

	internal static long _lastEscapeConsumedTicks = 0L;

	public static bool IsListening
	{
		get
		{
			lock (_lock)
			{
				return _activeUnbindAction != null;
			}
		}
	}

	public static void StartListening(Action onUnbindOrCancel)
	{
		lock (_lock)
		{
			_activeUnbindAction = onUnbindOrCancel;
		}
	}

	public static void StopListening(Action? expectedAction = null)
	{
		lock (_lock)
		{
			if (expectedAction == null || _activeUnbindAction == expectedAction)
			{
				_activeUnbindAction = null;
			}
		}
		UtilityHelper.smethod_3988();
	}

	public static void MarkEscapeConsumed()
	{
		_lastEscapeConsumedTicks = Stopwatch.GetTimestamp();
	}

	public static bool WasEscapeConsumedRecently(int thresholdMs = 350)
	{
		long lastEscapeConsumedTicks = _lastEscapeConsumedTicks;
		if (lastEscapeConsumedTicks == 0L)
		{
			return false;
		}
		long num = (Stopwatch.GetTimestamp() - lastEscapeConsumedTicks) * 1000 / Stopwatch.Frequency;
		if (num >= 0)
		{
			return num < thresholdMs;
		}
		return false;
	}

	public static bool CancelOrUnbindActive()
	{
		Action action = null;
		lock (_lock)
		{
			MarkEscapeConsumed();
			if (_activeUnbindAction != null)
			{
				action = _activeUnbindAction;
				_activeUnbindAction = null;
			}
		}
		if (action != null)
		{
			try
			{
				action();
				return true;
			}
			catch (Exception)
			{
			}
		}
		return false;
	}
}
