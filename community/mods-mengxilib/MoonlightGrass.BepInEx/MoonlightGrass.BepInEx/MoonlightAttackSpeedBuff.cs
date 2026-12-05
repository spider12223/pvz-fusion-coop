using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

internal static class MoonlightAttackSpeedBuff
{
	internal static bool PlantCanBenefitAttackSpeed(Plant target)
	{
		if ((UnityEngine.Object)(object)target == null)
		{
			return false;
		}
		try
		{
			if (target.attackDamage > 0)
			{
				return true;
			}
			if (target.thePlantAttackInterval > 0.05f)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	internal static void Apply(Plant target, float durationSeconds)
	{
		if ((UnityEngine.Object)(object)target == null || durationSeconds <= 0f || !PlantCanBenefitAttackSpeed(target))
		{
			return;
		}
		try
		{
			MoonlightAttackSpeedBuffState moonlightAttackSpeedBuffState = ((Component)(object)target).gameObject.GetComponent<MoonlightAttackSpeedBuffState>();
			if (moonlightAttackSpeedBuffState == null)
			{
				moonlightAttackSpeedBuffState = ((Component)(object)target).gameObject.AddComponent<MoonlightAttackSpeedBuffState>();
			}
			if (!(moonlightAttackSpeedBuffState == null))
			{
				if (!moonlightAttackSpeedBuffState.HeiTaStyleApplied)
				{
					MoonlightHeiTaStyleModifiers.ApplyAttackSpeedBoost(target, Core.AttackSpeedMultiplier, out var attackSpeedAdderDelta);
					moonlightAttackSpeedBuffState.HeiTaStyleApplied = true;
					moonlightAttackSpeedBuffState.StackCount = 1;
					moonlightAttackSpeedBuffState.AppliedSpeedMul = Core.AttackSpeedMultiplier;
					moonlightAttackSpeedBuffState.AttackSpeedAdderDelta = attackSpeedAdderDelta;
				}
				else if (moonlightAttackSpeedBuffState.Active && Time.time < moonlightAttackSpeedBuffState.EndTime)
				{
					MoonlightHeiTaStyleModifiers.ApplyAttackSpeedBoost(target, Core.AttackSpeedMultiplier, out var attackSpeedAdderDelta2);
					moonlightAttackSpeedBuffState.StackCount++;
					moonlightAttackSpeedBuffState.AppliedSpeedMul *= Core.AttackSpeedMultiplier;
					moonlightAttackSpeedBuffState.AttackSpeedAdderDelta += attackSpeedAdderDelta2;
				}
				else
				{
					MoonlightHeiTaStyleModifiers.RevertAttackSpeedBoost(target, moonlightAttackSpeedBuffState.AppliedSpeedMul, moonlightAttackSpeedBuffState.AttackSpeedAdderDelta);
					MoonlightHeiTaStyleModifiers.ApplyAttackSpeedBoost(target, Core.AttackSpeedMultiplier, out var attackSpeedAdderDelta3);
					moonlightAttackSpeedBuffState.StackCount = 1;
					moonlightAttackSpeedBuffState.AppliedSpeedMul = Core.AttackSpeedMultiplier;
					moonlightAttackSpeedBuffState.AttackSpeedAdderDelta = attackSpeedAdderDelta3;
				}
				moonlightAttackSpeedBuffState.EndTime = Time.time + durationSeconds;
				moonlightAttackSpeedBuffState.Active = true;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(23, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MoonlightGrass] 攻速增益: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal static void Tick(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		MoonlightAttackSpeedBuffState component;
		try
		{
			component = ((Component)(object)plant).gameObject.GetComponent<MoonlightAttackSpeedBuffState>();
		}
		catch
		{
			return;
		}
		if (!(component == null) && component.Active)
		{
			if (plant.dying || plant.thePlantHealth <= 0)
			{
				component.Release();
			}
			else if (Time.time >= component.EndTime)
			{
				component.Release();
			}
		}
	}
}
