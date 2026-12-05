using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace TallGarlicNut.BepInEx;

[HarmonyPatch(typeof(Plant), "Die")]
public class Plant_OnDestroy
{
	private const int ULTIMATE_BLACK_OLIVE_ZOMBIE_ID = 229;

	private const float ZOMBIE_SPAWN_POSITION = 9.9f;

	private const int GAME_PLAYING_STATUS = 0;

	[HarmonyPostfix]
	public static void Postfix(Plant __instance, Plant.DieReason reason)
	{
		try
		{
			if (IsTallGarlicNut(__instance) && IsGameStateValid())
			{
				ExecuteAnnihilationSkill();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("TallGarlicNut: 植物销毁处理时发生错误: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private static bool IsTallGarlicNut(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant != null)
		{
			return (int)plant.thePlantType == TallGarlicNut.PlantID;
		}
		return false;
	}

	private static bool IsGameStateValid()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)Board.Instance != null)
		{
			return (int)GameAPP.theGameStatus == 0;
		}
		return false;
	}

	private static void ExecuteAnnihilationSkill()
	{
		try
		{
			int rowNum = Board.Instance.rowNum;
			for (int i = 0; i < rowNum; i++)
			{
				CreateZombie.Instance.SetZombie(i, (ZombieType)229, 9.9f, false);
			}
			Debug.Log($"TallGarlicNut: 片甲不留技能已触发，在{rowNum}行召唤了究极黑橄榄大帅");
		}
		catch (Exception ex)
		{
			Debug.LogError("TallGarlicNut: 执行片甲不留技能时发生错误: " + ex.Message);
		}
	}
}
