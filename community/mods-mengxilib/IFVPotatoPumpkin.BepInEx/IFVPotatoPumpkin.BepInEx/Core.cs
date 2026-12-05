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

namespace IFVPotatoPumpkin.BepInEx;

[BepInPlugin("inf75.ifvpotatopumpkin", "IFVPotatoPumpkin", "1.0")]
public class Core : BasePlugin
{
	public static AssetBundle assetBundle;

	public const int IFV_POTATO_PUMPKIN_ID = 1791;

	public const int IFV_PUMPKIN_ID = 935;

	public const int POTATO_MINE_ID = 4;

	public const int MAGNET_SHROOM_ID = 25;

	public override void Load()
	{
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<IFVPotatoPumpkinComponent>();
		assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ifvpotatopumpkin" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[IFVPotatoPumpkin] 资源包 ifvpotatopumpkin 加载失败");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("IFVPotatoPumpkinPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("IFVPotatoPumpkinPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[IFVPotatoPumpkin] 无法从ifvpotatopumpkin assetbundle中读取IFVPotatoPumpkinPrefab或IFVPotatoPumpkinPreview");
			return;
		}
		IFVPotatoPumpkinVisualHelper.PreparePrefab(asset);
		CustomCore.RegisterCustomPlant<IFVPumpkin, IFVPotatoPumpkinComponent>(1791, asset, asset2, new List<(int, int)>
		{
			(935, 4),
			(4, 935)
		}, 0f, 0f, 0, 8000, 0f, 0);
		bool isEnabled = true;
		try
		{
			if (!CustomCore.TypeMgrExtra.IsPumpkin.Contains((PlantType)1791))
			{
				CustomCore.TypeMgrExtra.IsPumpkin.Add((PlantType)1791);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[IFVPotatoPumpkin] 注册南瓜类别失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		try
		{
			if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)1791))
			{
				CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)1791);
			}
			Log.LogInfo("[IFVPotatoPumpkin] 磁力植物类别注册成功");
		}
		catch (Exception ex2)
		{
			ManualLogSource log2 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler2 = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler2.AppendLiteral("[IFVPotatoPumpkin] 注册磁力植物类别失败：");
				bepInExErrorLogInterpolatedStringHandler2.AppendFormatted(ex2.Message);
			}
			log2.LogError(bepInExErrorLogInterpolatedStringHandler2);
		}
		try
		{
			CustomCore.AddFusion(935, 1791, 25);
			CustomCore.AddFusion(935, 25, 1791);
		}
		catch (Exception ex3)
		{
			ManualLogSource log3 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler3 = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler3.AppendLiteral("[IFVPotatoPumpkin] 注册融合配方失败：");
				bepInExErrorLogInterpolatedStringHandler3.AppendFormatted(ex3.Message);
			}
			log3.LogError(bepInExErrorLogInterpolatedStringHandler3);
		}
		try
		{
			foreach (BucketType value in Enum.GetValues(typeof(BucketType)))
			{
				CustomCore.RegisterCustomUseItemOnPlantEvent((PlantType)1791, value, (Action<Plant>)((Plant plant) =>
				{
					try
					{
						if ((UnityEngine.Object)(object)plant != null && !plant.isCrashed)
						{
							plant.Recover(8000f, (DamageType)0, true, false);
							plant.UpdateText();
						}
					}
					catch (Exception ex6)
					{
						ManualLogSource log6 = Log;
						bool isEnabled2 = true;
						BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler6 = new BepInExErrorLogInterpolatedStringHandler(28, 1, ref isEnabled2);
						if (isEnabled2)
						{
							bepInExErrorLogInterpolatedStringHandler6.AppendLiteral("[IFVPotatoPumpkin] 铁器回血事件错误：");
							bepInExErrorLogInterpolatedStringHandler6.AppendFormatted(ex6.Message);
						}
						log6.LogError(bepInExErrorLogInterpolatedStringHandler6);
					}
				}));
			}
			Log.LogInfo("[IFVPotatoPumpkin] 铁器回血事件注册成功");
		}
		catch (Exception ex4)
		{
			ManualLogSource log4 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler4 = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler4.AppendLiteral("[IFVPotatoPumpkin] 注册铁器回血事件失败：");
				bepInExErrorLogInterpolatedStringHandler4.AppendFormatted(ex4.Message);
			}
			log4.LogError(bepInExErrorLogInterpolatedStringHandler4);
		}
		try
		{
			CustomCore.AddPlantAlmanacStrings(1791, "潜伏南瓜", "融合配方：多功能南瓜 + 土豆雷\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X（废稿纪念）</color>\n\n<color=#3D1400>韧性：</color><color=red>8000</color>\n<color=#3D1400>特点：</color>\n<color=red>①免疫小丑爆炸，可以让矿工提前出土，免疫矿工挖掘，可以使用铁器回血（回满血）</color>\n<color=red>②属于低矮植物，无法抵挡子弹（土豆南瓜内非低矮植物会被打到）</color>\n<color=red>③每次损伤时发生小范围爆炸对僵尸造成500点伤害</color>\n<color=red>④血量首次低于某个损伤点（2/3倍韧性、1/3倍韧性）时和死亡时，释放1800伤害的土豆雷爆炸</color>\n<color=red>⑤每个磁力链接的植物为其增加10%的减伤，最高90%</color>\n\n<color=#3D1400>融合配方：</color>\n<color=red>多功能南瓜+ 土豆雷 → 潜伏南瓜</color>\n<color=red>潜伏南瓜 + 磁力菇 → 多功能南瓜</color>");
			Log.LogInfo("[IFVPotatoPumpkin] 图鉴文本注册成功");
		}
		catch (Exception ex5)
		{
			ManualLogSource log5 = Log;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler5 = new BepInExErrorLogInterpolatedStringHandler(29, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler5.AppendLiteral("[IFVPotatoPumpkin] 添加图鉴文本失败：");
				bepInExErrorLogInterpolatedStringHandler5.AppendFormatted(ex5.Message);
				bepInExErrorLogInterpolatedStringHandler5.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler5.AppendFormatted(ex5.StackTrace);
			}
			log5.LogError(bepInExErrorLogInterpolatedStringHandler5);
		}
		Log.LogInfo("[IFVPotatoPumpkin] 注册完成");
	}
}
