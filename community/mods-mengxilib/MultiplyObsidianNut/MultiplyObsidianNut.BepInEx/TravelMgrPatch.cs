using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MultiplyObsidianNut.BepInEx;

public static class TravelMgrPatch
{
	private static bool _resolved;

	private static readonly System.Collections.Generic.List<string> BuffTexts = new System.Collections.Generic.List<string> { "生生不息：终极黑曜石高坚果每秒额外恢复500点血量", "挖掘免疫：终极黑曜石高坚果为全场植物提供免疫矿工挖掘功能", "撑杆传送：所有撑杆僵尸跳跃时传送到植物前方9格" };

	public static void EnsureBuffIdsResolved()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected I4, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected I4, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected I4, but got Unknown
		if (_resolved)
		{
			return;
		}
		try
		{
			if (TravelDictionary.advancedBuffsText == null)
			{
				Debug.LogWarning("MultiplyObsidianNut: TravelDictionary.advancedBuffsText 为空，暂时无法解析自定义词条 ID");
				return;
			}
			int num = 0;
			foreach (Il2CppSystem.Collections.Generic.KeyValuePair<AdvBuff, string> item in TravelDictionary.advancedBuffsText)
			{
				AdvBuff key = item.Key;
				string value = item.Value;
				if (value == BuffTexts[0] && MultiplyObsidianNut.Buff1 == -1)
				{
					MultiplyObsidianNut.Buff1 = (int)key;
					num++;
				}
				else if (value == BuffTexts[1] && MultiplyObsidianNut.Buff2 == -1)
				{
					MultiplyObsidianNut.Buff2 = (int)key;
					num++;
				}
				else if (value == BuffTexts[2] && MultiplyObsidianNut.Buff4 == -1)
				{
					MultiplyObsidianNut.Buff4 = (int)key;
					num++;
				}
				if (num >= BuffTexts.Count)
				{
					break;
				}
			}
			_resolved = true;
			Debug.Log($"MultiplyObsidianNut: 自定义词条 ID 解析完成，Buff1={MultiplyObsidianNut.Buff1}, Buff2={MultiplyObsidianNut.Buff2}, Buff4={MultiplyObsidianNut.Buff4}");
		}
		catch (Exception ex)
		{
			Debug.LogError("MultiplyObsidianNut: 解析自定义词条 ID 失败: " + ex.Message + "\n" + ex.StackTrace);
		}
	}
}
