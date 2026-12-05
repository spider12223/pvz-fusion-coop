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

namespace DoominatorScaredyShroom.BepInEx;

[BepInPlugin("doominator.scaredyshroom", "DoominatorScaredyShroom", "1.0.0")]
public class Core : BasePlugin
{
	public const int PlantId = 5133;

	public const int AnimDoomFreezeValue = 1000;

	public const int AnimDoomHealthCap = 20000;

	public static ManualLogSource PluginLogger { get; private set; }

	public override void Load()
	{
		PluginLogger = Log;
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<DoominatorScaredyShroom>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "doominatorscaredyshroom" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[DoominatorScaredyShroom] 无法加载内嵌 AssetBundle：doominatorscaredyshroom");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("DoominatorScaredyShroomPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("DoominatorScaredyShroomPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[DoominatorScaredyShroom] AssetBundle 中缺少 DoominatorScaredyShroomPrefab / DoominatorScaredyShroomPreview");
			return;
		}
		CustomCore.RegisterCustomPlant<IceScaredyShroom, DoominatorScaredyShroom>(5133, asset, asset2, new List<(int, int)>
		{
			(1038, 1042),
			(1042, 1038)
		}, 0.1f, 0f, 150, 1000, 7.5f, 600);
		CustomCore.TypeMgrExtra.IsIcePlant.Add((PlantType)5133);
		CustomCore.AddPlantAlmanacStrings(5133, $"主宰者胆小菇（{5133}）", "僵尸越近，他缩得越快——可别小看这份胆怯：每一次把头埋进土里，生存的本钱反倒水涨船高。\n\n<color=#3D1400>作者：梧萱梦汐X</color>\n<color=#3D1400>伤害：</color><color=red>150/秒</color>\n<color=#3D1400>融合配方：</color><color=red>寒冰胆小菇 + 毁灭胆小菇</color>\n<color=#3D1400>特点：</color><color=#FF0000>韧性1000。害怕/死亡时：均在本格触发毁灭菇爆炸，对场上所有僵尸造成灰烬伤害（害怕按当前生命值造成伤害；死亡时若生命已为 0 则按生命上限计算伤害）并每人追加 " + 1000 + " 点冻结值。缩头后额外将生命变为「当前÷0.8」且不超过 " + 20000 + "</color>\n\n<color=#3D1400>他偷瞄着毁灭菇胆小菇和那些横冲直撞的狠角色，心里又羡又羞：「我也想吼一嗓子啊。」可念头刚起，茎秆先软了半截——凶狠这门课，他大概永远挂科。</color>");
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(38, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("[DoominatorScaredyShroom] 已加载，PlantID=");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(5133);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
	}
}
