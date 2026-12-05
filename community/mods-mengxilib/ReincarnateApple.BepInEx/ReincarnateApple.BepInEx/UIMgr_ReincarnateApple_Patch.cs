using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace ReincarnateApple.BepInEx;

[HarmonyPatch(typeof(UIMgr))]
public static class UIMgr_ReincarnateApple_Patch
{
	[HarmonyPatch("EnterLoseMenu")]
	[HarmonyPrefix]
	public static bool EnterLoseMenu_Prefix()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		try
		{
			Plant val = null;
			int num = 0;
			try
			{
				foreach (Plant allPlant in Lawnf.GetAllPlants())
				{
					if (!((UnityEngine.Object)(object)allPlant == null) && (int)allPlant.thePlantType == 5107 && allPlant.attributeCount > 0 && ((UnityEngine.Object)(object)val == null || allPlant.attributeCount > num))
					{
						val = allPlant;
						num = allPlant.attributeCount;
					}
				}
			}
			catch
			{
			}
			if ((UnityEngine.Object)(object)val == null || num <= 0)
			{
				return true;
			}
			Apple component = ((Component)(object)val).GetComponent<Apple>();
			num = Mathf.Max(1, num);
			val.attributeCount = num - 1;
			val.attributeCountdown = 0f;
			if ((UnityEngine.Object)(object)component != null)
			{
				((Plant)component).UpdateText();
			}
			TryClearLeftFiveColumnsZombies();
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(46, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[ReincarnateApple] UIMgr.EnterLoseMenu 补丁异常: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return true;
		}
	}

	private static void TryClearLeftFiveColumnsZombies()
	{
		try
		{
			if (GameAPP.board == null || !GameAPP.board.TryGetComponent<Board>(out var component) || component.zombieArray == null)
			{
				return;
			}
			for (int i = 0; i < component.zombieArray.Count; i++)
			{
				Zombie val = component.zombieArray[i];
				if ((UnityEngine.Object)(object)val == null || val.isMindControlled)
				{
					continue;
				}
				int num = 0;
				try
				{
					if ((UnityEngine.Object)(object)Mouse.Instance != null)
					{
						num = Mouse.Instance.GetColumnFromX(((Component)(object)val).transform.position.x);
					}
				}
				catch
				{
				}
				if (num > 4)
				{
					continue;
				}
				try
				{
					val.Die(0);
					if ((UnityEngine.Object)(object)val != null)
					{
						UnityEngine.Object.Destroy(((Component)(object)val).gameObject);
						if (component.theTotalNumOfZombie > 0)
						{
							Board val2 = component;
							int theTotalNumOfZombie = val2.theTotalNumOfZombie;
							val2.theTotalNumOfZombie = theTotalNumOfZombie - 1;
						}
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(29, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[ReincarnateApple] 清理僵尸时异常: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}
}
