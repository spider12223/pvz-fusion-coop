using Il2Cpp;
using MelonLoader;
using Il2CppCore;
using HarmonyLib;
using UnityEngine;

namespace Puni;

[HarmonyPatch(typeof(Plant))]
public static class DiePatch
{
	public static int abc;

	[HarmonyPatch("Die")]
	[HarmonyPrefix]
	public static bool Prefix(Plant __instance, Plant.DieReason reason)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Invalid comparison between Unknown and I4
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Invalid comparison between Unknown and I4
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Invalid comparison between Unknown and I4
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Invalid comparison between Unknown and I4
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Invalid comparison between Unknown and I4
		//IL_06bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance != (Object)null && (int)__instance.thePlantType == -2018)
		{
			if ((int)reason == 5)
			{
				InGameText.Instance.ShowText("Puni felt its seal power being stolen\nIt recalled all seals to chase the zombies\nWait for your next planting", 4f, false, -400f);
				Puni.a = 0;
				return true;
			}
			if ((int)reason == 8)
			{
				InGameText.Instance.ShowText("Puni was ambushed on the road\nSolensen slipped in while it was distracted\nBrace yourself for Solensen's madness", 4f, false, -400f);
				Puni.a = 0;
				CreatePlant.Instance.SetPlant(__instance.thePlantColumn, __instance.thePlantRow, (PlantType)Sls.PlantID, (Plant)null, default(Vector2), true, true, (Plant)null);
				return true;
			}
			if ((int)reason == 1)
			{
				InGameText.Instance.ShowText("A fake Puni is still fake\nThe true Puni must be met on its own", 4f, false, -400f);
				Puni.a = 0;
				return true;
			}
			if ((int)reason == 7)
			{
				Puni.a = 0;
				Board.Instance.SetSun(-250);
				Board.Instance.theMoney = 0;
				InGameText.Instance.ShowText("Puni felt it was being used\nIt left with all your sun and money, and made you write a 250-sun IOU\n(Don't try to use the shovel to change Puni's seals)", 4f, false, -400f);
				return true;
			}
			if (__instance.starUp)
			{
				if (Puni.a == 0)
				{
					Puni.a++;
					InGameText.Instance.ShowText("Puni's 1st Seal (Void) lifted\nPuni's 2nd Seal (Element) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
					int num = __instance.thePlantMaxHealth - __instance.thePlantHealth;
					__instance.Recover((float)num, (DamageType)0, true, false);
					return false;
				}
				if (Puni.a == 1)
				{
					Puni.a++;
					InGameText.Instance.ShowText("Puni's 2nd Seal (Element) lifted\nPuni's 3rd Seal (Energy) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
					int num2 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
					__instance.Recover((float)num2, (DamageType)0, true, false);
					return false;
				}
				if (Puni.a == 2)
				{
					Puni.a++;
					InGameText.Instance.ShowText("Puni's 3rd Seal (Energy) lifted\nPuni's 4th Seal (Life) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
					int num3 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
					__instance.Recover((float)num3, (DamageType)0, true, false);
					return false;
				}
				if (Puni.a == 3)
				{
					Puni.a++;
					InGameText.Instance.ShowText("Puni's 4th Seal (Life) lifted\nPuni's 5th Seal (Rebirth) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
					int num4 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
					__instance.Recover((float)num4, (DamageType)0, true, false);
					__instance.GetShield((float)__instance.thePlantMaxHealth);
					return false;
				}
				if (Puni.a == 4)
				{
					Puni.a++;
					InGameText.Instance.ShowText("Puni's 5th Seal (Rebirth) lifted\nPuni's 6th Seal (Eternity) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
					int num5 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
					__instance.Recover((float)num5, (DamageType)0, true, false);
					return false;
				}
				if (Puni.a == 5)
				{
					Puni.a++;
					InGameText.Instance.ShowText("Puni's 6th Seal (Eternity) lifted\nPuni's 7th Seal (Holiness) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
					int num6 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
					__instance.Recover((float)num6, (DamageType)0, true, false);
					return false;
				}
				if (Puni.a == 6)
				{
					Puni.a++;
					InGameText.Instance.ShowText("All seven of Puni's seals are lifted\nGuided by starlight, Puni's true form descends\nAre you ready to face Puni's wrath?", 4f, false, -400f);
					int num7 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
					__instance.Recover((float)num7, (DamageType)0, true, false);
					__instance.GetShield((float)__instance.thePlantMaxHealth);
					return false;
				}
				Puni.a = 0;
				InGameText.Instance.ShowText("You have earned Puni's approval\nThough it doesn't do much\nbut it means you can own another Puni, right?", 4f, false, -400f);
				return true;
			}
			if (Puni.a == 0)
			{
				Puni.a++;
				InGameText.Instance.ShowText("Puni's 1st Seal (Void) lifted\nPuni's 2nd Seal (Element) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
				int num8 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
				__instance.Recover((float)num8, (DamageType)0, true, false);
				return false;
			}
			if (Puni.a == 1)
			{
				Puni.a++;
				InGameText.Instance.ShowText("Puni's 2nd Seal (Element) lifted\nPuni's 3rd Seal (Energy) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
				int num9 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
				__instance.Recover((float)num9, (DamageType)0, true, false);
				return false;
			}
			if (Puni.a == 2)
			{
				Puni.a++;
				InGameText.Instance.ShowText("Puni's 3rd Seal (Energy) lifted\nPuni's 4th Seal (Life) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
				int num10 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
				__instance.Recover((float)num10, (DamageType)0, true, false);
				return false;
			}
			if (Puni.a == 3)
			{
				Puni.a++;
				InGameText.Instance.ShowText("Puni's 4th Seal (Life) lifted\nPuni's 5th Seal (Rebirth) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
				int num11 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
				__instance.Recover((float)num11, (DamageType)0, true, false);
				__instance.GetShield((float)__instance.thePlantMaxHealth);
				return false;
			}
			if (Puni.a == 4)
			{
				Puni.a++;
				InGameText.Instance.ShowText("Puni's 5th Seal (Rebirth) lifted\nPuni's 6th Seal (Eternity) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
				int num12 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
				__instance.Recover((float)num12, (DamageType)0, true, false);
				return false;
			}
			if (Puni.a == 5)
			{
				Puni.a++;
				InGameText.Instance.ShowText("Puni's 6th Seal (Eternity) lifted\nPuni's 7th Seal (Holiness) unlocked\nOnly by defeating the seal avatar within Puni can this seal be lifted", 4f, false, -400f);
				int num13 = __instance.thePlantMaxHealth - __instance.thePlantHealth;
				__instance.Recover((float)num13, (DamageType)0, true, false);
				return false;
			}
			InGameText.Instance.ShowText("All seven of Puni's seals are lifted\nPuni's body is trapped in a cross-dimensional passage and cannot arrive\nps: [Starlight Puni] can descend in true form", 4f, false, -400f);
			Puni.a = 0;
			return true;
		}
		if ((Object)(object)__instance != (Object)null && (int)__instance.thePlantType == -2019)
		{
			if ((int)reason == 8)
			{
				Sls.a = 0;
				return true;
			}
			if ((int)reason == 9)
			{
				Sls.a = 0;
				return true;
			}
			if ((int)reason == 1)
			{
				InGameText.Instance.ShowText("The fake Solensen will ultimately be taken away by Puni", 4f, false, -400f);
				Sls.a = 0;
				return true;
			}
			return false;
		}
		Sls.a = 0;
		return true;
	}
}
