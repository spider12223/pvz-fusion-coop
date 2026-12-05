using Il2Cpp;
using MelonLoader;
namespace PlanternDoomShroom.BepInEx;

internal static class PlanternDoomShroomGameState
{
	public static bool ExplosionEffectsActive { get; private set; }

	public static bool PermanentFogIllumination { get; private set; }

	public static void ActivateExplosionEffects()
	{
		ExplosionEffectsActive = true;
		PermanentFogIllumination = true;
		PlanternFusionAttackBuff.Reset();
		PlanternFusionRegistry.EnsureCustomParentIndexBuilt();
	}

	public static void ResetForNewBoard()
	{
		ExplosionEffectsActive = false;
		PermanentFogIllumination = false;
		PlanternFusionAttackBuff.Reset();
	}
}
