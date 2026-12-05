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

namespace CherryTallNut.BepInEx;

[BepInPlugin("inf75.cherrytallnut", "CherryTallNut", "1.0.0")]
public class Core : BasePlugin
{
	public static ManualLogSource Logger { get; private set; }

	public override void Load()
	{
		Logger = Log;
		try
		{
			new HarmonyLib.Harmony("inf75.cherrytallnut").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
			Log.LogInfo("[CherryTallNut] Harmony 补丁已注册");
		}
		catch (Exception t)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[CherryTallNut] Harmony 补丁注册失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(t);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
			return;
		}
		try
		{
			ClassInjector.RegisterTypeInIl2Cpp<CherryTallNut>();
		}
		catch (Exception t2)
		{
			ManualLogSource log2 = Log;
			bool isEnabled2 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled2);
			if (isEnabled2)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[CherryTallNut] IL2CPP 类型注册失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(t2);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
			return;
		}
		try
		{
			RegisterPlant();
			Log.LogInfo("[CherryTallNut] 插件加载完成");
		}
		catch (Exception t3)
		{
			ManualLogSource log3 = Log;
			bool isEnabled3 = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(21, 1, ref isEnabled3);
			if (isEnabled3)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[CherryTallNut] 注册失败：");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(t3);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler3);
		}
	}

	private void RegisterPlant()
	{
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "cherrytallnut" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			throw new Exception("无法加载 AssetBundle：cherrytallnut（请确认资源文件已嵌入工程）");
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("CherryTallNutPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("CherryTallNutPreview");
		if (asset == null || asset2 == null)
		{
			throw new Exception("AssetBundle 中缺少 CherryTallNutPrefab / CherryTallNutPreview");
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1027, 2),
			(1003, 1027),
			(1027, 1003)
		};
		CustomCore.RegisterCustomPlant<CherryNut, CherryTallNut>(CherryTallNut.PlantID, asset, asset2, fusions, 0f, 0f, 0, 8000, 0f, 0);
		try
		{
			CustomCore.TypeMgrExtra.IsNut.Add((PlantType)CherryTallNut.PlantID);
			CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)CherryTallNut.PlantID);
		}
		catch
		{
		}
		try
		{
			CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)CherryTallNut.PlantID, (Action<Plant>)((Plant plant) =>
			{
				try
				{
					if (!((UnityEngine.Object)(object)plant == null))
					{
						int thePlantMaxHealth = plant.thePlantMaxHealth;
						int thePlantHealth = plant.thePlantHealth;
						int num = 1000;
						int num2 = thePlantHealth + num;
						if (thePlantMaxHealth > 0 && num2 > thePlantMaxHealth)
						{
							num2 = thePlantMaxHealth;
						}
						plant.thePlantHealth = num2;
						try
						{
							plant.UpdateText();
							return;
						}
						catch
						{
							return;
						}
					}
				}
				catch
				{
				}
			}));
		}
		catch
		{
		}
		try
		{
			CustomCore.RegisterCustomUseFertilizeOnPlantEvent((PlantType)1003, (PlantType)CherryTallNut.PlantID);
		}
		catch
		{
		}
		int plantID = CherryTallNut.PlantID;
		string name = $"樱桃高坚果({plantID})";
		CustomCore.AddPlantAlmanacStrings(plantID, name, "\n\n<color=#3D1400>作者：梧萱梦汐X、MC屑鱼、碧蓝天空berateiron</color>\n<color=#3D1400>韧性：</color><color=red>8000</color>\n<color=#3D1400>特点：</color>\n<color=red>①免疫碾压。</color>\n<color=red>②每隔5秒释放一次樱桃爆炸；场上每增加1只僵尸，间隔减少0.05秒，最快0.3秒。</color>\n<color=red>③生命值降至2/3与1/3时，额外触发一次樱桃爆炸。</color>\n<color=red>④当任意樱桃爆炸在其3×3范围内触发时，回复1000。</color>\n<color=red>⑤使用肥料回复1000。</color>\n\n<color=#3D1400>{煮波灵感枯竭，不如去找本尊要一个吧}</color>");
	}
}
