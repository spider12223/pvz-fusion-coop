using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace UltimateIronGargantuarMod;

public class PlantCrushDamageComponent : MonoBehaviour
{
	private Plant plant;

	private float damageTimer;

	private int damageAmount;

	private bool isActive;

	private void Start()
	{
		plant = GetComponent<Plant>();
	}

	private void Update()
	{
		if (!isActive || (UnityEngine.Object)(object)plant == null || plant.dying)
		{
			return;
		}
		try
		{
			damageTimer += Time.deltaTime;
			if (damageTimer >= 1f)
			{
				plant.TakeDamage(damageAmount);
				damageTimer = 0f;
			}
		}
		catch (Exception ex)
		{
			ManualLogSource log = Plugin.Log;
			if (log != null)
			{
				bool isEnabled = true;
				BepInExErrorLogInterpolatedStringHandler bepInExErrorLogInterpolatedStringHandler = new BepInExErrorLogInterpolatedStringHandler(40, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExErrorLogInterpolatedStringHandler.AppendLiteral("PlantCrushDamageComponent Update error: ");
					bepInExErrorLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				log.LogError(bepInExErrorLogInterpolatedStringHandler);
			}
		}
	}

	public void StartDamage(int damage)
	{
		damageAmount = damage;
		isActive = true;
		damageTimer = 0f;
	}

	public void StopDamage()
	{
		isActive = false;
	}
}
