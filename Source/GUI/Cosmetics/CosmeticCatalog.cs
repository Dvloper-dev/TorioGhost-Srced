using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns12;
using ns14;
using ns2;
using ns4;

namespace TorioClient.GUI.Cosmetics;

internal static class CosmeticCatalog
{
	internal static Enum21 _odachiPick = Enum21.enum21_0;

	internal static readonly Dictionary<string, int> _variantPick = new Dictionary<string, int>();

	internal static ICosmeticsHost Host => CosmeticsService.Host;

	internal static Class7 Cfg => Host.Config;

	[Cosmetic(210)]
	internal static CosmeticDef CatTailItem()
	{
		return Toggle(StringDecryptor.Decode_1443(), StringDecryptor.Decode_2569(), CosmeticSlot.Tail, StringDecryptor.Decode_2033(), StringDecryptor.Decode_2570(), Class579.smethod_2670, Enum19.enum19_1);
	}

	[Cosmetic(180)]
	internal static CosmeticDef DragonWingsItem()
	{
		return WingsItem(Enum20.enum20_2, StringDecryptor.Decode_2571());
	}

	[Cosmetic(160)]
	internal static CosmeticDef FairyWingsItem()
	{
		return WingsItem(Enum20.enum20_0, StringDecryptor.Decode_2572());
	}

	[Cosmetic(190)]
	internal static CosmeticDef FlameSwordItem()
	{
		return Toggle(StringDecryptor.Decode_1441(), StringDecryptor.Decode_578(), CosmeticSlot.Sword, StringDecryptor.Decode_2033(), StringDecryptor.Decode_2573(), Class579.smethod_2668, Enum19.enum19_1);
	}

	[Cosmetic(200)]
	internal static CosmeticDef JetpackItem()
	{
		return Toggle(StringDecryptor.Decode_1444(), StringDecryptor.Decode_2574(), CosmeticSlot.Jetpack, StringDecryptor.Decode_2033(), StringDecryptor.Decode_2575(), Class579.smethod_2671, Enum19.enum19_1);
	}

	[Cosmetic(170)]
	internal static CosmeticDef MiniAngelWingsItem()
	{
		return WingsItem(Enum20.enum20_1, StringDecryptor.Decode_2576());
	}

	internal static Enum21 OdachiWorn()
	{
		return Class602.smethod_2792(Class615.smethod_2875().property_291);
	}

	internal static Enum21 OdachiShown()
	{
		Enum21 @enum = OdachiWorn();
		if (@enum == Enum21.enum21)
		{
			return _odachiPick;
		}
		return @enum;
	}

	internal static void SetOdachi(Enum21 look)
	{
		Class615.smethod_2875().method_2569(StringDecryptor.Decode_2577(), Class602.smethod_2793(look));
		Activate(StringDecryptor.Decode_1454());
	}

	[Cosmetic(195)]
	internal static CosmeticDef OdachiItem()
	{
		CosmeticDef cosmeticDef = new CosmeticDef();
		cosmeticDef.Id = StringDecryptor.Decode_1442();
		cosmeticDef.Name = StringDecryptor.Decode_2578();
		cosmeticDef.Category = StringDecryptor.Decode_2033();
		cosmeticDef.Slot = CosmeticSlot.Odachi;
		cosmeticDef.Framing = Enum19.enum19_1;
		cosmeticDef.Colorable = true;
		cosmeticDef.Variants = new string[2]
		{
			StringDecryptor.Decode_2579(),
			StringDecryptor.Decode_2580()
		};
		cosmeticDef.GetVariant = () => (OdachiShown() == Enum21.enum21_1) ? 1 : 0;
		cosmeticDef.SetVariant = delegate(int i)
		{
			bool num = OdachiWorn() != Enum21.enum21;
			_odachiPick = ((i != 1) ? Enum21.enum21_0 : Enum21.enum21_1);
			CosmeticsService.NotifyLooksChanged();
			if (num)
			{
				SetOdachi(_odachiPick);
			}
		};
		cosmeticDef.Build = delegate(List<Struct316> t, double time, Vector3 cam)
		{
			Class579.smethod_2669(OdachiShown())(t, time, cam);
		};
		cosmeticDef.IsEquipped = () => Host.IsModuleOn(StringDecryptor.Decode_1454()) && OdachiWorn() != Enum21.enum21;
		cosmeticDef.Equip = delegate
		{
			SetOdachi(OdachiShown());
		};
		cosmeticDef.Unequip = delegate
		{
			_odachiPick = OdachiShown();
			SetOdachi(Enum21.enum21);
		};
		return cosmeticDef;
	}

