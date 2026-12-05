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

namespace HammerShroom.BepInEx;

[BepInPlugin("hammershroom.bepinex", "HammerShroom", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 8002;

	public const int SunCost = 200;

	public const float CardCooldown = 12f;

	public const int MaxHealth = 3500;

	public const float AttackInterval = 3.5f;

	public const int BaseDamage = 200;

	private const string BundleName = "hammershroom";

	internal new static ManualLogSource Log { get; private set; }

	public override void Load()
	{
		Log = base.Log;
		HarmonyLib.Harmony harmony = HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		int num = 0;
		foreach (MethodBase patchedMethod in harmony.GetPatchedMethods())
		{
			_ = patchedMethod;
			num++;
		}
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(26, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[重槌菇] Harmony 补丁已注册，共 ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 个方法");
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		ClassInjector.RegisterTypeInIl2Cpp<HammershroomBehaviour>();
		Assembly executingAssembly = System.Reflection.Assembly.GetExecutingAssembly();
		string text = "hammershroom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : "");
		AssetBundle assetBundle;
		try
		{
			assetBundle = CustomCore.GetAssetBundle(executingAssembly, text);
		}
		catch (Exception ex)
		{
			ManualLogSource log2 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(18, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[重槌菇] 载入内嵌资源包异常（");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(text);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("）：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		if (assetBundle == null)
		{
			ManualLogSource log3 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(25, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[重槌菇] 无法加载内嵌 AssetBundle：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(text);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("HammershroomPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("HammershroomPreview");
		GameObject asset3 = assetBundle.GetAsset<GameObject>("HammershroomSkinPrefab");
		GameObject asset4 = assetBundle.GetAsset<GameObject>("HammershroomSkinPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[重槌菇] 资源包中缺少 HammershroomPrefab / HammershroomPreview");
			return;
		}
		EnsureAxis(asset);
		EnsureAxis(asset3);
		SkinSelfRegister.Remember(asset, asset2, asset3, asset4);
		List<(int, int)> fusions = new List<(int, int)>();
		CustomCore.RegisterCustomPlant<Swordshroom, HammershroomBehaviour>(8002, asset, asset2, fusions, 3.5f, 0f, 200, 3500, 12f, 200);
		if (asset3 != null && asset4 != null)
		{
			CustomCore.RegisterCustomPlantSkin<Swordshroom, HammershroomBehaviour>(8002, asset3, asset4, fusions, 3.5f, 0f, 200, 3500, 12f, 200, (List<(BulletType, List<GameObject?>)>?)null);
			Log.LogInfo("[重槌菇] 皮肤（HammershroomSkinPrefab / HammershroomSkinPreview）已注册");
		}
		else
		{
			Log.LogWarning("[重槌菇] 资源包中未找到皮肤预制体，跳过皮肤注册");
		}
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)8002);
		CustomCore.AddPlantAlmanacStrings(8002, "重槌菇", AlmanacText());
		ManualLogSource log4 = Log;
		bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(42, 7, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[重槌菇] 已加载：PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(8002);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 阳光=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(200);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 冷却=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(12f);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("s ");
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("血量=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(3500);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 伤害=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(200);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("/");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(3.5f);
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("s 资源包=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(text);
		}
		log4.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}

	private static void EnsureAxis(GameObject prefab)
	{
		if (prefab == null)
		{
			return;
		}
		try
		{
			Transform transform = prefab.transform;
			if (!(transform == null) && !(transform.Find("axis") != null))
			{
				GameObject gameObject = new GameObject("axis");
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				Log.LogInfo("[重槌菇] 已为预制体补建 axis 节点");
			}
		}
		catch (Exception ex)
		{
			Log.LogWarning("[重槌菇] 补建 axis 失败：" + ex.Message);
		}
	}

	private static string AlmanacText()
	{
		return "她不喜欢空谈。对付僵尸，光嘴上说说可不行，槌（吹）不得。\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、锤子</color>\n\n<color=#3D1400>阳光：</color><color=red>" + 200 + "</color>\n<color=#3D1400>卡槽冷却：</color><color=red>" + 12f + " 秒</color>\n<color=#3D1400>韧性：</color><color=red>" + 3500 + "</color>\n<color=#3D1400>伤害：</color><color=red>" + 200 + "/" + 3.5f + "秒</color>\n<color=#3D1400>特点：</color><color=red>每隔 " + 3.5f + " 秒向前方锤击，造成 " + 200 + " 点伤害；点击本体切换为蓄力形态，蓄力期间每 " + 0.5f + " 秒使下一次攻击增加 " + 100 + " 点伤害，再点击一次立即挥出。</color>";
	}
}
