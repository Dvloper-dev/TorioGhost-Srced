using System;
using System.Collections.Generic;
using System.Linq;
using _003CPrivateImplementationDetails_003E_007B175D55FC_002D8B95_002D4E87_002D9880_002D7E360B97F747_007D;
using ns0;
using ns1;
using ns10;
using ns11;
using ns13;
using ns14;
using ns15;
using ns16;
using ns17;
using ns19;
using ns2;
using ns20;
using ns3;
using ns4;
using ns6;
using ns7;
using ns8;
using ns9;

namespace TorioClient.GUI;

internal static class ModuleCatalog
{
	public static readonly ModuleInfo[] All = new ModuleInfo[103]
	{
		new ModuleInfo(StringDecryptor.Decode_117(), StringDecryptor.Decode_1328())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2169(),
			Aliases = new string[1] { StringDecryptor.Decode_116() },
			Key = ModuleKey.Own,
			Startup = ModuleStartup.Off,
			SelfToggling = true,
			OwnSound = true,
			Apply = delegate
			{
				Class739.smethod_3557();
			},
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_2029(), StringDecryptor.Decode_2025())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2170(),
			Key = ModuleKey.Own,
			HoldKey = () => true,
			SelfToggling = true,
			OwnSound = true,
			Apply = delegate
			{
				Class835.smethod_3924();
			},
			Settings = () => Class839.smethod_3925()
		},
		new ModuleInfo(StringDecryptor.Decode_1348(), StringDecryptor.Decode_1347())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2171(),
			Key = ModuleKey.Own,
			HoldKey = () => true,
			Mouse = true,
			SelfToggling = true,
			OwnSound = true,
			Apply = delegate
			{
				Class560.smethod_2518();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_1883(), StringDecryptor.Decode_1882())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2172(),
			Key = ModuleKey.Own,
			HoldKey = () => true,
			KeyLabel = StringDecryptor.Decode_2173(),
			Mouse = true,
			SelfToggling = true,
			Apply = delegate
			{
				Class733.smethod_3548();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_1405(), StringDecryptor.Decode_2174())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2175(),
			Apply = delegate
			{
				Class577.smethod_2654();
			},
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_145(), StringDecryptor.Decode_1289())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2176(),
			Apply = delegate
			{
				Class720.smethod_3503();
			},
			Settings = () => Class722.smethod_3504()
		},
		new ModuleInfo(StringDecryptor.Decode_314(), StringDecryptor.Decode_1290())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2177(),
			Apply = delegate
			{
				Class799.smethod_3786();
			},
			Settings = () => Class800.smethod_3787()
		},
		new ModuleInfo(StringDecryptor.Decode_2178(), StringDecryptor.Decode_2179())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2180(),
			Description = StringDecryptor.Decode_2181(),
			Aliases = new string[1] { StringDecryptor.Decode_2182() },
			Apply = delegate
			{
				ThirdPersonNametag.smethod_3869();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_1968(), StringDecryptor.Decode_1304())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2183(),
			Description = StringDecryptor.Decode_2184(),
			Aliases = new string[2]
			{
				StringDecryptor.Decode_2185(),
				StringDecryptor.Decode_2186()
			},
			Apply = delegate
			{
				Class786.smethod_3724();
			},
			Settings = () => Class791.smethod_3743()
		},
		new ModuleInfo(StringDecryptor.Decode_1889(), StringDecryptor.Decode_1303())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2187(),
			Description = StringDecryptor.Decode_2188(),
			Apply = delegate
			{
				Class742.smethod_3572();
			},
			Settings = () => Class745.smethod_3573()
		},
		new ModuleInfo(StringDecryptor.Decode_1965(), StringDecryptor.Decode_1962())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2189(),
			Description = StringDecryptor.Decode_2190(),
			Apply = delegate
			{
				Class783.smethod_3717();
			},
			Settings = () => Class784.smethod_3718(),
			StartupApply = delegate
			{
				Class783.smethod_3717(false);
			}
		},
		new ModuleInfo(StringDecryptor.Decode_102(), StringDecryptor.Decode_2191())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2192(),
			Aliases = new string[3]
			{
				StringDecryptor.Decode_2193(),
				StringDecryptor.Decode_101(),
				StringDecryptor.Decode_2194()
			},
			Apply = delegate
			{
				Class565.smethod_2620();
			},
			Settings = () => Class570.smethod_2622()
		},
		new ModuleInfo(StringDecryptor.Decode_147(), StringDecryptor.Decode_2195())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2196(),
			Aliases = new string[1] { StringDecryptor.Decode_2197() },
			Apply = delegate
			{
				Class564.smethod_2541();
			},
			Settings = () => Class571.smethod_2623()
		},
		new ModuleInfo(StringDecryptor.Decode_1892(), StringDecryptor.Decode_2198())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2199(),
			Aliases = new string[1] { StringDecryptor.Decode_2200() },
			Apply = delegate
			{
				Class750.smethod_3606();
			},
			Settings = () => Class751.smethod_3607()
		},
		new ModuleInfo(StringDecryptor.Decode_2021(), StringDecryptor.Decode_1293())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2201(),
			Apply = delegate
			{
				Class831.smethod_3901();
			},
			Settings = () => Class833.smethod_3903()
		},
		new ModuleInfo(StringDecryptor.Decode_179(), StringDecryptor.Decode_2016())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2202(),
			Apply = delegate
			{
				Class820.smethod_3864();
			},
			Settings = () => Class824.smethod_3865()
		},
		new ModuleInfo(StringDecryptor.Decode_2015(), StringDecryptor.Decode_1298())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2203(),
			Description = StringDecryptor.Decode_2204(),
			Apply = delegate
			{
				Class817.smethod_3842();
			},
			Settings = () => Class818.smethod_3849()
		},
		new ModuleInfo(StringDecryptor.Decode_2007(), StringDecryptor.Decode_2008())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2205(),
			Key = ModuleKey.Own,
			HoldKey = () => true,
			KeyName = StringDecryptor.Decode_2010(),
			KeyLabel = StringDecryptor.Decode_2206(),
			Apply = delegate
			{
				Class805.smethod_3804();
			},
			Settings = () => Class808.smethod_3805()
		},
		new ModuleInfo(StringDecryptor.Decode_1317(), StringDecryptor.Decode_1318())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2207(),
			Apply = delegate
			{
				Class546.smethod_2442();
			},
			Settings = () => Class548.smethod_2443()
		},
		new ModuleInfo(StringDecryptor.Decode_2012(), StringDecryptor.Decode_1310())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2013(),
			Description = StringDecryptor.Decode_2208(),
			Aliases = new string[1] { StringDecryptor.Decode_2209() },
			Apply = delegate
			{
				Class813.smethod_3833();
			},
			Settings = () => Class815.smethod_3834()
		},
		new ModuleInfo(StringDecryptor.Decode_177(), StringDecryptor.Decode_1311())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2210(),
			Apply = delegate
			{
				Class768.smethod_3662();
			},
			Settings = () => Class772.smethod_3663()
		},
		new ModuleInfo(StringDecryptor.Decode_175(), StringDecryptor.Decode_1986())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2211(),
			Description = StringDecryptor.Decode_2212(),
			Key = ModuleKey.Own,
			KeyName = StringDecryptor.Decode_1988(),
			KeyLabel = StringDecryptor.Decode_2213(),
			Mouse = true,
			Apply = delegate
			{
				Class793.smethod_3766();
			},
			Settings = () => Class797.smethod_3767()
		},
		new ModuleInfo(StringDecryptor.Decode_1898(), StringDecryptor.Decode_1312())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_1899(),
			Description = StringDecryptor.Decode_2214(),
			Apply = delegate
			{
				Class763.smethod_3633();
			},
			Settings = () => Class766.smethod_3637()
		},
		new ModuleInfo(StringDecryptor.Decode_1880(), StringDecryptor.Decode_1878())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2215(),
			KeyNotInMenu = true,
			Apply = delegate
			{
				Class726.smethod_3534();
			},
			Settings = () => Class731.smethod_3535()
		},
		new ModuleInfo(StringDecryptor.Decode_1926(), StringDecryptor.Decode_1305())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2216(),
			Description = StringDecryptor.Decode_2217(),
			Apply = delegate
			{
				Class774.smethod_3680();
			},
			Settings = () => Class775.smethod_3681()
		},
		new ModuleInfo(StringDecryptor.Decode_157(), StringDecryptor.Decode_1287())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2218(),
			Apply = delegate
			{
				Class828.smethod_3881();
			},
			Settings = () => Class829.smethod_3884()
		},
		new ModuleInfo(StringDecryptor.Decode_318(), StringDecryptor.Decode_1306())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2219(),
			Apply = delegate
			{
				Class777.smethod_3687();
			},
			Settings = () => Class781.smethod_3707()
		},
		new ModuleInfo(StringDecryptor.Decode_2011(), StringDecryptor.Decode_1299())
		{
			Category = ModuleCategory.Cosmetic,
			Key = ModuleKey.None,
			Header = StringDecryptor.Decode_2220(),
			Description = StringDecryptor.Decode_2221(),
			Apply = delegate
			{
				Class810.smethod_3822();
			},
			Settings = () => Class811.smethod_3825()
		},
		new ModuleInfo(StringDecryptor.Decode_1897(), StringDecryptor.Decode_1297())
		{
			Category = ModuleCategory.Cosmetic,
			Key = ModuleKey.None,
			Header = StringDecryptor.Decode_2222(),
			Description = StringDecryptor.Decode_2223(),
			Apply = delegate
			{
				Class758.smethod_3626();
			},
			Settings = () => Class761.smethod_3627()
		},
		new ModuleInfo(StringDecryptor.Decode_1890(), StringDecryptor.Decode_1296())
		{
			Category = ModuleCategory.Cosmetic,
			Key = ModuleKey.None,
			Header = StringDecryptor.Decode_2224(),
			Description = StringDecryptor.Decode_2225(),
			Apply = delegate
			{
				Class747.smethod_3594();
			},
			Settings = () => Class748.smethod_3597()
		},
		new ModuleInfo(StringDecryptor.Decode_1286(), StringDecryptor.Decode_2226())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2227(),
			Apply = delegate
			{
				Class525.smethod_2362();
			},
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_518(), StringDecryptor.Decode_2228())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2229(),
			Apply = delegate
			{
				Class203.smethod_1252();
			},
			Settings = () => Class205.smethod_1253(),
			ApplyInBackground = true,
			OnSetting = delegate
			{
			}
		},
		new ModuleInfo(StringDecryptor.Decode_1895(), StringDecryptor.Decode_1894())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2230(),
			Description = StringDecryptor.Decode_2231(),
			Aliases = new string[1] { StringDecryptor.Decode_2232() },
			Apply = delegate
			{
				Class753.smethod_3610();
			},
			Settings = () => Class756.smethod_3615(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_1316(), StringDecryptor.Decode_2233())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2234(),
			Description = StringDecryptor.Decode_2235(),
			Apply = delegate
			{
				Class544.smethod_2431();
			},
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_2006(), StringDecryptor.Decode_2236())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2237(),
			Apply = delegate
			{
				Class803.smethod_3793();
			},
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_1706(), StringDecryptor.Decode_1313())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2238(),
			Key = ModuleKey.Own,
			HoldKey = () => true,
			KeyLabel = StringDecryptor.Decode_2239(),
			ShownKey = () => Class703.smethod_3389(),
			Apply = delegate
			{
				Class703.smethod_3406();
			},
			Settings = () => Class709.smethod_3408(),
			ApplyInBackground = true,
			OnSetting = delegate
			{
			}
		},
		new ModuleInfo(StringDecryptor.Decode_104(), StringDecryptor.Decode_1331())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2240(),
			Apply = delegate
			{
				Class541.smethod_2425();
			},
			Settings = () => Class542.smethod_2427(),
			OnSetting = delegate(MainWindow _, string key)
			{
				Class541.smethod_2426(key);
			}
		},
		new ModuleInfo(StringDecryptor.Decode_111(), StringDecryptor.Decode_2241())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2242(),
			Description = StringDecryptor.Decode_2243(),
			Aliases = new string[1] { StringDecryptor.Decode_110() },
			Apply = delegate
			{
				Class699.smethod_3384();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_158(), StringDecryptor.Decode_2244())
		{
			Category = ModuleCategory.Visual,
			Description = StringDecryptor.Decode_2245(),
			Aliases = new string[1] { StringDecryptor.Decode_2246() },
			Apply = delegate
			{
				NotificationManager.NotificationsEnabled = NotificationState.smethod_4609(StringDecryptor.Decode_158());
			},
			Settings = () => NotificationSettings.Instance,
			OnSetting = delegate
			{
			}
		},
		new ModuleInfo(StringDecryptor.Decode_1704(), StringDecryptor.Decode_1703())
		{
			Category = ModuleCategory.Visual,
			Header = StringDecryptor.Decode_2247(),
			Description = StringDecryptor.Decode_2248(),
			Aliases = new string[1] { StringDecryptor.Decode_1332() },
			Apply = delegate
			{
				Class694.smethod_3348();
			},
			Settings = () => Class697.smethod_3350()
		},
		new ModuleInfo(StringDecryptor.Decode_112(), StringDecryptor.Decode_1334())
		{
			Category = ModuleCategory.Visual,
			StateKey = StringDecryptor.Decode_113(),
			Aliases = new string[1] { StringDecryptor.Decode_113() },
			Card = (MainWindow w) => w.moduleCard,
			KeyBox = (MainWindow w) => w.textBox_2,
			Apply = delegate
			{
				Class549.smethod_2500();
			},
			Settings = () => Class558.smethod_2502(),
			SettingsHost = (MainWindow w) => w.stackPanel_1
		},
		new ModuleInfo(StringDecryptor.Decode_232(), StringDecryptor.Decode_1249())
		{
			Category = ModuleCategory.Combat,
			Description = StringDecryptor.Decode_2249(),
			Apply = delegate
			{
				Class487.smethod_2253();
			},
			Settings = () => Class489.smethod_2254()
		},
		new ModuleInfo(StringDecryptor.Decode_1241(), StringDecryptor.Decode_2250())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2251(),
			Description = StringDecryptor.Decode_2252(),
			Aliases = new string[1] { StringDecryptor.Decode_2253() },
			Apply = delegate
			{
				Class473.smethod_2210();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_94(), StringDecryptor.Decode_1189())
		{
			Category = ModuleCategory.Combat,
			Card = (MainWindow w) => w.moduleCard_1,
			Key = ModuleKey.None,
			Apply = delegate
			{
				Class419.smethod_2028();
			},
			Settings = () => Class424.smethod_2030(),
			OnSetting = delegate(MainWindow _, string key)
			{
				Class419.smethod_2028();
				if (key.StartsWith(StringDecryptor.Decode_3769()) || key == StringDecryptor.Decode_514())
				{
					Class520.smethod_2358();
				}
			}
		},
		new ModuleInfo(StringDecryptor.Decode_266(), StringDecryptor.Decode_2254())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2255(),
			Description = StringDecryptor.Decode_2256(),
			Apply = delegate
			{
				Class469.smethod_2204();
			},
			Settings = () => Class471.smethod_2205()
		},
		new ModuleInfo(StringDecryptor.Decode_1243(), StringDecryptor.Decode_1242())
		{
			Category = ModuleCategory.Combat,
			Description = StringDecryptor.Decode_2257(),
			Apply = delegate
			{
				Class475.smethod_2216();
			},
			Settings = () => Class476.smethod_2217(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_217(), StringDecryptor.Decode_1280())
		{
			Category = ModuleCategory.Combat,
			Description = StringDecryptor.Decode_2258(),
			Apply = delegate
			{
				Class520.smethod_2358();
			},
			Settings = () => Class523.smethod_2359()
		},
		new ModuleInfo(StringDecryptor.Decode_268(), StringDecryptor.Decode_2259())
		{
			Category = ModuleCategory.Combat,
			Description = StringDecryptor.Decode_2260(),
			Apply = delegate
			{
				Class440.smethod_2115();
			},
			Settings = () => Class442.smethod_2116(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_139(), StringDecryptor.Decode_2261())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2262(),
			Description = StringDecryptor.Decode_2263(),
			Apply = delegate
			{
				Class427.smethod_2049();
			},
			Settings = () => Class431.smethod_2050()
		},
		new ModuleInfo(StringDecryptor.Decode_1220(), StringDecryptor.Decode_1221())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2264(),
			Description = StringDecryptor.Decode_2265(),
			Apply = delegate
			{
				Class454.smethod_2164();
			},
			Settings = () => Class459.smethod_2165()
		},
		new ModuleInfo(StringDecryptor.Decode_1250(), StringDecryptor.Decode_1251())
		{
			Category = ModuleCategory.Combat,
			Description = StringDecryptor.Decode_2266(),
			Apply = delegate
			{
				Class491.smethod_2279();
			},
			Settings = () => Class498.smethod_2280()
		},
		new ModuleInfo(StringDecryptor.Decode_1257(), StringDecryptor.Decode_1256())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2267(),
			Description = StringDecryptor.Decode_2268(),
			Apply = delegate
			{
				Class500.smethod_2298();
			},
			Settings = () => Class504.smethod_2299()
		},
		new ModuleInfo(StringDecryptor.Decode_171(), StringDecryptor.Decode_1168())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2269(),
			Description = StringDecryptor.Decode_2270(),
			Apply = delegate
			{
				Class410.smethod_1992();
			},
			Settings = () => Class413.smethod_1993()
		},
		new ModuleInfo(StringDecryptor.Decode_118(), StringDecryptor.Decode_1194())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2271(),
			Description = StringDecryptor.Decode_2272(),
			Apply = delegate
			{
				Class432.smethod_2086();
			},
			Settings = () => Class437.smethod_2093()
		},
		new ModuleInfo(StringDecryptor.Decode_221(), StringDecryptor.Decode_1258())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2273(),
			Description = StringDecryptor.Decode_2274(),
			Apply = delegate
			{
				Class506.smethod_2308();
			},
			Settings = () => Class509.smethod_2309(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_190(), StringDecryptor.Decode_1164())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2275(),
			Description = StringDecryptor.Decode_2276(),
			Apply = delegate
			{
				Class396.smethod_1926();
			},
			Settings = () => Class403.smethod_1936()
		},
		new ModuleInfo(StringDecryptor.Decode_96(), StringDecryptor.Decode_1227())
		{
			Category = ModuleCategory.Combat,
			Description = StringDecryptor.Decode_2277(),
			Key = ModuleKey.Own,
			HoldKey = () => Class463.smethod_2180().property_200 == 1,
			KeyName = StringDecryptor.Decode_1239(),
			Startup = ModuleStartup.Skip,
			SelfToggling = true,
			OwnSound = true,
			Apply = delegate
			{
				Class461.smethod_2179();
			},
			Settings = () => Class463.smethod_2180()
		},
		new ModuleInfo(StringDecryptor.Decode_98(), StringDecryptor.Decode_105())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2278(),
			Description = StringDecryptor.Decode_2279(),
			StateKey = StringDecryptor.Decode_105(),
			Aliases = new string[1] { StringDecryptor.Decode_106() },
			Key = ModuleKey.Own,
			KeyName = StringDecryptor.Decode_1219(),
			KeyLabel = StringDecryptor.Decode_2280(),
			Mouse = true,
			OwnSound = true,
			Apply = delegate
			{
				Class448.smethod_2145();
			},
			Settings = () => Class452.smethod_2146()
		},
		new ModuleInfo(StringDecryptor.Decode_1246(), StringDecryptor.Decode_2281())
		{
			Category = ModuleCategory.Combat,
			Description = StringDecryptor.Decode_2282(),
			Aliases = new string[1] { StringDecryptor.Decode_2283() },
			Apply = delegate
			{
				Class479.smethod_2238();
			},
			Settings = () => Class484.smethod_2239()
		},
		new ModuleInfo(StringDecryptor.Decode_295(), StringDecryptor.Decode_2284())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2285(),
			Description = StringDecryptor.Decode_2286(),
			Aliases = new string[1] { StringDecryptor.Decode_2287() },
			Apply = delegate
			{
				Class465.smethod_2195();
			},
			Settings = () => Class467.smethod_2196()
		},
		new ModuleInfo(StringDecryptor.Decode_1203(), StringDecryptor.Decode_2288())
		{
			Category = ModuleCategory.Combat,
			Description = StringDecryptor.Decode_2289(),
			Apply = delegate
			{
				Class444.smethod_2133();
			},
			Settings = () => Class446.smethod_2134()
		},
		new ModuleInfo(StringDecryptor.Decode_100(), StringDecryptor.Decode_1184())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2290(),
			Description = StringDecryptor.Decode_2291(),
			Aliases = new string[1] { StringDecryptor.Decode_107() },
			Key = ModuleKey.Own,
			KeyName = StringDecryptor.Decode_1185(),
			KeyLabel = StringDecryptor.Decode_2292(),
			Mouse = true,
			OwnSound = true,
			Apply = delegate
			{
				Class415.smethod_2001();
			},
			Settings = () => Class417.smethod_2002()
		},
		new ModuleInfo(StringDecryptor.Decode_2293(), StringDecryptor.Decode_2294())
		{
			Category = ModuleCategory.Combat,
			Header = StringDecryptor.Decode_2295(),
			Description = StringDecryptor.Decode_2296(),
			Aliases = new string[1] { StringDecryptor.Decode_2297() },
			Apply = delegate
			{
				NoUseDelay.smethod_2219();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_222(), StringDecryptor.Decode_2298())
		{
			Category = ModuleCategory.Combat,
			Card = (MainWindow w) => w.moduleCard_0,
			KeyBox = (MainWindow w) => w.textBox_3,
			Key = ModuleKey.Own,
			KeyLabel = StringDecryptor.Decode_2213(),
			ShownKey = () => Class841.smethod_3928().method_2063(),
			Mouse = true,
			Apply = delegate
			{
				Class841.smethod_3928().method_2060(NotificationState.smethod_4609(StringDecryptor.Decode_222()));
				Class841.smethod_3928().method_2068();
				Class968.smethod_4599();
			},
			Settings = () => Class970.smethod_4601()
		},
		new ModuleInfo(StringDecryptor.Decode_1275(), StringDecryptor.Decode_1274())
		{
			Category = ModuleCategory.Combat,
			Description = StringDecryptor.Decode_2299(),
			Apply = delegate
			{
				Class513.smethod_2322();
			},
			Settings = () => Class518.smethod_2332()
		},
		new ModuleInfo(StringDecryptor.Decode_1055(), StringDecryptor.Decode_26())
		{
			Category = ModuleCategory.Movement,
			Header = StringDecryptor.Decode_1147(),
			Description = StringDecryptor.Decode_2300(),
			Apply = delegate
			{
				Class378.smethod_1857();
			},
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_108(), StringDecryptor.Decode_1330())
		{
			Category = ModuleCategory.Movement,
			Header = StringDecryptor.Decode_2301(),
			Description = StringDecryptor.Decode_2302(),
			StateKey = StringDecryptor.Decode_109(),
			Aliases = new string[1] { StringDecryptor.Decode_109() },
			Apply = delegate
			{
				Class304.smethod_1586();
			},
			Settings = () => Class305.smethod_1587()
		},
		new ModuleInfo(StringDecryptor.Decode_1151(), StringDecryptor.Decode_1149())
		{
			Category = ModuleCategory.Movement,
			Description = StringDecryptor.Decode_2303(),
			Apply = delegate
			{
				Class382.smethod_1868();
			},
			Settings = () => Class384.smethod_1869(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_1131(), StringDecryptor.Decode_1130())
		{
			Category = ModuleCategory.Movement,
			Header = StringDecryptor.Decode_2304(),
			Description = StringDecryptor.Decode_2305(),
			Apply = delegate
			{
				Class359.smethod_1795();
			},
			Settings = () => Class362.smethod_1796(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_128(), StringDecryptor.Decode_1025())
		{
			Category = ModuleCategory.Movement,
			Header = StringDecryptor.Decode_2306(),
			Description = StringDecryptor.Decode_2307(),
			Apply = delegate
			{
				Class314.smethod_1621();
			},
			Settings = () => Class316.smethod_1622(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_169(), StringDecryptor.Decode_1034())
		{
			Category = ModuleCategory.Movement,
			Description = StringDecryptor.Decode_2308(),
			Apply = delegate
			{
				Class327.smethod_1696();
			},
			Settings = () => Class337.smethod_1697()
		},
		new ModuleInfo(StringDecryptor.Decode_1129(), StringDecryptor.Decode_1122())
		{
			Category = ModuleCategory.Movement,
			Header = StringDecryptor.Decode_2309(),
			Description = StringDecryptor.Decode_2310(),
			Apply = delegate
			{
				Class351.smethod_1777();
			},
			Settings = () => Class357.smethod_1779()
		},
		new ModuleInfo(StringDecryptor.Decode_1008(), StringDecryptor.Decode_1009())
		{
			Category = ModuleCategory.Movement,
			Header = StringDecryptor.Decode_2311(),
			Description = StringDecryptor.Decode_2312(),
			Key = ModuleKey.Own,
			HoldKey = () => true,
			SelfToggling = true,
			OwnSound = true,
			Apply = delegate
			{
				Class310.smethod_1598();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_1133(), StringDecryptor.Decode_1134())
		{
			Category = ModuleCategory.Movement,
			Header = StringDecryptor.Decode_2313(),
			Description = StringDecryptor.Decode_2314(),
			Aliases = new string[1] { StringDecryptor.Decode_2315() },
			Key = ModuleKey.Own,
			HoldKey = () => true,
			Startup = ModuleStartup.Off,
			SelfToggling = true,
			OwnSound = true,
			Apply = delegate
			{
				Class364.smethod_1810();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_182(), StringDecryptor.Decode_2316())
		{
			Category = ModuleCategory.Movement,
			Description = StringDecryptor.Decode_2317(),
			Apply = delegate
			{
				Class386.smethod_1887();
			},
			Settings = () => Class388.smethod_1888(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_2318(), StringDecryptor.Decode_2319())
		{
			Category = ModuleCategory.Movement,
			Description = StringDecryptor.Decode_2320(),
			Apply = delegate
			{
				NoSlowdown.smethod_1829();
			},
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_1145(), StringDecryptor.Decode_2321())
		{
			Category = ModuleCategory.Movement,
			Description = StringDecryptor.Decode_2322(),
			Apply = delegate
			{
				Class374.smethod_1843();
			},
			Settings = () => Class376.smethod_1844()
		},
		new ModuleInfo(StringDecryptor.Decode_1137(), StringDecryptor.Decode_1138())
		{
			Category = ModuleCategory.Movement,
			Description = StringDecryptor.Decode_2323(),
			Apply = delegate
			{
				Class367.smethod_1815();
			},
			Settings = () => Class370.smethod_1827(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_1007(), StringDecryptor.Decode_1006())
		{
			Category = ModuleCategory.Movement,
			Description = StringDecryptor.Decode_2324(),
			Key = ModuleKey.Own,
			OwnSound = true,
			Apply = delegate
			{
				Class307.smethod_1594();
			},
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_1030(), StringDecryptor.Decode_2325())
		{
			Category = ModuleCategory.Movement,
			Header = StringDecryptor.Decode_2326(),
			Description = StringDecryptor.Decode_2327(),
			Apply = delegate
			{
				Class318.smethod_1629();
			},
			Settings = () => Class320.smethod_1630(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_1161(), StringDecryptor.Decode_2328())
		{
			Category = ModuleCategory.Movement,
			Description = StringDecryptor.Decode_2329(),
			Aliases = new string[2]
			{
				StringDecryptor.Decode_2330(),
				StringDecryptor.Decode_2331()
			},
			Apply = delegate
			{
				Class390.smethod_1898();
			},
			Settings = () => Class394.smethod_1899(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_1033(), StringDecryptor.Decode_1031())
		{
			Category = ModuleCategory.Movement,
			Description = StringDecryptor.Decode_2332(),
			Apply = delegate
			{
				Class322.smethod_1644();
			},
			Settings = () => Class325.smethod_1645(),
			ApplyInBackground = true
		},
		new ModuleInfo(StringDecryptor.Decode_2333(), StringDecryptor.Decode_2334())
		{
			Category = ModuleCategory.Utility,
			Aliases = new string[2]
			{
				StringDecryptor.Decode_2335(),
				StringDecryptor.Decode_2336()
			},
			Card = (MainWindow w) => w.moduleCard_2,
			InClickGui = false,
			Key = ModuleKey.None,
			Startup = ModuleStartup.Skip,
			LoadState = false
		},
		new ModuleInfo(StringDecryptor.Decode_2337(), StringDecryptor.Decode_2338())
		{
			Category = ModuleCategory.Utility,
			Aliases = new string[3]
			{
				StringDecryptor.Decode_2339(),
				StringDecryptor.Decode_2340(),
				StringDecryptor.Decode_2341()
			},
			Card = (MainWindow w) => w.moduleCard_3,
			InClickGui = false,
			Key = ModuleKey.None,
			Startup = ModuleStartup.Skip,
			LoadState = false
		},
		new ModuleInfo(StringDecryptor.Decode_838(), StringDecryptor.Decode_2342())
		{
			Category = ModuleCategory.Utility,
			Description = StringDecryptor.Decode_2343(),
			Key = ModuleKey.Own,
			SelfToggling = true,
			OwnSound = true,
			Apply = delegate
			{
				Class251.smethod_1391();
			},
			Settings = () => Class253.smethod_1392()
		},
		new ModuleInfo(StringDecryptor.Decode_50(), StringDecryptor.Decode_715())
		{
			Category = ModuleCategory.Utility,
			Description = StringDecryptor.Decode_2344(),
			Key = ModuleKey.Own,
			HoldKey = () => true,
			SelfToggling = true,
			OwnSound = true,
			Apply = delegate
			{
				Class228.smethod_1326();
			},
			Settings = () => Class231.smethod_1327()
		},
		new ModuleInfo(StringDecryptor.Decode_840(), StringDecryptor.Decode_2345())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2346(),
			Description = StringDecryptor.Decode_2347(),
			Aliases = new string[1] { StringDecryptor.Decode_2348() },
			Apply = delegate
			{
				Class255.smethod_1401();
			},
			Settings = () => Class258.smethod_1402()
		},
		new ModuleInfo(StringDecryptor.Decode_2349(), StringDecryptor.Decode_35())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2350(),
			Description = StringDecryptor.Decode_2351(),
			Aliases = new string[1] { StringDecryptor.Decode_2352() },
			OwnSound = true,
			ApplyFirst = true,
			Apply = delegate(MainWindow w)
			{
				w.ApplyStreamProtect();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_8(), StringDecryptor.Decode_2353())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2354(),
			Description = StringDecryptor.Decode_2355(),
			Aliases = new string[1] { StringDecryptor.Decode_2356() },
			Key = ModuleKey.None
		},
		new ModuleInfo(StringDecryptor.Decode_2357(), StringDecryptor.Decode_36())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2358(),
			Description = StringDecryptor.Decode_2359(),
			Aliases = new string[1] { StringDecryptor.Decode_2360() },
			Key = ModuleKey.None,
			Apply = delegate(MainWindow w)
			{
				w.ApplySystemTray();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_2361(), StringDecryptor.Decode_797())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2362(),
			Description = StringDecryptor.Decode_2363(),
			Aliases = new string[2]
			{
				StringDecryptor.Decode_1329(),
				StringDecryptor.Decode_2364()
			},
			Apply = delegate(MainWindow w)
			{
				w.ApplyDiscordPresence();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_2365(), StringDecryptor.Decode_2366())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2367(),
			Description = StringDecryptor.Decode_2368(),
			Aliases = new string[2]
			{
				StringDecryptor.Decode_2369(),
				StringDecryptor.Decode_2370()
			},
			Key = ModuleKey.None,
			Apply = delegate
			{
				Class946.smethod_4513(NotificationState.smethod_4609(StringDecryptor.Decode_2365()));
			},
			Settings = () => Class950.smethod_4533(),
			OnSetting = delegate(MainWindow _, string key)
			{
				Class946.smethod_4523(Class950.smethod_4533().property_441);
				if (key == StringDecryptor.Decode_3770() && (Class946.smethod_4512() || Class946.smethod_4514()))
				{
					Class946.smethod_4529();
				}
			}
		},
		new ModuleInfo(StringDecryptor.Decode_115(), StringDecryptor.Decode_2371())
		{
			Category = ModuleCategory.Utility,
			Aliases = new string[1] { StringDecryptor.Decode_114() },
			Card = (MainWindow w) => w.moduleCard_4,
			Key = ModuleKey.None,
			Apply = delegate(MainWindow w)
			{
				w.ApplyDeviceIDSpoofer();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_980(), StringDecryptor.Decode_979())
		{
			Category = ModuleCategory.Utility,
			Description = StringDecryptor.Decode_2372(),
			Apply = delegate
			{
				Class278.smethod_1506();
			}
		},
		new ModuleInfo(StringDecryptor.Decode_290(), StringDecryptor.Decode_550())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2373(),
			Description = StringDecryptor.Decode_2374(),
			Key = ModuleKey.Own,
			Mouse = true,
			SelfToggling = true,
			OwnSound = true,
			Apply = delegate
			{
				Class207.smethod_1259();
			},
			Settings = () => Class209.smethod_1260()
		},
		new ModuleInfo(StringDecryptor.Decode_571(), StringDecryptor.Decode_2375())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2376(),
			Description = StringDecryptor.Decode_2377(),
			Aliases = new string[1] { StringDecryptor.Decode_2378() },
			Apply = delegate
			{
				Class220.smethod_1295();
			},
			Settings = () => Class222.smethod_1298()
		},
		new ModuleInfo(StringDecryptor.Decode_741(), StringDecryptor.Decode_2379())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2380(),
			Description = StringDecryptor.Decode_2381(),
			Aliases = new string[2]
			{
				StringDecryptor.Decode_2382(),
				StringDecryptor.Decode_2383()
			},
			Apply = delegate
			{
				Class233.smethod_1339();
			},
			Settings = () => Class236.smethod_1340()
		},
		new ModuleInfo(StringDecryptor.Decode_927(), StringDecryptor.Decode_2384())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2385(),
			Description = StringDecryptor.Decode_2386(),
			Aliases = new string[3]
			{
				StringDecryptor.Decode_2387(),
				StringDecryptor.Decode_2388(),
				StringDecryptor.Decode_2389()
			},
			Apply = delegate
			{
				Class263.smethod_1445();
			},
			Settings = () => Class267.smethod_1446()
		},
		new ModuleInfo(StringDecryptor.Decode_555(), StringDecryptor.Decode_2390())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2391(),
			Description = StringDecryptor.Decode_2392(),
			Aliases = new string[1] { StringDecryptor.Decode_2393() },
			Apply = delegate
			{
				Class211.smethod_1280();
			},
			Settings = () => Class218.smethod_1281()
		},
		new ModuleInfo(StringDecryptor.Decode_54(), StringDecryptor.Decode_961())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2394(),
			Description = StringDecryptor.Decode_2395(),
			Key = ModuleKey.Press,
			SelfToggling = true,
			Press = delegate
			{
				if (!ThreadWorker.sproperty_11.method_2210() && WindowManager.sproperty_12.method_2244() && DisposableResource.sproperty_14.method_2281() == 1)
				{
					Class269.smethod_1473();
				}
			},
			Apply = delegate
			{
				Class269.smethod_1499();
			},
			Settings = () => Class276.smethod_1502()
		},
		new ModuleInfo(StringDecryptor.Decode_712(), StringDecryptor.Decode_2396())
		{
			Category = ModuleCategory.Utility,
			Description = StringDecryptor.Decode_2397(),
			Apply = delegate
			{
				Class224.smethod_1313();
			},
			Settings = () => Class226.smethod_1314()
		},
		new ModuleInfo(StringDecryptor.Decode_195(), StringDecryptor.Decode_31())
		{
			Category = ModuleCategory.Utility,
			Header = StringDecryptor.Decode_2398(),
			Description = StringDecryptor.Decode_2399(),
			Aliases = new string[1] { StringDecryptor.Decode_2400() },
			Apply = delegate
			{
				Class294.smethod_1579();
			},
			Settings = () => Class302.smethod_1581(),
			OnSetting = delegate
			{
				Class294.smethod_1555(Class302.smethod_1581().property_82);
				Class294.smethod_1554(Class302.smethod_1581().property_83);
			}
		},
		new ModuleInfo(StringDecryptor.Decode_2401(), StringDecryptor.Decode_2402())
		{
			KeyBox = (MainWindow w) => w.textBox_7,
			Key = ModuleKey.Press,
			Press = Class279.smethod_1507,
			Startup = ModuleStartup.Skip
		}
	};

	internal static readonly Dictionary<string, ModuleInfo> ById = BuildIndex();

	internal static Dictionary<string, ModuleInfo> BuildIndex()
	{
		Dictionary<string, ModuleInfo> dictionary = new Dictionary<string, ModuleInfo>(StringComparer.OrdinalIgnoreCase);
		ModuleInfo[] all = All;
		foreach (ModuleInfo moduleInfo in all)
		{
			dictionary.Add(moduleInfo.Id, moduleInfo);
			string[] aliases = moduleInfo.Aliases;
			foreach (string key in aliases)
			{
				dictionary.Add(key, moduleInfo);
			}
		}
		return dictionary;
	}

	public static ModuleInfo? Find(string? id)
	{
		if (id == null || !ById.TryGetValue(id.Trim(), out ModuleInfo value))
		{
			return null;
		}
		return value;
	}

	public static ModuleInfo? FindByKey(string keybindName)
	{
		if (keybindName.StartsWith(StringDecryptor.Decode_56(), StringComparison.OrdinalIgnoreCase))
		{
			keybindName = keybindName.Substring(7);
		}
		return All.FirstOrDefault((ModuleInfo m) => m.Key != ModuleKey.None && string.Equals(m.KeyName, keybindName, StringComparison.OrdinalIgnoreCase));
	}

	public static string Normalize(string id)
	{
		return Find(id)?.Id ?? id.ToLowerInvariant();
	}

	public static string StateKeyOf(string id)
	{
		return Find(id)?.StateKey ?? Normalize(id);
	}
}