	[Cosmetic(156)]
	internal static CosmeticDef AuroraCapeItem()
	{
		return CapeDesignItem(Enum22.enum22_13, StringDecryptor.Decode_2581());
	}

	[Cosmetic(140)]
	internal static CosmeticDef BoopDuckCapeItem()
	{
		return CapeDesignItem(Enum22.enum22_4, StringDecryptor.Decode_2582());
	}

	[Cosmetic(151)]
	internal static CosmeticDef CamoCapeItem()
	{
		return CapeVariantsItem(StringDecryptor.Decode_2583(), StringDecryptor.Decode_2584(), new(Enum22, string)[3]
		{
			(Enum22.enum22_7, StringDecryptor.Decode_2585()),
			(Enum22.enum22_8, StringDecryptor.Decode_2586()),
			(Enum22.enum22_9, StringDecryptor.Decode_2587())
		});
	}

	[Cosmetic(130)]
	internal static CosmeticDef CitronCapeItem()
	{
		return CapeDesignItem(Enum22.enum22_3, StringDecryptor.Decode_2588());
	}

	[Cosmetic(157)]
	internal static CosmeticDef GalaxyCapeItem()
	{
		return CapeDesignItem(Enum22.enum22_14, StringDecryptor.Decode_2589());
	}

	[Cosmetic(100)]
	internal static CosmeticDef Gr3njaCapeItem()
	{
		return CapeVariantsItem(StringDecryptor.Decode_1518(), StringDecryptor.Decode_2590(), new(Enum22, string)[3]
		{
			(Enum22.enum22_0, StringDecryptor.Decode_2591()),
			(Enum22.enum22_1, StringDecryptor.Decode_2592()),
			(Enum22.enum22_2, StringDecryptor.Decode_2593())
		});
	}

	[Cosmetic(158)]
	internal static CosmeticDef KoiPondCapeItem()
	{
		return CapeDesignItem(Enum22.enum22_15, StringDecryptor.Decode_2594());
	}

	[Cosmetic(155)]
	internal static CosmeticDef MatrixCapeItem()
	{
		return CapeDesignItem(Enum22.enum22_12, StringDecryptor.Decode_2595());
	}

	[Cosmetic(160)]
	internal static CosmeticDef NeonCityCapeItem()
	{
		return CapeDesignItem(Enum22.enum22_16, StringDecryptor.Decode_2596());
	}

	[Cosmetic(90)]
	internal static CosmeticDef TorioCapeItem()
	{
		return CapeDesignItem(Enum22.enum22, StringDecryptor.Decode_2597());
	}

	[Cosmetic(154)]
	internal static CosmeticDef ToriSakuraCapeItem()
	{
		return CapeVariantsItem(StringDecryptor.Decode_2598(), StringDecryptor.Decode_2599(), new(Enum22, string)[2]
		{
			(Enum22.enum22_10, StringDecryptor.Decode_2600()),
			(Enum22.enum22_11, StringDecryptor.Decode_2601())
		});
	}

	[Cosmetic(150)]
	internal static CosmeticDef YesSirDaddyCapeItem()
	{
		return CapeDesignItem(Enum22.enum22_5, StringDecryptor.Decode_2602());
	}

	[Cosmetic(300)]
	internal static CosmeticDef CatFootprintsItem()
	{
		return Prints(Enum23.enum23_1, StringDecryptor.Decode_2603());
	}

	[Cosmetic(290)]
	internal static CosmeticDef DuckFootprintsItem()
	{
		return Prints(Enum23.enum23_0, StringDecryptor.Decode_2604());
	}

	[Cosmetic(320)]
	internal static CosmeticDef EmotePropsItem()
	{
		return Toggle(StringDecryptor.Decode_2605(), StringDecryptor.Decode_2606(), CosmeticSlot.EmoteProps, StringDecryptor.Decode_2607(), StringDecryptor.Decode_2608(), Class579.smethod_2683, Enum19.enum19, side: false, colorable: false);
	}

	[Cosmetic(310)]
	internal static CosmeticDef MagicCircleItem()
	{
		return Toggle(StringDecryptor.Decode_1451(), StringDecryptor.Decode_2609(), CosmeticSlot.MagicCircle, StringDecryptor.Decode_2607(), StringDecryptor.Decode_2610(), Class579.smethod_2678, Enum19.enum19_1);
	}

