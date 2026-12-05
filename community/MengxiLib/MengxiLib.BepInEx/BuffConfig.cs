using Il2Cpp;
using MelonLoader;
using System;

namespace MengxiLib.MelonLoader;

public struct BuffConfig
{
	public int? ID = null;

	public string desc = "";

	public BuffType type = (BuffType)0;

	public PlantType iconPlant = (PlantType)0;

	public ZombieType iconZombie = (ZombieType)0;

	public int maxLevel = 1;

	public Func<bool> unlock = () => true;

	public int cost = 5000;

	public BuffBgType backGround = BuffBgType.Day;

	public PlantType lockPlantType = (PlantType)0;

	public bool probably = false;

	public AlmanacBuffType almanac = AlmanacBuffType.Default;

	public BuffConfig()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
	}
}
