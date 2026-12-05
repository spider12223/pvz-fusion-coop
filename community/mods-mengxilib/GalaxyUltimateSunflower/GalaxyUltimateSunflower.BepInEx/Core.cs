using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace GalaxyUltimateSunflower.BepInEx;

[BepInPlugin("inf75.galaxyultimatesunflower", "GalaxyUltimateSunflower", "1.0")]
public class Core : BasePlugin
{
	public static int PlantID = 1660;

	public static Core Instance { get; private set; }

	public override void Load()
	{
		Instance = this;
		try
		{
			Log.LogInfo("GalaxyUltimateSunflower: 开始加载...");
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			Log.LogInfo("GalaxyUltimateSunflower: Harmony补丁已应用");
			ClassInjector.RegisterTypeInIl2Cpp<GalaxyUltimateSunflowerComponent>();
			Log.LogInfo("GalaxyUltimateSunflower: 组件已注册到Il2Cpp类型系统");
			LoadGalaxyUltimateSunflowerPlant();
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("GalaxyUltimateSunflower: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log2 = Log;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("GalaxyUltimateSunflower: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void LoadGalaxyUltimateSunflowerPlant()
	{
		try
		{
			Log.LogInfo("GalaxyUltimateSunflower: 开始加载AssetBundle...");
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "galaxyultimatesunflower" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Log.LogError("GalaxyUltimateSunflower: 无法加载AssetBundle");
				return;
			}
			Log.LogInfo("GalaxyUltimateSunflower: AssetBundle加载成功");
			CustomCore.RegisterCustomPlant<UltimateSunflower, GalaxyUltimateSunflowerComponent>(PlantID, assetBundle.GetAsset<GameObject>("GalaxyUltimateSunflowerPrefab"), assetBundle.GetAsset<GameObject>("GalaxyUltimateSunflowerPreview"), new List<(int, int)>
			{
				(954, 20),
				(20, 954)
			}, 0f, 3f, 1800, 300, 15f, 0);
			Log.LogInfo("GalaxyUltimateSunflower: 植物注册成功");
			CustomCore.RegisterSuperSkill(PlantID, (Plant _) => 3000, (Plant plant) =>
			{
				if (plant is UltimateSunflower)
				{
					ManualLogSource log3 = Instance.Log;
					bool isEnabled2 = true;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(38, 0, ref isEnabled2);
					if (isEnabled2)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("GalaxyUltimateSunflower: 大招已执行，植物状态已切换");
					}
					log3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
				}
			});
			Log.LogInfo("GalaxyUltimateSunflower: 大招注册成功（消耗3000金钱）");
			CustomCore.AddFusion(954, PlantID, 1304);
			CustomCore.AddFusion(954, 1304, PlantID);
			Log.LogInfo("GalaxyUltimateSunflower: 反向融合配方添加成功");
			string description = "极快地生产阳光并将周围子弹熔炼，开眼可迸射赤曜，闭目则蕴养金光。\r\n\r\n<color=#3D1400>作者：梧萱梦汐X、淦时队の猪猪</color>\r\n<color=#3D1400>韧性：</color><color=red>300</color>\r\n<color=#3D1400>融合配方：</color><color=red>究极向日葵+路灯花</color>\r\n<color=#3D1400>反向融合：</color><color=red>与火炬向日葵(1304)融合可以变回究极向日葵(954)</color>\r\n<color=#3D1400>阳光产量：</color><color=red>50/3秒</color>\r\n<color=#3D1400>伤害：</color><color=red>1800</color>\r\n<color=#3D1400>能量上限：</color><color=red>自身伤害的4倍</color>\r\n<color=#3D1400>特点：</color>\r\n<color=red>只保留究极向日葵的基础特性（睁眼状态），在场为全场提供20点光照等级（可叠加）吸收子弹生产阳光，每颗子弹可以为全场植物赋予突破血量上限的1点血和1点护盾</color>\r\n<color=#3D1400>赤阳子弹：</color><color=red>造成半径1格范围伤害</color>\r\n<color=#3D1400>大招：</color><color=red>消耗3000金钱。切换自身状态：睁眼←→闭眼</color>\r\n<color=#3D1400>词条1：</color><color=red>赤阳子弹命中时引爆半径1格其他子弹，造成半径1格范围伤害，伤害为赤阳子弹0.1倍</color>\r\n<color=#3D1400>词条2：</color><color=red>能量上限×3，自身存储的阳光×3</color>";
			CustomCore.AddPlantAlmanacStrings(PlantID, "究极银河向日葵(1660)", description);
			Log.LogInfo("GalaxyUltimateSunflower: 图鉴字符串添加成功");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(33, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("GalaxyUltimateSunflower: 加载植物失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource log2 = Log;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("GalaxyUltimateSunflower: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