	internal static CosmeticDef ModuleEffect(string module, CosmeticSlot slot, string name, Action<List<Struct316>, double, Vector3> build, SettingBase settings)
	{
		return new CosmeticDef
		{
			Id = StringDecryptor.Decode_2611() + module,
			Name = name,
			Category = StringDecryptor.Decode_2607(),
			Slot = slot,
			Framing = Enum19.enum19_1,
			Build = build,
			Settings = settings,
			IsEquipped = () => Host.IsModuleOn(module),
			Equip = delegate
			{
				Host.SetModuleOn(module, on: true);
			},
			Unequip = delegate
			{
				Host.SetModuleOn(module, on: false);
			}
		};
	}

	[Cosmetic(320)]
	internal static CosmeticDef JumpCircleItem()
	{
		return ModuleEffect(StringDecryptor.Decode_1897(), CosmeticSlot.JumpCircle, StringDecryptor.Decode_2222(), Class579.smethod_2679, Class761.smethod_3627());
	}

	[Cosmetic(330)]
	internal static CosmeticDef PlayerTrailItem()
	{
		return ModuleEffect(StringDecryptor.Decode_2011(), CosmeticSlot.PlayerTrail, StringDecryptor.Decode_2220(), Class579.smethod_2681, Class811.smethod_3825());
	}

	[Cosmetic(340)]
	internal static CosmeticDef HitParticlesItem()
	{
		return ModuleEffect(StringDecryptor.Decode_1890(), CosmeticSlot.HitParticles, StringDecryptor.Decode_2224(), Class579.smethod_2682, Class748.smethod_3597());
	}

	[Cosmetic(50)]
	internal static CosmeticDef CatEarsItem()
	{
		return Hat(Enum27.enum27_3, StringDecryptor.Decode_2612());
	}

	[Cosmetic(10)]
	internal static CosmeticDef ChinaHatItem()
	{
		return Hat(Enum27.enum27, StringDecryptor.Decode_2613(), rainbow: true);
	}

	[Cosmetic(270)]
	internal static CosmeticDef FoxMaskItem()
	{
		return Face(Enum26.enum26_0, StringDecryptor.Decode_2614());
	}

	[Cosmetic(60)]
	internal static CosmeticDef Gr3njaHatItem()
	{
		return Hat(Enum27.enum27_4, StringDecryptor.Decode_2615());
	}

	[Cosmetic(40)]
	internal static CosmeticDef HaloItem()
	{
		return Hat(Enum27.enum27_2, StringDecryptor.Decode_2616());
	}

	[Cosmetic(30)]
	internal static CosmeticDef PoopItem()
	{
		return Hat(Enum27.enum27_1, StringDecryptor.Decode_2617());
	}

	[Cosmetic(20)]
	internal static CosmeticDef RubberDuckItem()
	{
		return Hat(Enum27.enum27_0, StringDecryptor.Decode_2618());
	}

	[Cosmetic(70)]
	internal static CosmeticDef TorioBandanaItem()
	{
		return Hat(Enum27.enum27_5, StringDecryptor.Decode_2619());
	}

	[Cosmetic(80)]
	internal static CosmeticDef TurkeyHatItem()
	{
		return Hat(Enum27.enum27_6, StringDecryptor.Decode_2620());
	}

	[Cosmetic(85)]
	internal static CosmeticDef UshankaHatItem()
	{
		return Hat(Enum27.enum27_7, StringDecryptor.Decode_2621());
	}

	[Cosmetic(280)]
	internal static CosmeticDef VrGogglesItem()
	{
		return Face(Enum26.enum26_1, StringDecryptor.Decode_2622());
	}

	[Cosmetic(220)]
	internal static CosmeticDef Gr3njaBuddyItem()
	{
		return Toggle(StringDecryptor.Decode_1409(), StringDecryptor.Decode_2623(), CosmeticSlot.Buddy, StringDecryptor.Decode_2624(), StringDecryptor.Decode_2625(), Class579.smethod_2684, Enum19.enum19_0, side: true, colorable: false);
	}

