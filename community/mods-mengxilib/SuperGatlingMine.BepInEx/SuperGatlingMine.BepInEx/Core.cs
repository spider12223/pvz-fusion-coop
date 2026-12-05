using Il2Cpp;
using MelonLoader;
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

namespace SuperGatlingMine.BepInEx;

[BepInPlugin("supergatling.mine", "SuperGatlingMine", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5137;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperGatlingMineBehaviour>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "supergatlingmine" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[SuperGatlingMine] 无法加载内嵌 AssetBundle：supergatlingmine");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("PeaMinePrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("PeaMinePreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[SuperGatlingMine] AssetBundle 中需包含 PeaMinePrefab、PeaMinePreview");
			return;
		}
		List<(int, int)> fusions = new List<(int, int)>
		{
			(1168, 4),
			(4, 1168)
		};
		CustomCore.RegisterCustomPlant<SuperSnowGatling, SuperGatlingMineBehaviour>(5137, asset, asset2, fusions, 1.5f, 0f, 60, 300, 50f, 625);
		if (!CustomCore.TypeMgrExtra.IsPotatoMine.Contains((PlantType)5137))
		{
			CustomCore.TypeMgrExtra.IsPotatoMine.Add((PlantType)5137);
		}
		CustomCore.AddPlantAlmanacStrings(5137, $"超级机枪土豆地雷（{5137}）", "<color=#3D1400>一次发射六颗土豆豌豆，有概率一次发射大量土豆豌豆</color>\n\n<color=#3D1400>作者：</color><color=red>梧萱梦汐X</color>\n<color=#3D1400>伤害：</color><color=red>60*6/1.5秒</color>\n<color=#3D1400>特点：</color><color=red> 有3%几率狂暴，散射大量土豆豌豆，出土后触发爆炸可复活；僵尸距离越近，射击速度越快，最高可达0.1秒发射一次</color>\n<color=#3D1400>融合配方：</color><color=red>土豆地雷 + 超级机枪射手</color>\n\n<color=#3D1400>「咔啦——」刚钻出泥土的小芽先抖了抖圆滚滚的洋芋壳，壳缝里迸出几点火星——那是藏在地下的土豆雷在打招呼！它歪着脑袋数了数远处的僵尸，茎秆「唰」地绷直，六根黑黢黢的枪管从叶瓣里探出来，枪口还沾着新鲜的泥土香，没错，他准备开启他的狂暴模式了~</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(31, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[SuperGatlingMine] 已加载，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5137);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
