using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace UltimateStarGatling.BepInEx;

internal static class StarBulletMerge
{
	private sealed class Pending
	{
		internal int Damage;

		internal int PlantType;

		internal int Suppressed;

		internal float Since;

		internal float LastTouch;
	}

	[HarmonyPatch(typeof(SuperSnowGatling), "Shoot1")]
	internal static class SuperSnowGatling_Shoot1_MergeGate
	{
		[HarmonyPrefix]
		private static bool Prefix(SuperSnowGatling __instance, ref Bullet __result)
		{
			if (!Enabled || !IsOurGatling((Plant)(object)__instance))
			{
				return true;
			}
			try
			{
				if (AllowSpawn((Plant)(object)__instance, ShotDamage((Plant)(object)__instance)))
				{
					return true;
				}
				__result = null;
				return false;
			}
			catch
			{
				return true;
			}
		}
	}

	[HarmonyPatch(typeof(Board), "Start")]
	internal static class Board_Start_MergeReset
	{
		[HarmonyPostfix]
		private static void Postfix()
		{
			ResetLevelState();
		}
	}

	internal const int HolyBulletId = 249;

	internal const int MeteorBulletId = 49;

	internal const int DefaultMaxLive = 500;

	internal const float DefaultMaxHoldSeconds = 1.2f;

	private const int MinMaxLive = 16;

	private const int MaxMaxLive = 4000;

	private const float MinMaxHoldSeconds = 0.2f;

	private const float MaxMaxHoldSeconds = 10f;

	private const float PendingStaleSeconds = 20f;

	internal static MelonPreferences_Entry<bool> EnabledConfig;

	internal static MelonPreferences_Entry<int> MaxLiveConfig;

	internal static MelonPreferences_Entry<float> MaxHoldSecondsConfig;

	private static readonly System.Collections.Generic.Dictionary<IntPtr, Pending> PendingByPlant = new System.Collections.Generic.Dictionary<IntPtr, Pending>();

	private static int _countFrame = -1;

	private static int _countCached;

	private static bool _engagedLogged;

	private static bool _poolReadFailedLogged;

	internal static bool Enabled
	{
		get
		{
			try
			{
				return EnabledConfig == null || EnabledConfig.Value;
			}
			catch
			{
				return true;
			}
		}
	}

	internal static int MaxLive
	{
		get
		{
			try
			{
				int num = ((MaxLiveConfig == null) ? 500 : MaxLiveConfig.Value);
				if (num < 16)
				{
					return 16;
				}
				return (num > 4000) ? 4000 : num;
			}
			catch
			{
				return 500;
			}
		}
	}

	internal static float MaxHoldSeconds
	{
		get
		{
			try
			{
				float num = ((MaxHoldSecondsConfig == null) ? 1.2f : MaxHoldSecondsConfig.Value);
				if (num < 0.2f)
				{
					return 0.2f;
				}
				return (num > 10f) ? 10f : num;
			}
			catch
			{
				return 1.2f;
			}
		}
	}

