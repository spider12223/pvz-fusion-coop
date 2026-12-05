using Il2Cpp;
using MelonLoader;
using System;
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

namespace SuperHelmetGatling.BepInEx;

[BepInPlugin("inf75.superhelmetgatling", "SuperHelmetGatling", "1.0")]
public class Core : BasePlugin
{
	public static AssetBundle assetBundle;

	public const int SUPER_HELMET_GATLING_ID = 4079;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<SuperHelmetGatlingComponent>();
		assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "superhelmetgatling" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		if (assetBundle == null)
		{
			Log.LogError("[SuperHelmetGatling] 资源包 superhelmetgatling 加载失败");
			return;
		}
		GameObject asset = assetBundle.GetAsset<GameObject>("SuperHelmetGatlingPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("SuperHelmetGatlingPreview");
		if (asset == null || asset2 == null)
		{
			Log.LogError("[SuperHelmetGatling] 无法从superhelmetgatling assetbundle中读取SuperHelmetGatlingPrefab或SuperHelmetGatlingPreview");
			return;
		}
		CustomCore.RegisterCustomPlant<SuperSnowGatling, SuperHelmetGatlingComponent>(4079, asset, asset2, new List<(int, int)>
		{
			(1168, 225),
			(225, 1168)
		}, 1.5f, 0f, 80, 3000, 0f, 0);
		Log.LogInfo("[SuperHelmetGatling] 植物注册完成（铁植物特性需要在游戏内验证）");
		try
		{
			CustomCore.AddPlantAlmanacStrings(4079, "超级橄榄机枪射手", "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、橄榄TeTo、碧蓝天空</color>\n<color=#3D1400>韧性：</color><color=red>3000</color>\n<color=#3D1400>伤害：</color><color=red>80×6/1.5秒</color>\n<color=#3D1400>特点：</color>\n<color=red>①铁植物</color>\n<color=red>②攻击发射铁豌豆</color>\n<color=red>③每第三发会发射红橄榄豌豆</color>\n<color=red>④红橄榄豌豆仅对橄榄类（红黑橄榄类等）僵尸生效：命中红黑橄榄类僵尸后造成伤害并使其恐惧调头逃跑；命中非橄榄类僵尸时只会造成伤害</color>\n<color=red>⑤攻击有2%概率释放大招：额外每0.02秒散射3颗子弹，持续5秒</color>\n\n<color=#3D1400>融合配方：</color>\n<color=red>超级机枪射手 + 橄榄帽 → 超级橄榄机枪射手</color>");
			Log.LogInfo("[SuperHelmetGatling] 图鉴文本注册成功");
		}
		catch (Exception ex)
		{
			ManualLogSource log = Log;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(31, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[SuperHelmetGatling] 添加图鉴文本失败：");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
			}
			log.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
		Log.LogInfo("[SuperHelmetGatling] 注册完成");
	}
}
