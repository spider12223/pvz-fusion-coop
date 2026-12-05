using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace PlanternDoomShroom.BepInEx;

internal static class PlanternDoomShroomFieldEffect
{
	internal static void Apply(Plant sourcePlant)
	{
		if ((Object)(object)sourcePlant == null)
		{
			return;
		}
		Board val = (((Object)(object)((Entity)sourcePlant).board != null) ? ((Entity)sourcePlant).board : Board.Instance);
		if ((Object)(object)val == null)
		{
			return;
		}
		int thePlantColumn = sourcePlant.thePlantColumn;
		int thePlantRow = sourcePlant.thePlantRow;
		Vector2 vector = ((((Entity)sourcePlant).axis != null) ? ((Vector2)((Entity)sourcePlant).axis.position) : new Vector2(Lawnf.GetBoxXFromColumn(thePlantColumn), Lawnf.GetBoxYFromRow(thePlantRow, 5)));
		try
		{
			val.AddLightLevel(3);
		}
		catch
		{
		}
		try
		{
			if ((Object)(object)ScreenShine.Instance != null)
			{
				ScreenShine.Instance.StartEmit();
			}
		}
		catch
		{
		}
		PlanternDoomShroomGameState.ActivateExplosionEffects();
		PlanternFusionAttackBuff.ForceTick();
		PlanternDoomShroomFogUtil.EnablePermanentLanternFog(val);
		try
		{
			ScreenShake.TriggerShake(0.4f);
		}
		catch
		{
		}
		try
		{
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(98, (Vector3)vector, thePlantRow, true);
			GameAPP.PlaySound(41, 1.8f, 1f);
		}
		catch
		{
		}
		List<Zombie> zombieArray = val.zombieArray;
		if (zombieArray == null)
		{
			return;
		}
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val2 = zombieArray[i];
			if (!((Object)(object)val2 == null) && !val2.beforeDying)
			{
				try
				{
					val2.BodyTakeDamage(5400);
				}
				catch
				{
				}
			}
		}
	}
}
