using Il2Cpp;
using MelonLoader;
using HarmonyLib;
using UnityEngine;

namespace DoomBigGatlingPea.BepInEx;

[HarmonyPatch(typeof(BigGatling))]
public static class BigGatlingPatch
{
	[HarmonyPrefix]
	[HarmonyPatch("Shoot1")]
	public static bool PreShoot1(BigGatling __instance, ref Bullet __result)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)((Plant)__instance).thePlantType != 1949)
		{
			return true;
		}
		DoomBigGatlingPea component = ((Component)(object)__instance).gameObject.GetComponent<DoomBigGatlingPea>();
		if (component == null)
		{
			Debug.LogError("Error: DoomBigGatlingPea component not found on BigGatling instance!");
			__result = null;
			return false;
		}
		Vector3 position = ((Plant)component.plant).shoot.position;
		CreateBullet.Instance.SetBullet(position.x, position.y - 0.3f, ((Plant)__instance).thePlantRow, (BulletType)DoomBigGatlingPea.BulletId, (BulletMoveWay)5, false).Damage = 500;
		CreateBullet.Instance.SetBullet(position.x, position.y, ((Plant)__instance).thePlantRow, (BulletType)DoomBigGatlingPea.BulletId, (BulletMoveWay)5, false).Damage = 500;
		CreateBullet.Instance.SetBullet(position.x, position.y + 0.3f, ((Plant)__instance).thePlantRow, (BulletType)DoomBigGatlingPea.BulletId, (BulletMoveWay)5, false).Damage = 500;
		__result = null;
		return false;
	}
}
