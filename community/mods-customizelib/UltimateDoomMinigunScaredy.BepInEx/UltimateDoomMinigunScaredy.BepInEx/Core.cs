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

namespace UltimateDoomMinigunScaredy.BepInEx;

[BepInPlugin("salmon.ultimatedoomminigunscaredy", "UltimateDoomMinigunScaredy", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected I4, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected I4, but got Unknown
		//IL_00b9: Expected I4, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected I4, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected I4, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected I4, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected I4, but got Unknown
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly(), (string)null);
		ClassInjector.RegisterTypeInIl2Cpp<UltimateDoomMinigunScaredy>();
		Console.OutputEncoding = Encoding.UTF8;
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimatedoomminigunscaredy");
		CustomCore.RegisterCustomPlant<GatlingDoomScaredy, UltimateDoomMinigunScaredy>((int)UltimateDoomMinigunScaredy.PlantID, Extensions.GetAsset<GameObject>(assetBundle, "UltimateDoomMinigunScaredyPrefab"), Extensions.GetAsset<GameObject>(assetBundle, "UltimateDoomMinigunScaredyPreview"), new List<(int, int)>(), 0.5f, 0f, 300, 300, 90f, 1000);
		CustomCore.AddPlantAlmanacStrings((int)UltimateDoomMinigunScaredy.PlantID, $"究极速射毁灭机枪胆小菇({(int)UltimateDoomMinigunScaredy.PlantID})", "发射毁灭菇的加特林速射机枪胆小菇\n<color=#0000FF>毁灭机枪胆小菇的限定形态</color>\n\n<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n<color=#3D1400>使用条件：</color><color=red>①融合或转化毁灭机枪胆小菇时有2%概率变异\n②神秘模式\n*可使用胆小菇切回毁灭机枪胆小菇\n*可使用豌豆射手切换究极毁灭速射机枪</color>\n<color=#3D1400>伤害：</color><color=red>300/0.5秒</color>\n<color=#3D1400>特点：</color><color=red>①每攻击1次减少0.02秒攻击间隔，最低0.1秒\n②启动射击需要预热1秒\n③每次发射有5%概率发射大毁灭菇，每第16发为大毁灭菇\n④3x3范围内有僵尸会害怕自爆并释放毁灭菇效果</color>\n\n<color=#3D1400>究极毁灭速射机枪胆小菇经营着植物界最大的服装店，“一株植物，根据他的穿着就能看出他的性格或是爱好，我喜欢有个性的植物，他们勇敢又正义。”他曾荣获植物界服装设计绿叶奖，这是所有设计师们梦寐以求的奖项，每当有人问起，他总会说“不知道啊，我去参赛他们给我的～”</color>");
		CustomCore.TypeMgrExtra.LevelPlants.Add(UltimateDoomMinigunScaredy.PlantID, (CardLevel)5);
		CustomCore.AddFusion(930, (int)UltimateDoomMinigunScaredy.PlantID, 9);
		CustomCore.AddFusion(930, 9, (int)UltimateDoomMinigunScaredy.PlantID);
		CustomCore.AddFusion((int)UltimateDoomMinigunScaredy.PlantID, 1933, 9);
		CustomCore.AddFusion((int)UltimateDoomMinigunScaredy.PlantID, 9, 1933);
	}
}
