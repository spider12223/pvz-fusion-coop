using Il2Cpp;
using MelonLoader;
using CustomizeLib.MelonLoader;
using Unity.VisualScripting;
using UnityEngine;

namespace ZombieImitater.BepInEx;

public class ClearCold : MonoBehaviour
{
	public Zombie zombie;

	public void Update()
	{
		if ((Object)(object)zombie != (Object)null && !UnityObjectUtility.IsDestroyed((Object)(object)zombie))
		{
			zombie.freezeLevel = 0;
			if (ZombieExtensions.GetAttrTimers(zombie).coldTimer > 0f)
			{
				ZombieExtensions.UnCold(zombie);
				ZombieExtensions.GetAttrTimers(zombie).coldTimer = 0f;
			}
			if (ZombieExtensions.GetAttrTimers(zombie).freezeTimer > 0f)
			{
				ZombieExtensions.GetAttrTimers(zombie).freezeTimer = 0f;
				zombie.Unfreezing();
			}
		}
	}
}
