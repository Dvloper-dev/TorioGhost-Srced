using System;
using System.Collections.Generic;
using System.Windows;

namespace TorioClient.GUI.Hud;

internal sealed class HudElement
{
	public required string Id { get; init; }

	public required string Name { get; init; }

	public required Func<Size> GetSize { get; init; }

	public required Func<(HudAnchor Anchor, double X, double Y)> GetDefault { get; init; }

	public bool EdgeRowsOnly { get; init; }

	public Func<bool>? IsEnabled { get; init; }

	public double DefaultScale { get; init; } = 1.0;

	public bool DrawsInEditor { get; init; }

	public Func<IReadOnlyList<(string Name, bool Shown)>>? GetItems { get; init; }

	public Action<string, bool>? SetItemShown { get; init; }

	public Func<IReadOnlyDictionary<string, Rect>>? GetItemRects { get; init; }

	public Func<string, FrameworkElement>? MakeItemRow { get; init; }
}
