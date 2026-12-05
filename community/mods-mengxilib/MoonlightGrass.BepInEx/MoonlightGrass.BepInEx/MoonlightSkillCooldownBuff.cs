using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

internal static class MoonlightSkillCooldownBuff
{
	internal static bool IsActive(Plant plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			MoonlightSkillCooldownBuffState component = ((Component)(object)plant).gameObject.GetComponent<MoonlightSkillCooldownBuffState>();
			return component != null && component.Active && Time.time < component.EndTime;
		}
		catch
		{
			return false;
		}
	}

	internal static void Apply(Plant target, float durationSeconds)
	{
		if ((UnityEngine.Object)(object)target == null || durationSeconds <= 0f)
		{
			return;
		}
		try
		{
			MoonlightSkillCooldownBuffState moonlightSkillCooldownBuffState = ((Component)(object)target).gameObject.GetComponent<MoonlightSkillCooldownBuffState>();
			if (moonlightSkillCooldownBuffState == null)
			{
				moonlightSkillCooldownBuffState = ((Component)(object)target).gameObject.AddComponent<MoonlightSkillCooldownBuffState>();
			}
			if (moonlightSkillCooldownBuffState == null)
			{
				return;
			}
			if (moonlightSkillCooldownBuffState.Active && Time.time < moonlightSkillCooldownBuffState.EndTime)
			{
				moonlightSkillCooldownBuffState.StackCount++;
			}
			else
			{
				moonlightSkillCooldownBuffState.StackCount = 1;
			}
			moonlightSkillCooldownBuffState.EndTime = Time.time + durationSeconds;
			moonlightSkillCooldownBuffState.Active = true;
			try
			{
				moonlightSkillCooldownBuffState.PrevFlashCountDown = target.flashCountDown;
			}
			catch
			{
				moonlightSkillCooldownBuffState.PrevFlashCountDown = 0f;
			}
			try
			{
				moonlightSkillCooldownBuffState.PrevAttributeCountdown = target.attributeCountdown;
			}
			catch
			{
				moonlightSkillCooldownBuffState.PrevAttributeCountdown = 0f;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(25, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[MoonlightGrass] 技能冷却增益: ");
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
		MoonlightSkillCooldownBuffState component;
		try
		{
			component = ((Component)(object)plant).gameObject.GetComponent<MoonlightSkillCooldownBuffState>();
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
				return;
			}
			if (Time.time >= component.EndTime)
			{
				component.Release();
				return;
			}
			float deltaTime = Time.deltaTime;
			int num = Mathf.Max(1, component.StackCount);
			float recoverBoostPerSecond = 0.5f * (float)num;
			float factor = Mathf.Pow(0.5f, num);
			MoonlightSkillCooldownHelper.HandleCountdownJump(plant, component, factor);
			MoonlightSkillCooldownHelper.TickAllSkillCooldowns(plant, deltaTime, recoverBoostPerSecond);
			MoonlightSkillCooldownHelper.UpdateCountdownSnapshots(plant, component);
		}
	}
}
