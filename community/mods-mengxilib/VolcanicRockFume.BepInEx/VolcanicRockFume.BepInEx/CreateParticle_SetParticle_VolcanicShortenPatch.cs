using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace VolcanicRockFume.BepInEx;

[HarmonyPatch(typeof(ParticleManager), "SetParticle")]
internal static class CreateParticle_SetParticle_VolcanicShortenPatch
{
	private const int FireFumeShootParticleType = 101;

	private static void Postfix(ParticleType particleType, ref Particle __result)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		if (!VolcanicRockFumeFxScope.InVolcanicShoot || (Object)(object)__result == null || particleType != ParticleManager.GetLegacyType(FireFumeShootParticleType))
		{
			return;
		}
		try
		{
			FireFume currentFireFume = VolcanicRockFumeFxScope.CurrentFireFume;
			if ((Object)(object)currentFireFume != null && (int)((Plant)currentFireFume).thePlantType == VolcanicRockFume.PlantID)
			{
				VolcanicRockFume component = ((Component)(object)currentFireFume).gameObject.GetComponent<VolcanicRockFume>();
				if (component != null)
				{
					component.OnAfterAttack();
				}
			}
			float t = (Lawnf.TravelAdvanced((AdvBuff)VolcanicRockFume.BuffHotVolcano) ? 1.2f : 0.6f);
			Object.Destroy(((Component)(object)__result).gameObject, t);
		}
		catch
		{
		}
	}
}
