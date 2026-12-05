using Il2Cpp;
using MelonLoader;
namespace SuperObsidianGatling2;

internal static class DamageMultiplierHelper
{
	internal static double GetDamageMultByMissingPercent(int hp, int maxHp)
	{
		if (maxHp <= 0)
		{
			return 1.0;
		}
		double num = (1.0 - (double)hp / (double)maxHp) * 100.0;
		if (num < 0.0)
		{
			num = 0.0;
		}
		if (num > 100.0)
		{
			num = 100.0;
		}
		return 1.0 + num * 0.03;
	}
}
