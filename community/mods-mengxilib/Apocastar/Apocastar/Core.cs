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

namespace Apocastar;

[BepInPlugin("com.apocastar.bepinex", "Apocastar植物BepInEx版本", "1.0.0")]
public class Core : BasePlugin
{
	public static Core Instance { get; private set; }

	public ManualLogSource Logger { get; private set; }

	public static AssetBundle ApocastarBundle { get; private set; }

	public override void Load()
	{
		Instance = this;
		Logger = Log;
		try
		{
			Logger.LogInfo("Apocastar植物BepInEx版本: 开始加载...");
			ClassInjector.RegisterTypeInIl2Cpp<ApocastarComponent>();
			Logger.LogInfo("Apocastar植物BepInEx版本: Apocastar组件已注册到Il2Cpp类型系统");
			new HarmonyLib.Harmony("com.apocastar.bepinex").PatchAll();
			Logger.LogInfo("Apocastar植物BepInEx版本: Harmony补丁已应用");
			LoadApocastarPlant();
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 插件加载失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private void LoadApocastarPlant()
	{
		try
		{
			Logger.LogInfo("Apocastar植物BepInEx版本: 开始加载Apocastar植物资源...");
			AssetBundle assetBundle = (ApocastarBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "icedoomultistar" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "")));
			Logger.LogInfo("Apocastar植物BepInEx版本: icedoomultistar AssetBundle已包含完整的植物和子弹组件");
			if (assetBundle == null)
			{
				Logger.LogError("Apocastar植物BepInEx版本: 无法加载Apocastar植物资源包");
				return;
			}
			Logger.LogInfo("Apocastar植物BepInEx版本: 成功加载Apocastar植物资源包");
			CustomCore.RegisterCustomPlant<UltimateStar, ApocastarComponent>(ApocastarComponent.PlantID, assetBundle.GetAsset<GameObject>("UltimateStarPrefab"), assetBundle.GetAsset<GameObject>("UltimateStarPreview"), new List<(int, int)>
			{
				(909, 2),
				(909, 1040),
				(1040, 909)
			}, 1f, 0f, 150, 300, 20f, 700);
			Logger.LogInfo("Apocastar植物BepInEx版本: Apocastar植物注册成功");
			CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)ApocastarComponent.PlantID);
			Logger.LogInfo("Apocastar植物BepInEx版本: 磁铁植物属性添加成功");
			string description = "究极星星(821)\r\n究极星星植物，拥有强大的陨石攻击能力和冻结控制能力\r\n\r\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X（复刻）</color>\r\n<color=#3D1400>伤害：</color><color=red>1800</color>\r\n<color=#3D1400>特点：</color><color=red> 攻击时创建究极陨石并在场地中央设置Doom效果</color>\r\n<color=#3D1400>冻结能力：</color><color=red> 每一秒赋予全场僵尸25点冻结值（仅在场上有僵尸时触发）</color>\r\n<color=#3D1400>磁铁特性：</color><color=red> 具有磁铁植物特性，能够被磁铁类植物识别</color>\r\n<color=#3D1400>融合配方：</color><color=red>究极杨桃大帝(909)+寒冰毁灭菇(1040)</color>\r\n\r\n<color=#3D1400> 来自星空的究极力量，能够召唤陨石和毁灭性的Doom效果，并持续冻结全场僵尸（仅在有僵尸时激活）</color>";
			CustomCore.AddPlantAlmanacStrings(821, "究极星星(821)", description);
			Logger.LogInfo("Apocastar植物BepInEx版本: Apocastar植物图鉴字符串添加成功");
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(39, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 加载Apocastar植物失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			ManualLogSource logger2 = Logger;
			bool isEnabled2 = true;
			bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 错误详情: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex);
			}
			logger2.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}
}
