using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem;
using MengxiLib.MelonLoader.Coexist;
using UnityEngine;
using UnityEngine.Events;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(AlmanacZombieMenu))]
public class AlmanacZombieMenuPatch
{
	[HarmonyPatch("Start")]
	[HarmonyPriority(0)]
	[HarmonyPostfix]
	public static void Postfix(AlmanacZombieMenu __instance)
	{
		bool foreignLibPresent = CoexistMode.ForeignLibPresent;
		GameObject gameObject = UnityEngine.Object.Instantiate(((Component)(object)__instance).transform.Find("LookAll_1").gameObject, ((Component)(object)__instance).transform);
		gameObject.name = "LoolAllOtherMengxi";
		gameObject.transform.localPosition = new Vector2(440f, foreignLibPresent ? (-543) : (-499));
		CustomTabLabel.MarkZombies(gameObject.gameObject);
		UnityEvent unityEvent = new UnityEvent();
		System.Action action = () =>
		{
			System.Func<ZombieType, bool> func = (ZombieType zt) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return !System.Enum.IsDefined<ZombieType>(zt);
			};
			__instance.ShowZombieCards((Il2CppSystem.Func<ZombieType, bool>)func);
		};
		unityEvent.AddListener(action);
		gameObject.GetComponent<UIButton>().clickEvent = unityEvent;
	}
}
