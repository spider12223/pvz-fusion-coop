using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class UltimateStarGatlingCombat
{
	private readonly struct DirectShotSpawnInfo
	{
		internal readonly Vector2 Position;

		internal readonly float SpawnTime;

		internal DirectShotSpawnInfo(Vector2 position, float spawnTime)
		{
			Position = position;
			SpawnTime = spawnTime;
		}
	}

	private static readonly HashSet<IntPtr> DirectShotBullets = new HashSet<IntPtr>();

	private static readonly Dictionary<IntPtr, DirectShotSpawnInfo> DirectShotSpawnByBullet = new Dictionary<IntPtr, DirectShotSpawnInfo>();

	private const float MinTravelBeforeTorchSqr = 0.36f;

	private const float MinExistTimeBeforeTorch = 0.05f;

	private const float MinForwardTravelBeforeTorch = 0.18f;

	private const float DirectShotSpreadStepY = 0.14f;

	private const float PointBlankTorchXTolerance = 0.4f;

	private static int _directShotSpreadIndex;

	private static readonly Dictionary<IntPtr, Plant> PendingTorchByBullet = new Dictionary<IntPtr, Plant>();

	private static int _gatlingBoardCacheFrame = -1;

	private static bool _gatlingOnBoardCached;

	private static int _travelBuffCacheFrame = -1;

	private static bool _meteorShowerBuffCached;

	private static int _starPowerLevelCached;

	private static readonly Dictionary<IntPtr, SpriteRenderer[]> BulletRendererCache = new Dictionary<IntPtr, SpriteRenderer[]>();

	internal static bool HasPendingTorch => PendingTorchByBullet.Count > 0;

	internal static void ResetLevelState()
	{
		DirectShotBullets.Clear();
		DirectShotSpawnByBullet.Clear();
		PendingTorchByBullet.Clear();
		BulletRendererCache.Clear();
		_directShotSpreadIndex = 0;
		_gatlingBoardCacheFrame = -1;
		_travelBuffCacheFrame = -1;
		UltimateStarGatlingPatches.ResetLevelTorchMarks();
		UltimateStarGatlingTorch.ResetHypnoPending();
		UltimateStarGatlingSupernova.ClearTintGpuState();
	}

	internal static void RegisterDirectShotBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
			DirectShotBullets.Add(pointer);
			try
			{
				float y = (float)(_directShotSpreadIndex++ % 3 - 1) * 0.14f;
				Transform transform = ((Component)(object)bullet).transform;
				if (transform != null)
				{
					transform.position += new Vector3(0f, y, 0f);
				}
			}
			catch
			{
			}
			Vector3 position = ((Component)(object)bullet).transform.position;
			DirectShotSpawnByBullet[pointer] = new DirectShotSpawnInfo(new Vector2(position.x, position.y), Time.time);
		}
		catch
		{
		}
	}

	internal static void UnregisterDirectShotBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
			DirectShotBullets.Remove(pointer);
			DirectShotSpawnByBullet.Remove(pointer);
			PendingTorchByBullet.Remove(pointer);
			BulletRendererCache.Remove(pointer);
		}
		catch
		{
		}
	}

	internal static bool HasPassedShootPoint(Bullet bullet, Plant torch = null)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			if (!IsDirectShotBullet(bullet))
			{
				return true;
			}
			if (!DirectShotSpawnByBullet.TryGetValue(((Il2CppObjectBase)(object)bullet).Pointer, out var value))
			{
				return false;
			}
			if (Time.time - value.SpawnTime < 0.05f)
			{
				return false;
			}
			Vector3 position = ((Component)(object)bullet).transform.position;
			Vector2 vector = new Vector2(position.x, position.y) - value.Position;
			if ((UnityEngine.Object)(object)torch != null && IsPointBlankTorchPass(bullet, torch, value, position))
			{
				return true;
			}
			if (vector.sqrMagnitude < 0.36f)
			{
				return false;
			}
			return vector.x >= 0.18f;
		}
		catch
		{
			return false;
		}
	}

	private static bool IsPointBlankTorchPass(Bullet bullet, Plant torch, DirectShotSpawnInfo info, Vector2 pos)
	{
		try
		{
			if ((UnityEngine.Object)(object)bullet.from == null)
			{
				return false;
			}
			int thePlantColumn = bullet.from.thePlantColumn;
			int thePlantColumn2 = torch.thePlantColumn;
			if (thePlantColumn >= 0 && thePlantColumn2 >= 0 && (thePlantColumn2 < thePlantColumn || thePlantColumn2 > thePlantColumn + 2))
			{
				return false;
			}
			float num = ((((Entity)torch).axis != null) ? ((Entity)torch).axis.position.x : ((Component)(object)torch).transform.position.x);
			if (pos.x < num - 0.4f)
			{
				return false;
			}
			return Time.time - info.SpawnTime >= 0.05f;
		}
		catch
		{
			return false;
		}
	}

	internal static void QueueTorchRetry(Bullet bullet, Plant torch)
	{
		if ((UnityEngine.Object)(object)bullet == null || (UnityEngine.Object)(object)torch == null)
		{
			return;
		}
		try
		{
			PendingTorchByBullet[((Il2CppObjectBase)(object)bullet).Pointer] = torch;
		}
		catch
		{
		}
	}

	internal static void ProcessPendingTorch(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null || PendingTorchByBullet.Count == 0)
		{
			return;
		}
		try
		{
			if (PendingTorchByBullet.TryGetValue(((Il2CppObjectBase)(object)bullet).Pointer, out Plant value) && !((UnityEngine.Object)(object)value == null) && UltimateStarGatlingTorch.TryEnhanceThroughTorch(value, bullet))
			{
				PendingTorchByBullet.Remove(((Il2CppObjectBase)(object)bullet).Pointer);
			}
		}
		catch
		{
		}
	}

	internal static void ResetBulletTorchState(Bullet bullet)
	{
		if (!((UnityEngine.Object)(object)bullet == null))
		{
			try
			{
				bullet.torchWood = null;
			}
			catch
			{
			}
			UltimateStarGatlingPatches.ClearTorchMark(bullet);
			UltimateStarGatlingTorch.ResetBulletTint(bullet);
		}
	}

	internal static bool IsDirectShotBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			return DirectShotBullets.Contains(((Il2CppObjectBase)(object)bullet).Pointer);
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsOurPlant(Plant plant)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null)
		{
			return false;
		}
		try
		{
			return (int)plant.thePlantType == 5166;
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsOurBullet(Bullet bullet)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			if ((int)bullet.fromType == 5166)
			{
				return true;
			}
			return (UnityEngine.Object)(object)bullet.from != null && IsOurPlant(bullet.from);
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsUltimateStarBullet(Bullet bullet)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			return (int)bullet.theBulletType == 49;
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsAnyGatlingOnBoard()
	{
		try
		{
			int frameCount = Time.frameCount;
			if (_gatlingBoardCacheFrame == frameCount)
			{
				return _gatlingOnBoardCached;
			}
			_gatlingBoardCacheFrame = frameCount;
			_gatlingOnBoardCached = (UnityEngine.Object)(object)Board.Instance != null && Lawnf.GetPlantCount((PlantType)5166, Board.Instance) > 0;
			return _gatlingOnBoardCached;
		}
		catch
		{
			return false;
		}
	}

	private static void RefreshTravelBuffCacheIfNeeded()
	{
		int frameCount = Time.frameCount;
		if (_travelBuffCacheFrame == frameCount)
		{
			return;
		}
		_travelBuffCacheFrame = frameCount;
		try
		{
			_meteorShowerBuffCached = Lawnf.TravelUltimate((UltiBuff)8);
			_starPowerLevelCached = Lawnf.TravelUltimateLevel((UltiBuff)9);
		}
		catch
		{
			_meteorShowerBuffCached = false;
			_starPowerLevelCached = 0;
		}
	}

	internal static bool HasMeteorShowerBuff()
	{
		RefreshTravelBuffCacheIfNeeded();
		return _meteorShowerBuffCached;
	}

	internal static int GetStarPowerLevel()
	{
		RefreshTravelBuffCacheIfNeeded();
		return _starPowerLevelCached;
	}

	internal static SpriteRenderer[] GetBulletRenderers(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return Array.Empty<SpriteRenderer>();
		}
		try
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
			if (BulletRendererCache.TryGetValue(pointer, out SpriteRenderer[] value) && value != null)
			{
				return value;
			}
			Il2CppArrayBase<SpriteRenderer> componentsInChildren = ((Component)(object)bullet).GetComponentsInChildren<SpriteRenderer>(true);
			BulletRendererCache[pointer] = componentsInChildren;
			return componentsInChildren;
		}
		catch
		{
			return Array.Empty<SpriteRenderer>();
		}
	}

	internal static void InvalidateBulletRenderers(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			BulletRendererCache.Remove(((Il2CppObjectBase)(object)bullet).Pointer);
		}
		catch
		{
		}
	}

	internal static int ComputeBulletDamage(Plant plant, int baseDamage)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)plant == null)
		{
			return baseDamage;
		}
		try
		{
			Board val = ((Entity)plant).board ?? Board.Instance;
			if ((UnityEngine.Object)(object)val != null && val.boardTag.rogueShooting)
			{
				return baseDamage;
			}
		}
		catch
		{
		}
		float num = baseDamage;
		try
		{
			if (plant.currentLightLevel > 0)
			{
				num += (float)plant.currentLightLevel * 20f;
			}
		}
		catch
		{
		}
		try
		{
			num *= (float)plant.magnetCount * 0.05f + 1f;
		}
		catch
		{
		}
		int starPowerLevel = GetStarPowerLevel();
		if (starPowerLevel != 1)
		{
			num = ((starPowerLevel < 2) ? Mathf.Min(num, 300f) : (num * 3f));
		}
		else
		{
			num *= 2f;
			num = Mathf.Min(num, 3000f);
		}
		return Mathf.Max(1, Mathf.RoundToInt(num));
	}

	internal static void ConfigureStarBullet(Bullet bullet, SuperSnowGatling plant, int baseDamage)
	{
		if (!((UnityEngine.Object)(object)bullet == null) && !((UnityEngine.Object)(object)plant == null))
		{
			ResetBulletTorchState(bullet);
			int damage = ComputeBulletDamage((Plant)(object)plant, baseDamage) + StarBulletMerge.TakePending((Plant)(object)plant);
			try
			{
				bullet.Damage = damage;
				bullet.from = (Plant)(object)plant;
				bullet.fromType = (PlantType)5166;
			}
			catch
			{
			}
			RegisterDirectShotBullet(bullet);
		}
	}

	internal static void TrySpawnUltimateMeteor()
	{
		try
		{
			if (!((UnityEngine.Object)(object)Board.Instance == null))
			{
				Board.Instance.CreateUltimateMateorite();
			}
		}
		catch (Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateStarGatling] 召唤究极流星失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
		}
	}

	internal static void TriggerSuperShootTimer(SuperSnowGatling plant)
	{
		if ((UnityEngine.Object)(object)plant == null)
		{
			return;
		}
		try
		{
			FieldInfo field = typeof(SuperSnowGatling).GetField("timer", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				field.SetValue(plant, 5f);
			}
			if (((Entity)plant).anim != null)
			{
				((Entity)plant).anim.SetTrigger("supershoot");
			}
		}
		catch
		{
		}
	}
}