	[Cosmetic(240)]
	internal static CosmeticDef Gr3njaCatItem()
	{
		return Toggle(StringDecryptor.Decode_1407(), StringDecryptor.Decode_2626(), CosmeticSlot.GroundCat, StringDecryptor.Decode_2624(), StringDecryptor.Decode_2627(), Class579.smethod_2674, Enum19.enum19_1, side: false, colorable: false);
	}

	[Cosmetic(250)]
	internal static CosmeticDef PitBullItem()
	{
		return Toggle(StringDecryptor.Decode_1408(), StringDecryptor.Decode_2628(), CosmeticSlot.Dog, StringDecryptor.Decode_2624(), StringDecryptor.Decode_2629(), Class579.smethod_2675, Enum19.enum19_0, side: true, colorable: false);
	}

	[Cosmetic(260)]
	internal static CosmeticDef SlimeItem()
	{
		return Cube(Enum28.enum28_0, StringDecryptor.Decode_2630(), side: true);
	}

	[Cosmetic(230)]
	internal static CosmeticDef TorioPetItem()
	{
		return Toggle(StringDecryptor.Decode_1406(), StringDecryptor.Decode_2631(), CosmeticSlot.TorioPet, StringDecryptor.Decode_2624(), StringDecryptor.Decode_2632(), Class579.smethod_2673, Enum19.enum19_0, side: true);
	}

	public static List<CosmeticDef> Build()
	{
		List<CosmeticDef> list = (from m in typeof(CosmeticCatalog).GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			select (Method: m, Attr: m.GetCustomAttribute<CosmeticAttribute>()) into x
			where x.Attr != null
			orderby x.Attr.Order
			select (CosmeticDef)x.Method.Invoke(null, null)).ToList();
		foreach (IGrouping<string, CosmeticDef> item in from i in list
			group i by i.Id into g
			where g.Count() > 1
			select g)
		{
			_ = item;
		}
		return list;
	}

	internal static void Activate(string module)
	{
		CosmeticsService.Activate(module);
	}

	internal static Enum27 CurrentHat()
	{
		return Class637.smethod_3008(Class639.smethod_3032().property_303);
	}

	internal static Enum22 CurrentDesign()
	{
		return Class608.smethod_2851(Class615.smethod_2875().property_288);
	}

