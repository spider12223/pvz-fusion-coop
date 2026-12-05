using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public static class LoadZombieResources
{
	public static void LoadResources()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		GameObject asset = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "zombieflag1" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "")).GetAsset<GameObject>("IronFlag");
		if (asset == null)
		{
			Plugin.Log.LogError("黑橄榄机械巨人插件: 无法获取预制体 flag1Prefab");
			return;
		}
		Plugin.flag1Prefab = asset;
		Plugin.flag2Prefab = asset;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimateironzombie" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ironguardzombie" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		RegisterZombie(assetBundle, "UltimateIronZombie", "ultimateironpreview", 345, Plugin.theNewZombieType_a, Plugin.name_a, Plugin.introduce_a, ref Plugin.prefab_a, ref Plugin.sprite_a, 64000, isMainZombie: true);
		RegisterZombie(assetBundle2, "UltimateIronGargantuar", "ironguardzombiepreview", 346, Plugin.theNewZombieType_b, Plugin.name_b, Plugin.introduce_b, ref Plugin.prefab_b, ref Plugin.sprite_b, 25000, isMainZombie: false);
	}

	private static void RegisterZombie(AssetBundle mainBundle, string prefabName, string previewBundleName, int spriteId, ZombieType zombieType, string displayName, string description, ref GameObject prefab, ref Sprite sprite, int health, bool isMainZombie)
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected I4, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected I4, but got Unknown
		bool isEnabled2 = true;
		try
		{
			foreach (UnityEngine.Object item in mainBundle.LoadAllAssets())
			{
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(15, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("UltimateIronGargantuar AssetBundle asset: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(item.name);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(", type: ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(item.GetType().FullName);
				}
				Plugin.Log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			GameObject asset = mainBundle.GetAsset<GameObject>(prefabName);
			if (asset == null)
			{
				ManualLogSource log = Plugin.Log;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(12, 2, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(displayName);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("插件: 无法获取预制体 ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(prefabName);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
				return;
			}
			prefab = asset;
			sprite = LoadPreviewSprite(previewBundleName, spriteId, displayName);
			if (isMainZombie)
			{
				CustomCore.RegisterCustomZombie<IronGargantuar, UltimateIronGargantuar>(zombieType, asset, sprite, 1000, health, 0, 0);
			}
			else
			{
				CustomCore.RegisterCustomZombie<IronGargantuar, IronGuardGargantuar>(zombieType, asset, sprite, 1000, health, 0, 0);
			}
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(12, 1);
			defaultInterpolatedStringHandler.AppendLiteral(displayName + "(");
			defaultInterpolatedStringHandler.AppendFormatted((int)zombieType);
			defaultInterpolatedStringHandler.AppendLiteral(")");
			CustomCore.AddZombieAlmanacStrings((int)zombieType, defaultInterpolatedStringHandler.ToStringAndClear(), description);
			ManualLogSource log2 = Plugin.Log;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler2 = new BepInExInfoLogInterpolatedStringHandler(12, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(displayName);
				bepInExInfoLogInterpolatedStringHandler2.AppendLiteral("插件: 僵尸 ");
				bepInExInfoLogInterpolatedStringHandler2.AppendFormatted(displayName);
				bepInExInfoLogInterpolatedStringHandler2.AppendLiteral(" 注册成功");
			}
			log2.LogInfo(bepInExInfoLogInterpolatedStringHandler2);
		}
		catch (Exception t)
		{
			ManualLogSource log3 = Plugin.Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(11, 2, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(displayName);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("插件: 注册僵尸失败 ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	public static Sprite LoadPreviewSprite(string bundleName, int spriteId, string displayName)
	{
		bool isEnabled = true;
		try
		{
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), AndroidAbName.Resolve(bundleName));
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler;
			if (assetBundle == null)
			{
				ManualLogSource log = Plugin.Log;
				bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(14, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(displayName);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("插件: 预览图包 ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(bundleName);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 加载失败");
				}
				log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
				return null;
			}
			foreach (UnityEngine.Object item in assetBundle.LoadAllAssets())
			{
				Sprite sprite = item.ReflectionTryCast<Sprite>();
				if (sprite != null)
				{
					CustomCore.RegisterCustomSprite(spriteId, sprite);
					ManualLogSource log2 = Plugin.Log;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(12, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(displayName);
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("插件: 成功加载预览图 ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(sprite.name);
					}
					log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					return sprite;
				}
				GameObject gameObject = item.ReflectionTryCast<GameObject>();
				if (!(gameObject != null))
				{
					continue;
				}
				SpriteRenderer component = gameObject.GetComponent<SpriteRenderer>();
				if (component != null && component.sprite != null)
				{
					CustomCore.RegisterCustomSprite(spriteId, component.sprite);
					ManualLogSource log3 = Plugin.Log;
					BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(16, 2, ref isEnabled);
					if (isEnabled)
					{
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(displayName);
						bepInExInfoLogInterpolatedStringHandler.AppendLiteral("插件: 成功从预制体加载预览图 ");
						bepInExInfoLogInterpolatedStringHandler.AppendFormatted(gameObject.name);
					}
					log3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
					return component.sprite;
				}
			}
			ManualLogSource log4 = Plugin.Log;
			bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(16, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(displayName);
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("插件: 未找到预览图Sprite");
			}
			log4.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			return null;
		}
		catch (Exception t)
		{
			ManualLogSource log5 = Plugin.Log;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(12, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(displayName);
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("插件: 预览图加载异常 ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log5.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			return null;
		}
	}
}
