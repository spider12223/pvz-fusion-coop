using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace DoomBigGatlingPea.BepInEx;

[BepInPlugin("DoomBigGatlingPea.BepInEx", "DoomBigGatlingPea", "1.0.0")]
public class Core : BasePlugin
{
	public override void Load()
	{
		new HarmonyLib.Harmony("DoomBigGatlingPea.BepInEx").PatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<DoomBigGatlingPea>();
		try
		{
			AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "doombiggatlingpea" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
			if (assetBundle == null)
			{
				Debug.LogError("AssetBundle is null! Check if the resource name matches.");
				return;
			}
			CustomCore.RegisterCustomPlant<BigGatling, DoomBigGatlingPea>(1949, assetBundle.GetAsset<GameObject>("DoomBigGatlingPeaPrefab"), assetBundle.GetAsset<GameObject>("DoomBigGatlingPeaPreview"), new List<(int, int)>
			{
				(927, 959),
				(959, 927)
			}, 0.1f, 0f, 500, 4000, 1f, 1000);
			CustomCore.AddFusion(1949, 927, 959);
			CustomCore.AddFusion(1949, 959, 927);
			GameObject asset = assetBundle.GetAsset<GameObject>("ProjectileDoomPea");
			CustomCore.RegisterCustomBullet<Bullet>((BulletType)DoomBigGatlingPea.BulletId, asset);
			GameObject asset2 = assetBundle.GetAsset<GameObject>("DoomParticles");
			CustomCore.RegisterCustomParticle((ParticleType)DoomBigGatlingPea.DoomParticles, asset2);
			GameObject asset3 = assetBundle.GetAsset<GameObject>("DoomEffect");
			CustomCore.RegisterCustomParticle((ParticleType)DoomBigGatlingPea.DoomEffect, asset3);
			GameObject asset4 = assetBundle.GetAsset<GameObject>("DoomSpark");
			CustomCore.RegisterCustomParticle((ParticleType)DoomBigGatlingPea.DoomSpark, asset4);
		}
		catch (Exception ex)
		{
			Debug.LogError("Failed to load AssetBundle: " + ex.Message);
			Debug.LogError("Stack trace: " + ex.StackTrace);
		}
		CustomCore.AddPlantAlmanacStrings(1949, "终极毁灭机枪炮台(1949)", "持续发射大量小毁灭菇.\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X（复刻）</color>\n<color=#3D1400>伤害：</color><color=red>500×3/0.1秒</color>\n<color=#3D1400>特点：</color><color=red>小毁灭菇概率造成全屏范围9999伤害的爆炸。</color>\n<color=#3D1400>融合配方：</color><color=red>究极机枪炮台+核爆樱桃</color>\n<color=#3D1400>\n\"恐惧最大的原因是火力不足。\"终极毁灭机枪炮台扔着毁灭菇，嘴里还不停说着。</color>");
	}
}
