using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using UnityEngine;

namespace WildUltimateChomper.BepInEx;

[HarmonyPatch(typeof(UltimateChomper), "AnimShoot")]
public static class UltimateChomperAnimShootPatch
{
	[HarmonyPrefix]
	public static bool Prefix(UltimateChomper __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5187)
		{
			return true;
		}
		try
		{
			if (((Plant)__instance).shoot == null)
			{
				Transform transform = ((Component)(object)__instance).transform.FindChild("Shoot");
				if (transform == null)
				{
					transform = ((Component)(object)__instance).transform.FindChild("shoot");
				}
				if (transform == null)
				{
					return false;
				}
				((Plant)__instance).shoot = transform;
			}
			if ((UnityEngine.Object)(object)CreateBullet.Instance == null)
			{
				return false;
			}
			Vector3 position = ((Plant)__instance).shoot.position;
			int thePlantRow = ((Plant)__instance).thePlantRow;
			int attackDamage = ((Plant)__instance).attackDamage;
			int num = ((Plant)__instance).thePlantHealth / 100;
			int damage = attackDamage + num;
			float[] array = new float[4] { -0.1f, -0.05f, 0.05f, 0.1f };
			for (int i = 0; i < 4; i++)
			{
				Bullet val = CreateBullet.Instance.SetBullet(position.x, position.y + array[i], thePlantRow, (BulletType)3, (BulletMoveWay)0, false);
				if ((UnityEngine.Object)(object)val != null)
				{
					val.Damage = damage;
				}
			}
			GameAPP.PlaySound(UnityEngine.Random.Range(3, 5), 0.5f, 1f);
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogError("[巨型樱桃战神] AnimShoot 补丁错误: " + ex.Message + "\n" + ex.StackTrace);
			return true;
		}
	}
}
