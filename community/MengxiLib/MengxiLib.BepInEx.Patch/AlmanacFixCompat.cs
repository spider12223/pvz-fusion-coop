using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Il2CppAlmanacData;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppSystem.Collections.Generic;

namespace MengxiLib.MelonLoader.Patch;

internal static class AlmanacFixCompat
{
	internal static bool DiagEnabled = true;

	private static readonly System.Collections.Generic.HashSet<int> _reportedPlant = new System.Collections.Generic.HashSet<int>();

	private static readonly System.Collections.Generic.HashSet<int> _reportedZombie = new System.Collections.Generic.HashSet<int>();

	private static System.Collections.Generic.Dictionary<PlantType, PlantInfo>? _plantSnap;

	private static System.Collections.Generic.Dictionary<ZombieType, ZombieInfo>? _zombieSnap;

	private static void ReportOnce(System.Collections.Generic.HashSet<int> set, int id, string message)
	{
		if (DiagEnabled && set.Add(id))
		{
			ManualLogSource cLogger = CustomCore.CLogger;
			bool isEnabled = true;
			BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(7, 1, ref isEnabled);
			if (isEnabled)
			{
				bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[图鉴兼容] ");
				bepInExWarningLogInterpolatedStringHandler.AppendFormatted(message);
			}
			cLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
		}
	}

