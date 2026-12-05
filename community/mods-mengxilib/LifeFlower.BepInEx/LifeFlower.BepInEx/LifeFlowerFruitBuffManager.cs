using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using UnityEngine;

namespace LifeFlower.BepInEx;

internal static class LifeFlowerFruitBuffManager
{
	private const int MaxExtraHealthPerUse = 2000;

	public static void ApplyBuff(Plant target)
	{
		if ((UnityEngine.Object)(object)target == null || target.isCrashed || target.thePlantHealth <= 0)
		{
			return;
		}
		try
		{
			int thePlantMaxHealth = target.thePlantMaxHealth;
			if (thePlantMaxHealth <= 0)
			{
				return;
			}
			int num = (int)Math.Round((double)thePlantMaxHealth * 0.5);
			if (num <= 0)
			{
				return;
			}
			if (num > 2000)
			{
				num = 2000;
			}
			target.thePlantMaxHealth += num;
			try
			{
				int num2 = target.thePlantHealth + num;
				if (num2 > target.thePlantMaxHealth)
				{
					num2 = target.thePlantMaxHealth;
				}
				target.thePlantHealth = num2;
			}
			catch
			{
			}
			try
			{
				target.UpdateText();
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			BasePlugin instance = Core.Instance;
			if (instance != null)
			{
				ManualLogSource log = instance.Log;
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(27, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[LifeFlower] ApplyBuff 失败: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
