using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace UltimateCherrySpruce;

[HarmonyPatch(typeof(BoardAction), "CreateCherryExplode")]
public static class Board_CreateCherryExplode_Patch
{
	public static void Postfix(object[] __args)
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Invalid comparison between Unknown and I4
		if ((Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
		{
			return;
		}
		Vector2 a = Vector2.zero;
		float num = 2f;
		if (__args != null)
		{
			foreach (object obj in __args)
			{
				if (obj is Vector3 vector)
				{
					a = new Vector3(vector.x, vector.y);
				}
				else if (obj is Vector2)
				{
					a = (Vector2)obj;
				}
				else if (obj is float num2 && num2 > 0f && num2 < 20f)
				{
					num = num2;
				}
			}
		}
		foreach (Plant allPlant in Lawnf.GetAllPlants())
		{
			if (!((Object)(object)allPlant == null) && !allPlant.isCrashed && (int)allPlant.thePlantType == UltimateCherrySpruceComponent.PlantID && Vector2.Distance(a, new Vector2(((Component)(object)allPlant).transform.position.x, ((Component)(object)allPlant).transform.position.y)) <= num + 1f)
			{
				UltimateCherrySpruceComponent component = ((Component)(object)allPlant).gameObject.GetComponent<UltimateCherrySpruceComponent>();
				if (component != null)
				{
					component.AddEnergy(30);
				}
				int thePlantMaxHealth = allPlant.thePlantMaxHealth;
				int num3 = Mathf.Max(1, thePlantMaxHealth / 10);
				allPlant.thePlantHealth = Mathf.Min(thePlantMaxHealth, allPlant.thePlantHealth + num3);
			}
		}
	}
}
