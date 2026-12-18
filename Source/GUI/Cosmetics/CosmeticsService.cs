using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns1;
using ns12;
using ns2;

namespace TorioClient.GUI.Cosmetics;

internal static class CosmeticsService
{
	public static ICosmeticsHost? Host;

	public const string FavoritesCategory = "★ Favorites";

	public static readonly string[] Categories = new string[7]
	{
		StringDecryptor.Decode_2643(),
		StringDecryptor.Decode_2644(),
		StringDecryptor.Decode_2633(),
		StringDecryptor.Decode_2635(),
		StringDecryptor.Decode_2033(),
		StringDecryptor.Decode_2624(),
		StringDecryptor.Decode_2607()
	};

	internal static List<CosmeticDef>? _items;

	internal static List<CosmeticDef> _equipped = new List<CosmeticDef>();

	internal static float _hatY = 1.7f;

	internal static float _hatScale = 1f;

	internal static long _cacheMs = -1L;

	internal static HashSet<string>? _favorites;

	public static IReadOnlyList<CosmeticDef> Items => _items ?? (_items = CosmeticCatalog.Build());

	internal static Class7 Cfg => Host.Config;

	internal static HashSet<string> Favorites => _favorites ?? (_favorites = new HashSet<string>(Cfg.method_42(StringDecryptor.Decode_1633(), StringDecryptor.Decode_2639(), new List<string>()) ?? new List<string>()));

	public static bool ShowOnStream
	{
		get
		{
			if (Host != null)
			{
				return CosmeticsSettings.Instance.ShowOnStream;
			}
			return false;
		}
	}

	public static event Action? Changed;

	public static event Action? LooksChanged;

	internal static void Notify()
	{
		Invalidate();
		CosmeticsService.Changed?.Invoke();
	}

	internal static float HatY()
	{
		RefreshCache();
		return _hatY;
	}

	internal static float HatScale()
	{
		RefreshCache();
		return _hatScale;
	}

	internal static void Activate(string module)
	{
		if (Host != null)
		{
			Host.ModuleSettingsChanged(module);
			if (!Host.IsModuleOn(module))
			{
				Host.SetModuleOn(module, on: true);
			}
			Notify();
		}
	}

	public static void Toggle(CosmeticDef item)
	{
		item.Toggle();
		Notify();
	}

	public static void Invalidate()
	{
		_cacheMs = -1L;
	}

	internal static void RefreshCache()
	{
		long tickCount = Environment.TickCount64;
		if (_cacheMs >= 0 && tickCount - _cacheMs < 300)
		{
			return;
		}
		_cacheMs = tickCount;
		if (Host != null)
		{
			_hatY = (float)Class639.smethod_3032().property_307;
			_hatScale = (float)(Class639.smethod_3032().property_304 / 0.65);
			_equipped = Items.Where((CosmeticDef i) => i.IsEquipped()).ToList();
		}
	}

	public static IReadOnlyList<CosmeticDef> Equipped()
	{
		RefreshCache();
		return _equipped;
	}

	public static bool IsFavorite(CosmeticDef item)
	{
		if (Host != null)
		{
			return Favorites.Contains(item.Id);
		}
		return false;
	}

	public static void ToggleFavorite(CosmeticDef item)
	{
		if (Host != null)
		{
			if (!Favorites.Remove(item.Id))
			{
				Favorites.Add(item.Id);
			}
			Cfg.method_46(StringDecryptor.Decode_1633(), StringDecryptor.Decode_2639(), Favorites.ToList());
		}
	}

	public static void SetShowOnStream(bool on)
	{
		if (Host != null)
		{
			CosmeticsSettings.Instance.method_2569(StringDecryptor.Decode_2640(), on);
		}
		HashHelper.smethod_2380(on);
	}

	public static void LoadProfileData()
	{
		if (Host == null)
		{
			return;
		}
		_favorites = null;
		Class578.smethod_2658();
		Dictionary<string, double> dictionary = Cfg.method_42(StringDecryptor.Decode_1633(), StringDecryptor.Decode_2641(), new Dictionary<string, double>());
		Dictionary<string, CosmeticDef> dictionary2 = (from i in Items
			group i by i.Id).ToDictionary((IGrouping<string, CosmeticDef> g) => g.Key, (IGrouping<string, CosmeticDef> g) => g.First());
		string key;
		foreach (KeyValuePair<string, double> item in dictionary)
		{
			item.Deconstruct(out key, out var value);
			string text = key;
			double num = value;
			if (dictionary2.TryGetValue(text, out var value2) && value2.Colorable)
			{
				Class578.smethod_2656(text, (float)num);
			}
		}
		Class588.smethod_2692();
		foreach (KeyValuePair<string, bool> item2 in Cfg.method_42(StringDecryptor.Decode_1633(), StringDecryptor.Decode_2642(), new Dictionary<string, bool>()))
		{
			item2.Deconstruct(out key, out var value3);
			string text2 = key;
			bool flag = value3;
			if (dictionary2.TryGetValue(text2, out var value4) && value4.HasSide)
			{
				Class588.smethod_2690(text2, flag);
			}
		}
	}

	public static void NotifyLooksChanged()
	{
		CosmeticsService.LooksChanged?.Invoke();
	}

	public static void SetSide(CosmeticDef item, bool left)
	{
		Class588.smethod_2690(item.Id, left);
		if (Host != null)
		{
			Cfg.method_46(StringDecryptor.Decode_1633(), StringDecryptor.Decode_2642(), Class588.smethod_2691().ToDictionary<KeyValuePair<string, bool>, string, bool>((KeyValuePair<string, bool> kv) => kv.Key, (KeyValuePair<string, bool> kv) => kv.Value));
		}
		CosmeticsService.LooksChanged?.Invoke();
	}

	public static void SetHue(CosmeticDef item, float degrees)
	{
		Class578.smethod_2656(item.Id, degrees);
		if (Host != null)
		{
			Cfg.method_46(StringDecryptor.Decode_1633(), StringDecryptor.Decode_2641(), Class578.smethod_2657().ToDictionary<KeyValuePair<string, float>, string, double>((KeyValuePair<string, float> kv) => kv.Key, (KeyValuePair<string, float> kv) => kv.Value));
		}
		CosmeticsService.LooksChanged?.Invoke();
	}

	public static bool IsRainbow(CosmeticDef item)
	{
		if (Host != null && item.HasRainbow)
		{
			return Class639.smethod_3032().property_308;
		}
		return false;
	}

	public static void SetRainbow(CosmeticDef item, bool on)
	{
		if (Host != null && item.HasRainbow)
		{
			Class639.smethod_3032().method_2569(StringDecryptor.Decode_231(), on);
			Host.ModuleSettingsChanged(StringDecryptor.Decode_1456());
			CosmeticsService.LooksChanged?.Invoke();
		}
	}
}