	internal static CosmeticDef Hat(Enum27 type, string name, bool rainbow = false)
	{
		CosmeticDef cosmeticDef = new CosmeticDef();
		cosmeticDef.Id = StringDecryptor.Decode_1507() + Class637.smethod_3009(type);
		cosmeticDef.Name = name;
		cosmeticDef.Category = StringDecryptor.Decode_2633();
		cosmeticDef.Slot = CosmeticSlot.Hat;
		cosmeticDef.Framing = Enum19.enum19;
		CosmeticDef cosmeticDef2 = cosmeticDef;
		Enum27 @enum = type;
		bool flag = (((uint)(@enum - 1) <= 1u || (uint)(@enum - 5) <= 2u) ? true : false);
		cosmeticDef2.Colorable = !flag;
		cosmeticDef.HasRainbow = rainbow;
		cosmeticDef.Build = delegate(List<Struct316> t, double time, Vector3 cam)
		{
			Class579.smethod_2665(type, CosmeticsService.HatY(), CosmeticsService.HatScale())(t, time, cam);
		};
		cosmeticDef.IsEquipped = () => Host.IsModuleOn(StringDecryptor.Decode_1456()) && (CurrentHat() == type || (type == Enum27.enum27 && ChinaWorn()));
		cosmeticDef.Equip = delegate
		{
			if (type == Enum27.enum27_5 && Class615.smethod_2875().property_299 != StringDecryptor.Decode_55())
			{
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_2637(), StringDecryptor.Decode_55());
				Host.ModuleSettingsChanged(StringDecryptor.Decode_1454());
			}
			Class639 @class = Class639.smethod_3032();
			bool flag2 = Host.IsModuleOn(StringDecryptor.Decode_1456());
			if (type == Enum27.enum27 && flag2 && Class637.smethod_3001(CurrentHat()))
			{
				@class.method_2569(StringDecryptor.Decode_3793(), true);
			}
			else
			{
				bool flag3 = Class637.smethod_3001(type) && flag2 && (CurrentHat() == Enum27.enum27 || ChinaWorn());
				@class.method_2569(StringDecryptor.Decode_3794(), Class637.smethod_3009(type));
				@class.method_2569(StringDecryptor.Decode_3793(), flag3);
			}
			Activate(StringDecryptor.Decode_1456());
		};
		cosmeticDef.Unequip = delegate
		{
			Class639 @class = Class639.smethod_3032();
			if (type == Enum27.enum27 && CurrentHat() != Enum27.enum27)
			{
				@class.method_2569(StringDecryptor.Decode_3793(), false);
				Activate(StringDecryptor.Decode_1456());
			}
			else if (type != Enum27.enum27 && ChinaWorn())
			{
				@class.method_2569(StringDecryptor.Decode_3794(), Class637.smethod_3009(Enum27.enum27));
				@class.method_2569(StringDecryptor.Decode_3793(), false);
				Activate(StringDecryptor.Decode_1456());
			}
			else
			{
				Host.SetModuleOn(StringDecryptor.Decode_1456(), on: false);
			}
		};
		return cosmeticDef;
	}

	internal static bool ChinaWorn()
	{
		if (Class639.smethod_3032().property_309)
		{
			return Class637.smethod_3001(CurrentHat());
		}
		return false;
	}

	internal static CosmeticDef CapeDesignItem(Enum22 design, string name)
	{
		return new CosmeticDef
		{
			Id = StringDecryptor.Decode_2634() + Class608.smethod_2852(design),
			Name = name,
			Category = StringDecryptor.Decode_2635(),
			Slot = CosmeticSlot.Cape,
			Framing = Enum19.enum19_1,
			Build = Class579.smethod_2666(design),
			IsEquipped = () => Host.IsModuleOn(StringDecryptor.Decode_1454()) && Class615.smethod_2875().property_287 && CurrentDesign() == design,
			Equip = delegate
			{
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_3795(), Class608.smethod_2852(design));
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_3790(), true);
				Activate(StringDecryptor.Decode_1454());
			},
			Unequip = delegate
			{
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_3790(), false);
				Activate(StringDecryptor.Decode_1454());
			}
		};
	}

	internal static CosmeticDef CapeVariantsItem(string id, string name, (Enum22 Design, string Label)[] designs)
	{
		return new CosmeticDef
		{
			Id = StringDecryptor.Decode_2634() + id,
			Name = name,
			Category = StringDecryptor.Decode_2635(),
			Slot = CosmeticSlot.Cape,
			Framing = Enum19.enum19_1,
			Variants = Array.ConvertAll(designs, ((Enum22 Design, string Label) d) => d.Label),
			GetVariant = Pick,
			SetVariant = delegate(int i)
			{
				_variantPick[id] = i;
				CosmeticsService.NotifyLooksChanged();
				if (Host.IsModuleOn(StringDecryptor.Decode_1454()) && Class615.smethod_2875().property_287 && Array.Exists(designs, ((Enum22 Design, string Label) d) => d.Design == CurrentDesign()))
				{
					Class615.smethod_2875().method_2569(StringDecryptor.Decode_3795(), Class608.smethod_2852(designs[i].Design));
					Activate(StringDecryptor.Decode_1454());
				}
			},
			Build = delegate(List<Struct316> t, double time, Vector3 cam)
			{
				Class579.smethod_2666(designs[Pick()].Design)(t, time, cam);
			},
			IsEquipped = () => Host.IsModuleOn(StringDecryptor.Decode_1454()) && Class615.smethod_2875().property_287 && Array.Exists(designs, ((Enum22 Design, string Label) d) => d.Design == CurrentDesign()),
			Equip = delegate
			{
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_3795(), Class608.smethod_2852(designs[Pick()].Design));
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_3790(), true);
				Activate(StringDecryptor.Decode_1454());
			},
			Unequip = delegate
			{
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_3790(), false);
				Activate(StringDecryptor.Decode_1454());
			}
		};
		int Pick()
		{
			int num = Array.FindIndex(designs, ((Enum22 Design, string Label) d) => d.Design == CurrentDesign());
			if (num >= 0)
			{
				return num;
			}
			if (!_variantPick.TryGetValue(id, out var value))
			{
				return 0;
			}
			return value;
		}
	}

	internal static CosmeticDef WingsItem(Enum20 type, string name)
	{
		return new CosmeticDef
		{
			Id = StringDecryptor.Decode_2636() + Class608.smethod_2828(type),
			Name = name,
			Category = StringDecryptor.Decode_2033(),
			Slot = CosmeticSlot.Wings,
			Framing = Enum19.enum19_1,
			Colorable = (type != Enum20.enum20_1),
			Build = Class579.smethod_2667(type),
			IsEquipped = () => Host.IsModuleOn(StringDecryptor.Decode_1454()) && Class608.smethod_2827(Class615.smethod_2875().property_289) == type,
			Equip = delegate
			{
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_3791(), Class608.smethod_2828(type));
				Activate(StringDecryptor.Decode_1454());
			},
			Unequip = delegate
			{
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_3791(), StringDecryptor.Decode_55());
				Activate(StringDecryptor.Decode_1454());
			}
		};
	}

	internal static CosmeticDef Toggle(string id, string key, CosmeticSlot slot, string category, string name, Action<List<Struct316>, double, Vector3> build, Enum19 framing, bool side = false, bool colorable = true)
	{
		return new CosmeticDef
		{
			Id = id,
			Name = name,
			Category = category,
			Slot = slot,
			Framing = framing,
			Colorable = colorable,
			Build = build,
			HasSide = side,
			IsEquipped = () => Host.IsModuleOn(StringDecryptor.Decode_1454()) && Class615.smethod_2875().method_1610(key),
			Equip = delegate
			{
				Class615.smethod_2875().method_2569(key, true);
				Activate(StringDecryptor.Decode_1454());
			},
			Unequip = delegate
			{
				Class615.smethod_2875().method_2569(key, false);
				Activate(StringDecryptor.Decode_1454());
			}
		};
	}

	internal static CosmeticDef Cube(Enum28 type, string name, bool side = false)
	{
		return new CosmeticDef
		{
			Id = StringDecryptor.Decode_1445() + Class657.smethod_3112(type),
			Name = name,
			Category = StringDecryptor.Decode_2624(),
			Slot = CosmeticSlot.Cube,
			Framing = Enum19.enum19_0,
			Colorable = true,
			Build = Class579.smethod_2672(type),
			HasSide = side,
			IsEquipped = () => Host.IsModuleOn(StringDecryptor.Decode_1454()) && Class657.smethod_3111(Class615.smethod_2875().property_295) == type,
			Equip = delegate
			{
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_3792(), Class657.smethod_3112(type));
				Activate(StringDecryptor.Decode_1454());
			},
			Unequip = delegate
			{
				Class615.smethod_2875().method_2569(StringDecryptor.Decode_3792(), StringDecryptor.Decode_55());
				Activate(StringDecryptor.Decode_1454());
			}
		};
	}

	internal static CosmeticDef Choice(string id, string key, string value, CosmeticSlot slot, string category, string name, Action<List<Struct316>, double, Vector3> build, Enum19 framing, Action? beforeEquip = null)
	{
		return new CosmeticDef
		{
			Id = id,
			Name = name,
			Category = category,
			Slot = slot,
			Framing = framing,
			Colorable = true,
			Build = build,
			IsEquipped = () => Host.IsModuleOn(StringDecryptor.Decode_1454()) && Class615.smethod_2875().method_1611(key) == value,
			Equip = delegate
			{
				beforeEquip?.Invoke();
				Class615.smethod_2875().method_2569(key, value);
				Activate(StringDecryptor.Decode_1454());
			},
			Unequip = delegate
			{
				Class615.smethod_2875().method_2569(key, StringDecryptor.Decode_55());
				Activate(StringDecryptor.Decode_1454());
			}
		};
	}

	internal static void TakeOffBandana()
	{
		if (Host.IsModuleOn(StringDecryptor.Decode_1456()) && CurrentHat() == Enum27.enum27_5)
		{
			Host.SetModuleOn(StringDecryptor.Decode_1456(), on: false);
		}
	}

	internal static CosmeticDef Face(Enum26 type, string name)
	{
		return Choice(StringDecryptor.Decode_1449() + Class640.smethod_3034(type), StringDecryptor.Decode_2637(), Class640.smethod_3034(type), CosmeticSlot.Face, StringDecryptor.Decode_2633(), name, Class579.smethod_2676(type), Enum19.enum19, TakeOffBandana);
	}

	internal static CosmeticDef Prints(Enum23 type, string name)
	{
		return Choice(StringDecryptor.Decode_1450() + Class608.smethod_2830(type), StringDecryptor.Decode_2638(), Class608.smethod_2830(type), CosmeticSlot.Footprints, StringDecryptor.Decode_2607(), name, Class579.smethod_2677(type), Enum19.enum19_1);
	}
}
