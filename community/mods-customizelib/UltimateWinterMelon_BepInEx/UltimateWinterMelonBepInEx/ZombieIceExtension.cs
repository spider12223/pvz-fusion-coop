using Object = UnityEngine.Object;
using Il2Cpp;
using MelonLoader;
using System;
using CustomizeLib.MelonLoader;
using UnityEngine;

namespace UltimateWinterMelonBepInEx;

public class ZombieIceExtension : MonoBehaviour
{
	public int iceLevel = 0;

	public Zombie parent = null;

	public float coldSpeed = -1f;

	public void Update()
	{
		try
		{
			if ((Object)(object)parent != (Object)null && (ZombieExtensions.GetAttrTimers(parent).coldTimer > 0f || ZombieExtensions.GetAttrTimers(parent).freezeTimer > 0f) && iceLevel > 0)
			{
				coldSpeed = (float)Math.Pow(0.95, iceLevel);
				coldSpeed = ((coldSpeed < 0.3f) ? 0.3f : coldSpeed);
				coldSpeed = ((coldSpeed > 0.5f) ? 0.5f : coldSpeed);
			}
			else if ((Object)(object)parent != (Object)null && (ZombieExtensions.GetAttrTimers(parent).coldTimer <= 0f || ZombieExtensions.GetAttrTimers(parent).freezeTimer <= 0f))
			{
				iceLevel = 0;
			}
			if (iceLevel > 75)
			{
				iceLevel = 75;
			}
			if ((Object)(object)parent != (Object)null && coldSpeed != -1f)
			{
				parent.coldSpeed = coldSpeed;
			}
		}
		catch (Exception)
		{
		}
	}
}
