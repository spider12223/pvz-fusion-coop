using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MoneyGatlingPea;

[BepInPlugin("MoneyGatlingPea", "MoneyGatlingPea", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<SilverGatlingPea>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "silvergatlingpea");
		CustomCore.RegisterCustomPlant<SnowPeaShooter, SilverGatlingPea>(SilverGatlingPea.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "SilverGatlingPeaPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "SilverGatlingPeaPreview"), new System.Collections.Generic.List<(int, int)>
		{
			(1032, 31),
			(31, 1032)
		}, 1.5f, 0f, 250, 300, 20f, 250);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)SilverGatlingPea.PlantID);
		CustomCore.AddPlantAlmanacStrings(SilverGatlingPea.PlantID, "银币机枪射手(" + SilverGatlingPea.PlantID + ")", "一次发射四颗银币。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>250×4/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>免疫沉默，发射的银币击中僵尸可获得10金钱。</color>\n<color=#3D1400>融合配方:</color><color=red>机枪射手+金盏花</color>\n\n<color=#3D1400>银币机枪射手虽然花钱大手大脚，但是偶尔也会偷偷往家里带点钱回来~</color>\n");
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<GoldGatlingPea>();
		AssetBundle assetBundle2 = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "goldgatlingpea");
		CustomCore.RegisterCustomPlant<SnowPeaShooter, GoldGatlingPea>(GoldGatlingPea.PlantID, Extensions.GetAsset<GameObject>(assetBundle2, "GoldGatlingPeaPrefab"), Extensions.GetAsset<GameObject>(assetBundle2, "GoldGatlingPeaPreview"), new System.Collections.Generic.List<(int, int)>
		{
			(1032, 1140),
			(1140, 1032)
		}, 1.5f, 0f, 500, 300, 20f, 500);
		CustomCore.TypeMgrExtra.IsFirePlant.Add((PlantType)GoldGatlingPea.PlantID);
		CustomCore.RegisterSuperSkill(-2013, (Func<Plant, int>)((Plant plant) => 3000), (Action<Plant>)((Plant plant) =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			plant.Die((Plant.DieReason)0);
			CreatePlant.Instance.SetPlant(plant.thePlantColumn, plant.thePlantRow, (PlantType)(-2014), (Plant)null, default(Vector2), false, true, (Plant)null);
			var enumerator = Board.Instance.zombieArray.GetEnumerator();
			while (enumerator.MoveNext())
			{
				Zombie current = enumerator.Current;
				if ((Object)(object)current != (Object)null)
				{
					current.SetPoison(1E+19f);
				}
			}
		}), 1000);
		CustomCore.RegisterSuperSkill(-2014, (Func<Plant, int>)((Plant plant) => 3000), (Action<Plant>)((Plant plant) =>
		{
			GoldGatlingPea goldGatlingPea = default;
			if (((Component)plant).gameObject.TryGetComponent<GoldGatlingPea>(out goldGatlingPea))
			{
				var enumerator = Board.Instance.zombieArray.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Zombie current = enumerator.Current;
					if ((Object)(object)current != (Object)null)
					{
						current.SetPoison(1E+19f);
					}
				}
			}
		}), 1000);
		CustomCore.AddPlantAlmanacStrings(GoldGatlingPea.PlantID, "金币机枪射手(" + GoldGatlingPea.PlantID + ")", "一次发射四颗金币。\n\n<color=#3D1400>作者:</color><color=red>慕容孤晴</color>\n<color=#3D1400>伤害:</color><color=red>500×4/1.5秒</color>\n<color=#3D1400>特点:</color><color=red>免疫沉默，发射的金币击中僵尸可获得30金钱。</color>\n<color=#3D1400>融合配方:</color><color=red>机枪射手+双子金盏花/银币机枪射手+金盏花</color>\n<color=#3D1400>升级消耗:</color><color=red>3000金钱，附赠一次大招。</color>\n<color=#3D1400>大招:</color><color=red>消耗3000金钱，冷却2秒。回复1倍韧性血量，对全场僵尸永久赋予1层中毒状态(铜臭，可叠加)。</color>\n\n<color=#3D1400>金币机枪射手和银币机枪射手是好兄弟，不过它带回家的钱要比银币机枪射手多。</color>\n");
		CustomCore.AddFusion(-2014, 31, -2013);
		CustomCore.AddFusion(-2014, -2013, 31);
	}
}
