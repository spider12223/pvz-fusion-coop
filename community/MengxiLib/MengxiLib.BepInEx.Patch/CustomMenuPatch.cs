using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(CustomMenu))]
public static class CustomMenuPatch
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	public static void PostAwake(CustomMenu __instance)
	{
		if (!GameAPP.canvas.IsObjExist() || GameAPP.canvas.childCount <= 0 || !(GameAPP.canvas.GetChild(0).name == "ChallengeMenu(Clone)") || !GameAPP.canvas.GetChild(0).FindChild("Levels").IsObjExist())
		{
			return;
		}
		Transform transform = GameAPP.canvas.GetChild(0).FindChild("Levels").FindChild("FirstBtns")
			.FindChild("CustomLevels");
		if (transform.IsObjExist())
		{
			transform.GetChild(1).GetComponent<BoxCollider2D>().enabled = false;
		}
		Action action = () =>
		{
			if (GameAPP.canvas.IsObjExist() && GameAPP.canvas.GetChild(0).FindChild("Levels").IsObjExist())
			{
				Transform transform2 = GameAPP.canvas.GetChild(0).FindChild("Levels").FindChild("FirstBtns")
					.FindChild("CustomLevels");
				if (transform2.IsObjExist())
				{
					transform2.GetChild(1).GetComponent<BoxCollider2D>().enabled = true;
				}
			}
		};
		((Component)(object)__instance).transform.FindChild("LowerButtons/Exit").GetComponent<UIButton>().clickEvent.AddListener(action);
	}
}
