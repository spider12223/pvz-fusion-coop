using Il2Cpp;
using MelonLoader;
using System;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class HolyStarSupernova
{
	internal static void Begin(Plant plant, Vector2 center, int row)
	{
		try
		{
			HolyStarSupernovaSequence holyStarSupernovaSequence = HolyStarSupernovaSequence.Ensure();
			if (holyStarSupernovaSequence == null)
			{
				HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 超新星宿主创建失败，本次大招无效");
				return;
			}
			holyStarSupernovaSequence.Play(plant, center, row);
			try
			{
				HolyStarGatlingBehaviour holyStarGatlingBehaviour = HolyStarGatlingBehaviour.TryGetBehaviour(plant);
				if (holyStarGatlingBehaviour != null)
				{
					UltimateStarGatlingSupernova.TriggerBurst(plant, holyStarGatlingBehaviour);
				}
			}
			catch (Exception ex)
			{
				HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 原版超新星叠加失败：" + ex.Message);
			}
		}
		catch (Exception ex2)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 超新星启动异常：" + ex2.Message);
		}
	}
}
