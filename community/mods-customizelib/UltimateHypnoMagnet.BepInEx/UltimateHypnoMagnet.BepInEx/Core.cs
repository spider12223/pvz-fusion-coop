using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace UltimateHypnoMagnet.BepInEx;

[BepInPlugin("salmon.ultimatehypnomagnet", "UltimateHypnoMagnet", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<UltimateHypnoMagnet>();
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatehypnomagnet");
		CustomCore.RegisterCustomPlant<UltimateMagnet, UltimateHypnoMagnet>(((ID)(UltimateHypnoMagnet.PlantID)), Extensions.GetAsset<GameObject>(assetBundle, "UltimateHypnoMagnetPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "UltimateHypnoMagnetPreview"), new List<(int, int)>
		{
			(944, 8),
			(8, 944)
		}, 0.5f, 0f, 300, 300, 0f, 450);
		CustomCore.TypeMgrExtra.IsMagnetPlants.Add(((ID)(UltimateHypnoMagnet.PlantID)));
		CustomCore.AddFusion(944, ((ID)(UltimateHypnoMagnet.PlantID)), 2);
		CustomCore.AddFusion(944, 2, ((ID)(UltimateHypnoMagnet.PlantID)));
		int num = ((ID)(UltimateHypnoMagnet.PlantID));
		CustomCore.AddPlantAlmanacStrings(num, $"魅惑磁力菇王({((ID)(UltimateHypnoMagnet.PlantID))})", "磁性极强，快速吸引铁器并将其转化为对应的魅惑僵尸。\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>转换配方：</color><color=red>樱桃炸弹←→魅惑菇</color>\n<color=#3D1400>特点：</color><color=red>磁力菇王亚种。拥有磁力菇王和魅惑磁力菇的特点，吸取间隔为0.5秒，吸取铁器3秒后转化为对应魅惑僵尸，每0.5秒额外伤害吸取范围内所有的橄榄三叉戟类僵尸或黑橄榄类僵尸。</color>\n<color=#3D1400>词条1：</color><color=red>电磁涡轮：吸取半径翻倍。</color>\n<color=#3D1400>词条2：</color><color=red>万磁王：一次性可吸3个铁器，且召唤的僵尸血量和啃咬伤害+300%。</color>\n<color=#3D1400>词条3：</color><color=red>精兵强将：魅惑磁力菇王将召唤随机究极僵尸。</color>\n\n<color=#3D1400>作为植物界的“大魔术师”，魅惑磁力菇王最精湛的演技就是将铁器变成僵尸，不过被召唤的僵尸都以奇怪的姿势瘫在了舞台上。</color>");
		IEnumerator enumerator = Enum.GetValues(typeof(BucketType)).GetEnumerator();
		while (enumerator.MoveNext())
		{
			BucketType bucketType = (BucketType)enumerator.Current;
			CustomCore.RegisterCustomUseItemOnPlantEvent(((ID)(UltimateHypnoMagnet.PlantID)), bucketType, (Action<Plant>)((Plant plant) =>
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				if ((Object)(object)plant != (Object)null && plant.thePlantType == ((ID)(UltimateHypnoMagnet.PlantID)))
				{
					UltimateHypnoMagnet component = ((Component)plant).GetComponent<UltimateHypnoMagnet>();
					component.SpawnZombie(bucketType);
				}
			}));
		}
	}
}
