using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace ScaredyZombieBox.BepInEx;

[BepInPlugin("inf75.scaredyzombiebox", "ScaredyZombieBox", "1.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		ClassInjector.RegisterTypeInIl2Cpp<ScaredyZombieBox>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "scaredyzombiebox" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<ScaredyShroom, ScaredyZombieBox>(8000, assetBundle.GetAsset<GameObject>("ScaredyZombieBoxPrefab"), assetBundle.GetAsset<GameObject>("ScaredyZombieBoxPreview"), new List<(int, int)>(1) { (250, 1024) }, 0.8f, 0f, 40, 300, 7.5f, 300);
		CustomCore.AddPlantAlmanacStrings(8000, "僵尸盒子胆小菇(8000)", "作者：梧萱梦汐X（适配）、听雨夜荷（适配）、infinite75\n发射孢子，害怕时会缩头并生成一个魅惑黄金盲盒。\n<color=#3D1400>贴图：@林秋AutumnLin </color>\n<color=#3D1400>伤害：</color><color=red>40</color>\n<color=#3D1400>融合配方：</color><color=red>僵尸礼盒+魅惑胆小菇(有序)</color>\n<color=#3D1400>每当礼物胆小菇缩头时，身后都会传来一阵嘲笑，“我们知道是你” 。但这次却没有了笑声，因为在他的周围，全是僵尸礼盒...</color>");
	}
}
