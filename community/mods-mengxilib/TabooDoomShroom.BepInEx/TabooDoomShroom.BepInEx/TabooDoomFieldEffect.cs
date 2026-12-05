using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace TabooDoomShroom.BepInEx;

internal static class TabooDoomFieldEffect
{
	private static bool IsZomboss(Zombie z)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)z != null)
		{
			if ((int)z.theZombieType != 44)
			{
				return (int)z.theZombieType == 46;
			}
			return true;
		}
		return false;
	}

	public static void Apply(Plant sourcePlant)
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)sourcePlant == null)
		{
			return;
		}
		Board val = (((UnityEngine.Object)(object)((Entity)sourcePlant).board != null) ? ((Entity)sourcePlant).board : Board.Instance);
		if ((((UnityEngine.Object)(object)val != null) ? val.zombieArray : null) == null || val.boardAction == null)
		{
			return;
		}
		Il2CppSystem.Collections.Generic.List<Zombie> zombieArray = val.zombieArray;
		PlantType val2 = (PlantType)5135;
		int max = ((val.columnNum > 0) ? (val.columnNum - 1) : 0);
		int max2 = ((val.rowNum > 0) ? (val.rowNum - 1) : 0);
		System.Collections.Generic.List<(int, int, Vector2)> list = new System.Collections.Generic.List<(int, int, Vector2)>();
		for (int i = 0; i < zombieArray.Count; i++)
		{
			Zombie val3 = zombieArray[i];
			if (!((UnityEngine.Object)(object)val3 == null) && !val3.beforeDying && !IsZomboss(val3) && !(((Entity)val3).axis == null))
			{
				Vector2 item = ((Entity)val3).axis.position;
				int item2 = Mathf.Clamp(Lawnf.GetColumnFromX(item.x), 0, max);
				int item3 = Mathf.Clamp(val3.theZombieRow, 0, max2);
				list.Add((item2, item3, item));
			}
		}
		int num = Mathf.Clamp(sourcePlant.thePlantColumn, 0, max);
		int num2 = Mathf.Clamp(sourcePlant.thePlantRow, 0, max2);
		Vector2 item4 = new Vector2(Lawnf.GetBoxXFromColumn(num), Lawnf.GetBoxYFromRow(num2, 5));
		list.Add((num, num2, item4));
		try
		{
			ScreenShake.TriggerShake(0.22f);
		}
		catch
		{
		}
		try
		{
			GameAPP.PlaySound(41, 0.5f, 1f);
		}
		catch
		{
		}
		foreach (var item5 in list)
		{
			try
			{
				val.boardAction.SetDoom(item5.Item1, item5.Item2, true, item5.Item3, 99999999, DoomCompat.Effects(false, null), true, val2, (ParticleType)(25));
			}
			catch
			{
			}
		}
		for (int j = 0; j < zombieArray.Count; j++)
		{
			Zombie val4 = zombieArray[j];
			if (!((UnityEngine.Object)(object)val4 == null) && !val4.beforeDying && !IsZomboss(val4))
			{
				try
				{
					val4.Die(0);
				}
				catch
				{
				}
			}
		}
	}
}
