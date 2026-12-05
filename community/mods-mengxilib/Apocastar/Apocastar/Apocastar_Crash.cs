using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Apocastar;

[HarmonyPatch(typeof(BigStar), "Crash")]
public class Apocastar_Crash
{
	[HarmonyPrefix]
	private static bool Prefix(BigStar __instance)
	{
		if (!((Component)(object)__instance).gameObject.name.Contains("UltimateMateorite"))
		{
			return true;
		}
		global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(49, ((Component)(object)__instance).gameObject.transform.position, 2, true);
		DamageAllZombies(1800);
		__instance.CreateStars((BulletType)39);
		Object.Destroy(((Component)(object)__instance).gameObject);
		return false;
	}

	private static void DamageAllZombies(int damage)
	{
		Board instance = Board.Instance;
		Il2CppSystem.Collections.Generic.List<Zombie> list = (((Object)(object)instance != null) ? instance.zombieArray : null);
		if (list == null)
		{
			return;
		}
		System.Collections.Generic.List<Zombie> list2 = new System.Collections.Generic.List<Zombie>();
		for (int i = 0; i < list.Count; i++)
		{
			Zombie val = list._items[i];
			if ((Object)(object)val != null && ((Component)(object)val).gameObject != null && ((Component)(object)val).gameObject.activeInHierarchy)
			{
				list2.Add(val);
			}
		}
		foreach (Zombie item in list2)
		{
			if (!((Object)(object)item != null) || !(((Component)(object)item).gameObject != null) || !((Component)(object)item).gameObject.activeInHierarchy)
			{
				continue;
			}
			bool isMindControlled = item.isMindControlled;
			ManualLogSource logger = Core.Instance.Logger;
			bool isEnabled = true;
			BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(47, 2, ref isEnabled);
			if (isEnabled)
			{
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 僵尸 ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(((Object)(object)item).name);
				bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 的isMindControlled状态: ");
				bepInExInfoLogInterpolatedStringHandler.AppendFormatted(isMindControlled);
			}
			logger.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			if (!isMindControlled)
			{
				((Entity)item).TakeDamage(damage, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
				ManualLogSource logger2 = Core.Instance.Logger;
				bool isEnabled2 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(34, 2, ref isEnabled2);
				if (isEnabled2)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 对僵尸 ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(((Object)(object)item).name);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 造成 ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(damage);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral(" 点伤害");
				}
				logger2.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
			else
			{
				ManualLogSource logger3 = Core.Instance.Logger;
				bool isEnabled3 = true;
				bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler(35, 1, ref isEnabled3);
				if (isEnabled3)
				{
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("Apocastar植物BepInEx版本: 跳过魅惑僵尸 ");
					bepInExInfoLogInterpolatedStringHandler.AppendFormatted(((Object)(object)item).name);
					bepInExInfoLogInterpolatedStringHandler.AppendLiteral("，不造成伤害");
				}
				logger3.LogInfo(bepInExInfoLogInterpolatedStringHandler);
			}
		}
	}
}
