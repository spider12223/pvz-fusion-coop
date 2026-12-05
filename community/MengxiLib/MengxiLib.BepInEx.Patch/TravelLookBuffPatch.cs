using Il2Cpp;
using MelonLoader;
using System;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using HarmonyLib;
using Il2CppSystem;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

[HarmonyPatch(typeof(TravelLookBuff))]
public static class TravelLookBuffPatch
{
	[HarmonyPatch("SetBuff")]
	[HarmonyPrefix]
	public static void PreSetBuff(TravelLookBuff __instance, Il2CppSystem.Object buff)
	{
		((TravelBuffOptionButton)(object)__instance).GeneralSet(buff);
	}

	[HarmonyPatch("SetBuff")]
	[HarmonyPostfix]
	public static void PostSetBuff(TravelLookBuff __instance)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		var (val, num) = ((TravelBuffOptionButton)(object)__instance).TryGetTypeAndID();
		if (CustomCore.CustomBuffIcon.ContainsKey((val, num)))
		{
			if (((TravelBuffOptionButton)__instance).show != null)
			{
				UnityEngine.Object.Destroy(((TravelBuffOptionButton)__instance).show);
			}
			((TravelBuffOptionButton)__instance).SetPlant(CustomCore.CustomBuffIcon[(val, num)]);
		}
		if (CustomCore.CustomBuffsBg.ContainsKey((val, num)))
		{
			((TravelBuffOptionButton)__instance).SetBackground((TravelBuffOptionButton.BgType)CustomCore.CustomBuffsBg[(val, num)]);
		}
		if (CustomCore.CustomDebuffs.ContainsKey(num) && (int)val == 3)
		{
			if (((TravelBuffOptionButton)__instance).show != null)
			{
				UnityEngine.Object.Destroy(((TravelBuffOptionButton)__instance).show);
			}
			((TravelBuffOptionButton)__instance).SetZombie(CustomCore.CustomDebuffs[num].Item2);
		}
		(bool, int) tuple2 = MultiLevelBuff.IsMultiLevelBuff(val, num);
		try
		{
			if (!tuple2.Item1)
			{
				return;
			}
			int[] buffArray = MultiLevelBuff.GetBuffArray();
			if (buffArray == null)
			{
				return;
			}
			int item = tuple2.Item2;
			int buffMaxLevel = MultiLevelBuff.GetBuffMaxLevel(val, num);
			if (TravelLookMenu.Instance.showAll)
			{
				__instance.SetText(buffArray[item] != 0, buffArray[item]);
				if (buffArray[item] <= buffMaxLevel && buffArray[item] != 0)
				{
					if (buffMaxLevel > 1)
					{
						__instance.SetText($"已开启（{buffArray[item]}级）");
					}
					else
					{
						__instance.SetText("已开启");
					}
				}
			}
			else
			{
				if (buffArray[item] < buffMaxLevel && buffMaxLevel != 1)
				{
					__instance.SetText($"{buffArray[item]}级");
				}
				else if (buffArray[item] >= buffMaxLevel && buffMaxLevel != 1)
				{
					__instance.SetText("已满级");
				}
				((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", buffArray);
			}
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

	[HarmonyPatch("OnMouseUpAsButton")]
	[HarmonyPrefix]
	public static bool PreOnMouseUpAsButton(TravelLookBuff __instance)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		(BuffType, int) tuple = ((TravelBuffOptionButton)(object)__instance).TryGetTypeAndID();
		BuffType item = tuple.Item1;
		int item2 = tuple.Item2;
		(bool, int) tuple2 = MultiLevelBuff.IsMultiLevelBuff(item, item2);
		bool flag = false;
		if (tuple2.Item1)
		{
			try
			{
				int[] buffArray = MultiLevelBuff.GetBuffArray();
				if (buffArray == null)
				{
					return true;
				}
				int item3 = tuple2.Item2;
				int buffMaxLevel = MultiLevelBuff.GetBuffMaxLevel(item, item2);
				if (TravelLookMenu.Instance.showAll)
				{
					MultiLevelBuff.AddBuffLevel(item, item2);
					__instance.SetText(buffArray[item3] != 0, buffArray[item3]);
					if (buffArray[item3] <= buffMaxLevel && buffArray[item3] != 0)
					{
						if (buffMaxLevel > 1)
						{
							__instance.SetText($"已开启（{buffArray[item3]}级）");
						}
						else
						{
							__instance.SetText("已开启");
						}
					}
					((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", buffArray);
					return false;
				}
				if (buffArray[item3] < buffMaxLevel && CoreTools.TravelAdvanced("升级") && buffMaxLevel != 1)
				{
					buffArray[item3]++;
					flag = true;
					if (buffArray[item3] >= buffMaxLevel)
					{
						__instance.SetText("已满级");
					}
					else
					{
						__instance.SetText($"{buffArray[item3]}级");
					}
				}
				if (buffArray[item3] >= buffMaxLevel)
				{
					__instance.SetText("已满级");
				}
				((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", buffArray);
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
			((TravelBuffOptionButton)__instance).manager.data.advBuffs.Remove(CoreTools.GetAdvBuffByString("升级"));
			return false;
		}
		return true;
	}
}
