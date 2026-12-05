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

namespace HealPot.BepInEx;

[BepInPlugin("inf75.healpot", "HealPot", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantID = 1717;

	public const int SolarPotID = 936;

	public const int CherryPotID = 1243;

	private const int PLANT_TOUGHNESS = 300;

	private const float PLANT_COOLDOWN = 7.5f;

	private const int PLANT_SUN_COST = 9999;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<HealPotComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "healpot" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[HealPot] 资源包 healpot 加载失败——请确认已正确配置 EmbeddedResource。");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("HealPotPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("HealPotPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[HealPot] 无法从 assetbundle 读取 HealPotPrefab/HealPotPreview，请检查资源名称。");
			return;
		}
		CustomCore.RegisterCustomPlant<Pot, HealPotComponent>(1717, asset, asset2, new List<(int, int)>
		{
			(936, 1243),
			(1243, 936)
		}, 0f, 0f, 0, 300, 7.5f, 9999);
		if (!CustomCore.TypeMgrExtra.IsPot.Contains((PlantType)1717))
		{
			CustomCore.TypeMgrExtra.IsPot.Add((PlantType)1717);
		}
		CustomCore.AddFusion(1717, 936, 1243);
		CustomCore.AddFusion(1717, 1243, 936);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)1717);
		string name = $"激光治疗盆 ({1717})";
		string description = "融合了太阳能花盆和樱桃花盆的治疗型花盆。\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橙源是咸鱼</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>融合配方：</color><color=red>太阳能花盆+ 樱桃花盆</color>\n\n<color=green>【特性】</color>\n1. 每秒对本格植物回复300点生命值\n2. 为本格植物增加50%攻击速度加成\n3. 每5秒生产50阳光和300金钱";
		CustomCore.AddPlantAlmanacStrings(1717, name, description);
		Log.LogInfo("[HealPot] 插件加载完成。");
	}
}
