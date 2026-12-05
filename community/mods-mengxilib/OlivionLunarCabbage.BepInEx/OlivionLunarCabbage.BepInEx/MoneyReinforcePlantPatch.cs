using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace OlivionLunarCabbage.BepInEx;

[HarmonyPatch(typeof(Money), "ReinforcePlant")]
public static class MoneyReinforcePlantPatch
{
	[HarmonyPrefix]
	public static bool Prefix(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != OblivionLunarCabbageComponent.PlantID)
		{
			return true;
		}
		try
		{
			int num = 4000;
			if (Board.Instance.theMoney < num)
			{
				return false;
			}
			try
			{
				((Entity)plant).anim.SetTrigger("super");
			}
			catch
			{
			}
			OblivionLunarCabbageComponent.ShootBulletsToAllZombies(plant);
			OblivionLunarCabbageComponent.SummonMoon(((Entity)plant).board);
			plant.flashCountDown = 2f;
			plant.Recover((float)plant.thePlantMaxHealth, (DamageType)0, true, false);
			if (plant.shoot != null)
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(69, plant.shoot.position, plant.thePlantRow, true);
			}
			GameAPP.PlaySound(66, 0.5f, 1f);
			Board instance = Board.Instance;
			instance.theMoney -= num;
			Core instance2 = Core.Instance;
			if (instance2 != null)
			{
				ManualLogSource log = instance2.Log;
				bool isEnabled = true;
				BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(33, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 大招执行完成，消耗");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(num);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("金钱");
				}
				log.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex)
		{
			Core instance3 = Core.Instance;
			if (instance3 != null)
			{
				ManualLogSource log2 = instance3.Log;
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(30, 1, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("OblivionLunarCabbage: 大招执行失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
		return false;
	}
}
