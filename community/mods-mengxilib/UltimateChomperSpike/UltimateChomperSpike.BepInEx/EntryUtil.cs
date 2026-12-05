using Il2Cpp;
using MelonLoader;
namespace UltimateChomperSpike.BepInEx;

public static class EntryUtil
{
	public static bool HasUltimate(int id)
	{
		try
		{
			return Lawnf.TravelUltimate((UltiBuff)id);
		}
		catch
		{
			return false;
		}
	}

	public static bool HasAdvanced(int id)
	{
		try
		{
			return Lawnf.TravelAdvanced((AdvBuff)id);
		}
		catch
		{
			return false;
		}
	}
}
