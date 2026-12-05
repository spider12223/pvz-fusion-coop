using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace SichuanCabbagePult.BepInEx;

internal static class SichuanCabbagePultUmbrellaTarget
{
	internal static bool IsUmbrellaPlant(PlantType plantType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		try
		{
			if (TypeMgr.UmbrellaPlants(plantType))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			if (CustomCore.TypeMgrExtra.UmbrellaPlants.Contains(plantType))
			{
				return true;
			}
		}
		catch
		{
		}
		if ((int)plantType != 1128)
		{
			return (int)plantType == 916;
		}
		return true;
	}

	internal static Plant FindForwardUmbrella(Cabbage thrower)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)thrower == null)
		{
			return null;
		}
		Plant result = null;
		int num = int.MaxValue;
		try
		{
			List<Plant> allPlants = Lawnf.GetAllPlants();
			if (allPlants == null)
			{
				return null;
			}
			foreach (Plant item in allPlants)
			{
				if (!((Object)(object)item == null) && !((Object)(object)item == (Object)(object)thrower) && item.thePlantRow == ((Plant)thrower).thePlantRow && item.thePlantColumn >= ((Plant)thrower).thePlantColumn && IsUmbrellaPlant(item.thePlantType) && !item.dying && item.thePlantColumn < num)
				{
					num = item.thePlantColumn;
					result = item;
				}
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	internal static bool TryGetUmbrellaTargetPos(Plant umbrella, out Vector2 targetPos)
	{
		targetPos = Vector2.zero;
		if ((Object)(object)umbrella == null)
		{
			return false;
		}
		try
		{
			Transform axis = ((Entity)umbrella).axis;
			if (axis != null)
			{
				Vector3 position = axis.position;
				targetPos = new Vector2(position.x, position.y);
				return true;
			}
			Vector3 position2 = ((Component)(object)umbrella).transform.position;
			targetPos = new Vector2(position2.x, position2.y);
			return true;
		}
		catch
		{
			return false;
		}
	}
}
