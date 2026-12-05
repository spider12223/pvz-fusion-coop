using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace PeaShooterPot.BepInEx;

[HarmonyPatch(typeof(PeaPumpkin))]
public static class PeaShooterPotPatches
{
	private static readonly System.Collections.Generic.Dictionary<IntPtr, int> OriginalAttackDamage = new System.Collections.Generic.Dictionary<IntPtr, int>();

	private static readonly System.Collections.Generic.Dictionary<IntPtr, int> OriginalShooterDamage = new System.Collections.Generic.Dictionary<IntPtr, int>();

	[HarmonyPatch("AnimShoot")]
	[HarmonyPrefix]
	public static bool AnimShootPrefix(PeaPumpkin __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5108)
			{
				return true;
			}
			if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)Board.Instance == null)
			{
				return true;
			}
			Il2CppSystem.Collections.Generic.List<Plant> list = Lawnf.Get1x1Plants(((Plant)__instance).thePlantColumn, ((Plant)__instance).thePlantRow);
			Shooter val = null;
			Plant val2 = null;
			if (list != null)
			{
				foreach (Plant item in list)
				{
					if (!((UnityEngine.Object)(object)item == null) && !((UnityEngine.Object)(object)item == (UnityEngine.Object)(object)__instance) && !item.isCrashed)
					{
						Shooter val3 = (Shooter)(object)((item is Shooter) ? item : null);
						if ((UnityEngine.Object)(object)val3 != null)
						{
							val = val3;
							val2 = item;
							break;
						}
					}
				}
			}
			if ((UnityEngine.Object)(object)val != null && (UnityEngine.Object)(object)val2 != null)
			{
				Bullet val4 = null;
				try
				{
					val4 = val.AnimShoot();
				}
				catch
				{
				}
				if ((UnityEngine.Object)(object)val4 != null)
				{
					try
					{
						Transform transform = ((Component)(object)val4).transform;
						Transform shoot = ((Plant)__instance).shoot;
						if (transform != null && shoot != null)
						{
							transform.position = shoot.position;
						}
					}
					catch
					{
					}
				}
				TryApplyDoubleDamage(val2, val);
				return false;
			}
			Shooter component = ((Component)(object)__instance).GetComponent<Shooter>();
			if ((UnityEngine.Object)(object)component != null)
			{
				try
				{
					Bullet val5 = component.AnimShoot();
					if ((UnityEngine.Object)(object)val5 != null && ((Plant)__instance).shoot != null)
					{
						((Component)(object)val5).transform.position = ((Plant)__instance).shoot.position;
					}
				}
				catch (Exception ex)
				{
					ManualLogSource logger = Core.Logger;
					if (logger != null)
					{
						bool isEnabled = true;
						BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(41, 1, ref isEnabled);
						if (isEnabled)
						{
							bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[PeaShooterPot] 自身 Shooter.AnimShoot 异常: ");
							bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
						}
						logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
					}
				}
			}
			return false;
		}
		catch (Exception ex2)
		{
			ManualLogSource logger2 = Core.Logger;
			if (logger2 != null)
			{
				bool isEnabled2 = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(37, 2, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[PeaShooterPot] AnimShootPrefix 异常: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex2.StackTrace);
				}
				logger2.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return false;
		}
	}

	private static void TryApplyDoubleDamage(Plant plant, Shooter shooter)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
			if (pointer == IntPtr.Zero)
			{
				return;
			}
			if (!OriginalAttackDamage.TryGetValue(pointer, out var value))
			{
				value = plant.attackDamage;
				if (value <= 0)
				{
					value = 1;
				}
				OriginalAttackDamage[pointer] = value;
			}
			plant.attackDamage = value * 2;
			if (!((UnityEngine.Object)(object)shooter != null))
			{
				return;
			}
			if (!OriginalShooterDamage.TryGetValue(pointer, out var value2))
			{
				value2 = plant.attackDamage;
				try
				{
					FieldInfo field = ((object)shooter).GetType().GetField("theDamage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field != null && field.GetValue(shooter) is int num && num > 0)
					{
						value2 = num;
					}
				}
				catch
				{
				}
				if (value2 <= 0)
				{
					value2 = value;
				}
				OriginalShooterDamage[pointer] = value2;
			}
			try
			{
				FieldInfo field2 = ((object)shooter).GetType().GetField("theDamage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (field2 != null)
				{
					field2.SetValue(shooter, OriginalShooterDamage[pointer] * 2);
				}
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(41, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[PeaShooterPot] TryApplyDoubleDamage 异常: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				logger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}
}