	internal static string PlantName(PlantType type)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected I4, but got Unknown
		try
		{
			if (CustomCore.PlantsAlmanac.TryGetValue(type, out var value) && !string.IsNullOrEmpty(value.name))
			{
				return value.name;
			}
		}
		catch (Exception)
		{
		}
		int num = (int)type;
		if (!ExternalNameTable.Plants.TryGetValue(num, out string value2))
		{
			return $"植物 {num}";
		}
		return value2;
	}

	internal static string ZombieName(ZombieType type)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected I4, but got Unknown
		try
		{
			if (CustomCore.ZombiesAlmanac.TryGetValue(type, out (string, string, ZombieInfo) value) && !string.IsNullOrEmpty(value.Item1))
			{
				return value.Item1;
			}
		}
		catch (Exception)
		{
		}
		int num = (int)type;
		if (!ExternalNameTable.Zombies.TryGetValue(num, out string value2))
		{
			return $"僵尸 {num}";
		}
		return value2;
	}

	internal static string StripIdSuffix(string? name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			return Regex.Replace(name, "\\([^()]*\\)", string.Empty);
		}
		return string.Empty;
	}

	internal static bool EnsurePlantInfo(PlantType type)
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected I4, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected I4, but got Unknown
		//IL_00ce: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Il2CppSystem.Collections.Generic.Dictionary<PlantType, PlantInfo> plantDatas = AlmanacDataLoader.plantDatas;
			if (plantDatas == null)
			{
				return false;
			}
			if (plantDatas.ContainsKey(type))
			{
				return false;
			}
			string name = PlantName(type);
			string info = string.Empty;
			string introduce = string.Empty;
			string cost = string.Empty;
			try
			{
				if (CustomCore.PlantsAlmanac.TryGetValue(type, out var value))
				{
					string text = StripIdSuffix(value.name);
					if (!string.IsNullOrEmpty(text))
					{
						name = text;
					}
					info = value.info ?? string.Empty;
					introduce = value.introduce ?? string.Empty;
					cost = value.cost ?? string.Empty;
				}
			}
			catch (Exception)
			{
			}
			plantDatas[type] = new PlantInfo
			{
				name = name,
				introduce = introduce,
				info = info,
				cost = cost,
				seedType = (int)type
			};
			return true;
		}
		catch (Exception ex2)
		{
			ReportOnce(_reportedPlant, (int)type, $"补写植物 {type} 的图鉴条目失败：{ex2.GetType().Name} {ex2.Message}");
			return false;
		}
	}

	internal static bool EnsureZombieInfo(ZombieType type)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected I4, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			Il2CppSystem.Collections.Generic.Dictionary<ZombieType, ZombieInfo> zombieDatas = AlmanacDataLoader.zombieDatas;
			if (zombieDatas == null)
			{
				return false;
			}
			if (zombieDatas.ContainsKey(type))
			{
				return false;
			}
			string name = ZombieName(type);
			string info = string.Empty;
			try
			{
				if (CustomCore.ZombiesAlmanac.TryGetValue(type, out (string, string, ZombieInfo) value))
				{
					string text = StripIdSuffix(value.Item1);
					if (!string.IsNullOrEmpty(text))
					{
						name = text;
					}
					info = value.Item2 ?? string.Empty;
				}
			}
			catch (Exception)
			{
			}
			zombieDatas[type] = new ZombieInfo
			{
				name = name,
				introduce = "",
				info = info,
				theZombieType = type
			};
			return true;
		}
		catch (Exception ex2)
		{
			ReportOnce(_reportedZombie, (int)type, $"补写僵尸 {type} 的图鉴条目失败：{ex2.GetType().Name} {ex2.Message}");
			return false;
		}
	}

	internal static void SnapPlant()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			System.Collections.Generic.Dictionary<PlantType, PlantInfo> dictionary = new System.Collections.Generic.Dictionary<PlantType, PlantInfo>();
			Il2CppSystem.Collections.Generic.Dictionary<PlantType, PlantInfo> plantDatas = AlmanacDataLoader.plantDatas;
			if (plantDatas != null)
			{
				foreach (Il2CppSystem.Collections.Generic.KeyValuePair<PlantType, PlantInfo> item in plantDatas)
				{
					dictionary[item.Key] = item.Value;
				}
			}
			_plantSnap = dictionary;
		}
		catch (Exception ex)
		{
			_plantSnap = null;
			ReportOnce(_reportedPlant, -1, "图鉴快照失败（不影响游戏，仅说明本条加固未生效）：" + ex.GetType().Name + " " + ex.Message);
		}
	}

	internal static void RestorePlant(string who)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_plantSnap == null || _plantSnap.Count == 0)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.Dictionary<PlantType, PlantInfo> plantDatas = AlmanacDataLoader.plantDatas;
			if (plantDatas == null)
			{
				return;
			}
			int num = 0;
			foreach (System.Collections.Generic.KeyValuePair<PlantType, PlantInfo> item in _plantSnap)
			{
				if (item.Value != null && !plantDatas.ContainsKey(item.Key))
				{
					plantDatas[item.Key] = item.Value;
					num++;
				}
			}
			if (num > 0)
			{
				ManualLogSource cLogger = CustomCore.CLogger;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(27, 3, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[图鉴兼容] ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(who);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 后恢复了 ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(num);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" / ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(_plantSnap.Count);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 条被清掉的图鉴条目。");
				}
				cLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex)
		{
			ReportOnce(_reportedPlant, -2, "图鉴恢复失败：" + ex.GetType().Name + " " + ex.Message);
		}
	}

	internal static void SnapZombie()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			System.Collections.Generic.Dictionary<ZombieType, ZombieInfo> dictionary = new System.Collections.Generic.Dictionary<ZombieType, ZombieInfo>();
			Il2CppSystem.Collections.Generic.Dictionary<ZombieType, ZombieInfo> zombieDatas = AlmanacDataLoader.zombieDatas;
			if (zombieDatas != null)
			{
				foreach (Il2CppSystem.Collections.Generic.KeyValuePair<ZombieType, ZombieInfo> item in zombieDatas)
				{
					dictionary[item.Key] = item.Value;
				}
			}
			_zombieSnap = dictionary;
		}
		catch (Exception ex)
		{
			_zombieSnap = null;
			ReportOnce(_reportedZombie, -1, "僵尸图鉴快照失败：" + ex.GetType().Name + " " + ex.Message);
		}
	}

	internal static void RestoreZombie(string who)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_zombieSnap == null || _zombieSnap.Count == 0)
			{
				return;
			}
			Il2CppSystem.Collections.Generic.Dictionary<ZombieType, ZombieInfo> zombieDatas = AlmanacDataLoader.zombieDatas;
			if (zombieDatas == null)
			{
				return;
			}
			int num = 0;
			foreach (System.Collections.Generic.KeyValuePair<ZombieType, ZombieInfo> item in _zombieSnap)
			{
				if (item.Value != null && !zombieDatas.ContainsKey(item.Key))
				{
					zombieDatas[item.Key] = item.Value;
					num++;
				}
			}
			if (num > 0)
			{
				ManualLogSource cLogger = CustomCore.CLogger;
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(29, 3, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[图鉴兼容] ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(who);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 后恢复了 ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(num);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" / ");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(_zombieSnap.Count);
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral(" 条被清掉的僵尸图鉴条目。");
				}
				cLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
		catch (Exception ex)
		{
			ReportOnce(_reportedZombie, -2, "僵尸图鉴恢复失败：" + ex.GetType().Name + " " + ex.Message);
		}
	}

	internal static void ReportPlant(int id, string message)
	{
		ReportOnce(_reportedPlant, id, message);
	}

	internal static void ReportZombie(int id, string message)
	{
		ReportOnce(_reportedZombie, id, message);
	}

	internal static void EnsureAllCustom()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			foreach (PlantType key in CustomCore.PlantsAlmanac.Keys)
			{
				EnsurePlantInfo(key);
			}
		}
		catch (Exception)
		{
		}
		try
		{
			foreach (ZombieType key2 in CustomCore.ZombiesAlmanac.Keys)
			{
				EnsureZombieInfo(key2);
			}
		}
		catch (Exception)
		{
		}
	}
}
