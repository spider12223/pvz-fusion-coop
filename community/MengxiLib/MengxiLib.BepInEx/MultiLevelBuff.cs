using Il2Cpp;
using MelonLoader;
using MengxiLib.MelonLoader.ExtensionData.Basic;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MengxiLib.MelonLoader;

public static class MultiLevelBuff
{
	public static (bool, int) IsMultiLevelBuff(BuffType buffType, int returnID)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		(int, int) buffDataInDic = GetBuffDataInDic(buffType, returnID);
		(int, int) tuple = buffDataInDic;
		if (tuple.Item1 != -1 || tuple.Item2 != -1)
		{
			var (item, _) = buffDataInDic;
			return (buffDataInDic.Item2 > 0, item);
		}
		return (false, -1);
	}

	public static int GetBuffCurrentLevel(BuffType buffType, int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		(bool, int) tuple = IsMultiLevelBuff(buffType, id);
		if (tuple.Item1)
		{
			if (TravelMgr.Instance == null)
			{
				return 0;
			}
			int[] buffArray = GetBuffArray();
			if (buffArray == null)
			{
				return 0;
			}
			return buffArray[tuple.Item2];
		}
		return 0;
	}

	public static int GetBuffMaxLevel(BuffType buffType, int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetBuffDataInDic(buffType, id).Item2;
	}

	public static (int, int) GetBuffDataInDic(BuffType buffType, int id)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (CustomCore.CustomBuffsLevel.ContainsKey((buffType, id)))
		{
			return CustomCore.CustomBuffsLevel[(buffType, id)];
		}
		return (-1, -1);
	}

	public static int[] GetBuffArray()
	{
		return (int[])((Component)(object)TravelMgr.Instance).GetData("CustomBuffsLevel");
	}

	public static void AddBuffLevel(BuffType buffType, int buffID, int value = 1)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetBuffLevel(buffType, buffID, GetBuffCurrentLevel(buffType, buffID) + value);
	}

	public static void SetBuffLevel(BuffType buffType, int buffID, int value)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected I4, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected I4, but got Unknown
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		int num = value % (GetBuffMaxLevel(buffType, buffID) + 1);
		TravelData data = TravelMgr.Instance.data;
		int[] buffArray = GetBuffArray();
		BuffID buffID2 = new BuffID(buffID);
		int item = IsMultiLevelBuff(buffType, buffID).Item2;
		buffArray[item] = num;
		if (buffArray[item] > GetBuffMaxLevel(buffType, buffID))
		{
			buffArray[item] = 0;
		}
		if (buffArray[item] == 0)
		{
			switch ((int)buffType)
			{
			case 1:
				if (data.advBuffs.Contains(buffID2))
				{
					TravelMgr.Instance.data.advBuffs.Remove(buffID2);
				}
				break;
			case 2:
				if (data.ultiBuffs.Contains(buffID2))
				{
					data.ultiBuffs.Remove(buffID2);
				}
				if (data.ultiBuffs_lv2.Contains(buffID2))
				{
					data.ultiBuffs_lv2.Remove(buffID2);
				}
				break;
			case 3:
				if (data.travelDebuffs.Contains(buffID2))
				{
					data.travelDebuffs.Add(buffID2);
				}
				break;
			case 0:
				if (data.unlockedPlants.Contains(buffID2))
				{
					data.unlockedPlants.Add(buffID2);
				}
				break;
			}
		}
		else
		{
			switch ((int)buffType)
			{
			case 1:
				if (!data.advBuffs.Contains(buffID2))
				{
					data.advBuffs.Add(buffID2);
				}
				break;
			case 2:
				if (!data.ultiBuffs.Contains(buffID2))
				{
					data.ultiBuffs.Add(buffID2);
				}
				if (!data.ultiBuffs_lv2.Contains(buffID2))
				{
					data.ultiBuffs_lv2.Add(buffID2);
				}
				break;
			case 3:
				if (!data.travelDebuffs.Contains(buffID2))
				{
					data.travelDebuffs.Add(buffID2);
				}
				break;
			case 0:
				if (!data.unlockedPlants.Contains(buffID2))
				{
					data.unlockedPlants.Add(buffID2);
				}
				break;
			}
		}
		((Component)(object)TravelMgr.Instance).SetData("CustomBuffsLevel", buffArray);
	}

	public static int TravelCustomBuffLevel(BuffType buffType, int returnID)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetBuffCurrentLevel(buffType, returnID);
	}

	public static void SetToolText(UIButton self, BuffType buffType, int id, bool have)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		TextMeshProUGUI componentInChildren = ((Component)(object)self).GetComponentInChildren<TextMeshProUGUI>();
		int buffCurrentLevel = GetBuffCurrentLevel(buffType, id);
		if (!((Object)(object)componentInChildren == null))
		{
			if (have)
			{
				((TMP_Text)componentInChildren).text = $"已开启（{buffCurrentLevel}级）";
				((Graphic)(object)componentInChildren).color = Color.green;
			}
			else
			{
				((TMP_Text)componentInChildren).text = "已关闭";
				((Graphic)(object)componentInChildren).color = Color.white;
			}
		}
	}
}
