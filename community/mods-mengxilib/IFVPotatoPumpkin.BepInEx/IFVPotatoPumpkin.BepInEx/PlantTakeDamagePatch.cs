using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace IFVPotatoPumpkin.BepInEx;

[HarmonyPatch(typeof(Plant), "TakeDamage")]
internal static class PlantTakeDamagePatch
{
	[HarmonyPostfix]
	public static void Postfix(Plant __instance, int damage, DamageType damageType)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((UnityEngine.Object)(object)__instance == null)
			{
				return;
			}
			PlantType thePlantType;
			try
			{
				thePlantType = __instance.thePlantType;
			}
			catch
			{
				return;
			}
			if ((int)thePlantType != 1791 || ((Component)(object)__instance).transform == null || (UnityEngine.Object)(object)((Component)(object)__instance).GetComponent<IFVPumpkin>() == null)
			{
				return;
			}
			Vector3 position = ((Component)(object)__instance).transform.position;
			int num = __instance.thePlantRow;
			if (num < 0)
			{
				num = 0;
			}
			LayerMask zombieLayer = ((Entity)__instance).zombieLayer;
			AoeDamage.SmallBombPotato(position, 1f, zombieLayer, num, 500, thePlantType, (Action<Zombie>)null);
			try
			{
				if ((UnityEngine.Object)(object)ParticleManager.Instance != null)
				{
					ParticleManager.Instance.SetParticle((ParticleType)8, new Vector2(position.x, position.y), 11, true, 0f);
				}
				else
				{
					global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(8, position, num, true);
				}
			}
			catch
			{
			}
			try
			{
				GameAPP.PlaySound(47, 0.5f, 1f);
			}
			catch
			{
			}
			IFVPotatoPumpkinComponent component = ((Component)(object)__instance).gameObject.GetComponent<IFVPotatoPumpkinComponent>();
			if (component != null)
			{
				component.RefreshVisualImmediate();
			}
		}
		catch
		{
		}
	}
}
