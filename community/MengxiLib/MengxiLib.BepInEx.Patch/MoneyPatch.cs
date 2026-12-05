using Il2Cpp;
using MelonLoader;
using Il2CppCore;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(Money))]
public static class MoneyPatch
{
	[HarmonyPrefix]
	[HarmonyPatch("ReinforcePlant")]
	public static bool PreReinforcePlant(Money __instance, ref Plant plant)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		if (CustomCore.SuperSkills.ContainsKey(plant.thePlantType))
		{
			int num = CustomCore.SuperSkills[plant.thePlantType].Item1(plant);
			if (Board.Instance.theMoney < num)
			{
				InGameText.Instance.ShowText($"大招需要{num}金币", 5f, false, -400f);
				return false;
			}
			if (plant.SuperSkill())
			{
				CustomCore.SuperSkills[plant.thePlantType].Item2(plant);
				plant.AnimSuperShoot();
				__instance.UsedEvent(plant.thePlantColumn, plant.thePlantRow, num);
				__instance.OtherSuperSkill(plant);
			}
			return false;
		}
		return true;
	}
}
