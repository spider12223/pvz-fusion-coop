using Il2Cpp;
using MelonLoader;
namespace MoonlightGrass.BepInEx;

public interface IMoonlightSkillCooldownTarget
{
	bool HasSkillMechanism { get; }

	void AccelerateSkillCooldown(float reduceRatio);
}
