using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace UltimateStarGatling.BepInEx;

internal static class HolyStarTorch
{
	internal static bool ShouldHandle(Bullet bullet)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		if ((Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			if (bullet.shootByZombie)
			{
				return false;
			}
			if ((int)bullet.theBulletType != 249)
			{
				return false;
			}
			return HolyStarCombat.IsHolyGatlingOnBoard();
		}
		catch
		{
			return false;
		}
	}

	internal static bool IsSupportedTorch(Plant torch)
	{
		if ((Object)(object)torch == null)
		{
			return false;
		}
		try
		{
			UltimateStarGatlingTorch.EnhanceKind kind;
			float damageMultiplier;
			return UltimateStarGatlingTorch.TryResolve(torch, out kind, out damageMultiplier);
		}
		catch
		{
			return false;
		}
	}

	internal static bool TryResolveSupported(Plant torch, out UltimateStarGatlingTorch.EnhanceKind kind, out float damageMultiplier)
	{
		return UltimateStarGatlingTorch.TryResolve(torch, out kind, out damageMultiplier);
	}

	internal static bool ShouldSkipVanillaTorchHandler(Plant torch, Collider2D collision)
	{
		if ((Object)(object)torch == null || collision == null)
		{
			return false;
		}
		try
		{
			if (!collision.TryGetComponent<Bullet>(out var component) || !ShouldHandle(component))
			{
				return false;
			}
			return IsSupportedTorch(torch);
		}
		catch
		{
			return false;
		}
	}

	internal static void OnTorchTriggerEnter(Plant torch, Collider2D collision)
	{
		if ((Object)(object)torch == null || collision == null)
		{
			return;
		}
		try
		{
			if (collision.TryGetComponent<Bullet>(out var component) && !((Object)(object)component == null))
			{
				TryEnhance(torch, component);
			}
		}
		catch
		{
		}
	}

	internal static bool TryEnhance(Plant torch, Bullet bullet)
	{
		if ((Object)(object)torch == null || (Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			if (!ShouldHandle(bullet) || !IsSupportedTorch(torch))
			{
				return false;
			}
			if (UltimateStarGatlingPatches.GetTorchMark(bullet) != UltimateStarGatlingTorch.EnhanceKind.None)
			{
				return false;
			}
			if (!HolyStarCombat.HasPassedShootPoint(bullet, torch))
			{
				UltimateStarGatlingCombat.QueueTorchRetry(bullet, torch);
				return false;
			}
			if (!TryResolveSupported(torch, out var kind, out var damageMultiplier))
			{
				UltimateStarGatlingTorch.LogTorchUnresolved(torch);
				return false;
			}
			if (torch is UltimateTorch)
			{
				return UltimateStarGatlingTorch.TryEnhanceUltimateTorch(torch, bullet, kind, damageMultiplier);
			}
			bullet.torchWood = torch;
			if (damageMultiplier > 1.001f)
			{
				bullet.Damage = Mathf.Max(1, Mathf.RoundToInt((float)bullet.Damage * damageMultiplier));
			}
			UltimateStarGatlingPatches.SetTorchMark(bullet, kind);
			UltimateStarGatlingTorch.ApplyBulletTint(bullet, kind);
			GameAPP.PlaySound(61, 0.5f, 1f);
			UltimateStarGatlingTorch.LogTorchDiag(torch, "√ 极帝子弹已过火 " + kind.ToString() + "（伤害倍率 " + damageMultiplier.ToString("0.##") + "，已染色）");
			return true;
		}
		catch
		{
			return false;
		}
	}

	internal static void ApplyHitEffect(Bullet bullet, Zombie zombie, UltimateStarGatlingTorch.EnhanceKind kind)
	{
		try
		{
			UltimateStarGatlingTorch.ApplyHitEffect(bullet, zombie, kind);
		}
		catch
		{
		}
	}

	internal static void ResetBulletState(Bullet bullet)
	{
		if (!((Object)(object)bullet == null))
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

	internal static void ClearMark(Bullet bullet)
	{
		UltimateStarGatlingPatches.ClearTorchMark(bullet);
	}

	internal static void ResetLevelState()
	{
	}
}
