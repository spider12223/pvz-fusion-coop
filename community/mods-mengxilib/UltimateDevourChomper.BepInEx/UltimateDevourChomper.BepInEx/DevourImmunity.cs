using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateDevourChomper.BepInEx;

internal static class DevourImmunity
{
	internal static bool IsProtectedCell(Vector2 pos)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		Plant val = FindOurPlantAt(pos);
		if ((Object)(object)val == null)
		{
			return false;
		}
		try
		{
			int thePlantColumn = val.thePlantColumn;
			int thePlantRow = val.thePlantRow;
			List<Plant> list = Lawnf.Get1x1Plants(thePlantColumn, thePlantRow);
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					Plant val2 = list[i];
					if (!((Object)(object)val2 == null) && (int)val2.thePlantType != 5252)
					{
						return false;
					}
				}
			}
		}
		catch
		{
		}
		return true;
	}

	private static Plant FindOurPlantAt(Vector2 pos)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		try
		{
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return null;
			}
			for (int i = 0; i < allPlants.Count; i++)
			{
				Plant val = allPlants[i];
				if (!((Object)(object)val == null) && (int)val.thePlantType == 5252)
				{
					float x = ((Component)(object)val).transform.position.x;
					float y = ((Component)(object)val).transform.position.y;
					if (Mathf.Abs(x - pos.x) <= 0.7f && Mathf.Abs(y - pos.y) <= 0.9f)
					{
						return val;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	internal static void PurgeDebuffs(Plant plant)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)plant == null)
		{
			return;
		}
		try
		{
			if (((Entity)plant).HasBuff((EffectType)2))
			{
				((Entity)plant).RemoveBuff((EffectType)2);
			}
			if (((Entity)plant).HasBuff((EffectType)0))
			{
				((Entity)plant).RemoveBuff((EffectType)0);
			}
			if (((Entity)plant).HasBuff(Core.CurseEffect))
			{
				((Entity)plant).RemoveBuff(Core.CurseEffect);
			}
			if (plant.disableCount != 0)
			{
				plant.disableCount = 0;
			}
		}
		catch
		{
		}
	}
}
