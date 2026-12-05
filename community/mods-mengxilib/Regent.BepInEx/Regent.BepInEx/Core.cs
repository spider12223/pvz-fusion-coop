using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace Regent.BepInEx;

[BepInPlugin("regent.bepinex", "Regent", "1.0.0")]
public class Core : BasePlugin
{
	public const int PLANT_ID = 5130;

	public static AssetBundle RegentBundle;

	public static GameObject RegentPrefab;

	public static GameObject RegentPreview;

	public static GameObject RegentBoomPrefab;

	public static GameObject RegentShieldPrefab;

	public static AudioClip RegentAttackClip;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<RegentComponent>();
		RegentBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "regent" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (RegentBundle == null)
		{
			return;
		}
		RegentPrefab = RegentBundle.GetAsset<GameObject>("RegentPrefab");
		RegentPreview = RegentBundle.GetAsset<GameObject>("RegentPreview");
		RegentBoomPrefab = RegentBundle.GetAsset<GameObject>("RegentBoom");
		RegentShieldPrefab = RegentBundle.GetAsset<GameObject>("RegentShield");
		RegentAttackClip = RegentBundle.GetAsset<AudioClip>("regentattackmusic");
		if (!(RegentPrefab == null) && !(RegentPreview == null))
		{
			RegentPrefab.transform.localScale = RegentPrefab.transform.localScale * 1.35f;
			RegentPreview.transform.localScale = RegentPreview.transform.localScale * 1.35f;
			CustomCore.RegisterCustomPlant<BigGatling, RegentComponent>(5130, RegentPrefab, RegentPreview, new List<(int, int)>(), 0f, 0f, 0, 16000, 25f, 1200);
			if (!CustomCore.TypeMgrExtra.IsNut.Contains((PlantType)5130))
			{
				CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5130);
			}
			if (!CustomCore.TypeMgrExtra.IsTallNut.Contains((PlantType)5130))
			{
				CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5130);
			}
			CustomCore.AddPlantAlmanacStrings(5130, "储君", "储君\n\n<color=#3D1400>价格：</color><color=red>1200</color>\n<color=#3D1400>韧性：</color><color=red>16000</color>\n<color=#3D1400>冷却：</color><color=red>25秒</color>\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>特点：</color>\n<color=red>①高大，防碾压</color>\n<color=red>②限伤8000</color>\n<color=red>③每5秒为自身回复8000护盾</color>\n<color=red>④每30秒进入攻击状态，攻击状态下每3秒锁定场上最靠左的僵尸，降下星辉打击</color>\n<color=red>⑤星辉打击对落点周围僵尸造成18000的爆炸伤害</color>\n");
			CustomCore.RegisterCustomCardToColorfulCards((PlantType)5130);
		}
	}
}
