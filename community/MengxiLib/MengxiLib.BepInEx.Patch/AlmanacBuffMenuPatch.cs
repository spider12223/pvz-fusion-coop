using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(AlmanacBuffMenu))]
public static class AlmanacBuffMenuPatch
{
	[HarmonyPatch("OnToolClick")]
	[HarmonyPrefix]
	public static bool PreOnToolClick(AlmanacBuffMenu __instance, ref UIButton button)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)__instance.current == null)
		{
			return true;
		}
		Il2CppSystem.Object buff = __instance.cardInfos[__instance.current].buff;
		(BuffType, int) typeAndID = TravelExtensions.GetTypeAndID(buff);
		BuffType item = typeAndID.Item1;
		int item2 = typeAndID.Item2;
		(bool, int) tuple = MultiLevelBuff.IsMultiLevelBuff(item, item2);
		bool flag = false;
		if (tuple.Item1)
		{
			try
			{
				TextMeshProUGUI componentInChildren = ((Component)(object)button).GetComponentInChildren<TextMeshProUGUI>();
				int[] buffArray = MultiLevelBuff.GetBuffArray();
				if (buffArray == null)
				{
					return true;
				}
				int item3 = tuple.Item2;
				int buffMaxLevel = MultiLevelBuff.GetBuffMaxLevel(item, item2);
				if (__instance.editMode)
				{
					MultiLevelBuff.AddBuffLevel(item, item2);
					MultiLevelBuff.SetToolText(button, item, item2, buffArray[item3] != 0);
					((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", buffArray);
					float num = (Lawnf.HasTravelBuff(buff) ? 0f : 1f);
					((Component)(object)__instance.current).GetComponent<Image>().color = new Color(num, 1f, num, 1f);
					return false;
				}
				if (buffArray[item3] < buffMaxLevel && CoreTools.TravelAdvanced("升级") && buffMaxLevel != 1)
				{
					buffArray[item3]++;
					flag = true;
					if (buffArray[item3] >= buffMaxLevel)
					{
						((TMP_Text)componentInChildren).text = "已满级";
					}
					else
					{
						((TMP_Text)componentInChildren).text = $"{buffArray[item3]}级";
					}
				}
				if (buffArray[item3] >= buffMaxLevel)
				{
					((TMP_Text)componentInChildren).text = "已满级";
				}
				((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", buffArray);
				float num2 = (Lawnf.HasTravelBuff(buff) ? 0f : 1f);
				((Component)(object)__instance.current).GetComponent<Image>().color = new Color(num2, 1f, num2, 1f);
			}
			catch (System.ArgumentException ex)
			{
				ManualLogSource cLogger = CustomCore.CLogger;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(12, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("StackTrace: ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.StackTrace);
				}
				cLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		if (flag)
		{
			TravelMgr.Instance.data.advBuffs.Remove(CoreTools.GetAdvBuffByString("升级"));
			return false;
		}
		return true;
	}

	[HarmonyPatch("OnCardClick")]
	[HarmonyPostfix]
	public static void PostOnCardClick(AlmanacBuffMenu __instance, ref AlmanacCardUI card)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		UIButton component = ((Component)(object)__instance).transform.FindChild("Tool").GetComponent<UIButton>();
		((Component)(object)component).GetComponentInChildren<TextMeshProUGUI>();
		if ((UnityEngine.Object)(object)__instance.current == null || !__instance.cardInfos.ContainsKey(__instance.current))
		{
			return;
		}
		(BuffType, int) typeAndID = TravelExtensions.GetTypeAndID(__instance.cardInfos[__instance.current].buff);
		BuffType item = typeAndID.Item1;
		int item2 = typeAndID.Item2;
		int[] buffArray = MultiLevelBuff.GetBuffArray();
		if (buffArray != null)
		{
			(bool, int) tuple = MultiLevelBuff.IsMultiLevelBuff(item, item2);
			if (tuple.Item1)
			{
				MultiLevelBuff.SetToolText(component, item, item2, buffArray[tuple.Item2] != 0);
			}
		}
	}

	[HarmonyPatch("InitMenu")]
	[HarmonyPrefix]
	public static void PreInitMenu(AlmanacBuffMenu __instance, out bool __state)
	{
		__state = __instance.inited;
	}

	[HarmonyPatch("InitMenu")]
	[HarmonyPostfix]
	public static void PostInitMenu(AlmanacBuffMenu __instance, bool __state)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected I4, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Invalid comparison between Unknown and I4
		//IL_0182: Expected Obj, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Invalid comparison between Unknown and I4
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Expected Obj, but got Unknown
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		if (__state)
		{
			return;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(((Component)(object)__instance).transform.FindChild("Scroll View/Viewport/Content/curseBuffs").gameObject, ((Component)(object)__instance).transform.FindChild("Scroll View/Viewport/Content"));
		gameObject.name = "customBuffs";
		((TMP_Text)gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>()).text = "二创词条";
		Il2CppSystem.Collections.Generic.List<AlmanacCardUI> list = new Il2CppSystem.Collections.Generic.List<AlmanacCardUI>();
		int num = 0;
		(BuffType, int) key;
		foreach (System.Collections.Generic.KeyValuePair<(BuffType, int), (string, PlantType, ZombieType)> customBuff in CustomCore.CustomBuffs)
		{
			customBuff.Deconstruct(out key, out var value);
			(BuffType, int) tuple = key;
			(string, PlantType, ZombieType) tuple2 = value;
			BuffType item = tuple.Item1;
			int item2 = tuple.Item2;
			string item3 = tuple2.Item1;
			PlantType item4 = tuple2.Item2;
			ZombieType item5 = tuple2.Item3;
			Il2CppSystem.Object obj = new Il2CppSystem.Object();
			switch ((int)item)
			{
			case 0:
				obj = Il2CppExtensions.BoxEnumToIl2Object<TravelUnlocks>((object)item2);
				break;
			case 1:
				obj = Il2CppExtensions.BoxEnumToIl2Object<AdvBuff>((object)item2);
				break;
			case 2:
				obj = Il2CppExtensions.BoxEnumToIl2Object<UltiBuff>((object)item2);
				break;
			case 3:
				obj = Il2CppExtensions.BoxEnumToIl2Object<TravelDebuff>((object)item2);
				break;
			case 4:
				obj = Il2CppExtensions.BoxEnumToIl2Object<InvestBuff>((object)item2);
				break;
			}
			if (Lawnf.HasTravelBuff(obj) || __instance.editMode || !AlmanacBuffMenu.lookBuff)
			{
				AlmanacBuffMenu.CardInfo val = new AlmanacBuffMenu.CardInfo
				{
					buff = obj,
					description = item3,
					isZombie = ((int)item == 3)
				};
				if ((int)item == 3)
				{
					val.zombieType = item5;
				}
				else
				{
					val.plantType = item4;
				}
				__instance.CreateCardUI(val, list);
				if (__instance.editMode)
				{
					float num2 = (Lawnf.HasTravelBuff(obj) ? 0f : 1f);
					((Component)(object)list[num]).GetComponent<Image>().color = new Color(num2, 1f, num2, 1f);
					num++;
				}
			}
		}
		foreach (AlmanacCardUI item10 in list)
		{
			((Component)(object)item10).gameObject.SetActive(value: false);
		}
		System.Action action = () =>
		{
			__instance.SetAllCards(false);
			foreach (AlmanacCardUI item11 in list)
			{
				((Component)(object)item11).gameObject.SetActive(value: true);
			}
		};
		UnityEvent unityEvent = new UnityEvent();
		unityEvent.AddListener(action);
		gameObject.GetComponent<UIButton>().clickEvent = unityEvent;
		foreach (System.Collections.Generic.KeyValuePair<(BuffType, int), (AlmanacBuffType, PlantType, ZombieType)> item12 in CustomCore.CustomAlmanacBuffType)
		{
			item12.Deconstruct(out key, out var value2);
			(BuffType, int) tuple3 = key;
			(AlmanacBuffType, PlantType, ZombieType) tuple4 = value2;
			int item6 = tuple3.Item2;
			AlmanacBuffType item7 = tuple4.Item1;
			PlantType item8 = tuple4.Item2;
			ZombieType item9 = tuple4.Item3;
			Il2CppSystem.Object obj2 = new Il2CppSystem.Object();
			Il2CppSystem.Collections.Generic.List<AlmanacCardUI> list2 = new Il2CppSystem.Collections.Generic.List<AlmanacCardUI>();
			switch (item7)
			{
			case AlmanacBuffType.WeakUltimate:
				obj2 = Il2CppExtensions.BoxEnumToIl2Object<AdvBuff>((object)item6);
				list2 = __instance.weakUltiBuffs;
				break;
			case AlmanacBuffType.StrongUltimate:
				obj2 = Il2CppExtensions.BoxEnumToIl2Object<UltiBuff>((object)item6);
				list2 = __instance.strongUltiBuffs;
				break;
			case AlmanacBuffType.General:
				obj2 = Il2CppExtensions.BoxEnumToIl2Object<AdvBuff>((object)item6);
				list2 = __instance.generalBuffs;
				break;
			case AlmanacBuffType.Random:
				obj2 = Il2CppExtensions.BoxEnumToIl2Object<AdvBuff>((object)item6);
				list2 = __instance.randomBuffs;
				break;
			case AlmanacBuffType.Curse:
				obj2 = Il2CppExtensions.BoxEnumToIl2Object<AdvBuff>((object)item6);
				list2 = __instance.curseBuffs;
				break;
			case AlmanacBuffType.Rogue:
				obj2 = Il2CppExtensions.BoxEnumToIl2Object<AdvBuff>((object)item6);
				list2 = __instance.generalBuffs;
				break;
			case AlmanacBuffType.Combo:
				obj2 = Il2CppExtensions.BoxEnumToIl2Object<AdvBuff>((object)item6);
				list2 = __instance.comboBuffs;
				break;
			case AlmanacBuffType.Tiny:
				obj2 = Il2CppExtensions.BoxEnumToIl2Object<AdvBuff>((object)item6);
				list2 = __instance.tinyBuffs;
				break;
			case AlmanacBuffType.Zombie:
				obj2 = Il2CppExtensions.BoxEnumToIl2Object<TravelDebuff>((object)item6);
				list2 = __instance.zombieBuffs;
				break;
			case AlmanacBuffType.Shooting:
				obj2 = Il2CppExtensions.BoxEnumToIl2Object<AdvBuff>((object)item6);
				list2 = __instance.shootingBuffs;
				break;
			}
			if (Lawnf.HasTravelBuff(obj2) || __instance.editMode || !AlmanacBuffMenu.lookBuff)
			{
				AlmanacBuffMenu.CardInfo val2 = new AlmanacBuffMenu.CardInfo
				{
					buff = obj2,
					description = TravelMgr.Instance.GetText(obj2),
					isZombie = (item7 == AlmanacBuffType.Zombie)
				};
				if (item7 == AlmanacBuffType.Zombie)
				{
					val2.zombieType = item9;
				}
				else
				{
					val2.plantType = item8;
				}
				__instance.CreateCardUI(val2, list2);
			}
		}
	}

	[HarmonyPatch("OnCardClick")]
	[HarmonyPostfix]
	public static void PostOnCardClick(AlmanacBuffMenu __instance, AlmanacCardUI card)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		var (item, item2) = TravelExtensions.GetTypeAndID(__instance.cardInfos[card].buff);
		if (CustomCore.CustomBuffsBg.ContainsKey((item, item2)))
		{
			if (CustomCore.CustomBuffsBg[(item, item2)].BgType == (int)BuffBgType.Day)
			{
				__instance.windowBackground.sprite = __instance.day;
			}
			else if (CustomCore.CustomBuffsBg[(item, item2)].BgType == (int)BuffBgType.Night)
			{
				__instance.windowBackground.sprite = __instance.night;
			}
			else if (CustomCore.CustomBuffsBg[(item, item2)].BgType == (int)BuffBgType.Night)
			{
				__instance.windowBackground.sprite = __instance.pool;
			}
		}
	}
}
