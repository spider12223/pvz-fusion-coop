using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using BepInEx.Core.Logging.Interpolation;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class UltimateStarGatlingTorch
{
	internal enum EnhanceKind
	{
		None,
		NormalDouble,
		Triple,
		CherryExplosion,
		EmberOnHit,
		ColdOnHit,
		JalaOnHit,
		HypnoOnKill,
		GarlicPoisonOnHit
	}

	private const float IceColdDurationSeconds = 3f;

	private const int IceColdLevel = 100;

	private const int IceFreezeLevel = 100;

	private const float IceHpPercentDamage = 0.03f;

	private const int GarlicPoisonLayers = 5;

	private const int GarlicPoisonDamagePerLevel = 100;

	private static readonly Color TintNormal = new Color(1f, 0.95f, 0.35f, 1f);

	private static readonly Color TintTriple = new Color(1f, 0.82f, 0.12f, 1f);

	private static readonly Color TintCherry = new Color(0.88f, 0.12f, 0.12f, 1f);

	private static readonly Color TintEmber = new Color(0.78f, 0.32f, 0.98f, 1f);

	private static readonly Color TintCold = new Color(0.42f, 0.72f, 1f, 1f);

	private static readonly Color TintJala = new Color(1f, 0.28f, 0.18f, 1f);

	private static readonly Color TintHypno = new Color(1f, 0.62f, 0.82f, 1f);

	private static readonly Color TintGarlic = new Color(0.72f, 0.72f, 0.72f, 1f);

	private static readonly HashSet<System.IntPtr> HypnoPendingZombies = new HashSet<System.IntPtr>();

	private static readonly Dictionary<System.IntPtr, Color> ActiveTints = new Dictionary<System.IntPtr, Color>();

	private static readonly Dictionary<System.IntPtr, float> TintDeadlines = new Dictionary<System.IntPtr, float>();

	private const float TintReassertSeconds = 1.5f;

	private static readonly HashSet<string> TorchResolveDiagLogged = new HashSet<string>();

	internal static bool HasHypnoPending => HypnoPendingZombies.Count > 0;

	internal static void ResetHypnoPending()
	{
		HypnoPendingZombies.Clear();
	}

	internal static bool TryResolve(Plant torch, out EnhanceKind kind, out float damageMultiplier)
	{
		kind = EnhanceKind.None;
		damageMultiplier = 1f;
		if ((UnityEngine.Object)(object)torch == null)
		{
			return false;
		}
		if (torch is ThreeTorch)
		{
			kind = EnhanceKind.Triple;
			damageMultiplier = 3f;
			return true;
		}
		if (torch is CherryTorch)
		{
			kind = EnhanceKind.CherryExplosion;
			return true;
		}
		if (torch is IceTorch)
		{
			kind = EnhanceKind.ColdOnHit;
			return true;
		}
		if (torch is DoomTorch)
		{
			kind = EnhanceKind.EmberOnHit;
			return true;
		}
		if (torch is UltimateTorch)
		{
			kind = EnhanceKind.JalaOnHit;
			damageMultiplier = 6f;
			return true;
		}
		if (torch is SuperTorch)
		{
			kind = EnhanceKind.JalaOnHit;
			damageMultiplier = 4f;
			return true;
		}
		if (torch is JalaTorch)
		{
			kind = EnhanceKind.JalaOnHit;
			damageMultiplier = 2f;
			return true;
		}
		if (torch is HypnoTorch)
		{
			kind = EnhanceKind.HypnoOnKill;
			return true;
		}
		if (torch is GarlicTorch)
		{
			kind = EnhanceKind.GarlicPoisonOnHit;
			return true;
		}
		if (IsPlainTorchWood(torch))
		{
			kind = EnhanceKind.NormalDouble;
			damageMultiplier = 2f;
			return true;
		}
		return false;
	}

	private static bool IsPlainTorchWood(Plant torch)
	{
		if (torch is TorchWood && !(torch is IceTorch) && !(torch is DoomTorch) && !(torch is JalaTorch) && !(torch is SquashTorch) && !(torch is HypnoTorch) && !(torch is GarlicTorch) && !(torch is NutTorch) && !(torch is StarTorch) && !(torch is TorchFume))
		{
			return !(torch is GoldThreeTorch);
		}
		return false;
	}

	internal static void ResetBulletTint(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		ClearTintRecord(bullet);
		try
		{
			SpriteRenderer[] bulletRenderers = UltimateStarGatlingCombat.GetBulletRenderers(bullet);
			foreach (SpriteRenderer spriteRenderer in bulletRenderers)
			{
				if (!(spriteRenderer == null) && !IsBulletShadow(spriteRenderer))
				{
					Color color = spriteRenderer.color;
					if (color.r < 0.999f || color.g < 0.999f || color.b < 0.999f)
					{
						spriteRenderer.color = new Color(1f, 1f, 1f, color.a);
					}
				}
			}
		}
		catch
		{
		}
	}

	internal static Color GetTint(EnhanceKind kind)
	{
		return kind switch
		{
			EnhanceKind.NormalDouble => TintNormal, 
			EnhanceKind.Triple => TintTriple, 
			EnhanceKind.CherryExplosion => TintCherry, 
			EnhanceKind.EmberOnHit => TintEmber, 
			EnhanceKind.ColdOnHit => TintCold, 
			EnhanceKind.JalaOnHit => TintJala, 
			EnhanceKind.HypnoOnKill => TintHypno, 
			EnhanceKind.GarlicPoisonOnHit => TintGarlic, 
			_ => Color.white, 
		};
	}

	internal static void ApplyBulletTint(Bullet bullet, EnhanceKind kind)
	{
		if ((UnityEngine.Object)(object)bullet == null || kind == EnhanceKind.None)
		{
			return;
		}
		Color tint = GetTint(kind);
		try
		{
			SpriteRenderer[] bulletRenderers = UltimateStarGatlingCombat.GetBulletRenderers(bullet);
			foreach (SpriteRenderer spriteRenderer in bulletRenderers)
			{
				if (!(spriteRenderer == null) && !IsBulletShadow(spriteRenderer))
				{
					Color color = spriteRenderer.color;
					spriteRenderer.color = new Color(tint.r, tint.g, tint.b, color.a);
				}
			}
		}
		catch
		{
		}
		RecordTint(bullet, tint);
	}

	private static bool IsBulletShadow(SpriteRenderer spriteRenderer)
	{
		try
		{
			GameObject gameObject = spriteRenderer.gameObject;
			string text = ((gameObject != null) ? gameObject.name : "");
			if (!string.IsNullOrEmpty(text) && text.ToLowerInvariant().Contains("shadow"))
			{
				return true;
			}
			Sprite sprite = spriteRenderer.sprite;
			string text2 = ((sprite != null) ? sprite.name : "");
			return !string.IsNullOrEmpty(text2) && text2.ToLowerInvariant().Contains("shadow");
		}
		catch
		{
			return false;
		}
	}

	private static void RecordTint(Bullet bullet, Color tint)
	{
		try
		{
			System.IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
			ActiveTints[pointer] = tint;
			TintDeadlines[pointer] = Time.time + 1.5f;
		}
		catch
		{
		}
	}

	internal static void ClearTintRecord(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			System.IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
			ActiveTints.Remove(pointer);
			TintDeadlines.Remove(pointer);
		}
		catch
		{
		}
	}

	internal static void ReassertTint(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null || ActiveTints.Count == 0)
		{
			return;
		}
		try
		{
			System.IntPtr pointer = ((Il2CppObjectBase)(object)bullet).Pointer;
			if (!ActiveTints.TryGetValue(pointer, out var value))
			{
				return;
			}
			if (TintDeadlines.TryGetValue(pointer, out var value2) && Time.time > value2)
			{
				ClearTintRecord(bullet);
				return;
			}
			SpriteRenderer[] bulletRenderers = UltimateStarGatlingCombat.GetBulletRenderers(bullet);
			foreach (SpriteRenderer spriteRenderer in bulletRenderers)
			{
				if (!(spriteRenderer == null) && !IsBulletShadow(spriteRenderer))
				{
					Color color = spriteRenderer.color;
					if (color.r != value.r || color.g != value.g || color.b != value.b)
					{
						spriteRenderer.color = new Color(value.r, value.g, value.b, color.a);
					}
				}
			}
		}
		catch
		{
		}
	}

	internal static void ResetTintRecords()
	{
		ActiveTints.Clear();
		TintDeadlines.Clear();
		TorchResolveDiagLogged.Clear();
	}

	internal static void LogTorchDiag(Plant torch, string detail)
	{
		if (HolyStarGatling.VerboseRuntimeLog)
		{
			string obj = (((UnityEngine.Object)(object)torch != null) ? ((object)torch).GetType().Name : "null");
			LogTorchDiagInternal(obj, obj, detail);
		}
	}

	private static void LogTorchDiagInternal(string key, string torchName, string detail)
	{
		try
		{
			if (TorchResolveDiagLogged.Add(key))
			{
				HolyStarGatling.LogVerbose("[UltimateStarGatling] 过火诊断：" + torchName + " → " + detail);
			}
		}
		catch
		{
		}
	}

	internal static void LogTorchUnresolved(Plant torch)
	{
		LogTorchDiag(torch, "不在支持列表（TryResolve=false ⇒ 不会染色、也不加伤）");
	}

	internal static void ApplyHitEffect(Bullet bullet, Zombie zombie, EnhanceKind kind)
	{
		if ((UnityEngine.Object)(object)bullet == null || (UnityEngine.Object)(object)zombie == null || zombie.beforeDying || zombie.isMindControlled)
		{
			return;
		}
		try
		{
			switch (kind)
			{
			case EnhanceKind.CherryExplosion:
				TryCreateCherryExplodeAtZombie(bullet, zombie);
				break;
			case EnhanceKind.EmberOnHit:
				zombie.SetEmbered(false);
				ApplyAreaDamageAroundZombie(bullet, zombie, bullet.Damage);
				break;
			case EnhanceKind.ColdOnHit:
				ApplyColdHitEffect(zombie);
				break;
			case EnhanceKind.JalaOnHit:
				zombie.SetJalaed();
				break;
			case EnhanceKind.GarlicPoisonOnHit:
				ApplyGarlicPoisonHitEffect(zombie);
				break;
			case EnhanceKind.HypnoOnKill:
				break;
			}
		}
		catch
		{
		}
	}

	private static void ApplyColdHitEffect(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			zombie.SetCold(3f, 100, false);
		}
		catch
		{
		}
		try
		{
			zombie.AddfreezeLevel(100, 0);
		}
		catch
		{
		}
		try
		{
			int num = Mathf.Max(1, Mathf.RoundToInt((float)zombie.theHealth * 0.03f));
			((Entity)zombie).TakeDamage(num, (IDamageMaker)null, (DamageType)2, (PlantType)(-1), false);
		}
		catch
		{
		}
	}

	private static void ApplyGarlicPoisonHitEffect(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		ApplyGarlicPoison(zombie);
		try
		{
			int poisonLevel = zombie.poisonLevel;
			if (poisonLevel > 0)
			{
				int num = poisonLevel * 100;
				if (num > 0)
				{
					((Entity)zombie).TakeDamage(num, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
				}
			}
		}
		catch
		{
		}
	}

	private static void ApplyAreaDamageAroundZombie(Bullet bullet, Zombie center, int damage)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Invalid comparison between Unknown and I4
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)center == null || damage <= 0)
		{
			return;
		}
		Board val = (((UnityEngine.Object)(object)bullet != null) ? bullet.board : null) ?? Board.Instance;
		if ((((UnityEngine.Object)(object)val != null) ? val.zombieArray : null) == null)
		{
			return;
		}
		int column = center.Column;
		int theZombieRow = center.theZombieRow;
		PlantType fromType = (PlantType)((!((UnityEngine.Object)(object)bullet != null) || (int)bullet.fromType < 0) ? 5166 : ((int)bullet.fromType));
		ForEachZombieIn3x3(val, column, theZombieRow, (Zombie z) =>
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			if ((UnityEngine.Object)(object)z == null || z.beforeDying || z.isMindControlled)
			{
				return;
			}
			try
			{
				((Entity)z).TakeDamage(damage, (IDamageMaker)null, (DamageType)10, fromType, false);
			}
			catch
			{
				try
				{
					((Entity)z).TakeDamage(damage, (IDamageMaker)null, (DamageType)10, (PlantType)(-1), false);
				}
				catch
				{
				}
			}
		});
	}

	private static void ForEachZombieIn3x3(Board board, int centerCol, int centerRow, System.Action<Zombie> action)
	{
		if ((((UnityEngine.Object)(object)board != null) ? board.zombieArray : null) == null || action == null)
		{
			return;
		}
		for (int i = 0; i < board.zombieArray.Count; i++)
		{
			Zombie val = board.zombieArray[i];
			if ((UnityEngine.Object)(object)val == null)
			{
				continue;
			}
			try
			{
				if (!val.beforeDying && Mathf.Abs(val.theZombieRow - centerRow) <= 1 && Mathf.Abs(val.Column - centerCol) <= 1)
				{
					action(val);
				}
			}
			catch
			{
			}
		}
	}

	internal static void MarkHypnoPending(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null || zombie.isMindControlled || zombie.beforeDying || !CanHypnoZombie(zombie))
		{
			return;
		}
		try
		{
			HypnoPendingZombies.Add(((Il2CppObjectBase)(object)zombie).Pointer);
		}
		catch
		{
		}
	}

	internal static void TrySpawnHypnoCloneOnDeath(Zombie zombie)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			if (!HypnoPendingZombies.Remove(((Il2CppObjectBase)(object)zombie).Pointer))
			{
				return;
			}
		}
		catch
		{
			return;
		}
		if (zombie.isMindControlled || !CanHypnoZombie(zombie) || (UnityEngine.Object)(object)CreateZombie.Instance == null)
		{
			return;
		}
		try
		{
			Vector3 vector = ((((Entity)zombie).axis != null) ? ((Entity)zombie).axis.position : ((Component)(object)zombie).transform.position);
			CreateZombie.Instance.SetZombieWithMindControl(zombie.theZombieRow, zombie.theZombieType, vector.x, true);
		}
		catch
		{
		}
	}

	private static bool CanHypnoZombie(Zombie zombie)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (TypeMgr.IsBossZombie(zombie.theZombieType))
			{
				return false;
			}
			if (TypeMgr.IsLeaderZombie(zombie.theZombieType))
			{
				return false;
			}
		}
		catch
		{
			return false;
		}
		return true;
	}

	private static void ApplyGarlicPoison(Zombie zombie)
	{
		if ((UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		try
		{
			for (int i = 0; i < 5; i++)
			{
				zombie.AddPoisonLevel();
			}
		}
		catch
		{
			try
			{
				zombie.poisonLevel += 5;
			}
			catch
			{
			}
		}
	}

	private static void TryCreateCherryExplodeAtZombie(Bullet bullet, Zombie zombie)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)bullet == null || (UnityEngine.Object)(object)zombie == null)
		{
			return;
		}
		Board val = bullet.board ?? Board.Instance;
		if ((((UnityEngine.Object)(object)val != null) ? val.boardAction : null) == null)
		{
			return;
		}
		Vector2 pos = ((((Entity)zombie).axis != null) ? ((Entity)zombie).axis.position : ((Component)(object)zombie).transform.position);
		int theZombieRow = zombie.theZombieRow;
		int damage = Mathf.Max(1, bullet.Damage);
		PlantType val2 = bullet.fromType;
		if ((int)val2 < 0)
		{
			val2 = (PlantType)5166;
		}
		if (!CreateCherryExplode(val, pos, theZombieRow, damage, val2))
		{
			return;
		}
		try
		{
			GameAPP.PlaySound(40, 0.2f, 1f);
		}
		catch
		{
		}
	}

	private static bool CreateCherryExplode(Board board, Vector2 pos, int row, int damage, PlantType fromType)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			board.boardAction.CreateCherryExplode(pos, row, (CherryBombType)2, damage, fromType, (Il2CppSystem.Action<Zombie>)null, true);
			return true;
		}
		catch
		{
		}
		try
		{
			board.boardAction.CreateCherryExplode(pos, row, (CherryBombType)0, damage, fromType, (Il2CppSystem.Action<Zombie>)null, true);
			return true;
		}
		catch
		{
		}
		try
		{
			board.boardAction.CreateCherryExplode(pos, row, (CherryBombType)0, damage, fromType, (Il2CppSystem.Action<Zombie>)null, true);
			return true;
		}
		catch
		{
		}
		try
		{
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(2, (Vector3)pos, row, true);
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static bool ShouldHandleUltimateStarTorch(Bullet bullet)
	{
		if (!((UnityEngine.Object)(object)bullet == null) && !bullet.shootByZombie && UltimateStarGatlingCombat.IsUltimateStarBullet(bullet))
		{
			return UltimateStarGatlingCombat.IsAnyGatlingOnBoard();
		}
		return false;
	}

	internal static bool ShouldSkipVanillaTorchHandler(Collider2D collision)
	{
		if (collision == null || !UltimateStarGatlingCombat.IsAnyGatlingOnBoard())
		{
			return false;
		}
		try
		{
			Bullet component;
			return collision.TryGetComponent<Bullet>(out component) && ShouldHandleUltimateStarTorch(component);
		}
		catch
		{
			return false;
		}
	}

	internal static void OnTorchTriggerEnter(Plant torch, Collider2D collision)
	{
		if (!((UnityEngine.Object)(object)torch == null) && !(collision == null) && collision.TryGetComponent<Bullet>(out var component) && !((UnityEngine.Object)(object)component == null))
		{
			TryEnhanceThroughTorch(torch, component);
		}
	}

	internal static bool TryEnhanceThroughTorch(Plant torch, Bullet bullet)
	{
		if ((UnityEngine.Object)(object)torch == null || (UnityEngine.Object)(object)bullet == null || bullet.shootByZombie)
		{
			return false;
		}
		if (!ShouldHandleUltimateStarTorch(bullet))
		{
			return false;
		}
		if (!UltimateStarGatlingCombat.HasPassedShootPoint(bullet, torch))
		{
			UltimateStarGatlingCombat.QueueTorchRetry(bullet, torch);
			return false;
		}
		if (UltimateStarGatlingPatches.GetTorchMark(bullet) != EnhanceKind.None)
		{
			return false;
		}
		if (!TryResolve(torch, out var kind, out var damageMultiplier))
		{
			LogTorchUnresolved(torch);
			return false;
		}
		try
		{
			if (torch is UltimateTorch)
			{
				return TryEnhanceUltimateTorch(torch, bullet, kind, damageMultiplier);
			}
			bullet.torchWood = torch;
			if (damageMultiplier > 1.001f)
			{
				int damage = Mathf.Max(1, Mathf.RoundToInt((float)bullet.Damage * damageMultiplier));
				bullet.Damage = damage;
			}
			UltimateStarGatlingPatches.SetTorchMark(bullet, kind);
			ApplyBulletTint(bullet, kind);
			GameAPP.PlaySound(61, 0.5f, 1f);
			LogTorchDiag(torch, "√ 已过火 " + kind.ToString() + "（伤害倍率 " + damageMultiplier.ToString("0.##") + "，已染色）");
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static bool TryEnhanceUltimateTorch(Plant torch, Bullet bullet, EnhanceKind kind, float damageMultiplier)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		Board val;
		if ((UnityEngine.Object)(object)(val = ((Entity)torch).board) == null)
		{
			val = bullet.board ?? Board.Instance;
		}
		Board val2 = val;
		if ((((UnityEngine.Object)(object)val2 != null) ? val2.boardAction : null) == null)
		{
			return false;
		}
		int num = Mathf.Max(1, Mathf.RoundToInt((float)bullet.Damage * damageMultiplier));
		try
		{
			Bullet val3 = val2.boardAction.FirePeas(bullet, torch, num, (BulletType)36, true);
			if ((UnityEngine.Object)(object)val3 == null)
			{
				return false;
			}
			val3.torchWood = torch;
			val3.from = bullet.from;
			val3.fromType = (PlantType)(((int)bullet.fromType < 0) ? 5166 : ((int)bullet.fromType));
			UltimateStarGatlingPatches.SetTorchMark(val3, kind);
			ApplyBulletTint(val3, kind);
			GameAPP.PlaySound(61, 0.5f, 1f);
			return true;
		}
		catch (System.Exception ex)
		{
			ManualLogSource pluginLogger = Core.PluginLogger;
			if (pluginLogger != null)
			{
				bool isEnabled = true;
				BepInExWarningLogInterpolatedStringHandler bepInExWarningLogInterpolatedStringHandler = new BepInExWarningLogInterpolatedStringHandler(31, 1, ref isEnabled);
				if (isEnabled)
				{
					bepInExWarningLogInterpolatedStringHandler.AppendLiteral("[UltimateStarGatling] 究极火爆过火失败：");
					bepInExWarningLogInterpolatedStringHandler.AppendFormatted(ex.Message);
				}
				pluginLogger.LogWarning(bepInExWarningLogInterpolatedStringHandler);
			}
			return false;
		}
	}
}
