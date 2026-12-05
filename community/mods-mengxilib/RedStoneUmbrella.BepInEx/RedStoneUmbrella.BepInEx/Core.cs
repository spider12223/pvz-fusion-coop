using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace RedStoneUmbrella.BepInEx;

[BepInPlugin("inf75.redstoneumbrella", "RedStoneUmbrella", "1.0.0")]
public class Core : BasePlugin
{
	public const int RedStoneBlockId = 5121;

	public const float StarApproachRadius = 2f;

	public const float StarApproachCheckInterval = 0.1f;

	public const float StarVisionMultiplier = 2f;

	public const int RedStoneRepeaterId = 5122;

	public const int RedStoneUmbrellaId = 5123;

	public const int RedEmeraldUmbrellaId = 923;

	public new static ManualLogSource Log { get; private set; }

	public override void Load()
	{
		Log = base.Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<RedStoneUmbrellaComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<RedStoneBlockComponent>();
		ClassInjector.RegisterTypeInIl2Cpp<RedStoneRepeaterComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "redstoneumbrella" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		CustomCore.RegisterCustomPlant<WallNut, RedStoneBlockComponent>(5121, assetBundle.GetAsset<GameObject>("RedStonePrefab"), assetBundle.GetAsset<GameObject>("RedStonePreview"), new List<(int, int)>(), 0f, 0f, 0, 10000, 30f, 300);
		CustomCore.RegisterCustomPlant<WallNut, RedStoneRepeaterComponent>(5122, assetBundle.GetAsset<GameObject>("RepeaterPrefab"), assetBundle.GetAsset<GameObject>("RepeaterPreview"), new List<(int, int)>(), 0f, 0f, 0, 300, 15f, 150);
		CustomCore.RegisterCustomPlant<RedEmeraldUmbrella, RedStoneUmbrellaComponent>(5123, assetBundle.GetAsset<GameObject>("RedStoneUmbrellaPrefab"), assetBundle.GetAsset<GameObject>("RedStoneUmbrellaPreview"), new List<(int, int)>
		{
			(923, 5121),
			(5121, 923)
		}, 0f, 0f, 100, 40000, 15f, 1000);
		CustomCore.RegisterCustomCardToColorfulCards((PlantType)5121);
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5121);
		CustomCore.TypeMgrExtra.IsTallNut.Add((PlantType)5121);
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5122);
		CustomCore.TypeMgrExtra.IsNut.Add((PlantType)5123);
		CustomCore.TypeMgrExtra.UmbrellaPlants.Add((PlantType)5123);
		if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)5121))
		{
			CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)5121);
		}
		if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)5122))
		{
			CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)5122);
		}
		if (!CustomCore.TypeMgrExtra.IsMagnetPlants.Contains((PlantType)5123))
		{
			CustomCore.TypeMgrExtra.IsMagnetPlants.Add((PlantType)5123);
		}
		CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)5121);
		CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)5122);
		CustomCore.TypeMgrExtra.UncrashablePlants.Add((PlantType)5123);
		CustomCore.RegisterSuperSkill(5123, (Plant _) => 1000, RedStoneMechanics.CastSuper);
		CustomCore.AddPlantAlmanacStrings(5121, $"红石块({5121})", "红石块\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、铭师呀</color>\n<color=#3D1400>价格：</color><color=red>300</color>\n<color=#3D1400>韧性：</color><color=red>10000</color>\n<color=#3D1400>冷却：</color><color=red>30秒</color>\n\n<color=#3D1400>特性：</color>\n<color=red>①坚果类，磁力植物，高大植物，免疫碾压。</color>\n<color=red>②限伤8000，场上所有红石块共同分摊承受伤害。</color>\n<color=red>③彩卡植物。</color>\n");
		CustomCore.AddPlantAlmanacStrings(5122, $"红石中继器({5122})", "红石中继器\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、铭师呀</color>\n<color=#3D1400>价格：</color><color=red>150</color>\n<color=#3D1400>韧性：</color><color=red>300</color>\n<color=#3D1400>冷却：</color><color=red>15秒</color>\n\n<color=#3D1400>特性：</color>\n<color=red>①坚果类，磁力植物，低矮植物，免疫碾压。</color>\n<color=red>②死亡后在自身3x3范围内对僵尸造成2000点真伤。</color>\n<color=red>③死亡后掉落3枚钱币。</color>\n");
		CustomCore.AddPlantAlmanacStrings(5123, $"红石伞({5123})", "红石伞\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X、铭师呀</color>\n<color=#3D1400>价格：</color><color=red>1000</color>\n<color=#3D1400>韧性：</color><color=red>40000</color>\n<color=#3D1400>冷却：</color><color=red>15秒</color>\n\n<color=#3D1400>融合配方：</color><color=red>红宝石伞+ 红石块</color>\n\n<color=#3D1400>特性：</color>\n<color=red>①伞类，左右弹取范围增大一倍，磁力植物，使用西瓜反弹僵尸子弹与投射物，索敌上下两行最靠近左边的僵尸，可吃菜盆增益。</color>\n<color=red>②反弹掉落：反弹时有1%概率掉落红石块卡片。</color>\n<color=red>④免疫碾压，限伤1000，每秒最多承受1000伤害。</color>\n\n<color=#3D1400>磁力链接：</color><color=red>与周围铁磁植物形成磁链，同链植物互相联动。</color>\n\n<color=#3D1400>大招：</color>\n<color=red>消耗1000金币，无冷却。</color>\n\n<color=red>①治愈磁链：将同一磁链内所有植物回满韧性。</color>\n<color=red>②转化低血僵尸：当僵尸生命值低于50%时，会在死亡后于原地生成红石中继器。</color>\n\n<color=#3D1400>星辉：</color><color=red>种植时有" + 10 + "%概率为星辉。\n星辉下弹取范围翻倍，僵尸靠近时自动免费释放大招（效果同金币大招，无冷却）。</color>\n");
	}
}
