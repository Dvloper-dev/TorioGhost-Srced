using System;
using System.Collections.Generic;
using System.Numerics;
using ns1;
using ns2;
using ns4;

namespace TorioClient.GUI.Cosmetics;

internal sealed class CosmeticDef
{
	public string Id;

	public string Name;

	public string Category;

	public CosmeticSlot Slot;

	public Enum19 Framing;

	public Action<List<Struct316>, double, Vector3> Build;

	public Func<bool> IsEquipped;

	public Action Equip;

	public Action Unequip;

	public bool Colorable;

	public bool HasSide { get; set; }

	public bool HasRainbow { get; set; }

	public string[]? Variants { get; set; }

	public Func<int>? GetVariant { get; set; }

	public Action<int>? SetVariant { get; set; }

	public SettingBase? Settings { get; set; }

	public bool IsHat => Slot == CosmeticSlot.Hat;

	public bool Exclusive
	{
		get
		{
			CosmeticSlot slot = Slot;
			if ((uint)slot <= 3u || (uint)(slot - 12) <= 1u)
			{
				return true;
			}
			return false;
		}
	}

	public void Toggle()
	{
		if (IsEquipped())
		{
			Unequip();
		}
		else
		{
			Equip();
		}
	}

	public void BuildColored(List<Struct316> t, double time, Vector3 cam)
	{
		int count = t.Count;
		Build(t, time, cam);
		Class578.smethod_2659(t, count, Id);
	}
}
