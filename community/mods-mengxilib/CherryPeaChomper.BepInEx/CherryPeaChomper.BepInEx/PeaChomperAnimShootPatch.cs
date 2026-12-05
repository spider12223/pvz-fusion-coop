using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace CherryPeaChomper.BepInEx;

[HarmonyPatch(typeof(PeaChomper), "AnimShoot")]
public static class PeaChomperAnimShootPatch
{
	[HarmonyPrefix]
	public static bool Prefix(PeaChomper __instance, ref Bullet __result)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((Object)(object)__instance == null || (int)((Plant)__instance).thePlantType != 2017)
		{
			return true;
		}
		try
		{
			if (((Plant)__instance).shoot == null)
			{
				Transform transform = ((Component)(object)__instance).transform.Find("Shoot");
				if (transform == null)
				{
					transform = ((Component)(object)__instance).transform.Find("shoot");
				}
				if (transform == null)
				{
					return true;
				}
				((Plant)__instance).shoot = transform;
			}
			if ((Object)(object)CreateBullet.Instance == null)
			{
				return true;
			}
			Vector3 position = ((Plant)__instance).shoot.position;
			int thePlantRow = ((Plant)__instance).thePlantRow;
			Bullet val = CreateBullet.Instance.SetBullet(position.x + 0.1f, position.y, thePlantRow, (BulletType)3, (BulletMoveWay)0, false);
			if ((Object)(object)val != null)
			{
				val.Damage = 900;
			}
			GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
			__result = val;
			return false;
		}
		catch
		{
			return true;
		}
	}
}
