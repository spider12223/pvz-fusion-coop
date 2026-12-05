using Il2Cpp;
using MelonLoader;
using MengxiLib.MelonLoader.ExtensionData.Unity;
using MengxiLib.MelonLoader.LibTools;
using UnityEngine;

namespace MengxiLib.MelonLoader.Extra.ZombieExtra;

public static class ZombieExtra
{
	public static void AddColor(this Zombie zombie, Color color)
	{
		if (!((Object)(object)zombie == null))
		{
			ZombieColorData zombieColorData = ((Component)(object)zombie).GetData<ZombieColorData>(Strings.ZombieColorData).val.SetZombie(zombie).AddColor(color, (Zombie.ZombieColor)(-1));
			((Component)(object)zombie).SetData(Strings.ZombieColorData, zombieColorData);
		}
	}

	public static void AddColor(this Zombie zombie, Color color, Zombie.ZombieColor id)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)zombie == null))
		{
			ZombieColorData zombieColorData = ((Component)(object)zombie).GetData<ZombieColorData>(Strings.ZombieColorData).val.SetZombie(zombie).AddColor(color, id);
			((Component)(object)zombie).SetData(Strings.ZombieColorData, zombieColorData);
		}
	}

	public static void RemoveColor(this Zombie zombie, Color color)
	{
		if (!((Object)(object)zombie == null))
		{
			ZombieColorData zombieColorData = ((Component)(object)zombie).GetData<ZombieColorData>(Strings.ZombieColorData).val.SetZombie(zombie).RemoveColor(color);
			((Component)(object)zombie).SetData(Strings.ZombieColorData, zombieColorData);
		}
	}

	public static void RemoveColor(this Zombie zombie, Zombie.ZombieColor id)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)zombie == null))
		{
			ZombieColorData zombieColorData = ((Component)(object)zombie).GetData<ZombieColorData>(Strings.ZombieColorData).val.SetZombie(zombie).RemoveColor(id);
			((Component)(object)zombie).SetData(Strings.ZombieColorData, zombieColorData);
		}
	}
}
