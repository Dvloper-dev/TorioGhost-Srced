using System;
using System.Collections.Generic;
using System.Windows;

namespace TorioClient.GUI.Hud;

internal sealed class HudElement
{
	public string Id { get; set; }

	public string Name { get; set; }

	public Func<Size> GetSize { get; set; }

	public Func<(HudAnchor Anchor, double X, double Y)> GetDefault { get; set; }

	public bool EdgeRowsOnly { get; set; }

	public Func<bool>? IsEnabled { get; set; }

	public double DefaultScale { get; set; } = 1.0;

	public bool DrawsInEditor { get; set; }

	public Func<IReadOnlyList<(string Name, bool Shown)>>? GetItems { get; set; }

	public Action<string, bool>? SetItemShown { get; set; }

	public Func<IReadOnlyDictionary<string, Rect>>? GetItemRects { get; set; }

	public Func<string, FrameworkElement>? MakeItemRow { get; set; }
}
