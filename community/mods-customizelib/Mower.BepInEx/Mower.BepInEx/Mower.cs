using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace Mower.BepInEx;

public class Mower : MonoBehaviour
{
	public static ID PlantID = ((ID)(1965));

	public Plant plant => ((Component)this).gameObject.GetComponent<Plant>();

	public void Start()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		if ((int)GameAPP.theGameStatus == 0 && CreateMower.Instance != null && (Object)(object)Mouse.Instance != (Object)null && (Object)(object)plant != (Object)null && (Object)(object)((Entity)plant).board != (Object)null)
		{
			float boxXFromColumn = Mouse.Instance.GetBoxXFromColumn(plant.thePlantColumn);
			MowerType val = (MowerType)0;
			BoxType boxType = ((Entity)plant).board.GetBoxType(plant.thePlantColumn, plant.thePlantRow);
			BoxType val2 = boxType;
			if ((int)val2 == 1)
			{
				val = (MowerType)1;
			}
			CreateMower.Instance.SetMower(val, boxXFromColumn, plant.thePlantRow);
			plant.Die((Plant.DieReason)0);
		}
	}

	static Mower()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
