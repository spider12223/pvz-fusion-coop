using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using HarmonyLib;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(AlmanacPlantWindow))]
public static class AlmanacPlantWindowPatch
{
	[HarmonyPatch("SetPlant")]
	[HarmonyPostfix]
	public static void PostInitWindow(AlmanacPlantWindow __instance, ref PlantType thePlantType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected I4, but got Unknown
		PlantType key = thePlantType;
		if (CustomCore.CustomPlantsSkin.ContainsKey(key))
		{
			__instance.skinButton.SetActive(CustomCore.CustomPlantsSkin.ContainsKey(key));
		}
		PlantType val = thePlantType;
		if (CustomCore.CustomPlantTypes.Contains(val))
		{
			__instance.skinButton.SetActive(CustomCore.CustomPlantsSkin.ContainsKey(val));
		}
		PlantType val2 = thePlantType;
		if (CustomCore.CustomPlantsSkinActive.ContainsKey(val2) && CustomCore.CustomPlantsSkinActive[val2])
		{
			return;
		}
		string text = Directory.GetParent(Application.dataPath)?.FullName;
		if (text == null)
		{
			return;
		}
		string path = Path.Combine(text, "BepInEx", "plugins", "Skin");
		if (Directory.Exists(path))
		{
			Regex regex = new Regex($"^skin_{(int)val2}(?!\\d).*$", RegexOptions.IgnoreCase);
			List<string> list = (from str in Directory.GetFiles(path)
				where regex.IsMatch(Path.GetFileNameWithoutExtension(str))
				select str).ToList();
			__instance.skinButton.SetActive(list.Count > 0);
		}
	}

	[HarmonyPatch("LeftSkin")]
	[HarmonyPrefix]
	public static void PreLeftSkin(AlmanacPlantWindow __instance, out (bool active, int oldIndex) __state)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		__state = (active: __instance.skinButton.active, oldIndex: GameAPP.resourcesManager.plantSkinDic[__instance.currentPlantType]);
	}

	[HarmonyPatch("LeftSkin")]
	[HarmonyPostfix]
	public static void PostLeftSkin(AlmanacPlantWindow __instance, (bool active, int oldIndex) __state)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		__instance.skinButton.SetActive(__state.active);
		PatchMgr.OnChangeSkin(__instance.currentPlantType, GameAPP.resourcesManager.plantSkinDic[__instance.currentPlantType]);
		PatchMgr.RunSkinScript(__instance.currentPlantType, __state.oldIndex, GameAPP.resourcesManager.plantSkinDic[__instance.currentPlantType]);
		PatchMgr.SaveSkin();
	}

	[HarmonyPatch("RightSkin")]
	[HarmonyPrefix]
	public static void PreRightSkin(AlmanacPlantWindow __instance, out (bool active, int oldIndex) __state)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		__state = (active: __instance.skinButton.active, oldIndex: GameAPP.resourcesManager.plantSkinDic[__instance.currentPlantType]);
	}

	[HarmonyPatch("RightSkin")]
	[HarmonyPostfix]
	public static void PostRightSkin(AlmanacPlantWindow __instance, (bool active, int oldIndex) __state)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		__instance.skinButton.SetActive(__state.active);
		PatchMgr.OnChangeSkin(__instance.currentPlantType, GameAPP.resourcesManager.plantSkinDic[__instance.currentPlantType]);
		PatchMgr.RunSkinScript(__instance.currentPlantType, __state.oldIndex, GameAPP.resourcesManager.plantSkinDic[__instance.currentPlantType]);
		PatchMgr.SaveSkin();
	}
}
