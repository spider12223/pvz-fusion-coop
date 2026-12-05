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
using UnityEngine;

namespace IceSniperBepInEx;

[BepInPlugin("salmon.icesniperpea", "IceSniperPea", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		Console.OutputEncoding = Encoding.UTF8;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<IceSniper>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "icesniper");
		List<(int, int)> list = new List<(int, int)>
		{
			(1109, 10),
			(10, 1109),
			(1165, 0),
			(0, 1165)
		};
		CustomCore.RegisterCustomPlant<SniperPea, IceSniper>(IceSniper.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "IceSniperPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "IceSniperPreview"), list, 3f, 0f, 300, 300, 0f, 675);
		CustomCore.AddPlantAlmanacStrings(IceSniper.PlantID, "寒冰狙击豌豆(" + IceSniper.PlantID + ")", "定期狙击一只僵尸，造成高额伤害并施加减速效果\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>伤害：</color><color=red>300/3秒</color>\n<color=#3D1400>特点：</color><color=red>特点同狙击射手，每次攻击为目标僵尸累积75点冻结值和15秒减速，每6次狙击对目标僵尸造成100万伤害，可以与超级寒冰机枪射手相转化</color>\n<color=#3D1400>融合配方：</color><color=red>狙击射手+寒冰菇</color>\n<color=#3D1400>转换配方：</color><color=red>豌豆射手←→豌豆射手</color>\n\n<color=#3D1400>“时间热寂观测站”前首席计量员。它说10秒不是冻结，是给僵尸的怀表上了发条——往回调的！6次‘绝对零度收据’？嘘——别数，那是宇宙在它算盘上打了个寒颤！警告：请勿在易碎草坪、热血哲学家或试图计算自己熵值的僵尸面前种植… 毕竟，它射出的不是豌豆，是讣告——温度计当笔写的，且不接受体温复议（包括临终忏悔）。</color>");
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)IceSniper.PlantID);
		CustomCore.AddFusion(1165, IceSniper.PlantID, 0);
		CustomCore.AddFusion(1165, 0, IceSniper.PlantID);
	}
}
