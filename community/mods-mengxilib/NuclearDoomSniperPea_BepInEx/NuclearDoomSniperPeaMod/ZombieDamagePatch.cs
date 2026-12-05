using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace NuclearDoomSniperPeaMod;

[HarmonyPatch(typeof(Zombie), "TakeDamage")]
internal static class ZombieDamagePatch
{
	private static float _beforeHp;

	private static readonly List<NuclearDoomSniperPea> _activeInstances = new List<NuclearDoomSniperPea>();

	internal static void RegisterInstance(NuclearDoomSniperPea instance)
	{
		if (instance == null)
		{
			return;
		}
		lock (_activeInstances)
		{
			if (!_activeInstances.Contains(instance))
			{
				_activeInstances.Add(instance);
			}
		}
	}

	internal static void UnregisterInstance(NuclearDoomSniperPea instance)
	{
		if (instance == null)
		{
			return;
		}
		lock (_activeInstances)
		{
			_activeInstances.Remove(instance);
		}
	}

	[HarmonyPrefix]
	private static void Prefix(Zombie __instance)
	{
		try
		{
			if (!((Object)(object)__instance == null))
			{
				_beforeHp = __instance.theHealth + __instance.theFirstArmorHealth + __instance.theSecondArmorHealth;
			}
		}
		catch
		{
			_beforeHp = 0f;
		}
	}

	[HarmonyPostfix]
	private static void Postfix(Zombie __instance)
	{
		try
		{
			if ((Object)(object)__instance == null)
			{
				return;
			}
			float num = __instance.theHealth + __instance.theFirstArmorHealth + __instance.theSecondArmorHealth;
			float num2 = _beforeHp - num;
			if (!(num2 > 0f))
			{
				return;
			}
			lock (_activeInstances)
			{
				if (_activeInstances.Count == 0)
				{
					return;
				}
				for (int i = 0; i < _activeInstances.Count; i++)
				{
					NuclearDoomSniperPea nuclearDoomSniperPea = _activeInstances[i];
					if (nuclearDoomSniperPea != null)
					{
						try
						{
							nuclearDoomSniperPea.OnZombieDamagedForMark(__instance, num2);
						}
						catch
						{
						}
					}
				}
			}
		}
		catch
		{
		}
	}
}
