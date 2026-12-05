using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

internal static class MoonlightHeiTaStyleModifiers
{
	internal static void ApplyAttackSpeedBoost(Plant plant, float speedMul, out float attackSpeedAdderDelta)
	{
		attackSpeedAdderDelta = 0f;
		if ((Object)(object)plant == null || speedMul <= 1.001f)
		{
			return;
		}
		try
		{
			float num = ((plant.attributeSpeed > 0.0001f) ? plant.attributeSpeed : 1f);
			plant.attributeSpeed = Mathf.Max(0.02f, speedMul * num);
		}
		catch
		{
		}
		try
		{
			attackSpeedAdderDelta = speedMul - 1f;
			plant.attackSpeedAdder += attackSpeedAdderDelta;
		}
		catch
		{
			attackSpeedAdderDelta = 0f;
		}
		try
		{
			float num2 = ((plant.thePlantSpeed > 0.0001f) ? plant.thePlantSpeed : 1f);
			plant.thePlantSpeed = speedMul * num2;
		}
		catch
		{
		}
		try
		{
			if (plant.thePlantAttackInterval > 0.01f)
			{
				plant.thePlantAttackInterval /= speedMul;
			}
		}
		catch
		{
		}
		try
		{
			if (plant.thePlantProduceInterval > 0.001f)
			{
				plant.thePlantProduceInterval /= speedMul;
			}
		}
		catch
		{
		}
	}

	internal static void RevertAttackSpeedBoost(Plant plant, float speedMul, float attackSpeedAdderDelta)
	{
		if ((Object)(object)plant == null || speedMul <= 1.001f)
		{
			return;
		}
		try
		{
			plant.attributeSpeed = Mathf.Max(0.02f, plant.attributeSpeed / speedMul);
		}
		catch
		{
		}
		try
		{
			plant.attackSpeedAdder -= attackSpeedAdderDelta;
		}
		catch
		{
		}
		try
		{
			plant.thePlantSpeed /= speedMul;
		}
		catch
		{
		}
		try
		{
			if (plant.thePlantAttackInterval > 0.01f)
			{
				plant.thePlantAttackInterval *= speedMul;
			}
		}
		catch
		{
		}
		try
		{
			if (plant.thePlantProduceInterval > 0.001f)
			{
				plant.thePlantProduceInterval *= speedMul;
			}
		}
		catch
		{
		}
	}

	internal static void AccelerateProduceCountdown(Plant plant, float factor)
	{
		if ((Object)(object)plant == null || factor <= 0f || factor >= 0.999f)
		{
			return;
		}
		try
		{
			if (plant.thePlantProduceCountDown > 0.001f)
			{
				plant.thePlantProduceCountDown *= factor;
			}
		}
		catch
		{
		}
	}

	internal static void TickProduceCountdown(Plant plant, float deltaTime, float recoverBoostPerSecond)
	{
		if ((Object)(object)plant == null || recoverBoostPerSecond <= 0f)
		{
			return;
		}
		try
		{
			if (plant.thePlantProduceCountDown > 0f)
			{
				plant.thePlantProduceCountDown -= deltaTime * recoverBoostPerSecond;
			}
		}
		catch
		{
		}
	}
}
