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

namespace UltimateGlimmerCactus.BepInEx;

[BepInPlugin("inf75.ultimateglimmercactus", "UltimateGlimmerCactus", "1.0")]
public class Core : BasePlugin
{
	public const int PlantID = 1701;

	public static int Buff1Id { get; private set; } = -1;

	public static int Buff2Id { get; private set; } = -1;

	public override void Load()
	{
		HarmonyLib.Harmony.CreateAndPatchAll(System.Reflection.Assembly.GetExecutingAssembly());
		ClassInjector.RegisterTypeInIl2Cpp<UltimateGlimmerCactusComponent>();
		AssetBundle assetBundle = CustomCore.GetAssetBundle(System.Reflection.Assembly.GetExecutingAssembly(), "ultimateglimmercactus" + ((Application.platform == RuntimePlatform.Android) ? ".android" : ""));
		GameObject asset = assetBundle.GetAsset<GameObject>("UltimateGlimmerCactusPrefab");
		GameObject asset2 = assetBundle.GetAsset<GameObject>("UltimateGlimmerCactusPreview");
		if (asset == null)
		{
			Log.LogError("[UltimateGlimmerCactus] 预制体加载失败！");
			return;
		}
		if (asset2 == null)
		{
			Log.LogError("[UltimateGlimmerCactus] 预览图加载失败！");
			return;
		}
		CustomCore.RegisterCustomPlant<UltimateCactus, UltimateGlimmerCactusComponent>(1701, asset, asset2, new List<(int, int)>
		{
			(933, 949),
			(949, 933)
		}, 2f, 0f, 300, 300, 15f, 1000);
		CustomCore.TypeMgrExtra.IsPlantern.Add((PlantType)1701);
		Buff1Id = CustomCore.RegisterCustomBuff("幽光充能：每次攻击有4%开大,每次攻击都会使开大概率增加2%,每次开大会使下次开大概率增加2%,开大时额外增加全屏光照20级,持续5秒", (BuffType)1, () => Lawnf.GetPlantCount((PlantType)1701, Board.Instance) > 0, 0, (PlantType)1701, 1, 0);
		ManualLogSource log = Log;
		bool isEnabled = true;
		BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(41, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("UltimateGlimmerCactus: 词条1（幽光充能）注册成功，ID: ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Buff1Id);
		}
		log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		Buff2Id = CustomCore.RegisterCustomBuff("寒光锋芒：终极幽光仙人掌伤害*3,施加的冻结值*3", (BuffType)1, () => Lawnf.GetPlantCount((PlantType)1701, Board.Instance) > 0, 0, (PlantType)1701, 1, 0);
		ManualLogSource log2 = Log;
		bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(41, 1, ref isEnabled);
		if (isEnabled)
		{
			bepInExInfoLogInterpolatedStringHandler.AppendLiteral("UltimateGlimmerCactus: 词条2（寒光锋芒）注册成功，ID: ");
			bepInExInfoLogInterpolatedStringHandler.AppendFormatted(Buff2Id);
		}
		log2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
		string text = "终极幽光仙人掌\n";
		text += "融合了究极仙人掌和究极路灯花的力量，散发着极寒幽光的终极植物。\n\n";
		text += "<color=#3D1400>作者：</color><color=red>梧萱梦汐X、文枭S、挥刀不事灰刀</color>\n";
		text += "<color=#3D1400>融合配方: </color><color=red>究极仙人掌+究极路灯花</color>\n";
		text += "<color=#3D1400>血量: </color><color=red>300</color>\n";
		text += "<color=#3D1400>攻击力: </color><color=red>300*(光照等级+2)/2s</color>\n\n";
		text += "<color=#3D1400>特点: </color>\n";
		text += "<color=red>1. 种下后立刻开大:向前方发射极寒幽光对全屏僵尸造成7次伤害,每次伤害间隔0.1秒,伤害为300*(光照等级+3),并增加全屏光照10级,持续5秒</color>\n";
		text += "<color=red>2. 每2s发射一道可穿透无限单位的极寒幽光,伤害为300*(光照等级+2),为命中目标施加50冻结值,幽光对冻结目标造成四倍伤害,在目标血量≤60%时有概率将其转换为雪爪高冰果僵尸,并在原地产生一次极寒爆炸,对3*3的僵尸造成1800*全场光照等级的伤害并增加全场光照2级,持续5s,为范围内的目标施加50冻结值,若范围内的目标血量≤60%依然有概率将其转换为雪爪高冰果僵尸,再次触发极寒爆炸</color>\n";
		text += "<color=red>3. 每次攻击有2%的概率开大,每次开大会使下次开大概率增加1%,到达15%时再次开大使自身攻击力*2,持续10s,重置开大概率为2%,每次杀死目标都会增加0.2%开大率。开大时等待2秒后对全屏僵尸造成7次伤害,每次伤害间隔0.1秒,伤害为300*(光照等级+3),并增加全屏光照10级,持续5秒</color>\n";
		text += "<color=red>4. 植物在场时所有空军无法存活</color>\n";
		text += "<color=red>5. 死亡后冻结全屏僵尸并增加光照等级20级,持续5秒</color>\n";
		text += "<color=red>6. 能够为3*3范围的同类添加2点光照等级</color>\n\n";
		text += "<color=#3D1400>词条：</color>\n";
		text += "<color=#0080FF>词条1:幽光充能</color><color=red>:每次攻击有4%开大,每次攻击都会使开大概率增加2%,每次开大会使下次开大概率增加2%,开大时额外增加全屏光照20级,持续5秒</color>\n";
		text += "<color=#0080FF>词条2:寒光锋芒</color><color=red>:终极幽光仙人掌伤害*3,施加的冻结值*3</color>\n";
		CustomCore.AddPlantAlmanacStrings(1701, "终极幽光仙人掌", text);
	}
}
