using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace MoonlightGrass.BepInEx;

internal static class MoonlightBuffApplier
{
	internal static void ApplyToPlant(Plant target)
	{
		if (!((Object)(object)target == null) && !target.dying && target.thePlantHealth > 0)
		{
			if (MoonlightSkillCooldownHelper.PlantHasSkillMechanism(target))
			{
				MoonlightSkillCooldownHelper.AccelerateSkillCooldown(target, 0.5f);
				MoonlightSkillCooldownBuff.Apply(target, 60f);
			}
			else if (MoonlightAttackSpeedBuff.PlantCanBenefitAttackSpeed(target))
			{
				MoonlightAttackSpeedBuff.Apply(target, 60f);
			}
		}
	}
}
