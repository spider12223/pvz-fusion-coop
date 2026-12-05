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
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace WinterMelonQueen.BepInEx;

[BepInPlugin("inf75.wintermelonqueen", "WinterMelonQueen", "1.0.0")]
public class Core : BasePlugin
{
	internal const int PlantId = 1770;

	internal const int PlantToughness = 1000;

	private const float AttackInterval = 0.375f;

	private const float PlantCooldown = 30f;

	private const int PlantSunCost = 500;

	internal const int BaseAttackDamage = 80;

	internal static ManualLogSource PluginLog { get; private set; }

	public override void Load()
	{
		try
		{
			PluginLog = Log;
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(15, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 初始化日志失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		try
		{
			HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(21, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[冰瓜女王] Harmony补丁注册失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<WinterMelonQueenComponent>();
		}
		catch (Exception ex3)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(20, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[冰瓜女王] IL2CPP类型注册失败：");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler3);
			return;
		}
		GameObject gameObject = null;
		GameObject gameObject2 = null;
		try
		{
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "wintermelonqueen" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle != null)
			{
				gameObject = assetBundle.GetAsset<GameObject>("WinterMelonQueenPrefab");
				gameObject2 = assetBundle.GetAsset<GameObject>("WinterMelonQueenPreview");
			}
		}
		catch (Exception ex4)
		{
			ManualLogSource log4 = Log;
			bool isEnabled4 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(28, 1, ref isEnabled4);
			if (isEnabled4)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 从嵌入资源加载AssetBundle失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex4.Message);
			}
			log4.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			Log.LogInfo("[冰瓜女王] 尝试使用备用方案：从游戏资源加载...");
		}
		if (gameObject == null || gameObject2 == null)
		{
			Log.LogInfo("[冰瓜女王] 使用备用方案：从游戏资源创建预制体...");
			try
			{
				gameObject = GetOrCreatePrefab();
				gameObject2 = GetOrCreatePreview();
			}
			catch (Exception ex5)
			{
				ManualLogSource log5 = Log;
				bool isEnabled5 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler4 = new BepInExErrorLogInterpolatedStringHandler(14, 1, ref isEnabled5);
				if (isEnabled5)
				{
					bepInExErrorLogInterpolatedStringHandler4.AppendLiteral("[冰瓜女王] 备用方案失败：");
					bepInExErrorLogInterpolatedStringHandler4.AppendFormatted(ex5.Message);
				}
				log5.LogError(bepInExErrorLogInterpolatedStringHandler4);
				Log.LogError("[冰瓜女王] 请确保：");
				Log.LogError("  1. 将 wintermelonqueen 资源包文件放在项目根目录并重新构建");
				Log.LogError("  2. 或者确保游戏中有 WinterMelon 预制体资源");
				return;
			}
		}
		if (gameObject == null || gameObject2 == null || gameObject.transform == null || gameObject2.transform == null)
		{
			Log.LogError("[冰瓜女王] 无法获取植物预制体，注册失败。");
			return;
		}
		try
		{
			gameObject.tag = "Plant";
			gameObject2.tag = "Preview";
			gameObject.transform.localScale = Vector3.one * 0.35f;
			gameObject2.transform.localScale = Vector3.one * 0.3f;
		}
		catch (Exception ex6)
		{
			ManualLogSource log6 = Log;
			bool isEnabled6 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler5 = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled6);
			if (isEnabled6)
			{
				bepInExErrorLogInterpolatedStringHandler5.AppendLiteral("[冰瓜女王] 预制体初始化失败：");
				bepInExErrorLogInterpolatedStringHandler5.AppendFormatted(ex6.Message);
			}
			log6.LogError(bepInExErrorLogInterpolatedStringHandler5);
			return;
		}
		try
		{
			CustomCore.RegisterCustomPlant<WinterMelon, WinterMelonQueenComponent>(1770, gameObject, gameObject2, new List<(int, int)>(), 0.375f, 0f, 80, 1000, 30f, 500);
		}
		catch (Exception ex7)
		{
			ManualLogSource log7 = Log;
			bool isEnabled7 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler6 = new BepInExErrorLogInterpolatedStringHandler(14, 1, ref isEnabled7);
			if (isEnabled7)
			{
				bepInExErrorLogInterpolatedStringHandler6.AppendLiteral("[冰瓜女王] 注册植物失败：");
				bepInExErrorLogInterpolatedStringHandler6.AppendFormatted(ex7.Message);
			}
			log7.LogError(bepInExErrorLogInterpolatedStringHandler6);
			return;
		}
		try
		{
			CustomCore.AddUltimatePlant((PlantType)1770);
		}
		catch (Exception ex8)
		{
			ManualLogSource log8 = Log;
			bool isEnabled8 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler7 = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled8);
			if (isEnabled8)
			{
				bepInExErrorLogInterpolatedStringHandler7.AppendLiteral("[冰瓜女王] 添加究极植物失败：");
				bepInExErrorLogInterpolatedStringHandler7.AppendFormatted(ex8.Message);
			}
			log8.LogError(bepInExErrorLogInterpolatedStringHandler7);
			return;
		}
		try
		{
			CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)1770);
		}
		catch (Exception ex9)
		{
			ManualLogSource log9 = Log;
			bool isEnabled9 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler8 = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled9);
			if (isEnabled9)
			{
				bepInExErrorLogInterpolatedStringHandler8.AppendLiteral("[冰瓜女王] 设置植物类型失败：");
				bepInExErrorLogInterpolatedStringHandler8.AppendFormatted(ex9.Message);
			}
			log9.LogError(bepInExErrorLogInterpolatedStringHandler8);
			return;
		}
		try
		{
			CustomCore.AddPlantAlmanacStrings(1770, "冰瓜女王", "<color=#3D1400>作者：</color><color=#FF0000>梧萱梦汐X、文枭S、灵镰灭</color>\n<color=#3D1400>阳光消耗：</color><color=#FF0000>500</color>\n<color=#3D1400>攻击特性：</color><color=#FF0000>平射并投射冰瓜子弹，命中时赋予僵尸10点冻结值</color>");
		}
		catch (Exception ex10)
		{
			ManualLogSource log10 = Log;
			bool isEnabled10 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler9 = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled10);
			if (isEnabled10)
			{
				bepInExErrorLogInterpolatedStringHandler9.AppendLiteral("[冰瓜女王] 添加图鉴文本失败：");
				bepInExErrorLogInterpolatedStringHandler9.AppendFormatted(ex10.Message);
			}
			log10.LogError(bepInExErrorLogInterpolatedStringHandler9);
			return;
		}
		try
		{
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)1770);
		}
		catch (Exception ex11)
		{
			ManualLogSource log11 = Log;
			bool isEnabled11 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler10 = new BepInExErrorLogInterpolatedStringHandler(16, 1, ref isEnabled11);
			if (isEnabled11)
			{
				bepInExErrorLogInterpolatedStringHandler10.AppendLiteral("[冰瓜女王] 注册彩卡植物失败：");
				bepInExErrorLogInterpolatedStringHandler10.AppendFormatted(ex11.Message);
			}
			log11.LogError(bepInExErrorLogInterpolatedStringHandler10);
			return;
		}
		Log.LogInfo("[冰瓜女王] 注册完成，已注册为彩卡植物。");
	}

	private GameObject GetOrCreatePrefab()
	{
		try
		{
			GameObject gameObject = Resources.Load<GameObject>("WinterMelon");
			if (gameObject != null)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
				gameObject2.name = "WinterMelonQueenPrefab";
				gameObject2.tag = "Plant";
				return gameObject2;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(22, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 从Resources加载失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		try
		{
			Il2CppArrayBase<WinterMelon> il2CppArrayBase = UnityEngine.Object.FindObjectsOfType<WinterMelon>();
			if (il2CppArrayBase != null && il2CppArrayBase.Length > 0)
			{
				GameObject gameObject3 = UnityEngine.Object.Instantiate(((Component)(object)il2CppArrayBase[0]).gameObject);
				gameObject3.name = "WinterMelonQueenPrefab";
				gameObject3.tag = "Plant";
				return gameObject3;
			}
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler2 = new BepInExWarningLogInterpolatedStringHandler(17, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExWarningLogInterpolatedStringHandler2.AppendLiteral("[冰瓜女王] 从现有对象克隆失败：");
				bepInExWarningLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogWarning(bepInExWarningLogInterpolatedStringHandler2);
		}
		Log.LogWarning("[冰瓜女王] 无法获取WinterMelon预制体，创建基础GameObject。");
		GameObject gameObject4 = new GameObject("WinterMelonQueenPrefab");
		gameObject4.tag = "Plant";
		gameObject4.AddComponent<WinterMelon>();
		return gameObject4;
	}

	private GameObject GetOrCreatePreview()
	{
		try
		{
			GameObject gameObject = Resources.Load<GameObject>("WinterMelonPreview");
			if (gameObject != null)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject);
				gameObject2.name = "WinterMelonQueenPreview";
				gameObject2.tag = "Preview";
				return gameObject2;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(17, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[冰瓜女王] 加载预览预制体失败：");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
		return new GameObject("WinterMelonQueenPreview")
		{
			tag = "Preview"
		};
	}
}
