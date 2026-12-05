using Il2Cpp;
using MelonLoader;
using System;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace Shrine_BepInEx;

public static class ForcePlantAttackPatches
{
	public static void PlantUpdatePostfix(Plant __instance)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		try
		{
			if (CheckShrineOnField() && (UnityEngine.Object)(object)__instance != null && (int)__instance.thePlantType != 820 && (int)__instance.thePlantType != 909)
			{
				ForcePlantToAttack(__instance);
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: PlantUpdatePostfix 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static void ForcePlantToAttack(Plant plant)
	{
		try
		{
			FieldInfo field = ((object)plant).GetType().GetField("thePlantAttackCountDown", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(plant, 0f);
			}
			FieldInfo field2 = ((object)plant).GetType().GetField("cd", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field2 != null)
			{
				field2.SetValue(plant, 0f);
			}
			MethodInfo method = ((object)plant).GetType().GetMethod("Attack", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				method.Invoke(plant, null);
			}
			string[] array = new string[4] { "Shoot", "Fire", "Launch", "AttackTarget" };
			foreach (string name in array)
			{
				MethodInfo method2 = ((object)plant).GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (method2 != null)
				{
					try
					{
						method2.Invoke(plant, null);
					}
					catch
					{
					}
				}
			}
			Animator component = ((Component)(object)plant).GetComponent<Animator>();
			if (component != null)
			{
				component.speed = 5f;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: ForcePlantToAttack 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
		}
	}

	private static bool CheckShrineOnField()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null || Lawnf.GetAllPlants() == null)
			{
				return false;
			}
			if (Time.frameCount % 10 == 0)
			{
				foreach (Plant allPlant in Lawnf.GetAllPlants())
				{
					if ((UnityEngine.Object)(object)allPlant != null && (int)allPlant.thePlantType == 820)
					{
						return true;
					}
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(44, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExErrorLogInterpolatedStringHandler.AppendLiteral("Shrine植物BepInEx版本: CheckShrineOnField 执行失败: ");
				bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
			}
			logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			return false;
		}
	}
}
