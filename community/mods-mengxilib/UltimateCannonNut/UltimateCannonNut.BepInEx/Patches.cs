using Il2Cpp;
using MelonLoader;
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace UltimateCannonNut.BepInEx;

[HarmonyPatch]
public static class Patches
{
	private static readonly MethodInfo CannonEffectMethod = AccessTools.Method(typeof(Bullet), "CannonEffect", Type.EmptyTypes) ?? AccessTools.Method(typeof(Bullet_melonCannon2), "CannonEffect", Type.EmptyTypes);

	private static readonly System.Collections.Generic.HashSet<IntPtr> ChargeLobBullets = new System.Collections.Generic.HashSet<IntPtr>();

	private static float _synergyMeteorTimer;

	private const float SynergyMeteorInterval = 0.55f;

	private const int SynergyMeteorsPerTick = 2;

	private const float CloudCoverHalfWidth = 3.4f;

	private const float LandSpreadHalfWidth = 4.2f;

	public static void TrackChargeLobBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			ChargeLobBullets.Add(((Il2CppObjectBase)(object)bullet).Pointer);
		}
		catch
		{
		}
	}

	private static bool ConsumeChargeLobBullet(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return false;
		}
		try
		{
			return ChargeLobBullets.Remove(((Il2CppObjectBase)(object)bullet).Pointer);
		}
		catch
		{
			return false;
		}
	}

	[HarmonyPatch(typeof(TypeMgr), "UncrashablePlant")]
	[HarmonyPrefix]
	private static bool TypeMgrUncrashablePlant_Prefix(ref Plant plant, ref bool __result)
	{
		if (Core.IsMine(plant))
		{
			__result = true;
			return false;
		}
		return true;
	}

	[HarmonyPatch(typeof(Plant), "Crashed")]
	[HarmonyPrefix]
	private static bool PlantCrashed_Prefix(Plant __instance, Zombie zombie)
	{
		if (!Core.IsMine(__instance))
		{
			return true;
		}
		try
		{
			if ((UnityEngine.Object)(object)zombie != null)
			{
				zombie.KnockBack(2f, (Zombie.KnockBackReason)2);
			}
		}
		catch
		{
		}
		return false;
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	[HarmonyPrefix]
	private static void PlantTakeDamage_Prefix(Plant __instance, ref int damage, DamageType damageType)
	{
		if (Core.IsMine(__instance) && !__instance.isCrashed && damage > 500)
		{
			damage = 500;
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	[HarmonyPostfix]
	private static void PlantTakeDamage_Postfix(Plant __instance, int damage, DamageType damageType)
	{
		if (Core.IsMine(__instance) && damage > 0 && !__instance.isCrashed)
		{
			UltimateCannonNutComponent component = ((Component)(object)__instance).GetComponent<UltimateCannonNutComponent>();
			if (component != null)
			{
				component.OnSelfDamaged(damage);
			}
		}
	}

	[HarmonyPatch(typeof(BoardAction), "CreateFreeze")]
	[HarmonyPostfix]
	private static void BoardCreateFreeze_Postfix()
	{
		Il2CppSystem.Collections.Generic.List<Plant> allPlants = Lawnf.GetAllPlants();
		if (allPlants == null)
		{
			return;
		}
		foreach (Plant item in allPlants)
		{
			if (Core.IsMine(item) && !item.isCrashed)
			{
				UltimateCannonNutComponent component = ((Component)(object)item).GetComponent<UltimateCannonNutComponent>();
				if (component != null)
				{
					component.OnIceShroomHeal();
				}
			}
		}
	}

	[HarmonyPatch(typeof(Plant), "Start")]
	[HarmonyPostfix]
	private static void PlantStart_Postfix(Plant __instance)
	{
		if (Core.IsMine(__instance) && ((Component)(object)__instance).GetComponent<UltimateCannonNutComponent>() == null)
		{
			((Component)(object)__instance).gameObject.AddComponent<UltimateCannonNutComponent>();
		}
	}

	[HarmonyPatch(typeof(CabbageNut), "SaveDamage")]
	[HarmonyPrefix]
	private static bool CabbageNutSaveDamage_Prefix(CabbageNut __instance)
	{
		return !Core.IsMine((Plant)(object)__instance);
	}

	[HarmonyPatch(typeof(MelonNut), "SaveDamage")]
	[HarmonyPrefix]
	private static bool MelonNutSaveDamage_Prefix(MelonNut __instance)
	{
		return !Core.IsMine((Plant)(object)__instance);
	}

	[HarmonyPatch(typeof(MelonNut), "AnimShoot")]
	[HarmonyPrefix]
	private static bool MelonNutAnimShoot_Prefix(MelonNut __instance)
	{
		if (!Core.IsMine((Plant)(object)__instance))
		{
			return true;
		}
		UltimateCannonNutComponent component = ((Component)(object)__instance).GetComponent<UltimateCannonNutComponent>();
		if (component != null)
		{
			component.AnimShoot();
		}
		return false;
	}

	[HarmonyPatch(typeof(Bullet_cannon), "HitLand")]
	[HarmonyPrefix]
	private static bool BulletCannonHitLand_Prefix(Bullet_cannon __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		try
		{
			if ((UnityEngine.Object)(object)__instance == null || (int)((Bullet)__instance).theBulletType != 187)
			{
				return true;
			}
			if (ConsumeChargeLobBullet((Bullet)(object)__instance))
			{
				DetonateFlatImpact((Bullet)(object)__instance, null);
				return false;
			}
			if ((int)((Bullet)__instance).MoveWay == 9 && (int)((Bullet)__instance).fromType == 5192)
			{
				InvokeCannonEffect((Bullet)(object)__instance);
			}
		}
		catch
		{
		}
		return true;
	}

	private static void DetonateFlatImpact(Bullet bullet, Zombie primary)
	{
		if ((UnityEngine.Object)(object)bullet == null || bullet.dying)
		{
			return;
		}
		Vector3 vector = ((Component)(object)bullet).transform.position;
		try
		{
			if ((UnityEngine.Object)(object)primary != null)
			{
				vector = new Vector3(((((Entity)primary).axis != null) ? ((Entity)primary).axis.position : ((Component)(object)primary).transform.position).x, vector.y, vector.z);
			}
		}
		catch
		{
		}
		bullet.cannonPos = new Vector2(vector.x, vector.y);
		int num = ((bullet.Damage > 0) ? bullet.Damage : 1800);
		int theBulletRow = bullet.theBulletRow;
		try
		{
			global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(66, vector, theBulletRow, true);
		}
		catch
		{
			try
			{
				global::MengxiLib.MelonLoader.ParticleBridge.SpawnLegacy(55, vector, theBulletRow, true);
			}
			catch
			{
			}
		}
		try
		{
			GameAPP.PlaySound(UnityEngine.Random.Range(3, 5), 0.5f, 1f);
		}
		catch
		{
		}
		try
		{
			Collider2D[] array = Physics2D.OverlapCircleAll(new Vector2(vector.x, vector.y), 1.5f);
			if (array != null)
			{
				foreach (Collider2D collider2D in array)
				{
					if (!(collider2D == null))
					{
						Zombie component = collider2D.GetComponent<Zombie>();
						if (!((UnityEngine.Object)(object)component == null) && !component.isMindControlled && component.theHealth > 0 && Math.Abs(component.theZombieRow - theBulletRow) <= 1)
						{
							((Entity)component).TakeDamage(num, (IDamageMaker)null, (DamageType)3, (PlantType)5192, false);
						}
					}
				}
			}
		}
		catch
		{
			try
			{
				if ((UnityEngine.Object)(object)primary != null && !primary.isMindControlled)
				{
					((Entity)primary).TakeDamage(num, (IDamageMaker)null, (DamageType)3, (PlantType)5192, false);
				}
			}
			catch
			{
			}
		}
		try
		{
			bullet.Die();
		}
		catch
		{
		}
	}

	private static void InvokeCannonEffect(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null || CannonEffectMethod == null)
		{
			return;
		}
		try
		{
			CannonEffectMethod.Invoke(bullet, null);
		}
		catch
		{
		}
	}

	[HarmonyPatch(typeof(UltimateWinterCloud), "Update")]
	[HarmonyPostfix]
	private static void UltimateWinterCloudUpdate_Postfix(UltimateWinterCloud __instance)
	{
		if (!Core.BoardHasSynergyPair() || (UnityEngine.Object)(object)__instance == null)
		{
			_synergyMeteorTimer = 0f;
		}
		else
		{
			TickSynergyMeteorFromCloud(__instance);
		}
	}

	private static void TickSynergyMeteorFromCloud(UltimateWinterCloud cloud)
	{
		_synergyMeteorTimer -= Time.deltaTime;
		if (_synergyMeteorTimer > 0f)
		{
			return;
		}
		_synergyMeteorTimer = 0.55f;
		if ((UnityEngine.Object)(object)CreateBullet.Instance == null)
		{
			return;
		}
		Vector3 position;
		try
		{
			position = ((Component)(object)cloud).transform.position;
		}
		catch
		{
			return;
		}
		Board val = null;
		try
		{
			val = cloud.board ?? Board.Instance;
		}
		catch
		{
			val = Board.Instance;
		}
		int maxExclusive = 5;
		try
		{
			if ((UnityEngine.Object)(object)val != null)
			{
				maxExclusive = Math.Max(1, val.rowNum);
			}
		}
		catch
		{
		}
		for (int i = 0; i < 2; i++)
		{
			float t = (float)i / 1f;
			float num = Mathf.Lerp(-3.4f, 3.4f, t);
			num += UnityEngine.Random.Range(-0.45f, 0.45f);
			float num2 = position.x + num;
			float num3 = position.y + UnityEngine.Random.Range(0.3f, 1.2f);
			int num4 = UnityEngine.Random.Range(0, maxExclusive);
			float x = position.x + UnityEngine.Random.Range(-4.2f, 4.2f);
			float y = ResolveLandY(x, num4, position.y - 4f);
			try
			{
				Bullet val2 = CreateBullet.Instance.SetBullet(num2, num3, num4, (BulletType)187, (BulletMoveWay)9, false);
				if (!((UnityEngine.Object)(object)val2 == null))
				{
					val2.cannonPos = new Vector2(x, y);
					ApplyMeteorCannonTrajectory(val2);
				}
			}
			catch
			{
			}
		}
	}

	private static float ResolveLandY(float x, int row, float fallbackY)
	{
		try
		{
			if ((UnityEngine.Object)(object)Mouse.Instance != null)
			{
				return Mouse.Instance.GetLandY(x, row);
			}
		}
		catch
		{
		}
		try
		{
			return Lawnf.GetBoxYFromRow(row, 5);
		}
		catch
		{
			return fallbackY;
		}
	}

	private static void ApplyMeteorCannonTrajectory(Bullet bullet)
	{
		if ((UnityEngine.Object)(object)bullet == null)
		{
			return;
		}
		try
		{
			Vector2 cannonPos = bullet.cannonPos;
			if (cannonPos.x == 0f && cannonPos.y == 0f)
			{
				Vector3 position = ((Component)(object)bullet).transform.position;
				cannonPos = new Vector2(position.x, ResolveLandY(position.x, bullet.theBulletRow, position.y - 3f));
			}
			bullet.MoveWay = (BulletMoveWay)9;
			bullet.cannonPos = cannonPos;
			bullet.theStatus = (BulletStatus)1;
			bullet.fromType = (PlantType)5192;
			bullet.Damage = 1800;
			bullet.acceleration = new Vector2(0f, bullet.acceleration.y);
			bullet.acceleration = new Vector2(bullet.acceleration.x, 0f);
			if (!(bullet.rb != null))
			{
				return;
			}
			float y = 1f;
			try
			{
				Board instance = Board.Instance;
				if ((UnityEngine.Object)(object)instance != null)
				{
					y = Math.Max(1f, (float)instance.rowNum * 0.65f);
				}
			}
			catch
			{
			}
			bullet.rb.velocity = new Vector2(UnityEngine.Random.Range(-1.1f, 1.1f), y);
		}
		catch
		{
		}
	}
}
