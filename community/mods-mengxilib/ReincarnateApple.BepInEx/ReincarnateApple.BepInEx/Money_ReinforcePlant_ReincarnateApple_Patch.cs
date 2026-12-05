using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace ReincarnateApple.BepInEx;

[HarmonyPatch(typeof(Money), "ReinforcePlant", new Type[] { typeof(Plant) })]
public static class Money_ReinforcePlant_ReincarnateApple_Patch
{
	private const int MONEY_COST = 50000;

	[HarmonyPrefix]
	public static bool Prefix(Plant plant)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != 5107)
		{
			return true;
		}
		try
		{
			if ((UnityEngine.Object)(object)Board.Instance == null)
			{
				return false;
			}
			if (Board.Instance.theMoney < 50000)
			{
				return false;
			}
			Apple component = ((Component)(object)plant).GetComponent<Apple>();
			if ((UnityEngine.Object)(object)component == null)
			{
				return false;
			}
			Board instance = Board.Instance;
			instance.theMoney -= 50000;
			plant.attributeCount = Mathf.Max(0, plant.attributeCount) + 1;
			plant.attributeCountdown = 0f;
			((Plant)component).UpdateText();
			try
			{
				if (plant.shoot != null)
				{
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(69, plant.shoot.position, plant.thePlantRow, true);
				}
				GameAPP.PlaySound(66, 0.8f, 1f);
			}
			catch
			{
			}
			return false;
		}
		catch (Exception ex)
		{
			ManualLogSource logger = Core.Logger;
			if (logger != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(47, 2, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("[ReincarnateApple] Money.ReinforcePlant 补丁异常: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("\n");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				logger.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
			return true;
		}
	}
}
