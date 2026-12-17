using System;
using System.Collections.Generic;
using System.Numerics;
using ns1;
using ns2;
using ns4;

namespace TorioClient.GUI.Cosmetics;

internal sealed class CosmeticDef
{
	public required string Id;

	public required string Name;

	public required string Category;

	public required CosmeticSlot Slot;

	public required Enum19 Framing;

	public required Action<List<Struct316>, double, Vector3> Build;

	public required Func<bool> IsEquipped;

	public required Action Equip;

	public required Action Unequip;

	public bool Colorable;

	public bool HasSide { get; init; }

	public bool HasRainbow { get; init; }

	public string[]? Variants { get; init; }

	public Func<int>? GetVariant { get; init; }

	public Action<int>? SetVariant { get; init; }

	public Class1029? Settings { get; init; }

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
