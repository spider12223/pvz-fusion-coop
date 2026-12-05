using Il2Cpp;
using MelonLoader;
using System;
using HarmonyLib;
using MengxiLib.MelonLoader;
using UnityEngine;

namespace CatPot.BepInEx;

[HarmonyPatch(typeof(PeaPumpkin))]
internal static class CatPotPeaPumpkinAnimShootPatch
{
	[HarmonyPatch("AnimShoot")]
	[HarmonyPrefix]
	public static bool AnimShootPrefix(PeaPumpkin __instance)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		if ((UnityEngine.Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 5145)
		{
			return true;
		}
		try
		{
			if (((Plant)__instance).isCrashed || (UnityEngine.Object)(object)Board.Instance == null || (UnityEngine.Object)(object)CreateBullet.Instance == null)
			{
				return false;
			}
			if (((Plant)__instance).shoot == null)
			{
				((Plant)(object)__instance).FindShoot(((Component)(object)__instance).transform);
				if (((Plant)__instance).shoot == null)
				{
					Transform transform = ((Component)(object)__instance).transform.Find("Shoot") ?? ((Component)(object)__instance).transform.Find("shoot");
					if (transform == null && ((Component)(object)__instance).transform.childCount > 0)
					{
						transform = ((Component)(object)__instance).transform.GetChild(0);
					}
					if (transform != null)
					{
						((Plant)__instance).shoot = transform;
					}
				}
			}
			Vector3 vector = ((((Plant)__instance).shoot != null) ? ((Plant)__instance).shoot.position : ((Component)(object)__instance).transform.position);
			int thePlantRow = ((Plant)__instance).thePlantRow;
			float num = 0.06f;
			for (int i = 0; i < 2; i++)
			{
				Bullet val = CreateBullet.Instance.SetBullet(vector.x + ((float)i - 0.5f) * num, vector.y, thePlantRow, (BulletType)12, (BulletMoveWay)3, false);
				if (!((UnityEngine.Object)(object)val == null))
				{
					val.from = (Plant)(object)__instance;
					val.Damage = 20;
					val.fromType = ((Plant)__instance).thePlantType;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[CatPot] AnimShoot: " + ex.Message);
			return false;
		}
	}
}
