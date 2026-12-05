using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Events;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(AlmanacPlantMenu))]
public static class AlmanacPlantMenuPatch
{
	[HarmonyPatch("Awake")]
	[HarmonyPriority(0)]
	[HarmonyPostfix]
	public static void PostAwake(AlmanacPlantMenu __instance)
	{
		Transform transform = ((Component)(object)__instance).transform.FindChild("Scroll View/Viewport/Content");
		GameObject gameObject = UnityEngine.Object.Instantiate(transform.FindChild("LookRedCard").gameObject, transform);
		System.Action action = () =>
		{
			System.Func<PlantType, bool> func = (PlantType plantType) =>
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				return !System.Enum.IsDefined<PlantType>(plantType);
			};
			__instance.ShowPlants((Il2CppSystem.Func<PlantType, bool>)func);
		};
		UnityEvent unityEvent = new UnityEvent();
		unityEvent.AddListener(action);
		gameObject.GetComponent<UIButton>().clickEvent = unityEvent;
		gameObject.name = "LookCustomMengxi";
		CustomTabLabel.MarkPlants(gameObject.gameObject);
		gameObject.transform.localPosition = new Vector3(0f, -44f * (float)gameObject.transform.childCount + 72f, 0f);
		RectTransform component = ((Component)(object)__instance).transform.FindChild("Scroll View/Viewport/Content").GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.sizeDelta.x, component.sizeDelta.y + 80f);
	}
}
