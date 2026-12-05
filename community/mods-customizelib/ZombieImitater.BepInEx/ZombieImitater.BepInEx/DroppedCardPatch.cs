using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace ZombieImitater.BepInEx;

[HarmonyPatch(typeof(DroppedCard), "Update")]
public static class DroppedCardPatch
{
	[HarmonyPrefix]
	public static void Prefix(DroppedCard __instance)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		if (!(__instance.existTime + Time.deltaTime >= 15f) || (int)GameAPP.theGameStatus != 0 || !(Time.timeScale > 0f) || (((CardUI)__instance).thePlantType != ((ID)(ZombieImitater.PlantID)) && ((CardUI)__instance).thePlantType != ((ID)(ZombieImitater.PlantIDRed))))
		{
			return;
		}
		for (int i = 4; i < Board.Instance.columnNum; i++)
		{
			for (int j = 0; j < Board.Instance.rowNum; j++)
			{
				if (Lawnf.Get1x1Plants(i, j).Count <= 0)
				{
					ParticleManager.Instance.SetParticle((ParticleType)11, new Vector2(Mouse.Instance.GetBoxXFromColumn(i), Mouse.Instance.GetBoxYFromRow(j)), 11, true, 0f);
					CreatePlant.Instance.SetPlant(i, j, ((ID)(ZombieImitater.PlantID)), (Plant)null, default(Vector2), true, true, (Plant)null);
					return;
				}
			}
		}
		int num = Random.Range(4, Board.Instance.columnNum);
		int num2 = Random.Range(0, Board.Instance.rowNum);
		var enumerator = Lawnf.Get1x1Plants(num, num2).GetEnumerator();
		while (enumerator.MoveNext())
		{
			Plant current = enumerator.Current;
			if (!((Object)(object)current == (Object)null) && !TypeMgr.IsLily(current.thePlantType) && !TypeMgr.IsPot(current.thePlantType))
			{
				current.Die((Plant.DieReason)0);
			}
		}
		ParticleManager.Instance.SetParticle((ParticleType)11, new Vector2(Mouse.Instance.GetBoxXFromColumn(num), Mouse.Instance.GetBoxYFromRow(num2)), 11, true, 0f);
		CreatePlant.Instance.SetPlant(num, num2, ((ID)(ZombieImitater.PlantID)), (Plant)null, default(Vector2), true, true, (Plant)null);
	}
}
