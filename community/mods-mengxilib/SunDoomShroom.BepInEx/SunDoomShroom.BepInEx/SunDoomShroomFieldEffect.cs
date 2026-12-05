using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace SunDoomShroom.BepInEx;

internal static class SunDoomShroomFieldEffect
{
	internal static void Apply(Plant sourcePlant)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)sourcePlant == null)
		{
			return;
		}
		Board val = (((Object)(object)((Entity)sourcePlant).board != null) ? ((Entity)sourcePlant).board : Board.Instance);
		if ((Object)(object)val == null)
		{
			return;
		}
		PlantType fromType = (PlantType)5162;
		int thePlantColumn = sourcePlant.thePlantColumn;
		int thePlantRow = sourcePlant.thePlantRow;
		Vector2 vector = ((((Entity)sourcePlant).axis != null) ? ((Vector2)((Entity)sourcePlant).axis.position) : new Vector2(Lawnf.GetBoxXFromColumn(thePlantColumn), Lawnf.GetBoxYFromRow(thePlantRow, 5)));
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
		DropBigSunAtZombies(val);
		DamageAllZombies(val, fromType);
		SunDoomShroomProducerBuff.HalveBoardProducerIntervals();
	}

	private static void DamageAllZombies(Board board, PlantType fromType)
	{
		Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = board.zombieArray;
		if (zombieArray == null)
		{
			return;
		}
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val = zombieArray[i];
			if (!((Object)(object)val == null) && !val.beforeDying)
			{
				try
				{
					val.BodyTakeDamage(5400);
				}
				catch
				{
				}
			}
		}
	}

	private static void DropBigSunAtZombies(Board board)
	{
		if ((Object)(object)CreateItem.Instance == null)
		{
			return;
		}
		Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = board.zombieArray;
		if (zombieArray == null)
		{
			return;
		}
		System.Collections.Generic.List<(int, int, Vector3)> list = new System.Collections.Generic.List<(int, int, Vector3)>();
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val = zombieArray[i];
			if ((Object)(object)val == null || val.beforeDying)
			{
				continue;
			}
			try
			{
				if (val.Alive)
				{
					Vector3 item = ((((Entity)val).axis != null) ? ((Entity)val).axis.position : ((Component)(object)val).transform.position);
					item.z = 0f;
					list.Add((val.Column, val.theZombieRow, item));
				}
			}
			catch
			{
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			(int, int, Vector3) tuple = list[j];
			try
			{
				CreateItem.Instance.SetCoin(tuple.Item1, tuple.Item2, 1, 0, tuple.Item3, false);
			}
			catch
			{
			}
		}
	}
}
