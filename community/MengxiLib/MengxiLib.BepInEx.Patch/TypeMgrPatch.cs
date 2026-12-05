using Il2Cpp;
using MelonLoader;
using HarmonyLib;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TypeMgr))]
public static class TypeMgrPatch
{
	[HarmonyPrefix]
	[HarmonyPatch("BigNut")]
	public static bool PreBigNut(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.BigNut.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.BigNut.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsDriverZombie")]
	public static bool PreDriverZombie(ref ZombieType theZombieType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.DriverZombie.Contains(theZombieType))
		{
			__result = true;
			return false;
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("BigZombie")]
	public static bool PreBigZombie(ref ZombieType theZombieType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.BigZombie.Contains(theZombieType))
		{
			__result = true;
			return false;
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("DoubleBoxPlants")]
	public static bool PreDoubleBoxPlants(ref PlantType thePlantType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.DoubleBoxPlants.Contains(thePlantType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.DoubleBoxPlants.TryGetValue(thePlantType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("FlyingPlants")]
	public static bool PreFlyingPlants(ref PlantType thePlantType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.FlyingPlants.Contains(thePlantType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.FlyingPlants.TryGetValue(thePlantType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("GetPlantTag")]
	public static bool PreGetPlantTag(ref Plant plant)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		if (CustomCore.CustomPlantTypes.Contains(plant.thePlantType))
		{
			plant.plantTag = new Plant.PlantTag
			{
				icePlant = TypeMgr.IsIcePlant(plant.thePlantType),
				caltropPlant = TypeMgr.IsCaltrop(plant.thePlantType),
				doubleBoxPlant = TypeMgr.DoubleBoxPlants(plant.thePlantType),
				firePlant = TypeMgr.IsFirePlant(plant.thePlantType),
				flyingPlant = TypeMgr.FlyingPlants(plant.thePlantType),
				lanternPlant = TypeMgr.IsPlantern(plant.thePlantType),
				smallLanternPlant = TypeMgr.IsSmallRangeLantern(plant.thePlantType),
				magnetPlant = TypeMgr.IsMagnetPlants(plant.thePlantType),
				nutPlant = TypeMgr.IsNut(plant.thePlantType),
				tallNutPlant = TypeMgr.IsTallNut(plant.thePlantType),
				potatoPlant = TypeMgr.IsPotatoMine(plant.thePlantType),
				potPlant = TypeMgr.IsPot(plant.thePlantType),
				puffPlant = TypeMgr.IsPuff(plant.thePlantType),
				pumpkinPlant = TypeMgr.IsPumpkin(plant.thePlantType),
				spickRockPlant = TypeMgr.IsSpickRock(plant.thePlantType),
				tanglekelpPlant = TypeMgr.IsTangkelp(plant.thePlantType),
				waterPlant = TypeMgr.IsWaterPlant(plant.thePlantType)
			};
			return false;
		}
		if (CustomCore.CustomPlantsSkin.ContainsKey(plant.thePlantType))
		{
			plant.plantTag = new Plant.PlantTag
			{
				icePlant = TypeMgr.IsIcePlant(plant.thePlantType),
				caltropPlant = TypeMgr.IsCaltrop(plant.thePlantType),
				doubleBoxPlant = TypeMgr.DoubleBoxPlants(plant.thePlantType),
				firePlant = TypeMgr.IsFirePlant(plant.thePlantType),
				flyingPlant = TypeMgr.FlyingPlants(plant.thePlantType),
				lanternPlant = TypeMgr.IsPlantern(plant.thePlantType),
				smallLanternPlant = TypeMgr.IsSmallRangeLantern(plant.thePlantType),
				magnetPlant = TypeMgr.IsMagnetPlants(plant.thePlantType),
				nutPlant = TypeMgr.IsNut(plant.thePlantType),
				tallNutPlant = TypeMgr.IsTallNut(plant.thePlantType),
				potatoPlant = TypeMgr.IsPotatoMine(plant.thePlantType),
				potPlant = TypeMgr.IsPot(plant.thePlantType),
				puffPlant = TypeMgr.IsPuff(plant.thePlantType),
				pumpkinPlant = TypeMgr.IsPumpkin(plant.thePlantType),
				spickRockPlant = TypeMgr.IsSpickRock(plant.thePlantType),
				tanglekelpPlant = TypeMgr.IsTangkelp(plant.thePlantType),
				waterPlant = TypeMgr.IsWaterPlant(plant.thePlantType)
			};
			return false;
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsCaltrop")]
	public static bool PreIsCaltrop(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsCaltrop.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsCaltrop.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsFirePlant")]
	public static bool PreIsFirePlant(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsFirePlant.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsFirePlant.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsIcePlant")]
	public static bool PreIsIcePlant(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsIcePlant.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsIcePlant.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsMagnetPlants")]
	public static bool PreIsMagnetPlants(ref PlantType thePlantType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsMagnetPlants.Contains(thePlantType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsMagnetPlants.TryGetValue(thePlantType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsNut")]
	public static bool PreIsNut(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsNut.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsNut.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsPlantern")]
	public static bool PreIsPlantern(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsPlantern.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsPlantern.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsPot")]
	public static bool PreIsPot(ref PlantType thePlantType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsPot.Contains(thePlantType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsPot.TryGetValue(thePlantType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsPotatoMine")]
	public static bool PreIsPotatoMine(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsPotatoMine.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsPotatoMine.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsPuff")]
	public static bool PreIsPuff(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsPuff.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsPuff.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsPumpkin")]
	public static bool PreIsPumpkin(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsPumpkin.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsPumpkin.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsSmallRangeLantern")]
	public static bool PreIsSmallRangeLantern(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsSmallRangeLantern.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsSmallRangeLantern.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsPurplePlant")]
	public static bool PreIsPurplePlant(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsSpecialPlant.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsSpecialPlant.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsSpickRock")]
	public static bool PreIsSpickRock(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsSpickRock.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsSpickRock.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsTallNut")]
	public static bool PreIsTallNut(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsTallNut.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsTallNut.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsTangkelp")]
	public static bool PreIsTangkelp(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsTangkelp.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsTangkelp.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("IsWaterPlant")]
	public static bool PreIsWaterPlant(ref PlantType theSeedType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.IsWaterPlant.Contains(theSeedType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.IsWaterPlant.TryGetValue(theSeedType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}

	[HarmonyPrefix]
	[HarmonyPatch("UmbrellaPlants")]
	public static bool PreUmbrellaPlants(ref PlantType thePlantType, ref bool __result)
	{
		if (CustomCore.TypeMgrExtra.UmbrellaPlants.Contains(thePlantType))
		{
			__result = true;
			return false;
		}
		if (CustomCore.TypeMgrExtraSkin.UmbrellaPlants.TryGetValue(thePlantType, out var value))
		{
			switch (value)
			{
			case -1:
				return true;
			case 0:
				__result = false;
				return false;
			case 1:
				__result = true;
				return false;
			}
		}
		return true;
	}
}