	internal static bool IsWatched(BulletType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)type != 249)
		{
			return (int)type == 49;
		}
		return true;
	}

	internal static bool IsOurGatling(Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			PlantType thePlantType = plant.thePlantType;
			return (int)thePlantType == 8003 || (int)thePlantType == 5166;
		}
		catch
		{
			return false;
		}
	}

	internal static int ShotDamage(Plant plant)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)plant == null)
			{
				return 0;
			}
			if ((int)plant.thePlantType == 5166)
			{
				return UltimateStarGatlingCombat.ComputeBulletDamage(plant, 50);
			}
			return HolyStarCombat.ComputeDamage(plant, 300);
		}
		catch
		{
			return 0;
		}
	}

	internal static int CountLive()
	{
		try
		{
			int frameCount = Time.frameCount;
			if (_countFrame == frameCount)
			{
				return _countCached;
			}
			_countFrame = frameCount;
			int num = CountFromPools();
			if (num >= 0 && num < MaxLive)
			{
				_countCached = num;
				return num;
			}
			int num2 = CountFromBulletArray();
			if (num < 0)
			{
				_countCached = num2;
				return num2;
			}
			return _countCached = ((num < num2) ? num : num2);
		}
		catch
		{
			_countCached = 0;
			return 0;
		}
	}

	private static int CountFromPools()
	{
		BulletPoolManager instance = BulletPoolManager.Instance;
		if ((UnityEngine.Object)(object)instance == null)
		{
			return -1;
		}
		Il2CppSystem.Collections.Generic.Dictionary<BulletType, ObjectPool<Bullet>> pools = instance.pools;
		if (pools == null)
		{
			return -1;
		}
		int num = CountActiveOf(pools, (BulletType)249);
		if (num < 0)
		{
			return -1;
		}
		int num2 = CountActiveOf(pools, (BulletType)49);
		if (num2 < 0)
		{
			return -1;
		}
		return num + num2;
	}

	private static int CountActiveOf(Il2CppSystem.Collections.Generic.Dictionary<BulletType, ObjectPool<Bullet>> pools, BulletType type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (pools.TryGetValue(type, out var value) && value != null)
			{
				return value.CountActive;
			}
			return 0;
		}
		catch (Exception ex)
		{
			if (!_poolReadFailedLogged)
			{
				_poolReadFailedLogged = true;
				HolyStarGatling.LogWarn("[终焉·撰星极帝机枪射手] 子弹池计数不可用（改用子弹列表回退）：" + ex.Message);
			}
			return -1;
		}
	}

	private static int CountFromBulletArray()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		Board instance = Board.Instance;
		BoardEntity val = (((UnityEngine.Object)(object)instance == null) ? null : instance.boardEntity);
		Il2CppSystem.Collections.Generic.List<Bullet> list = ((val == null) ? null : val.bulletArray);
		if (list == null)
		{
			return 0;
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			Bullet val2 = list[i];
			if (!((UnityEngine.Object)(object)val2 == null) && IsWatched(val2.theBulletType))
			{
				num++;
			}
		}
		return num;
	}

	internal static bool AllowSpawn(Plant plant, int damage)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected I4, but got Unknown
		if (!Enabled || (UnityEngine.Object)(object)plant == null)
		{
			return true;
		}
		try
		{
			int num = CountLive();
			if (num < MaxLive)
			{
				return true;
			}
			IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
			if (!PendingByPlant.TryGetValue(pointer, out var value))
			{
				value = new Pending();
				value.PlantType = (int)plant.thePlantType;
				value.Since = Time.time;
				PendingByPlant[pointer] = value;
			}
			if (damage > 0)
			{
				value.Damage += damage;
			}
			value.Suppressed++;
			value.LastTouch = Time.time;
			NoteEngaged(num);
			if (Time.time - value.Since >= MaxHoldSeconds)
			{
				value.Since = Time.time;
				PrunePending(Time.time);
				return true;
			}
			PrunePending(Time.time);
			return false;
		}
		catch
		{
			return true;
		}
	}

	internal static int TakePending(Plant plant)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between I4 and Unknown
		if ((UnityEngine.Object)(object)plant == null)
		{
			return 0;
		}
		try
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)plant).Pointer;
			if (!PendingByPlant.TryGetValue(pointer, out var value))
			{
				return 0;
			}
			PendingByPlant.Remove(pointer);
			if (value.PlantType != (int)plant.thePlantType)
			{
				return 0;
			}
			if (value.Damage > 0)
			{
				HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 大帝子弹合并：这一枚承接了累积攻击力 +" + value.Damage + "（此前压制 " + value.Suppressed + " 发，场上大帝子弹 " + CountLive() + "）");
			}
			return value.Damage;
		}
		catch
		{
			return 0;
		}
	}

	private static void PrunePending(float now)
	{
		if (PendingByPlant.Count <= 8)
		{
			return;
		}
		System.Collections.Generic.List<IntPtr> list = null;
		foreach (System.Collections.Generic.KeyValuePair<IntPtr, Pending> item in PendingByPlant)
		{
			if (now - item.Value.LastTouch > 20f)
			{
				if (list == null)
				{
					list = new System.Collections.Generic.List<IntPtr>();
				}
				list.Add(item.Key);
			}
		}
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				PendingByPlant.Remove(list[i]);
			}
		}
	}

	internal static void ResetLevelState()
	{
		PendingByPlant.Clear();
		_countFrame = -1;
		_countCached = 0;
		_engagedLogged = false;
	}

	private static void NoteEngaged(int live)
	{
		if (!_engagedLogged)
		{
			_engagedLogged = true;
			HolyStarGatling.LogVerbose("[终焉·撰星极帝机枪射手] 大帝子弹合并已生效：场上大帝子弹 " + live + " 发已达上限 " + MaxLive + "，新子弹不再生成，其攻击力并入本植物下一枚子弹（配置「性能」可关闭或调整上限）");
		}
	}
}
