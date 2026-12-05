using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace WildUltimateMelon.BepInEx;

[HarmonyPatch]
public static class WildUltimateMelonPatches
{
	private const int PLANT_ID = 1666;

	private const int ORIGINAL_ULTIMATE_MELON_ID = 914;

	private static void ApplyBulletFromPlant(Bullet bullet, UltimateMelon plant)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnityEngine.Object)(object)bullet == null) && !((UnityEngine.Object)(object)plant == null) && (int)((Plant)plant).thePlantType == 1666)
		{
			bullet.from = (Plant)(object)plant;
			bullet.fromType = ((Plant)plant).thePlantType;
			int num = ((Plant)plant).attackDamage;
			if (num <= 0)
			{
				num = 1000;
			}
			bullet.Damage = num;
		}
	}

	[HarmonyPatch(typeof(Thrower), "Shoot1")]
	[HarmonyPostfix]
	public static void Thrower_Shoot1_Postfix(Thrower __instance, ref Bullet __result)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		try
		{
			if (!((UnityEngine.Object)(object)__instance == null) && !((UnityEngine.Object)(object)__result == null) && (int)((Plant)__instance).thePlantType == 1666)
			{
				UltimateMelon val = (UltimateMelon)(object)((__instance is UltimateMelon) ? __instance : null);
				if (val != null && (int)__result.theBulletType == Bullet_UltimateMelon.Bullet_ID)
				{
					ApplyBulletFromPlant(__result, val);
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型究极投手] Thrower.Shoot1补丁错误: " + ex.Message);
		}
	}

	[HarmonyPatch(typeof(UltimateMelon), "GetBulletType")]
	[HarmonyPostfix]
	public static void UltimateMelon_GetBulletType_Postfix(UltimateMelon __instance, ref BulletType __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance != null && (int)((Plant)__instance).thePlantType == 1666)
		{
			__result = (BulletType)Bullet_UltimateMelon.Bullet_ID;
		}
	}

	[HarmonyPatch(typeof(Bullet_ultimateMelon), "HitZombie")]
	[HarmonyPostfix]
	public static void Bullet_ultimateMelon_HitZombie_Postfix(Bullet_ultimateMelon __instance, Zombie zombie)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)zombie == null || (UnityEngine.Object)(object)Board.Instance == null)
		{
			return;
		}
		try
		{
			if ((int)((Bullet)__instance).theBulletType != Bullet_UltimateMelon.Bullet_ID)
			{
				return;
			}
			Plant val = ((Bullet)__instance).from;
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			PlantType thePlantType = val.thePlantType;
			if ((int)thePlantType == 914 || (int)thePlantType != 1666)
			{
				return;
			}
			Vector3 position = ((Component)(object)__instance).transform.position;
			int theZombieRow = zombie.theZombieRow;
			CreateBullet component = ((Component)(object)Board.Instance).GetComponent<CreateBullet>();
			if (!((UnityEngine.Object)(object)component == null))
			{
				for (int i = 0; i < 3; i++)
				{
					CreateSplitBullet(component, position, theZombieRow, (BulletType)61, __instance);
				}
				for (int j = 0; j < 3; j++)
				{
					CreateSplitBullet(component, position, theZombieRow, (BulletType)63, __instance);
				}
				for (int k = 0; k < 3; k++)
				{
					BulletType bulletType = (BulletType)((UnityEngine.Random.Range(0, 100) < 25) ? 62 : 61);
					CreateSplitBullet(component, position, theZombieRow, bulletType, __instance);
				}
				for (int l = 0; l < 3; l++)
				{
					CreateSplitBullet(component, position, theZombieRow, (BulletType)64, __instance);
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型究极投手] HitZombie补丁错误: " + ex.Message);
		}
	}

	private static void CreateSplitBullet(CreateBullet createBullet, Vector3 position, int row, BulletType bulletType, Bullet_ultimateMelon originalBullet)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected I4, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Invalid comparison between Unknown and I4
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Invalid comparison between Unknown and I4
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Invalid comparison between Unknown and I4
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)createBullet == null || (UnityEngine.Object)(object)originalBullet == null)
		{
			return;
		}
		try
		{
			Bullet val = createBullet.SetBullet(position.x, position.y + 0.3f, row, bulletType, (BulletMoveWay)8, false);
			if ((UnityEngine.Object)(object)val != null)
			{
				val.velocity = new Vector2(val.velocity.x, Mathf.Abs(((Bullet)originalBullet).velocity.y) * 0.3f);
				val.velocity = new Vector2(((Bullet)originalBullet).velocity.x * 0.3f, val.velocity.y);
				val.acceleration = new Vector2(val.acceleration.x, ((Bullet)originalBullet).acceleration.y);
				val.Damage = ((int)bulletType - 61) switch
				{
					0 => 20, 
					1 => 40, 
					2 => 40, 
					3 => 80, 
					_ => 20, 
				};
				if (((int)bulletType == 61 || (int)bulletType == 62 || (int)bulletType == 63 || (int)bulletType == 64) && (UnityEngine.Object)(object)originalBullet != null && (UnityEngine.Object)(object)val != null)
				{
					val.melonSputter = ((Bullet)originalBullet).melonSputter;
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型究极投手] CreateSplitBullet错误: " + ex.Message);
		}
	}

	[HarmonyPatch(typeof(Bullet_melon), "AttackOtherZombie")]
	[HarmonyPostfix]
	public static void Bullet_melon_AttackOtherZombie_Postfix(Bullet_melon __instance, Zombie targetZombie, MelonSputterType damageType)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (UnityEngine.Object)(object)targetZombie == null)
		{
			return;
		}
		try
		{
			Plant val = ((Bullet)__instance).from;
			if ((UnityEngine.Object)(object)val == null)
			{
				return;
			}
			PlantType thePlantType = val.thePlantType;
			if ((int)thePlantType == 914 || (int)thePlantType != 1666)
			{
				return;
			}
			BulletType theBulletType = ((Bullet)__instance).theBulletType;
			bool num = (int)theBulletType == 61 || (int)theBulletType == 62 || (int)theBulletType == 63 || (int)theBulletType == 64;
			bool flag = (int)theBulletType == Bullet_UltimateMelon.Bullet_ID;
			if ((num | flag) && (UnityEngine.Object)(object)targetZombie != null)
			{
				targetZombie.poisonLevel += 3;
				int poisonLevel = targetZombie.poisonLevel;
				float num2 = 1f + (float)poisonLevel * 0.1f;
				if (((Bullet)__instance).Damage > 0)
				{
					int damage = ((Bullet)__instance).Damage;
					((Bullet)__instance).Damage = (int)((float)damage * num2);
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型究极投手] AttackOtherZombie补丁错误: " + ex.Message);
		}
	}

	[HarmonyPatch(typeof(Plant), "TakeDamage")]
	[HarmonyPrefix]
	public static bool Plant_TakeDamage_Prefix(Plant __instance, ref int damage)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)__instance.thePlantType != 1666)
		{
			return true;
		}
		if (damage > 15)
		{
			damage = 15;
		}
		return true;
	}

	[HarmonyPatch(typeof(Zombie), "EatEffect")]
	[HarmonyPrefix]
	public static bool Zombie_EatEffect_Prefix(Zombie __instance, ref Plant plant, ref bool __result)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)plant == null || (int)plant.thePlantType != 1666)
		{
			return true;
		}
		if ((UnityEngine.Object)(object)__instance == null)
		{
			return true;
		}
		try
		{
			if (!TypeMgr.IsDriverZombie(__instance.theZombieType) && !__instance.isChangingRow)
			{
				int num = (((int)plant.PotType == 1130) ? 10 : 15);
				__instance.EatGarlic(plant, 0.5f, true);
				__instance.eatGarlic = true;
				__instance.garlicSpeed = 0f;
				((Entity)plant).TakeDamage(num, (IDamageMaker)null, (DamageType)0, (PlantType)(-1), false);
				__result = true;
				return false;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("[巨型究极投手] EatEffect补丁错误: " + ex.Message);
		}
		return true;
	}
}
