using Il2Cpp;
using MelonLoader;
using Il2CppSystem;
using UnityEngine;

namespace CherryFume.BepInEx;

internal static class CherryFumeExplosionUtil
{
	internal static void TriggerCherryExplode(Board board, float worldX, int row, int damage, PlantType fromType)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)board == null || damage <= 0)
		{
			return;
		}
		try
		{
			Vector2 vector = new Vector2(worldX, Lawnf.GetBoxYFromRow(row, 5));
			board.boardAction.CreateCherryExplode(vector, row, (CherryBombType)0, damage, fromType, (Action<Zombie>)null, true);
		}
		catch
		{
		}
	}

	internal static void TriggerCherryExplodeAtZombie(Zombie zombie, int damage, PlantType fromType)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)zombie == null) && !(((Component)(object)zombie).transform == null))
		{
			TriggerCherryExplode(Board.Instance, ((Component)(object)zombie).transform.position.x, zombie.theZombieRow, damage, fromType);
		}
	}

	internal static void TriggerCherryExplodeAtPlant(Plant plant, int damage)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		Board val = ((Entity)plant).board ?? Board.Instance;
		if (!((UnityEngine.Object)(object)val == null))
		{
			float worldX;
			try
			{
				worldX = ((((Entity)plant).axis != null) ? ((Entity)plant).axis.transform.position.x : ((Component)(object)plant).transform.position.x);
			}
			catch
			{
				worldX = ((Component)(object)plant).transform.position.x;
			}
			TriggerCherryExplode(val, worldX, plant.thePlantRow, damage, plant.thePlantType);
		}
	}
}
