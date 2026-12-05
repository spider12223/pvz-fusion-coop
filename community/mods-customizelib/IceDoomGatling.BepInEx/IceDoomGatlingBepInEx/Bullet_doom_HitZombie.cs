using Il2Cpp;
using MelonLoader;
using Object = UnityEngine.Object;
using Math = System.Math;
using Random = UnityEngine.Random;
using Exception = System.Exception;
using Type = System.Type;
using String = System.String;
using CustomizeLib.MelonLoader;
using HarmonyLib;
using Il2CppSystem;
using UnityEngine;

namespace IceDoomGatlingBepInEx;

[HarmonyPatch(typeof(Bullet_doom), "HitZombie")]
public class Bullet_doom_HitZombie
{
	[HarmonyPrefix]
	public static bool Prefix(Bullet_doom __instance, ref Zombie zombie)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Bullet)__instance).theBulletType == Bullet_iceDoomGatling_doom.Bullet_ID || (int)((Bullet)__instance).theBulletType == Bullet_iceDoomGatling_doomBig.Bullet_ID)
		{
			Transform transform = ((Component)__instance).transform;
			Vector3 position = transform.position;
			Particle val = ParticleManager.Instance.SetParticle((ParticleType)28, (Vector2)position, ((Bullet)__instance).theBulletRow, true);
			if ((int)((Bullet)__instance).theStatus == 6)
			{
				if ((Object)(object)val != (Object)null)
				{
					Transform transform2 = val.transform;
					Vector3 localScale = transform2.localScale;
					transform2.localScale = new Vector3(localScale.x * 2f, localScale.y * 2f, localScale.z * 2f);
					AoeDamage.BigBomb(position, 3f, ((Bullet)__instance).zombieLayer, ((Bullet)__instance).theBulletRow, 1800, (PlantType)IceDoomGatling.PlantID);
					GameAPP.board.GetComponent<Board>().boardAction.SetDoom(Mouse.Instance.GetColumnFromX(((Component)((Entity)zombie).axis).transform.position.x), zombie.theZombieRow, false, ((Vector2)(((Entity)zombie).axis.position)), 1800, null, true, (PlantType)(-1), (ParticleType)25);
				}
				zombie.AddfreezeLevel(100, 0);
				GameAPP.PlaySound(41, 0.5f, 1f);
			}
			else
			{
				GameAPP.PlaySound(70, 0.5f, 1f);
				zombie.AddfreezeLevel(10, 0);
			}
			zombie.SetCold(10f, 0, false);
			if (Lawnf.TravelAdvanced((AdvBuff)2000) && (Object)(object)zombie != (Object)null && (Object)(object)((Entity)zombie).axis != (Object)null)
			{
				Vector3 position2 = ((Entity)zombie).axis.position;
				int columnFromX = Mouse.Instance.GetColumnFromX(position2.x);
				int theZombieRow = zombie.theZombieRow;
				Board.Instance.boardAction.SetDoom(columnFromX, theZombieRow, false, ((Vector2)(position2)), 3600, null, true, (PlantType)(-1), (ParticleType)25);
			}
			if ((Object)(object)zombie != (Object)null && ZombieExtensions.GetAttrTimers(zombie).freezeTimer > 0f)
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)3, ((Bullet)__instance).Damage * 4, (PlantType)(-1), false);
			}
			else if ((Object)(object)zombie != (Object)null)
			{
				PlantExtensions.TakeDamage(zombie, (DmgType)3, ((Bullet)__instance).Damage, (PlantType)(-1), false);
			}
			((Bullet)__instance).Die();
			return false;
		}
		return true;
	}
}
