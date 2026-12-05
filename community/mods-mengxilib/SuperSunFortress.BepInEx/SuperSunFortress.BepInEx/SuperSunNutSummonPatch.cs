using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace SuperSunFortress.BepInEx;

[HarmonyPatch(typeof(SuperSunNut), "SummonAndRecover")]
internal static class SuperSunNutSummonPatch
{
	private const int BigSunNutId = 251;

	[HarmonyPrefix]
	public static bool Prefix(SuperSunNut __instance, ref bool __runOriginal)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5090)
		{
			__runOriginal = true;
			return true;
		}
		__runOriginal = false;
		try
		{
			Board board = ((Entity)__instance).board;
			if ((UnityEngine.Object)(object)board == null)
			{
				return false;
			}
			int num = 200;
			if (board.theSun < num)
			{
				return false;
			}
			board.UseSun((float)num);
			float num2 = ((Plant)__instance).thePlantMaxHealth;
			((Plant)__instance).Recover(num2, (DamageType)0, true, false);
			Plant targetPlant = ((Plant)__instance).targetPlant;
			if ((UnityEngine.Object)(object)targetPlant != null && (int)targetPlant.theStatus == 0)
			{
				BigSunNut component = ((Component)(object)targetPlant).GetComponent<BigSunNut>();
				if ((UnityEngine.Object)(object)component != null)
				{
					component.Larger();
					TrySpawnLoonSunNut(__instance);
					return false;
				}
			}
			int thePlantColumn = ((Plant)__instance).thePlantColumn;
			int thePlantRow = ((Plant)__instance).thePlantRow;
			int num3 = thePlantColumn + 1;
			if (num3 >= board.columnNum)
			{
				return false;
			}
			if ((UnityEngine.Object)(object)Lawnf.GetPlant(num3, thePlantRow, board) != null)
			{
				return false;
			}
			GameObject gameObject;
			if (Core.BigSunNutPrefab != null)
			{
				if ((UnityEngine.Object)(object)Core.BigSunNutPrefab.GetComponent<Plant>() == null)
				{
					gameObject = ((Component)(object)CreatePlant.Instance.SetPlant(num3, thePlantRow, (PlantType)251, (Plant)null, default(Vector2), true, true, (Plant)null)).gameObject;
				}
				else
				{
					Mouse val = UnityEngine.Object.FindObjectOfType<Mouse>();
					Vector3 position = ((Component)(object)__instance).transform.position;
					float x = position.x;
					float y = position.y;
					if ((UnityEngine.Object)(object)val != null)
					{
						x = val.GetBoxXFromColumn(num3);
						y = val.GetLandY(x, thePlantRow);
					}
					else
					{
						int num4 = num3 - thePlantColumn;
						x = position.x + (float)num4 * 1f;
					}
					gameObject = UnityEngine.Object.Instantiate(Core.BigSunNutPrefab);
					if (gameObject != null)
					{
						gameObject.transform.position = new Vector3(x, y, 0f);
						Plant component2 = gameObject.GetComponent<Plant>();
						if ((UnityEngine.Object)(object)component2 != null)
						{
							component2.thePlantColumn = num3;
							component2.thePlantRow = thePlantRow;
							((Entity)component2).board = board;
						}
					}
				}
			}
			else
			{
				gameObject = ((Component)(object)CreatePlant.Instance.SetPlant(num3, thePlantRow, (PlantType)251, (Plant)null, default(Vector2), true, true, (Plant)null)).gameObject;
			}
			if (gameObject != null)
			{
				BigSunNut component3 = gameObject.GetComponent<BigSunNut>();
				if ((UnityEngine.Object)(object)component3 != null)
				{
					((Plant)__instance).targetPlant = (Plant)(object)component3;
				}
				if ((UnityEngine.Object)(object)ParticleManager.Instance != null && (UnityEngine.Object)(object)component3 != null && ((Entity)component3).axis != null)
				{
					Vector3 position2 = ((Entity)component3).axis.position;
					ParticleManager.Instance.SetParticle((ParticleType)5, new Vector2(position2.x, position2.y + 0.5f), thePlantRow, true, 0f);
				}
			}
			TrySpawnLoonSunNut(__instance);
		}
		catch (Exception)
		{
		}
		return false;
	}

	private static void TrySpawnLoonSunNut(SuperSunNut plant)
	{
		if ((UnityEngine.Object)(object)plant == null || Core.LoonSunNutPrefab == null || UnityEngine.Random.Range(0f, 1f) > 0.25f)
		{
			return;
		}
		try
		{
			Vector3 position = ((Component)(object)plant).transform.position;
			int thePlantColumn = ((Plant)plant).thePlantColumn;
			int thePlantRow = ((Plant)plant).thePlantRow;
			Board board = ((Entity)plant).board;
			CreateLoonSunNut(plant, position, thePlantColumn, thePlantRow, board);
		}
		catch (Exception)
		{
		}
	}

	private static void CreateLoonSunNut(SuperSunNut plant, Vector3 plantPos, int plantCol, int plantRow, Board board)
	{
		try
		{
			Plant val = CreatePlant.Instance.SetPlant(plantCol, plantRow, (PlantType)251, (Plant)null, default(Vector2), true, true, (Plant)null);
			if (!((UnityEngine.Object)(object)val == null))
			{
				BigSunNut component = ((Component)(object)val).GetComponent<BigSunNut>();
				if (!((UnityEngine.Object)(object)component == null))
				{
					((Plant)component).AttributeEvent();
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
