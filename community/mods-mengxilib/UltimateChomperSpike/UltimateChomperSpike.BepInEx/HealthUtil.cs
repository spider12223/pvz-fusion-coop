using Il2Cpp;
using MelonLoader;
namespace UltimateChomperSpike.BepInEx;

public static class HealthUtil
{
	public static bool IsBelowHalfHealth(Zombie z)
	{
		try
		{
			if (z == null)
			{
				return false;
			}
			long theMaxHealth = z.theMaxHealth;
			if (theMaxHealth <= 0)
			{
				return false;
			}
			return z.theHealth * 2 < theMaxHealth;
		}
		catch
		{
			return false;
		}
	}
}
