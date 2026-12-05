using Il2Cpp;
using MelonLoader;
using Il2CppAlmanacData;
using HarmonyLib;

namespace MegaSuperGatling.BepInEx;

[HarmonyPatch(typeof(AlmanacDataLoader))]
public static class AlmanacDataLoaderPatch
{
	private static bool init;

	[HarmonyPatch("LoadPlantData")]
	[HarmonyPostfix]
	public static void PostLoadPlantData()
	{
		if (!init)
		{
			PlantInfo val = AlmanacDataLoader.plantDatas[(PlantType)1168];
			val.info += "\n<color=#3D1400>词条1:</color><color=red>五阶升级：超级机枪射手的攻击力x10，每次发射有概率额外散射20发随机豌豆子弹</color>";
			PlantInfo val2 = AlmanacDataLoader.plantDatas[(PlantType)1165];
			val2.info += "\n<color=#3D1400>词条1:</color><color=red>五阶升级：寒冰超级机枪射手的攻击力x10，将发射冰锥，子弹首次击中目标时赋予1秒冻结，对冻结或者免疫寒冷的目标伤害x10</color>";
			PlantInfo val3 = AlmanacDataLoader.plantDatas[(PlantType)1271];
			val3.info += "\n<color=#3D1400>词条1:</color><color=red>五阶升级：三线超级机枪射手的攻击力x10，大招效果改为每0.02秒散射9颗伤害为3倍的豌豆</color>";
			init = true;
		}
	}
}
