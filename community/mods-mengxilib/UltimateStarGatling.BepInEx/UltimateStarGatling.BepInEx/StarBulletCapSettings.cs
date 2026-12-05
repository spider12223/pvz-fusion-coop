using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;

namespace UltimateStarGatling.BepInEx;

internal static class StarBulletCapSettings
{
	internal static MelonPreferences_Entry<bool> ShowIntroConfig;

	internal static MelonPreferences_Entry<string> OptionValuesConfig;

	internal static MelonPreferences_Entry<float> PanelScaleConfig;

	internal const string DefaultOptionValues = "100,200,300,500,800,1500,4000";

	internal const int MinCap = 16;

	internal const int MaxCap = 4000;

	internal const float MinPanelScale = 1f;

	internal const float MaxPanelScale = 1.7f;

	internal static bool ShowIntro
	{
		get
		{
			try
			{
				return ShowIntroConfig == null || ShowIntroConfig.Value;
			}
			catch
			{
				return true;
			}
		}
	}

	internal static void SetShowIntro(bool on)
	{
		try
		{
			if (ShowIntroConfig != null)
			{
				ShowIntroConfig.Value = on;
			}
		}
		catch
		{
		}
	}

	internal static float PanelScale()
	{
		float num = 1.45f;
		try
		{
			if (PanelScaleConfig != null)
			{
				num = PanelScaleConfig.Value;
			}
		}
		catch
		{
		}
		if (num < 1f)
		{
			num = 1f;
		}
		else if (num > 1.7f)
		{
			num = 1.7f;
		}
		return num;
	}

	internal static int CurrentCap()
	{
		try
		{
			return StarBulletMerge.MaxLive;
		}
		catch
		{
			return 500;
		}
	}

	internal static void ApplyCap(int value)
	{
		try
		{
			if (value < 16)
			{
				value = 16;
			}
			else if (value > 4000)
			{
				value = 4000;
			}
			if (StarBulletMerge.MaxLiveConfig != null)
			{
				StarBulletMerge.MaxLiveConfig.Value = value;
			}
		}
		catch (Exception ex)
		{
			HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 写入大帝子弹上限失败：" + ex.Message);
		}
	}

	internal static List<int> OptionValues()
	{
		List<int> list = new List<int>();
		try
		{
			string text = ((OptionValuesConfig == null) ? "100,200,300,500,800,1500,4000" : OptionValuesConfig.Value);
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(new char[5] { ',', '，', ';', '；', ' ' }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					if (int.TryParse(array[i].Trim(), out var result))
					{
						if (result < 16)
						{
							result = 16;
						}
						else if (result > 4000)
						{
							result = 4000;
						}
						if (!list.Contains(result))
						{
							list.Add(result);
						}
					}
				}
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			string[] array2 = "100,200,300,500,800,1500,4000".Split(',');
			for (int j = 0; j < array2.Length; j++)
			{
				if (int.TryParse(array2[j], out var result2))
				{
					list.Add(result2);
				}
			}
		}
		list.Sort();
		return list;
	}

	internal static string HintFor(int value)
	{
		if (value <= 150)
		{
			return "Smoothest: few stars, their damage goes into the next one";
		}
		if (value <= 350)
		{
			return "Smooth first: clearly fewer stars";
		}
		if (value <= 700)
		{
			return "Recommended · balanced: steps in only when stars flood the screen";
		}
		if (value <= 1600)
		{
			return "Close to the original: rarely merges";
		}
		return "Almost no limit: lower it if the game lags";
	}
}
