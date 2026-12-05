using Il2Cpp;
using MelonLoader;
namespace UltimateChomperSpike.BepInEx;

public static class CarUtil
{
	public static bool IsCarZombie(Zombie z)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (z == null)
			{
				return false;
			}
			return TypeMgr.IsDriverZombie(z.theZombieType);
		}
		catch
		{
			return false;
		}
	}
}
